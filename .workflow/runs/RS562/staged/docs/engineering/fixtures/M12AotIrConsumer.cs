using Dw.Tools.Math.Ir;
using dw.quantities;
using System.Text.Json;
using System.Runtime.CompilerServices;
if(new ExactRational(2,4).ToFractionString()!="1/2")throw new InvalidDataException("Rational normalization.");
foreach(var (json,semantic,presentation) in new (string,string,string)[]{
    ("{\"version\":\"math-ir/1\",\"root\":{\"kind\":\"exact\",\"numerator\":\"-3\",\"denominator\":\"4\"}}","be764c435511c0a2acc8e842949982564e03442e9dc18ece2e2510d5243c3d08","5724c990b31d9622f771dece45ee7064d15a14489f7d5b270085395096045917"),
    ("{\"version\":\"math-ir/1\",\"root\":{\"kind\":\"binary64\",\"bits\":\"8000000000000000\"}}","ff88a8b69c39288759253118335ec3f1fb9f79676f0b363cd8ae8c5fa3d4dcce","22d0b8997de0da80e0ee177057c05f2e3bce39e43d9d82a2e097aef74a81d8f4"),
    ("{\"version\":\"math-ir/1\",\"root\":{\"kind\":\"quantity\",\"value\":{\"kind\":\"exact\",\"numerator\":\"5463\",\"denominator\":\"20\"},\"unit\":\"si.kelvin\",\"system\":\"Si\",\"dimensions\":[0,0,0,0,1,0,0,0],\"temperature\":\"Absolute\"}}","a3ef1a9c8f44e6db44ba21126b1c30e5c32ef23b4cfc15c8a6c1909081f34514","5afa0a200632a702e2a5e9a2cc8cde390da122840f23f01d231cd56c0b304480"),
    ("{\"version\":\"math-ir/1\",\"root\":{\"kind\":\"apply\",\"operator\":\"Add\",\"arguments\":[{\"kind\":\"symbol\",\"identity\":\"free:x\",\"label\":\"x\",\"domain\":\"Real\",\"scope\":null,\"slot\":-1},{\"kind\":\"symbol\",\"identity\":\"bound:scope-a:0\",\"label\":\"x\",\"domain\":\"Real\",\"scope\":\"scope-a\",\"slot\":0}]}}","a030a795d66af555882fec3308e3f374765dd7cc349e5d09aad52f45d1265664","d025ae2a450b20fcbe0785e75095138143bf539b80c8a3f7258430672042a8b6"),
    ("{\"version\":\"math-ir/1\",\"root\":{\"kind\":\"restricted\",\"expression\":{\"kind\":\"apply\",\"operator\":\"Add\",\"arguments\":[{\"kind\":\"symbol\",\"identity\":\"free:x\",\"label\":\"x\",\"domain\":\"Real\",\"scope\":null,\"slot\":-1},{\"kind\":\"exact\",\"numerator\":\"1\",\"denominator\":\"1\"}]},\"assumptions\":[{\"symbol\":{\"kind\":\"symbol\",\"identity\":\"free:x\",\"label\":\"x\",\"domain\":\"Real\",\"scope\":null,\"slot\":-1},\"relation\":\"NotEqual\",\"right\":{\"kind\":\"exact\",\"numerator\":\"0\",\"denominator\":\"1\"}}]}}","fe8403160420193b82899d70d02533e5f226c013709fbe9c474fe10de2f39197","cc2767a756c2fc3e04558658d11af13d8cabb09723a0447c51bb2224d5bd4041")
})
{
    var model=IrCanonicalJsonCodec.Decode(json);
    if(IrCanonicalJsonCodec.Encode(model)!=json || IrCanonicalHashes.SemanticStructuralSha256(model)!=semantic ||
        IrCanonicalHashes.PresentationSha256(model)!=presentation)throw new InvalidDataException("Canonical oracle mismatch.");
}
try{IrCanonicalJsonCodec.Decode("{\"version\":\"math-ir/1\",\"root\":{\"kind\":\"exact\",\"numerator\":\"-6\",\"denominator\":\"8\"}}");throw new InvalidDataException("Missing refusal.");}
catch(FormatException){}
Console.WriteLine("MATH-RS562-CONSUMER|goldens=5|refusals=1|rational=1/2|PASS");
Console.WriteLine("MATH-RS562-RUNTIME|dynamicCode="+RuntimeFeature.IsDynamicCodeSupported.ToString().ToLowerInvariant());
