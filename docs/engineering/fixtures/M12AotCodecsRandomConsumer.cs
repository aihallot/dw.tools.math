using Dw.Tools.Math.Ir;
using Dw.Tools.Math.Codecs;
using Dw.Tools.Math.Statistics;
using System.Runtime.CompilerServices;
using System.Xml.Linq;
using System.Security.Cryptography;
using System.Text;
void Need(bool value,string label){if(!value)throw new InvalidDataException(label);}
const string halfJson="{\"version\":\"math-ir/1\",\"root\":{\"kind\":\"exact\",\"numerator\":\"1\",\"denominator\":\"2\"}}";
var half=IrCanonicalJsonCodec.Decode(halfJson);
var digest=Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes("math-ir/1-sha256\nsemantic-structural\n"+halfJson)));
void Admit(bool admitted,IrNode? node,string? text,string? semantic)
{
    Need(admitted&&node is not null&&text=="1/2"&&semantic==digest,"Admitted exact identity.");
    Need(IrCanonicalJsonCodec.Encode(node!)==halfJson,"Original IR.");
}
void Refuse(bool admitted,IrNode? node,string? semantic,string status,string expected)
    =>Need(!admitted&&node is null&&semantic is null&&status==expected,"Typed refusal "+expected);
void Xml(string? actual,string expected)=>Need(actual is not null&&XNode.DeepEquals(XElement.Parse(actual),XElement.Parse(expected)),"XML golden.");
var parsed=CanonicalMathNotation.Parse("1/2");
var rendered=CanonicalMathNotation.Render(half);
Admit(parsed.IsAdmitted,parsed.Expression,parsed.CanonicalText,parsed.SemanticStructuralSha256);
Admit(rendered.IsAdmitted,rendered.Expression,rendered.CanonicalText,rendered.SemanticStructuralSha256);
Need(rendered.CanonicalText=="1/2"&&rendered.Latex=="\\frac{1}{2}"&&parsed.Latex==rendered.Latex,"Notation goldens.");
var latex=BoundedLatexImporter.Import(rendered.Latex!,LatexJuxtapositionConvention.RequireExplicitOperator);
Admit(latex.IsAdmitted,latex.Expression,latex.CanonicalText,latex.SemanticStructuralSha256);
var math=ExactMathMlInterop.Render(half);
Admit(math.IsAdmitted,math.Expression,math.CanonicalText,math.SemanticStructuralSha256);
Xml(math.ContentMathMl,"<math xmlns=\"http://www.w3.org/1998/Math/MathML\"><apply><divide /><cn type=\"integer\">1</cn><cn type=\"integer\">2</cn></apply></math>");
Xml(math.PresentationMathMl,"<math xmlns=\"http://www.w3.org/1998/Math/MathML\"><mfrac><mn>1</mn><mn>2</mn></mfrac></math>");
Xml(math.AnnotatedMathMl,"<math xmlns=\"http://www.w3.org/1998/Math/MathML\"><semantics><mfrac><mn>1</mn><mn>2</mn></mfrac><annotation encoding=\"application/x-dw-math-canonical-text-v1\">1/2</annotation><annotation-xml encoding=\"application/mathml-content+xml\"><apply><divide /><cn type=\"integer\">1</cn><cn type=\"integer\">2</cn></apply></annotation-xml></semantics></math>");
var imported=ExactMathMlInterop.ImportAnnotated(math.AnnotatedMathMl!);
Admit(imported.IsAdmitted,imported.Expression,imported.CanonicalText,imported.SemanticStructuralSha256);
var office=ExactOfficeOmmlCodec.Render(half);
Admit(office.IsAdmitted,office.Expression,office.CanonicalText,office.SemanticStructuralSha256);
Xml(office.Omml,"<m:oMath xmlns:m=\"http://schemas.openxmlformats.org/officeDocument/2006/math\"><m:f><m:num><m:r><m:t>1</m:t></m:r></m:num><m:den><m:r><m:t>2</m:t></m:r></m:den></m:f></m:oMath>");
var officeImported=ExactOfficeOmmlCodec.ImportCanonical(office.Omml!,half);
Admit(officeImported.IsAdmitted,officeImported.Expression,officeImported.CanonicalText,officeImported.SemanticStructuralSha256);
foreach(var (placement,expected) in new[]{(MarkdownMathPlacement.Inline,"$1⁄2$"),(MarkdownMathPlacement.Block,"$$\n1⁄2\n$$")})
{
    var markdown=MarkdownUnicodeMathCodec.Render(half,placement);
    Admit(markdown.IsAdmitted,markdown.Expression,markdown.CanonicalText,markdown.SemanticStructuralSha256);
    Need(markdown.Markdown==expected&&markdown.UnicodeText=="1⁄2","Markdown golden.");
}
var r1=CanonicalMathNotation.Parse("2/4");
Refuse(r1.IsAdmitted,r1.Expression,r1.SemanticStructuralSha256,r1.Status.ToString(),"NonCanonical");
var r2=BoundedLatexImporter.Import("x(y)",LatexJuxtapositionConvention.RequireExplicitOperator);
Refuse(r2.IsAdmitted,r2.Expression,r2.SemanticStructuralSha256,r2.Status.ToString(),"Ambiguous");
var r3=ExactMathMlInterop.ImportAnnotated(math.PresentationMathMl!);
Refuse(r3.IsAdmitted,r3.Expression,r3.SemanticStructuralSha256,r3.Status.ToString(),"PresentationAmbiguous");
var altered=office.Omml!.Replace(">2</m:t>",">9</m:t>",StringComparison.Ordinal);
Need(altered!=office.Omml,"OMML alteration anchor.");
var r4=ExactOfficeOmmlCodec.ImportCanonical(altered,half);
Refuse(r4.IsAdmitted,r4.Expression,r4.SemanticStructuralSha256,r4.Status.ToString(),"IntegrityMismatch");
var r5=MarkdownUnicodeMathCodec.Render(half,(MarkdownMathPlacement)42);
Refuse(r5.IsAdmitted,r5.Expression,r5.SemanticStructuralSha256,r5.Status.ToString(),"Unsupported");
foreach(var (seed,words) in new (ulong,ulong[])[]{
    (0x0000000000000000UL,new ulong[]{0xe220a8397b1dcdafUL,0x6e789e6aa1b965f4UL,0x06c45d188009454fUL,0xf88bb8a8724c81ecUL,0x1b39896a51a8749bUL}),
    (0x0000000000000001UL,new ulong[]{0x910a2dec89025cc1UL,0xbeeb8da1658eec67UL,0xf893a2eefb32555eUL,0x71c18690ee42c90bUL,0x71bb54d8d101b5b9UL}),
    (0x000000000000002aUL,new ulong[]{0xbdd732262feb6e95UL,0x28efe333b266f103UL,0x47526757130f9f52UL,0x581ce1ff0e4ae394UL,0x09bc585a244823f2UL})
})
{
    var rng=new SplitMix64Random(seed);
    foreach(var word in words)Need(rng.NextUInt64()==word,"Historical raw vector.");
    Need(rng.Counter==5,"Counter.");
    var checkpoint=SplitMix64PositionCodec.Format(rng.Snapshot());
    Need(checkpoint=="splitmix64/v1|"+seed.ToString("x16",System.Globalization.CultureInfo.InvariantCulture)+"|0000000000000005","Checkpoint literal.");
    var resumed=SplitMix64Random.FromSnapshot(SplitMix64PositionCodec.Parse(checkpoint));
    Need(resumed.NextUInt64()==rng.NextUInt64()&&resumed.Snapshot()==rng.Snapshot(),"Checkpoint continuation.");
}
var bounded=new SplitMix64Random(0);
foreach(ulong value in new ulong[]{1,0,1,1,1})Need(bounded.NextBoundedUInt64(3,1)==value,"Bounded residue.");
Need(bounded.Counter==5,"Bounded counter.");
var difficult=new SplitMix64Random(0);_=difficult.NextUInt64();
try{_=difficult.NextBoundedUInt64(0x8000000000000001UL,1);throw new InvalidDataException("Missing budget refusal.");}catch(InvalidOperationException){}
Need(difficult.Counter==2,"Rejection consumes word.");
Need(difficult.NextBoundedUInt64(0x8000000000000001UL,2)==0xf88bb8a8724c81ecUL%0x8000000000000001UL&&difficult.Counter==4,"Rejection continuation.");
var full=new SplitMix64Random(0);
Need(full.NextInt64Inclusive(long.MinValue,long.MaxValue,1)==unchecked((long)(0xe220a8397b1dcdafUL^(1UL<<63)))&&full.Counter==1,"Full signed range.");
Console.WriteLine("MATH-RS564-CONSUMER|codecGoldens=8|codecRefusals=5|rawWords=15|checkpoints=3|boundedResidues=5|rejectionBudget=true|signedRange=true|PASS");
Console.WriteLine("MATH-RS564-RUNTIME|dynamicCode="+RuntimeFeature.IsDynamicCodeSupported.ToString().ToLowerInvariant());
