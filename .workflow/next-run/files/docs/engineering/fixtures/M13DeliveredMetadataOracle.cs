using System.Globalization;
using System.Reflection;
using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using System.Reflection.PortableExecutable;
using System.Security.Cryptography;
using System.Text.Json;
using Dw.Tools.NuGet;

// Fixture-only independent oracle. The unchanged RS591/RS592 consumer runs
// first, including its legacy roster and independent raw-signature observations.
internal static class DeliveredMetadataOracle
{
    private static void Need(bool condition, string reason)
    {
        if (!condition) throw new InvalidDataException("M13 delivered metadata: " + reason);
    }

    private static string Sha(byte[] bytes) => Convert.ToHexStringLower(SHA256.HashData(bytes));

    public static void Verify(string[] args)
    {
        Need(args.Length is 2 or 3, "Fixture argument count.");
        var loaded = Sha(File.ReadAllBytes(typeof(DotNetAssemblyMetadataReader).Assembly.Location));
        Need(loaded == args[1], "Exact loaded provider.");
        var bytes = File.ReadAllBytes(args[0]);
        using var pe = new PEReader(new MemoryStream(bytes, writable: false));
        var md = pe.GetMetadataReader();
        var limits = DotNetApiAccountingPolicy.Default;
        Need(limits.Visibility == DotNetApiVisibility.PublicOnly, "Default visibility changed.");
        var pub = Read(bytes, limits);
        var protectedLimits = limits with { Visibility = DotNetApiVisibility.PublicAndProtected };
        var expanded = Read(bytes, protectedLimits);

        CheckRoster(md, bytes, pub, false);
        CheckRoster(md, bytes, expanded, true);
        var expandedTypes = expanded.Types.ToDictionary(x => x.MetadataToken);
        var expandedMethods = expanded.Methods.ToDictionary(x => x.MetadataToken);
        Need(pub.Types.All(x => expandedTypes.TryGetValue(x.MetadataToken, out var y) && x.CanonicalKey == y.CanonicalKey) &&
            pub.Methods.All(x => expandedMethods.TryGetValue(x.MetadataToken, out var y) && x.CanonicalKey == y.CanonicalKey),
            "Canonical identity changed between policies for admitted declarations.");

        var savedCulture = CultureInfo.CurrentCulture;
        var savedUi = CultureInfo.CurrentUICulture;
        try
        {
            var publicBytes = JsonSerializer.SerializeToUtf8Bytes(pub);
            var protectedBytes = JsonSerializer.SerializeToUtf8Bytes(expanded);
            foreach (var name in new[] { "", "fr-BE", "tr-TR" })
            {
                CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo(name);
                CultureInfo.CurrentUICulture = CultureInfo.CurrentCulture;
                Need(JsonSerializer.SerializeToUtf8Bytes(Read(bytes, limits)).SequenceEqual(publicBytes) &&
                    JsonSerializer.SerializeToUtf8Bytes(Read(bytes, protectedLimits)).SequenceEqual(protectedBytes),
                    "Same-byte/policy/culture replay differs.");
            }
        }
        finally
        {
            CultureInfo.CurrentCulture = savedCulture;
            CultureInfo.CurrentUICulture = savedUi;
        }

        if (args.Length == 2) Accounting(md, pub, expanded);
        else Signatures(md, File.ReadAllBytes(args[2]), pub);

        bool Refuses(byte[] data, DotNetApiAccountingLimits policy, DotNetApiAccountingFailureKind kind) =>
            DotNetAssemblyMetadataReader.ReadApiAccounting(data, policy, CancellationToken.None)
                is DotNetApiAccountingOutcome.Failure f && f.Kind == kind;
        Need(Refuses([1, 2, 3, 4], limits, DotNetApiAccountingFailureKind.InvalidDocument) &&
            Refuses(bytes, limits with { MaximumSourceBytes = 1 }, DotNetApiAccountingFailureKind.SourceLimitExceeded) &&
            Refuses(bytes, limits with { MaximumRows = 1 }, DotNetApiAccountingFailureKind.RowLimitExceeded) &&
            Refuses(bytes, limits with { MaximumMethodDefinitions = 1 }, DotNetApiAccountingFailureKind.RowLimitExceeded) &&
            Refuses(bytes, limits with { MaximumWorkUnits = 1 }, DotNetApiAccountingFailureKind.WorkLimitExceeded) &&
            Refuses(bytes, limits with { MaximumOutputBytes = 1 }, DotNetApiAccountingFailureKind.OutputLimitExceeded) &&
            Refuses(bytes, limits with { MaximumRows = 0 }, DotNetApiAccountingFailureKind.InvalidLimits),
            "Expected hard refusal without a partial inventory.");
        var cancelled = false;
        try { _ = DotNetAssemblyMetadataReader.ReadApiAccounting(bytes, limits, new CancellationToken(canceled: true)); }
        catch (OperationCanceledException) { cancelled = true; }
        Need(cancelled, "Pre-cancellation.");
        Console.WriteLine("MATH-RS595-ROWS|public=PASS|protected=PASS|missing=refused|duplicate=refused|drift=refused|repeat=identical|isComplete=false|PASS");
        Console.WriteLine("MATH-RS595-REFUSALS|malformed=PASS|limits=PASS|cancellation=PASS");
        Console.WriteLine("MATH-RS595-EXACT-DLL|sha256=" + loaded + "|fixtureSha256=" + Sha(bytes) + "|inspectedAssembliesLoaded=false|PASS");
    }

