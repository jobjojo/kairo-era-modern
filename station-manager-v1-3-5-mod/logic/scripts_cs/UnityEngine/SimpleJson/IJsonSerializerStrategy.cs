namespace SimpleJson;

internal interface IJsonSerializerStrategy
{
	bool TrySerializeNonPrimitiveObject(object input, out object output);
}
