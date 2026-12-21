namespace Sandbox;

[AssetType( Name = "Curve Definition", Extension = "curve", Category = "Other", Flags = AssetTypeFlags.NoEmbedding )]
public sealed class CurveDefinition : GameResource
{
	public Curve Curve { get; set; }

	protected override Bitmap CreateAssetTypeIcon( int width, int height )
	{
		return CreateSimpleAssetTypeIcon( "line_curve", width, height );
	}
}