    private static DotNetApiAccountingInventory Read(byte[] bytes, DotNetApiAccountingLimits limits) =>
        DotNetAssemblyMetadataReader.ReadApiAccounting(bytes, limits, CancellationToken.None) switch
        {
            DotNetApiAccountingOutcome.Success s => s.Inventory,
            DotNetApiAccountingOutcome.Failure f => throw new InvalidDataException("Delivered provider refused fixture: " + f.Kind),
            _ => throw new InvalidDataException("Unknown accounting outcome.")
        };

    internal static void CheckPhysicalRoster(MetadataReader md, byte[] bytes, DotNetApiAccountingInventory inv, bool protect)
    {
        var scope = md.GetAssemblyDefinition();
        var module = md.GetModuleDefinition();
        Need(inv.SchemaVersion == 1 && !inv.IsComplete && inv.SourceSha256 == Sha(bytes) &&
            inv.SourceBytes == bytes.Length && inv.Assembly.Name == md.GetString(scope.Name) &&
            inv.Assembly.Version == scope.Version.ToString() && inv.Assembly.Culture == md.GetString(scope.Culture) &&
            inv.Assembly.IsUnsigned && inv.Assembly.PublicKeyToken is null &&
            inv.ModuleName == md.GetString(module.Name) && inv.ModuleVersionId == md.GetGuid(module.Mvid) &&
            inv.Visibility == (protect ? DotNetApiVisibility.PublicAndProtected : DotNetApiVisibility.PublicOnly),
            "Assembly scope, source identity or completeness boundary differs.");

        // Independent physical ECMA/BCL roster, not the provider's table counts.
        TableIndex[] ledger = [TableIndex.TypeDef, TableIndex.Field, TableIndex.MethodDef, TableIndex.Param,
            TableIndex.InterfaceImpl, TableIndex.Constant, TableIndex.CustomAttribute, TableIndex.Event,
            TableIndex.Property, TableIndex.MethodSemantics, TableIndex.MethodImpl, TableIndex.ExportedType,
            TableIndex.GenericParam, TableIndex.GenericParamConstraint];
        TableIndex[] auxiliary = [TableIndex.Module, TableIndex.TypeRef, TableIndex.MemberRef, TableIndex.ModuleRef,
            TableIndex.TypeSpec, TableIndex.Assembly, TableIndex.AssemblyRef, TableIndex.File];
        var tables = ledger.Concat(auxiliary).OrderBy(x => (int)x).ToArray();
        Need(inv.TableCounts.Select(x => (x.Table, x.Rows, x.InLedger)).SequenceEqual(
            tables.Select(t => (t.ToString(), md.GetTableRowCount(t), ledger.Contains(t)))), "Independent 22-table census.");
        var expected = ledger.OrderBy(t => (int)t).SelectMany(t => Enumerable.Range(1, md.GetTableRowCount(t))
            .Select(i => (t.ToString(), i))).ToArray();
        var actual = inv.Rows.Select(x => (x.Table, x.Row)).ToArray();
        bool Match(IEnumerable<(string, int)> rows) => rows.SequenceEqual(expected);
        Need(expected.Length > 1 && Match(actual) &&
            !Match(actual.Skip(1)) && !Match(actual.Append(actual[0])) &&
            !Match(actual.Select((row, i) => i == 1 ? actual[0] : row)) &&
            !Match(actual.Select((row, i) => i == 0 ? (row.Table, 0) : row)),
            "Physical roster ordering or missing/duplicate/equal-count duplicate/drift control.");
        Need(inv.Rows.All(x => Enum.IsDefined(x.Disposition) && !string.IsNullOrWhiteSpace(x.Reason) &&
            (x.Table is "Constant" or "MethodSemantics" ? x.MetadataToken is null :
                x.MetadataToken == (((int)Enum.Parse<TableIndex>(x.Table) << 24) | x.Row))),
            "Explicit dispositions and physical row/token distinction.");

    }

    private static void CheckRoster(MetadataReader md, byte[] bytes, DotNetApiAccountingInventory inv, bool protect)
    {
        CheckPhysicalRoster(md, bytes, inv, protect);
        // Independent selection is limited to the known source fixtures.
        bool Visible(TypeDefinitionHandle h)
        {
            var t = md.GetTypeDefinition(h);
            var flags = t.Attributes & TypeAttributes.VisibilityMask;
            var parent = t.GetDeclaringType();
            return parent.IsNil ? flags == TypeAttributes.Public :
                Visible(parent) && (flags == TypeAttributes.NestedPublic ||
                    (protect && flags is TypeAttributes.NestedFamily or TypeAttributes.NestedFamORAssem));
        }
        var selectedTypes = md.TypeDefinitions.Where(Visible).ToArray();
        var selectedMethods = selectedTypes.SelectMany(h => md.GetTypeDefinition(h).GetMethods()).Where(h =>
        {
            var access = md.GetMethodDefinition(h).Attributes & MethodAttributes.MemberAccessMask;
            return access == MethodAttributes.Public ||
                (protect && access is MethodAttributes.Family or MethodAttributes.FamORAssem);
        }).ToArray();
        Need(inv.Types.Select(x => x.MetadataToken).Order().SequenceEqual(selectedTypes.Select(h => MetadataTokens.GetToken(h)).Order()) &&
            inv.Methods.Select(x => x.MetadataToken).Order().SequenceEqual(selectedMethods.Select(h => MetadataTokens.GetToken(h)).Order()),
            "Exact fixture type/method visibility roster.");
        var keys = inv.Types.Select(x => x.CanonicalKey).Concat(inv.Methods.Select(x => x.CanonicalKey)).ToArray();
        Need(keys.All(k => !string.IsNullOrWhiteSpace(k)) && keys.Distinct(StringComparer.Ordinal).Count() == keys.Length,
            "Distinct canonical keys in declared fixture scope.");
        foreach (var h in selectedMethods)
        {
            var m = md.GetMethodDefinition(h);
            var declared = inv.Methods.Single(x => x.MetadataToken == MetadataTokens.GetToken(h));
            Need(declared.OwnerToken == MetadataTokens.GetToken(m.GetDeclaringType()) &&
                declared.Name == md.GetString(m.Name) && declared.RawAttributes == (int)m.Attributes &&
                string.Equals(declared.SignatureHex, Convert.ToHexString(md.GetBlobBytes(m.Signature)), StringComparison.OrdinalIgnoreCase),
                "Independent declared method owner, attributes and raw signature.");
        }
    }

    private static void Accounting(MetadataReader md, DotNetApiAccountingInventory pub, DotNetApiAccountingInventory all)
    {
        TypeDefinitionHandle Top(string name) => md.TypeDefinitions.Single(h =>
            md.GetTypeDefinition(h).GetDeclaringType().IsNil && md.GetString(md.GetTypeDefinition(h).Namespace) == "M13Fixture" &&
            md.GetString(md.GetTypeDefinition(h).Name) == name);
        MethodDefinitionHandle Method(TypeDefinitionHandle t, string name) =>
            md.GetTypeDefinition(t).GetMethods().Single(h => md.GetString(md.GetMethodDefinition(h).Name) == name);
        var derived = Top("Derived");
        var d = md.GetTypeDefinition(derived);
        var owner = MetadataTokens.GetToken(derived);
        var evtHandle = d.GetEvents().Single();
        var e = md.GetEventDefinition(evtHandle);
        var access = e.GetAccessors();
        var evt = pub.Events.Single();
        int[] accessorTokens = [MetadataTokens.GetToken(access.Adder), MetadataTokens.GetToken(access.Remover)];
        Need(evt.MetadataToken == MetadataTokens.GetToken(evtHandle) && evt.OwnerToken == owner && evt.Name == "Changed" &&
            evt.EventTypeToken == MetadataTokens.GetToken(e.Type) &&
            evt.Accessors.Count == 2 && evt.Accessors.All(a => a.SelectedByVisibility) &&
            evt.Accessors.Select(a => a.MethodToken).Order().SequenceEqual(accessorTokens.Order()),
            "Explicit event declaration and accessor association.");
        var semantics = pub.MethodSemantics.Where(x => x.AssociationToken == evt.MetadataToken).ToArray();
        Need(semantics.Length == 2 && semantics.All(x => x.Disposition == DotNetApiRowDisposition.Included &&
            x.SignatureStatus == DotNetApiAccessorSignatureStatus.Compatible && x.DeclaringTypeToken == owner) &&
            semantics.Single(x => x.MethodToken == accessorTokens[0]).RawSemantics == 8 &&
            semantics.Single(x => x.MethodToken == accessorTokens[1]).RawSemantics == 16,
            "Physical event semantics add/remove and signature compatibility.");
        var propertyHandle = d.GetProperties().Single();
        var property = pub.Properties.Single();
        var getter = md.GetPropertyDefinition(propertyHandle).GetAccessors().Getter;
        Need(property.MetadataToken == MetadataTokens.GetToken(propertyHandle) && property.Name == "ReadOnly" &&
            property.Accessors.Count == 1 && property.Accessors[0].MethodToken == MetadataTokens.GetToken(getter) &&
            pub.MethodSemantics.Count(x => x.AssociationToken == property.MetadataToken &&
                x.MethodToken == MetadataTokens.GetToken(getter) &&
                x.SignatureStatus == DotNetApiAccessorSignatureStatus.Compatible) == 1, "Physical property getter.");
        foreach (var h in new[] { md.GetTypeDefinition(Top("Generic" + (char)96 + "1")).GetGenericParameters().Single(),
            md.GetMethodDefinition(Method(derived, "Make")).GetGenericParameters().Single() })
        {
            var gp = md.GetGenericParameter(h);
            var p = pub.GenericParameters.Single(x => x.MetadataToken == MetadataTokens.GetToken(h));
            var constraintHandle = gp.GetConstraints().Single();
            var c = md.GetGenericParameterConstraint(constraintHandle);
            var projected = pub.GenericConstraints.Single(x => x.MetadataToken == MetadataTokens.GetToken(constraintHandle));
            Need(p.OwnerToken == MetadataTokens.GetToken(gp.Parent) && p.Position == gp.Index &&
                p.RawAttributes == (int)gp.Attributes &&
                p.SpecialConstraintFlags == (int)(gp.Attributes & GenericParameterAttributes.SpecialConstraintMask) &&
                p.VarianceFlags == (int)(gp.Attributes & GenericParameterAttributes.VarianceMask) &&
                projected.ParameterToken == p.MetadataToken && projected.ConstraintTypeToken == MetadataTokens.GetToken(c.Type) &&
                projected.Disposition == DotNetApiRowDisposition.Included,
                "Declared type/method generic parameter and constraint relation.");
        }
        foreach (var h in new[] { Method(Top("Base"), "ProtectedScore"), Method(derived, "ProtectedScore") })
        {
            var token = MetadataTokens.GetToken(h);
            Need(!pub.Methods.Any(x => x.MetadataToken == token) && all.Methods.Count(x => x.MetadataToken == token) == 1 &&
                all.Rows.Single(x => x.Table == "MethodDef" && x.MetadataToken == token).Disposition == DotNetApiRowDisposition.Included,
                "Protected method policy delta.");
        }
        Need(!pub.Types.Any(x => x.Name == "ProtectedNested") && all.Types.Count(x => x.Name == "ProtectedNested") == 1 &&
            !all.Types.Any(x => x.Name == "Hidden") && !all.Methods.Any(x => x.Name == "Leaked"), "Protected and hidden type chains.");

        var nested = pub.Types.Where(x => x.Name == "Nested").ToArray();
        Need(nested.Length == 2 && nested.Select(x => x.OwnerToken).ToHashSet().SetEquals(
            new int?[] { MetadataTokens.GetToken(Top("Left")), MetadataTokens.GetToken(Top("Right")) }) &&
            nested.All(x => x.DeclaringTypeKey == pub.Types.Single(t => t.MetadataToken == x.OwnerToken).CanonicalKey) &&
            nested.Select(x => x.CanonicalKey).Distinct(StringComparer.Ordinal).Count() == 2 &&
            pub.Methods.Where(x => x.Name == "Touch").Select(x => x.CanonicalKey).Distinct(StringComparer.Ordinal).Count() == 2,
            "Distinct nested type/declaring chain and method identity.");

        var iface = md.GetInterfaceImplementation(d.GetInterfaceImplementations().Single());
        var implHandle = d.GetMethodImplementations().Single();
        var impl = md.GetMethodImplementation(implHandle);
        var link = pub.MethodImplementations.Single(x => x.MetadataToken == MetadataTokens.GetToken(implHandle));
        var score = pub.Methods.Single(x => x.MetadataToken == MetadataTokens.GetToken(Method(derived, "Score")));
        Need(pub.BaseTypes.Any(x => x.OwnerToken == owner && x.TargetTypeToken == MetadataTokens.GetToken(d.BaseType) &&
                x.Disposition == DotNetApiRowDisposition.Included) &&
            pub.InterfaceImplementations.Any(x => x.OwnerToken == owner && x.TargetTypeToken == MetadataTokens.GetToken(iface.Interface) &&
                x.Disposition == DotNetApiRowDisposition.Included) &&
            link.OwnerToken == owner && link.Body.MetadataToken == MetadataTokens.GetToken(impl.MethodBody) &&
            link.Declaration.MetadataToken == MetadataTokens.GetToken(impl.MethodDeclaration) &&
            !pub.Methods.Any(x => x.MetadataToken == link.Body.MetadataToken) &&
            score.IsVirtual && !score.IsNewSlot && !pub.Methods.Any(x => x.OwnerToken == owner && x.Name == "Inherited"),
            "Declared base/interface/MethodImpl/override flags without inherited duplication.");
        Console.WriteLine("MATH-RS595-ACCOUNTING-CATEGORIES|eventDeclaration=PASS|genericConstraints=PASS|protectedVisibility=PASS|nestedTypeIdentity=PASS|baseInterfaceOverride=PASS");
    }

    private static void Signatures(MetadataReader md, byte[] targetBytes, DotNetApiAccountingInventory inv)
    {
        var surface = inv.Types.Single(x => x.Name == "Surface");
        DotNetApiMethodDeclaration M(string name) => inv.Methods.Single(x => x.OwnerToken == surface.MetadataToken && x.Name == name);
        DotNetApiParameterSlot Slot(string name, int sequence) =>
            inv.ParameterSlots.Single(x => x.OwnerToken == M(name).MetadataToken && x.Sequence == sequence);

        var optional = Slot("Optional", 1);
        var required = Slot("Required", 1);
        var parameter = md.GetParameter(MetadataTokens.ParameterHandle((optional.MetadataToken ??
            throw new InvalidDataException("Optional Param missing.")) & 0x00ffffff));
        var ch = parameter.GetDefaultValue();
        var constant = md.GetConstant(ch);
        var fact = inv.Constants.Single(x => x.Row == MetadataTokens.GetRowNumber(ch));
        Need(optional.HasOptionalFlag == true && optional.HasDefaultFlag == true &&
            optional.DeclaredDefault?.Status == DotNetApiParameterDefaultStatus.Constant &&
            optional.DeclaredDefault?.ConstantRow == fact.Row && fact.OwnerToken == optional.MetadataToken &&
            fact.RawTypeCode == (int)constant.TypeCode && fact.ValueText == "42" &&
            required.HasOptionalFlag == false && required.DeclaredDefault?.Status == DotNetApiParameterDefaultStatus.Absent &&
            M("Required").SignatureHex == M("Optional").SignatureHex, "Declared default versus equal raw signature.");

        foreach (var name in new[] { "NonNullText", "NullableText" })
        foreach (var sequence in new[] { 0, 1 })
        {
            var slot = Slot(name, sequence);
            var source = slot.NullableSource ?? throw new InvalidDataException("Nullable source absent.");
            var application = slot.NullableApplication ?? throw new InvalidDataException("Nullable application absent.");
            byte expected = name == "NonNullText" ? (byte)1 : (byte)2;
            Need(source.Status == DotNetApiNullableSourceStatus.Selected && source.AttributeRow is not null &&
                inv.NullableAttributeFacts.Any(x => x.Row == source.AttributeRow && x.OwnerToken == source.SourceOwnerToken &&
                    x.Flags.Contains(expected)) &&
                application.Status == DotNetApiNullableApplicationStatus.Applied &&
                application.Nodes.Count == 1 && application.Nodes[0].Flag == expected,
                "Declared nullable annotation and attribute provenance: " + name);
        }
        Need(M("NonNullText").SignatureHex == M("NullableText").SignatureHex, "Nullable facts must remain separate from raw signature.");
        Need(Slot("ByRef", 0).DeclaredDirection == DotNetApiParameterDirection.ReturnByReference &&
            Slot("ByRef", 1).IsByRef == true && Slot("ByRef", 1).HasOutFlag == false &&
            Slot("ByRef", 1).DeclaredDirection == DotNetApiParameterDirection.ByReferenceUnspecified &&
            Slot("SetOut", 1).IsByRef == true && Slot("SetOut", 1).HasOutFlag == true &&
            Slot("SetOut", 1).DeclaredDirection == DotNetApiParameterDirection.ByReferenceOut,
            "Structural ref/out and actual parameter flags.");

        using var pe = new PEReader(new MemoryStream(targetBytes, writable: false));
        var target = pe.GetMetadataReader();
        var identity = target.GetAssemblyDefinition();
        var exportedHandle = md.ExportedTypes.Single();
        var row = md.GetExportedType(exportedHandle);
        var forward = inv.ExportedTypes.Single();
        Need(forward.MetadataToken == MetadataTokens.GetToken(exportedHandle) &&
            forward.HasForwarderFlag && forward.Namespace == "M13Forwarded" && forward.Name == "PublicType" &&
            forward.ImplementationToken == MetadataTokens.GetToken(row.Implementation) &&
            forward.TargetAssemblyToken == MetadataTokens.GetToken(row.Implementation) &&
            forward.TargetAssembly?.Name == target.GetString(identity.Name) &&
            forward.TargetAssembly?.Version == identity.Version.ToString() &&
            forward.TargetAssembly?.Culture == target.GetString(identity.Culture) &&
            !inv.Types.Any(x => x.Namespace == "M13Forwarded" && x.Name == "PublicType"),
            "Physical forwarder and declared target identity, not resolved declaration.");
        Console.WriteLine("MATH-RS595-SIGNATURE-CATEGORIES|optionalDefault=PASS|nullableAnnotations=PASS|outDirection=PASS|forwarders=PASS");
    }
}
