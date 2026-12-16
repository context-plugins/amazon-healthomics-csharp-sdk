# Reference

Every operation below is shown in its throwing form. On an error status it throws `ApiException<TError>` — the status code, headers, content type and the operation's error type, `RawError` (the raw body) when the spec declares none — and every operation's `…AsResult` sibling returns `ApiResult<TResponse, TError>` instead. A request that produces no usable response surfaces as `SdkConnectionException` or `SdkTimeoutException`, a body that does not match the documented response type as `ResponseDeserializationException`, and a required credential that is not configured, or one that cannot be applied, as `AuthSchemeException`; all of them derive from `SdkException` and name the failed call. See [README → Error Handling](README.md#error-handling).

Every operation also takes an optional `RequestOptions`, after its request record when it has one. It changes the timeout, the number of retries, the headers, the log level or the hooks for that one call. See [README → Per-request options](README.md#per-request-options).

> Source: [AmazonHealthomicsClient](src/AmazonHealthomics/AmazonHealthomicsClient.cs)

## AnnotationStore

> Source: [AnnotationStore](src/AmazonHealthomics/Api/AnnotationStore.cs)

<details>
<summary><code>Task&lt;CreateAnnotationStoreResponse&gt; CreateAnnotationStore(CreateAnnotationStoreRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Amazon Web Services HealthOmics variant stores and annotation stores are no longer open to new customers. Existing customers can continue to use the service as normal. For more information, see Amazon Web Services HealthOmics variant store and annotation store availability change. Creates an annotation store.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AnnotationStore.CreateAnnotationStore(new CreateAnnotationStoreRequest());
    // TODO: Handle 'response' of type CreateAnnotationStoreResponse
}
catch (ApiException<CreateAnnotationStoreError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AnnotationStore.CreateAnnotationStoreAsResult(new CreateAnnotationStoreRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateAnnotationStoreResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateAnnotationStoreRequest](src/AmazonHealthomics/Requests/AnnotationStore/CreateAnnotationStoreRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateAnnotationStoreResponse](src/AmazonHealthomics/Models/CreateAnnotationStoreResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonHealthomics/Core/Exceptions/ApiException.cs)&lt;[CreateAnnotationStoreError](src/AmazonHealthomics/Errors/CreateAnnotationStoreError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateAnnotationStoreResponse, CreateAnnotationStoreError&gt;&gt; CreateAnnotationStoreAsResult(CreateAnnotationStoreRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeleteAnnotationStoreResponse&gt; DeleteAnnotationStore(DeleteAnnotationStoreRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Amazon Web Services HealthOmics variant stores and annotation stores are no longer open to new customers. Existing customers can continue to use the service as normal. For more information, see Amazon Web Services HealthOmics variant store and annotation store availability change. Deletes an annotation store.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AnnotationStore.DeleteAnnotationStore(new DeleteAnnotationStoreRequest
    {
        Name = "some example string",
    });
    // TODO: Handle 'response' of type DeleteAnnotationStoreResponse
}
catch (ApiException<DeleteAnnotationStoreError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AnnotationStore.DeleteAnnotationStoreAsResult(new DeleteAnnotationStoreRequest
{
    Name = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DeleteAnnotationStoreResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteAnnotationStoreRequest](src/AmazonHealthomics/Requests/AnnotationStore/DeleteAnnotationStoreRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteAnnotationStoreResponse](src/AmazonHealthomics/Models/DeleteAnnotationStoreResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonHealthomics/Core/Exceptions/ApiException.cs)&lt;[DeleteAnnotationStoreError](src/AmazonHealthomics/Errors/DeleteAnnotationStoreError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DeleteAnnotationStoreResponse, DeleteAnnotationStoreError&gt;&gt; DeleteAnnotationStoreAsResult(DeleteAnnotationStoreRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetAnnotationStoreResponse&gt; GetAnnotationStore(GetAnnotationStoreRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Amazon Web Services HealthOmics variant stores and annotation stores are no longer open to new customers. Existing customers can continue to use the service as normal. For more information, see Amazon Web Services HealthOmics variant store and annotation store availability change. Gets information about an annotation store.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AnnotationStore.GetAnnotationStore(new GetAnnotationStoreRequest
    {
        Name = "some example string",
    });
    // TODO: Handle 'response' of type GetAnnotationStoreResponse
}
catch (ApiException<GetAnnotationStoreError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AnnotationStore.GetAnnotationStoreAsResult(new GetAnnotationStoreRequest
{
    Name = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetAnnotationStoreResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetAnnotationStoreRequest](src/AmazonHealthomics/Requests/AnnotationStore/GetAnnotationStoreRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetAnnotationStoreResponse](src/AmazonHealthomics/Models/GetAnnotationStoreResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonHealthomics/Core/Exceptions/ApiException.cs)&lt;[GetAnnotationStoreError](src/AmazonHealthomics/Errors/GetAnnotationStoreError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetAnnotationStoreResponse, GetAnnotationStoreError&gt;&gt; GetAnnotationStoreAsResult(GetAnnotationStoreRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateAnnotationStoreResponse&gt; UpdateAnnotationStore(UpdateAnnotationStoreRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Amazon Web Services HealthOmics variant stores and annotation stores are no longer open to new customers. Existing customers can continue to use the service as normal. For more information, see Amazon Web Services HealthOmics variant store and annotation store availability change. Updates an annotation store.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AnnotationStore.UpdateAnnotationStore(new UpdateAnnotationStoreRequest
    {
        Name = "some example string",
    });
    // TODO: Handle 'response' of type UpdateAnnotationStoreResponse
}
catch (ApiException<UpdateAnnotationStoreError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AnnotationStore.UpdateAnnotationStoreAsResult(new UpdateAnnotationStoreRequest
{
    Name = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type UpdateAnnotationStoreResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateAnnotationStoreRequest](src/AmazonHealthomics/Requests/AnnotationStore/UpdateAnnotationStoreRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateAnnotationStoreResponse](src/AmazonHealthomics/Models/UpdateAnnotationStoreResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonHealthomics/Core/Exceptions/ApiException.cs)&lt;[UpdateAnnotationStoreError](src/AmazonHealthomics/Errors/UpdateAnnotationStoreError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;UpdateAnnotationStoreResponse, UpdateAnnotationStoreError&gt;&gt; UpdateAnnotationStoreAsResult(UpdateAnnotationStoreRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## AnnotationStores

> Source: [AnnotationStores](src/AmazonHealthomics/Api/AnnotationStores.cs)

<details>
<summary><code>Task&lt;CreateAnnotationStoreResponse&gt; CreateAnnotationStore2(CreateAnnotationStore2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Amazon Web Services HealthOmics variant stores and annotation stores are no longer open to new customers. Existing customers can continue to use the service as normal. For more information, see Amazon Web Services HealthOmics variant store and annotation store availability change. Creates an annotation store.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AnnotationStores.CreateAnnotationStore2(new CreateAnnotationStore2Request());
    // TODO: Handle 'response' of type CreateAnnotationStoreResponse
}
catch (ApiException<CreateAnnotationStore2Error> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AnnotationStores.CreateAnnotationStore2AsResult(new CreateAnnotationStore2Request());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateAnnotationStoreResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateAnnotationStore2Request](src/AmazonHealthomics/Requests/AnnotationStores/CreateAnnotationStore2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateAnnotationStoreResponse](src/AmazonHealthomics/Models/CreateAnnotationStoreResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonHealthomics/Core/Exceptions/ApiException.cs)&lt;[CreateAnnotationStore2Error](src/AmazonHealthomics/Errors/CreateAnnotationStore2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateAnnotationStoreResponse, CreateAnnotationStore2Error&gt;&gt; CreateAnnotationStore2AsResult(CreateAnnotationStore2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeleteAnnotationStoreResponse&gt; DeleteAnnotationStore2(DeleteAnnotationStore2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Amazon Web Services HealthOmics variant stores and annotation stores are no longer open to new customers. Existing customers can continue to use the service as normal. For more information, see Amazon Web Services HealthOmics variant store and annotation store availability change. Deletes an annotation store.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AnnotationStores.DeleteAnnotationStore2(new DeleteAnnotationStore2Request
    {
        Name = "some example string",
    });
    // TODO: Handle 'response' of type DeleteAnnotationStoreResponse
}
catch (ApiException<DeleteAnnotationStore2Error> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AnnotationStores.DeleteAnnotationStore2AsResult(new DeleteAnnotationStore2Request
{
    Name = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DeleteAnnotationStoreResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteAnnotationStore2Request](src/AmazonHealthomics/Requests/AnnotationStores/DeleteAnnotationStore2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteAnnotationStoreResponse](src/AmazonHealthomics/Models/DeleteAnnotationStoreResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonHealthomics/Core/Exceptions/ApiException.cs)&lt;[DeleteAnnotationStore2Error](src/AmazonHealthomics/Errors/DeleteAnnotationStore2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DeleteAnnotationStoreResponse, DeleteAnnotationStore2Error&gt;&gt; DeleteAnnotationStore2AsResult(DeleteAnnotationStore2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetAnnotationStoreResponse&gt; GetAnnotationStore2(GetAnnotationStore2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Amazon Web Services HealthOmics variant stores and annotation stores are no longer open to new customers. Existing customers can continue to use the service as normal. For more information, see Amazon Web Services HealthOmics variant store and annotation store availability change. Gets information about an annotation store.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AnnotationStores.GetAnnotationStore2(new GetAnnotationStore2Request
    {
        Name = "some example string",
    });
    // TODO: Handle 'response' of type GetAnnotationStoreResponse
}
catch (ApiException<GetAnnotationStore2Error> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AnnotationStores.GetAnnotationStore2AsResult(new GetAnnotationStore2Request
{
    Name = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetAnnotationStoreResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetAnnotationStore2Request](src/AmazonHealthomics/Requests/AnnotationStores/GetAnnotationStore2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetAnnotationStoreResponse](src/AmazonHealthomics/Models/GetAnnotationStoreResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonHealthomics/Core/Exceptions/ApiException.cs)&lt;[GetAnnotationStore2Error](src/AmazonHealthomics/Errors/GetAnnotationStore2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetAnnotationStoreResponse, GetAnnotationStore2Error&gt;&gt; GetAnnotationStore2AsResult(GetAnnotationStore2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListAnnotationStoresResponse&gt; ListAnnotationStores(ListAnnotationStoresRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Amazon Web Services HealthOmics variant stores and annotation stores are no longer open to new customers. Existing customers can continue to use the service as normal. For more information, see Amazon Web Services HealthOmics variant store and annotation store availability change. Retrieves a list of annotation stores.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AnnotationStores.ListAnnotationStores(new ListAnnotationStoresRequest());
    // TODO: Handle 'response' of type ListAnnotationStoresResponse
}
catch (ApiException<ListAnnotationStoresError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AnnotationStores.ListAnnotationStoresAsResult(new ListAnnotationStoresRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListAnnotationStoresResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListAnnotationStoresRequest](src/AmazonHealthomics/Requests/AnnotationStores/ListAnnotationStoresRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListAnnotationStoresResponse](src/AmazonHealthomics/Models/ListAnnotationStoresResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonHealthomics/Core/Exceptions/ApiException.cs)&lt;[ListAnnotationStoresError](src/AmazonHealthomics/Errors/ListAnnotationStoresError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListAnnotationStoresResponse, ListAnnotationStoresError&gt;&gt; ListAnnotationStoresAsResult(ListAnnotationStoresRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateAnnotationStoreResponse&gt; UpdateAnnotationStore2(UpdateAnnotationStore2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Amazon Web Services HealthOmics variant stores and annotation stores are no longer open to new customers. Existing customers can continue to use the service as normal. For more information, see Amazon Web Services HealthOmics variant store and annotation store availability change. Updates an annotation store.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AnnotationStores.UpdateAnnotationStore2(new UpdateAnnotationStore2Request
    {
        Name = "some example string",
    });
    // TODO: Handle 'response' of type UpdateAnnotationStoreResponse
}
catch (ApiException<UpdateAnnotationStore2Error> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AnnotationStores.UpdateAnnotationStore2AsResult(new UpdateAnnotationStore2Request
{
    Name = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type UpdateAnnotationStoreResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateAnnotationStore2Request](src/AmazonHealthomics/Requests/AnnotationStores/UpdateAnnotationStore2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateAnnotationStoreResponse](src/AmazonHealthomics/Models/UpdateAnnotationStoreResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonHealthomics/Core/Exceptions/ApiException.cs)&lt;[UpdateAnnotationStore2Error](src/AmazonHealthomics/Errors/UpdateAnnotationStore2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;UpdateAnnotationStoreResponse, UpdateAnnotationStore2Error&gt;&gt; UpdateAnnotationStore2AsResult(UpdateAnnotationStore2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## ConfigurationApi

> Source: [ConfigurationApi](src/AmazonHealthomics/Api/ConfigurationApi.cs)

<details>
<summary><code>Task&lt;CreateConfigurationResponse&gt; CreateConfiguration(CreateConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Create a new configuration.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ConfigurationApi.CreateConfiguration(new CreateConfigurationRequest());
    // TODO: Handle 'response' of type CreateConfigurationResponse
}
catch (ApiException<CreateConfigurationError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ConfigurationApi.CreateConfigurationAsResult(new CreateConfigurationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateConfigurationResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateConfigurationRequest](src/AmazonHealthomics/Requests/ConfigurationApi/CreateConfigurationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateConfigurationResponse](src/AmazonHealthomics/Models/CreateConfigurationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonHealthomics/Core/Exceptions/ApiException.cs)&lt;[CreateConfigurationError](src/AmazonHealthomics/Errors/CreateConfigurationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateConfigurationResponse, CreateConfigurationError&gt;&gt; CreateConfigurationAsResult(CreateConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; DeleteConfiguration(DeleteConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Delete an existing configuration.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ConfigurationApi.DeleteConfiguration(new DeleteConfigurationRequest
    {
        Name = "some example string",
    });
    // TODO: Handle 'response' of type string
}
catch (ApiException<DeleteConfigurationError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ConfigurationApi.DeleteConfigurationAsResult(new DeleteConfigurationRequest
{
    Name = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type string
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteConfigurationRequest](src/AmazonHealthomics/Requests/ConfigurationApi/DeleteConfigurationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonHealthomics/Core/Exceptions/ApiException.cs)&lt;[DeleteConfigurationError](src/AmazonHealthomics/Errors/DeleteConfigurationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;string, DeleteConfigurationError&gt;&gt; DeleteConfigurationAsResult(DeleteConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetConfigurationResponse&gt; GetConfiguration(GetConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieve configuration details for specified name.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ConfigurationApi.GetConfiguration(new GetConfigurationRequest
    {
        Name = "some example string",
    });
    // TODO: Handle 'response' of type GetConfigurationResponse
}
catch (ApiException<GetConfigurationError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ConfigurationApi.GetConfigurationAsResult(new GetConfigurationRequest
{
    Name = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetConfigurationResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetConfigurationRequest](src/AmazonHealthomics/Requests/ConfigurationApi/GetConfigurationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetConfigurationResponse](src/AmazonHealthomics/Models/GetConfigurationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonHealthomics/Core/Exceptions/ApiException.cs)&lt;[GetConfigurationError](src/AmazonHealthomics/Errors/GetConfigurationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetConfigurationResponse, GetConfigurationError&gt;&gt; GetConfigurationAsResult(GetConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListConfigurationsResponse&gt; ListConfigurations(ListConfigurationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List all configurations for the account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ConfigurationApi.ListConfigurations(new ListConfigurationsRequest());
    // TODO: Handle 'response' of type ListConfigurationsResponse
}
catch (ApiException<ListConfigurationsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ConfigurationApi.ListConfigurationsAsResult(new ListConfigurationsRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListConfigurationsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListConfigurationsRequest](src/AmazonHealthomics/Requests/ConfigurationApi/ListConfigurationsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListConfigurationsResponse](src/AmazonHealthomics/Models/ListConfigurationsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonHealthomics/Core/Exceptions/ApiException.cs)&lt;[ListConfigurationsError](src/AmazonHealthomics/Errors/ListConfigurationsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListConfigurationsResponse, ListConfigurationsError&gt;&gt; ListConfigurationsAsResult(ListConfigurationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Import

> Source: [Import](src/AmazonHealthomics/Api/Import.cs)

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; CancelAnnotationImportJob(CancelAnnotationImportJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Amazon Web Services HealthOmics variant stores and annotation stores are no longer open to new customers. Existing customers can continue to use the service as normal. For more information, see Amazon Web Services HealthOmics variant store and annotation store availability change. Cancels an annotation import job.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Import.CancelAnnotationImportJob(new CancelAnnotationImportJobRequest
    {
        JobId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<CancelAnnotationImportJobError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Import.CancelAnnotationImportJobAsResult(new CancelAnnotationImportJobRequest
{
    JobId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CancelAnnotationImportJobRequest](src/AmazonHealthomics/Requests/Import/CancelAnnotationImportJobRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonHealthomics/Core/Exceptions/ApiException.cs)&lt;[CancelAnnotationImportJobError](src/AmazonHealthomics/Errors/CancelAnnotationImportJobError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, CancelAnnotationImportJobError&gt;&gt; CancelAnnotationImportJobAsResult(CancelAnnotationImportJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; CancelVariantImportJob(CancelVariantImportJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Amazon Web Services HealthOmics variant stores and annotation stores are no longer open to new customers. Existing customers can continue to use the service as normal. For more information, see Amazon Web Services HealthOmics variant store and annotation store availability change. Cancels a variant import job.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Import.CancelVariantImportJob(new CancelVariantImportJobRequest
    {
        JobId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<CancelVariantImportJobError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Import.CancelVariantImportJobAsResult(new CancelVariantImportJobRequest
{
    JobId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CancelVariantImportJobRequest](src/AmazonHealthomics/Requests/Import/CancelVariantImportJobRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonHealthomics/Core/Exceptions/ApiException.cs)&lt;[CancelVariantImportJobError](src/AmazonHealthomics/Errors/CancelVariantImportJobError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, CancelVariantImportJobError&gt;&gt; CancelVariantImportJobAsResult(CancelVariantImportJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetAnnotationImportResponse&gt; GetAnnotationImportJob(GetAnnotationImportJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Amazon Web Services HealthOmics variant stores and annotation stores are no longer open to new customers. Existing customers can continue to use the service as normal. For more information, see Amazon Web Services HealthOmics variant store and annotation store availability change. Gets information about an annotation import job.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Import.GetAnnotationImportJob(new GetAnnotationImportJobRequest
    {
        JobId = "some example string",
    });
    // TODO: Handle 'response' of type GetAnnotationImportResponse
}
catch (ApiException<GetAnnotationImportJobError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Import.GetAnnotationImportJobAsResult(new GetAnnotationImportJobRequest
{
    JobId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetAnnotationImportResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetAnnotationImportJobRequest](src/AmazonHealthomics/Requests/Import/GetAnnotationImportJobRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetAnnotationImportResponse](src/AmazonHealthomics/Models/GetAnnotationImportResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonHealthomics/Core/Exceptions/ApiException.cs)&lt;[GetAnnotationImportJobError](src/AmazonHealthomics/Errors/GetAnnotationImportJobError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetAnnotationImportResponse, GetAnnotationImportJobError&gt;&gt; GetAnnotationImportJobAsResult(GetAnnotationImportJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetVariantImportResponse&gt; GetVariantImportJob(GetVariantImportJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Amazon Web Services HealthOmics variant stores and annotation stores are no longer open to new customers. Existing customers can continue to use the service as normal. For more information, see Amazon Web Services HealthOmics variant store and annotation store availability change. Gets information about a variant import job.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Import.GetVariantImportJob(new GetVariantImportJobRequest
    {
        JobId = "some example string",
    });
    // TODO: Handle 'response' of type GetVariantImportResponse
}
catch (ApiException<GetVariantImportJobError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Import.GetVariantImportJobAsResult(new GetVariantImportJobRequest
{
    JobId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetVariantImportResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetVariantImportJobRequest](src/AmazonHealthomics/Requests/Import/GetVariantImportJobRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetVariantImportResponse](src/AmazonHealthomics/Models/GetVariantImportResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonHealthomics/Core/Exceptions/ApiException.cs)&lt;[GetVariantImportJobError](src/AmazonHealthomics/Errors/GetVariantImportJobError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetVariantImportResponse, GetVariantImportJobError&gt;&gt; GetVariantImportJobAsResult(GetVariantImportJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListAnnotationImportJobsResponse&gt; ListAnnotationImportJobs(ListAnnotationImportJobsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Amazon Web Services HealthOmics variant stores and annotation stores are no longer open to new customers. Existing customers can continue to use the service as normal. For more information, see Amazon Web Services HealthOmics variant store and annotation store availability change. Retrieves a list of annotation import jobs.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Import.ListAnnotationImportJobs(new ListAnnotationImportJobsRequest());
    // TODO: Handle 'response' of type ListAnnotationImportJobsResponse
}
catch (ApiException<ListAnnotationImportJobsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Import.ListAnnotationImportJobsAsResult(new ListAnnotationImportJobsRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListAnnotationImportJobsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListAnnotationImportJobsRequest](src/AmazonHealthomics/Requests/Import/ListAnnotationImportJobsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListAnnotationImportJobsResponse](src/AmazonHealthomics/Models/ListAnnotationImportJobsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonHealthomics/Core/Exceptions/ApiException.cs)&lt;[ListAnnotationImportJobsError](src/AmazonHealthomics/Errors/ListAnnotationImportJobsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListAnnotationImportJobsResponse, ListAnnotationImportJobsError&gt;&gt; ListAnnotationImportJobsAsResult(ListAnnotationImportJobsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListVariantImportJobsResponse&gt; ListVariantImportJobs(ListVariantImportJobsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Amazon Web Services HealthOmics variant stores and annotation stores are no longer open to new customers. Existing customers can continue to use the service as normal. For more information, see Amazon Web Services HealthOmics variant store and annotation store availability change. Retrieves a list of variant import jobs.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Import.ListVariantImportJobs(new ListVariantImportJobsRequest());
    // TODO: Handle 'response' of type ListVariantImportJobsResponse
}
catch (ApiException<ListVariantImportJobsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Import.ListVariantImportJobsAsResult(new ListVariantImportJobsRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListVariantImportJobsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListVariantImportJobsRequest](src/AmazonHealthomics/Requests/Import/ListVariantImportJobsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListVariantImportJobsResponse](src/AmazonHealthomics/Models/ListVariantImportJobsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonHealthomics/Core/Exceptions/ApiException.cs)&lt;[ListVariantImportJobsError](src/AmazonHealthomics/Errors/ListVariantImportJobsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListVariantImportJobsResponse, ListVariantImportJobsError&gt;&gt; ListVariantImportJobsAsResult(ListVariantImportJobsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;StartAnnotationImportResponse&gt; StartAnnotationImportJob(StartAnnotationImportJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Amazon Web Services HealthOmics variant stores and annotation stores are no longer open to new customers. Existing customers can continue to use the service as normal. For more information, see Amazon Web Services HealthOmics variant store and annotation store availability change. Starts an annotation import job.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Import.StartAnnotationImportJob(new StartAnnotationImportJobRequest());
    // TODO: Handle 'response' of type StartAnnotationImportResponse
}
catch (ApiException<StartAnnotationImportJobError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Import.StartAnnotationImportJobAsResult(new StartAnnotationImportJobRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type StartAnnotationImportResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartAnnotationImportJobRequest](src/AmazonHealthomics/Requests/Import/StartAnnotationImportJobRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[StartAnnotationImportResponse](src/AmazonHealthomics/Models/StartAnnotationImportResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonHealthomics/Core/Exceptions/ApiException.cs)&lt;[StartAnnotationImportJobError](src/AmazonHealthomics/Errors/StartAnnotationImportJobError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;StartAnnotationImportResponse, StartAnnotationImportJobError&gt;&gt; StartAnnotationImportJobAsResult(StartAnnotationImportJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;StartVariantImportResponse&gt; StartVariantImportJob(StartVariantImportJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Amazon Web Services HealthOmics variant stores and annotation stores are no longer open to new customers. Existing customers can continue to use the service as normal. For more information, see Amazon Web Services HealthOmics variant store and annotation store availability change. Starts a variant import job.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Import.StartVariantImportJob(new StartVariantImportJobRequest());
    // TODO: Handle 'response' of type StartVariantImportResponse
}
catch (ApiException<StartVariantImportJobError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Import.StartVariantImportJobAsResult(new StartVariantImportJobRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type StartVariantImportResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartVariantImportJobRequest](src/AmazonHealthomics/Requests/Import/StartVariantImportJobRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[StartVariantImportResponse](src/AmazonHealthomics/Models/StartVariantImportResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonHealthomics/Core/Exceptions/ApiException.cs)&lt;[StartVariantImportJobError](src/AmazonHealthomics/Errors/StartVariantImportJobError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;StartVariantImportResponse, StartVariantImportJobError&gt;&gt; StartVariantImportJobAsResult(StartVariantImportJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Operations

> Source: [Operations](src/AmazonHealthomics/Api/Operations.cs)

<details>
<summary><code>Task&lt;DeleteAnnotationStoreVersionsResponse&gt; DeleteAnnotationStoreVersions(DeleteAnnotationStoreVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes one or multiple versions of an annotation store.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.DeleteAnnotationStoreVersions(new DeleteAnnotationStoreVersionsRequest
    {
        Name = "some example string",
    });
    // TODO: Handle 'response' of type DeleteAnnotationStoreVersionsResponse
}
catch (ApiException<DeleteAnnotationStoreVersionsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.DeleteAnnotationStoreVersionsAsResult(new DeleteAnnotationStoreVersionsRequest
{
    Name = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DeleteAnnotationStoreVersionsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteAnnotationStoreVersionsRequest](src/AmazonHealthomics/Requests/Operations/DeleteAnnotationStoreVersionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteAnnotationStoreVersionsResponse](src/AmazonHealthomics/Models/DeleteAnnotationStoreVersionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonHealthomics/Core/Exceptions/ApiException.cs)&lt;[DeleteAnnotationStoreVersionsError](src/AmazonHealthomics/Errors/DeleteAnnotationStoreVersionsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DeleteAnnotationStoreVersionsResponse, DeleteAnnotationStoreVersionsError&gt;&gt; DeleteAnnotationStoreVersionsAsResult(DeleteAnnotationStoreVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListAnnotationStoreVersionsResponse&gt; ListAnnotationStoreVersions(ListAnnotationStoreVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the versions of an annotation store.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListAnnotationStoreVersions(new ListAnnotationStoreVersionsRequest
    {
        Name = "some example string",
    });
    // TODO: Handle 'response' of type ListAnnotationStoreVersionsResponse
}
catch (ApiException<ListAnnotationStoreVersionsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ListAnnotationStoreVersionsAsResult(new ListAnnotationStoreVersionsRequest
{
    Name = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListAnnotationStoreVersionsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListAnnotationStoreVersionsRequest](src/AmazonHealthomics/Requests/Operations/ListAnnotationStoreVersionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListAnnotationStoreVersionsResponse](src/AmazonHealthomics/Models/ListAnnotationStoreVersionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonHealthomics/Core/Exceptions/ApiException.cs)&lt;[ListAnnotationStoreVersionsError](src/AmazonHealthomics/Errors/ListAnnotationStoreVersionsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListAnnotationStoreVersionsResponse, ListAnnotationStoreVersionsError&gt;&gt; ListAnnotationStoreVersionsAsResult(ListAnnotationStoreVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListSharesResponse&gt; ListShares(ListSharesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves the resource shares associated with an account. Use the filter parameter to retrieve a specific subset of the shares.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListShares(new ListSharesRequest());
    // TODO: Handle 'response' of type ListSharesResponse
}
catch (ApiException<ListSharesError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ListSharesAsResult(new ListSharesRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListSharesResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListSharesRequest](src/AmazonHealthomics/Requests/Operations/ListSharesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListSharesResponse](src/AmazonHealthomics/Models/ListSharesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonHealthomics/Core/Exceptions/ApiException.cs)&lt;[ListSharesError](src/AmazonHealthomics/Errors/ListSharesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListSharesResponse, ListSharesError&gt;&gt; ListSharesAsResult(ListSharesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Referencestore

> Source: [Referencestore](src/AmazonHealthomics/Api/Referencestore.cs)

<details>
<summary><code>Task&lt;CreateReferenceStoreResponse&gt; CreateReferenceStore(CreateReferenceStoreRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a reference store and returns metadata in JSON format. Reference stores are used to store reference genomes in FASTA format. A reference store is created when the first reference genome is imported. To import additional reference genomes from an Amazon S3 bucket, use the StartReferenceImportJob API operation. For more information, see Creating a HealthOmics reference store in the Amazon Web Services HealthOmics User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Referencestore.CreateReferenceStore(new CreateReferenceStoreRequest());
    // TODO: Handle 'response' of type CreateReferenceStoreResponse
}
catch (ApiException<CreateReferenceStoreError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Referencestore.CreateReferenceStoreAsResult(new CreateReferenceStoreRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateReferenceStoreResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateReferenceStoreRequest](src/AmazonHealthomics/Requests/Referencestore/CreateReferenceStoreRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateReferenceStoreResponse](src/AmazonHealthomics/Models/CreateReferenceStoreResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonHealthomics/Core/Exceptions/ApiException.cs)&lt;[CreateReferenceStoreError](src/AmazonHealthomics/Errors/CreateReferenceStoreError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateReferenceStoreResponse, CreateReferenceStoreError&gt;&gt; CreateReferenceStoreAsResult(CreateReferenceStoreRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteReference(DeleteReferenceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a reference genome and returns a response with no body if the operation is successful. The read set associated with the reference genome must first be deleted before deleting the reference genome. After the reference genome is deleted, you can delete the reference store using the DeleteReferenceStore API operation. For more information, see Deleting HealthOmics reference and sequence stores in the Amazon Web Services HealthOmics User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Referencestore.DeleteReference(new DeleteReferenceRequest
    {
        Id = "some example string",
        ReferenceStoreId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteReferenceError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Referencestore.DeleteReferenceAsResult(new DeleteReferenceRequest
{
    Id = "some example string",
    ReferenceStoreId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteReferenceRequest](src/AmazonHealthomics/Requests/Referencestore/DeleteReferenceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonHealthomics/Core/Exceptions/ApiException.cs)&lt;[DeleteReferenceError](src/AmazonHealthomics/Errors/DeleteReferenceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, DeleteReferenceError&gt;&gt; DeleteReferenceAsResult(DeleteReferenceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteReferenceStore(DeleteReferenceStoreRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a reference store and returns a response with no body if the operation is successful. You can only delete a reference store when it does not contain any reference genomes. To empty a reference store, use DeleteReference. For more information about your workflow status, see Deleting HealthOmics reference and sequence stores in the Amazon Web Services HealthOmics User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Referencestore.DeleteReferenceStore(new DeleteReferenceStoreRequest
    {
        Id = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteReferenceStoreError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Referencestore.DeleteReferenceStoreAsResult(new DeleteReferenceStoreRequest
{
    Id = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteReferenceStoreRequest](src/AmazonHealthomics/Requests/Referencestore/DeleteReferenceStoreRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonHealthomics/Core/Exceptions/ApiException.cs)&lt;[DeleteReferenceStoreError](src/AmazonHealthomics/Errors/DeleteReferenceStoreError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, DeleteReferenceStoreError&gt;&gt; DeleteReferenceStoreAsResult(DeleteReferenceStoreRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetReferenceResponse&gt; GetReference(GetReferenceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Downloads parts of data from a reference genome and returns the reference file in the same format that it was uploaded. For more information, see Creating a HealthOmics reference store in the Amazon Web Services HealthOmics User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Referencestore.GetReference(new GetReferenceRequest
    {
        Id = "some example string",
        ReferenceStoreId = "some example string",
        PartNumber = 1,
    });
    // TODO: Handle 'response' of type GetReferenceResponse
}
catch (ApiException<GetReferenceError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Referencestore.GetReferenceAsResult(new GetReferenceRequest
{
    Id = "some example string",
    ReferenceStoreId = "some example string",
    PartNumber = 1,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetReferenceResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetReferenceRequest](src/AmazonHealthomics/Requests/Referencestore/GetReferenceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetReferenceResponse](src/AmazonHealthomics/Models/GetReferenceResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonHealthomics/Core/Exceptions/ApiException.cs)&lt;[GetReferenceError](src/AmazonHealthomics/Errors/GetReferenceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetReferenceResponse, GetReferenceError&gt;&gt; GetReferenceAsResult(GetReferenceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetReferenceImportJobResponse&gt; GetReferenceImportJob(GetReferenceImportJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Monitors the status of a reference import job. This operation can be called after calling the StartReferenceImportJob operation.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Referencestore.GetReferenceImportJob(new GetReferenceImportJobRequest
    {
        Id = "some example string",
        ReferenceStoreId = "some example string",
    });
    // TODO: Handle 'response' of type GetReferenceImportJobResponse
}
catch (ApiException<GetReferenceImportJobError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Referencestore.GetReferenceImportJobAsResult(new GetReferenceImportJobRequest
{
    Id = "some example string",
    ReferenceStoreId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetReferenceImportJobResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetReferenceImportJobRequest](src/AmazonHealthomics/Requests/Referencestore/GetReferenceImportJobRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetReferenceImportJobResponse](src/AmazonHealthomics/Models/GetReferenceImportJobResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonHealthomics/Core/Exceptions/ApiException.cs)&lt;[GetReferenceImportJobError](src/AmazonHealthomics/Errors/GetReferenceImportJobError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetReferenceImportJobResponse, GetReferenceImportJobError&gt;&gt; GetReferenceImportJobAsResult(GetReferenceImportJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetReferenceMetadataResponse&gt; GetReferenceMetadata(GetReferenceMetadataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves metadata for a reference genome. This operation returns the number of parts, part size, and MD5 of an entire file. This operation does not return tags. To retrieve the list of tags for a read set, use the ListTagsForResource API operation.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Referencestore.GetReferenceMetadata(new GetReferenceMetadataRequest
    {
        Id = "some example string",
        ReferenceStoreId = "some example string",
    });
    // TODO: Handle 'response' of type GetReferenceMetadataResponse
}
catch (ApiException<GetReferenceMetadataError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Referencestore.GetReferenceMetadataAsResult(new GetReferenceMetadataRequest
{
    Id = "some example string",
    ReferenceStoreId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetReferenceMetadataResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetReferenceMetadataRequest](src/AmazonHealthomics/Requests/Referencestore/GetReferenceMetadataRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetReferenceMetadataResponse](src/AmazonHealthomics/Models/GetReferenceMetadataResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonHealthomics/Core/Exceptions/ApiException.cs)&lt;[GetReferenceMetadataError](src/AmazonHealthomics/Errors/GetReferenceMetadataError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetReferenceMetadataResponse, GetReferenceMetadataError&gt;&gt; GetReferenceMetadataAsResult(GetReferenceMetadataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetReferenceStoreResponse&gt; GetReferenceStore(GetReferenceStoreRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about a reference store.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Referencestore.GetReferenceStore(new GetReferenceStoreRequest
    {
        Id = "some example string",
    });
    // TODO: Handle 'response' of type GetReferenceStoreResponse
}
catch (ApiException<GetReferenceStoreError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Referencestore.GetReferenceStoreAsResult(new GetReferenceStoreRequest
{
    Id = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetReferenceStoreResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetReferenceStoreRequest](src/AmazonHealthomics/Requests/Referencestore/GetReferenceStoreRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetReferenceStoreResponse](src/AmazonHealthomics/Models/GetReferenceStoreResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonHealthomics/Core/Exceptions/ApiException.cs)&lt;[GetReferenceStoreError](src/AmazonHealthomics/Errors/GetReferenceStoreError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetReferenceStoreResponse, GetReferenceStoreError&gt;&gt; GetReferenceStoreAsResult(GetReferenceStoreRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListReferenceImportJobsResponse&gt; ListReferenceImportJobs(ListReferenceImportJobsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves the metadata of one or more reference import jobs for a reference store.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Referencestore.ListReferenceImportJobs(new ListReferenceImportJobsRequest
    {
        ReferenceStoreId = "some example string",
    });
    // TODO: Handle 'response' of type ListReferenceImportJobsResponse
}
catch (ApiException<ListReferenceImportJobsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Referencestore.ListReferenceImportJobsAsResult(new ListReferenceImportJobsRequest
{
    ReferenceStoreId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListReferenceImportJobsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListReferenceImportJobsRequest](src/AmazonHealthomics/Requests/Referencestore/ListReferenceImportJobsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListReferenceImportJobsResponse](src/AmazonHealthomics/Models/ListReferenceImportJobsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonHealthomics/Core/Exceptions/ApiException.cs)&lt;[ListReferenceImportJobsError](src/AmazonHealthomics/Errors/ListReferenceImportJobsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListReferenceImportJobsResponse, ListReferenceImportJobsError&gt;&gt; ListReferenceImportJobsAsResult(ListReferenceImportJobsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListReferenceStoresResponse&gt; ListReferenceStores(ListReferenceStoresRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a list of reference stores linked to your account and returns their metadata in JSON format. For more information, see Creating a reference store in the Amazon Web Services HealthOmics User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Referencestore.ListReferenceStores(new ListReferenceStoresRequest());
    // TODO: Handle 'response' of type ListReferenceStoresResponse
}
catch (ApiException<ListReferenceStoresError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Referencestore.ListReferenceStoresAsResult(new ListReferenceStoresRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListReferenceStoresResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListReferenceStoresRequest](src/AmazonHealthomics/Requests/Referencestore/ListReferenceStoresRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListReferenceStoresResponse](src/AmazonHealthomics/Models/ListReferenceStoresResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonHealthomics/Core/Exceptions/ApiException.cs)&lt;[ListReferenceStoresError](src/AmazonHealthomics/Errors/ListReferenceStoresError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListReferenceStoresResponse, ListReferenceStoresError&gt;&gt; ListReferenceStoresAsResult(ListReferenceStoresRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListReferencesResponse&gt; ListReferences(ListReferencesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves the metadata of one or more reference genomes in a reference store. For more information, see Creating a reference store in the Amazon Web Services HealthOmics User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Referencestore.ListReferences(new ListReferencesRequest
    {
        ReferenceStoreId = "some example string",
    });
    // TODO: Handle 'response' of type ListReferencesResponse
}
catch (ApiException<ListReferencesError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Referencestore.ListReferencesAsResult(new ListReferencesRequest
{
    ReferenceStoreId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListReferencesResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListReferencesRequest](src/AmazonHealthomics/Requests/Referencestore/ListReferencesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListReferencesResponse](src/AmazonHealthomics/Models/ListReferencesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonHealthomics/Core/Exceptions/ApiException.cs)&lt;[ListReferencesError](src/AmazonHealthomics/Errors/ListReferencesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListReferencesResponse, ListReferencesError&gt;&gt; ListReferencesAsResult(ListReferencesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;StartReferenceImportJobResponse&gt; StartReferenceImportJob(StartReferenceImportJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Imports a reference genome from Amazon S3 into a specified reference store. You can have multiple reference genomes in a reference store. You can only import reference genomes one at a time into each reference store. Monitor the status of your reference import job by using the GetReferenceImportJob API operation.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Referencestore.StartReferenceImportJob(new StartReferenceImportJobRequest
    {
        ReferenceStoreId = "some example string",
    });
    // TODO: Handle 'response' of type StartReferenceImportJobResponse
}
catch (ApiException<StartReferenceImportJobError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Referencestore.StartReferenceImportJobAsResult(new StartReferenceImportJobRequest
{
    ReferenceStoreId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type StartReferenceImportJobResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartReferenceImportJobRequest](src/AmazonHealthomics/Requests/Referencestore/StartReferenceImportJobRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[StartReferenceImportJobResponse](src/AmazonHealthomics/Models/StartReferenceImportJobResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonHealthomics/Core/Exceptions/ApiException.cs)&lt;[StartReferenceImportJobError](src/AmazonHealthomics/Errors/StartReferenceImportJobError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;StartReferenceImportJobResponse, StartReferenceImportJobError&gt;&gt; StartReferenceImportJobAsResult(StartReferenceImportJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Referencestores

> Source: [Referencestores](src/AmazonHealthomics/Api/Referencestores.cs)

<details>
<summary><code>Task&lt;ListReferenceStoresResponse&gt; ListReferenceStores2(ListReferenceStores2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a list of reference stores linked to your account and returns their metadata in JSON format. For more information, see Creating a reference store in the Amazon Web Services HealthOmics User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Referencestores.ListReferenceStores2(new ListReferenceStores2Request());
    // TODO: Handle 'response' of type ListReferenceStoresResponse
}
catch (ApiException<ListReferenceStores2Error> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Referencestores.ListReferenceStores2AsResult(new ListReferenceStores2Request());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListReferenceStoresResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListReferenceStores2Request](src/AmazonHealthomics/Requests/Referencestores/ListReferenceStores2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListReferenceStoresResponse](src/AmazonHealthomics/Models/ListReferenceStoresResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonHealthomics/Core/Exceptions/ApiException.cs)&lt;[ListReferenceStores2Error](src/AmazonHealthomics/Errors/ListReferenceStores2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListReferenceStoresResponse, ListReferenceStores2Error&gt;&gt; ListReferenceStores2AsResult(ListReferenceStores2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Run

> Source: [Run](src/AmazonHealthomics/Api/Run.cs)

<details>
<summary><code>Task&lt;string&gt; CancelRun(CancelRunRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Cancels a run using its ID and returns a response with no body if the operation is successful. To confirm that the run has been cancelled, use the ListRuns API operation to check that it is no longer listed.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Run.CancelRun(new CancelRunRequest { Id = "some example string" });
    // TODO: Handle 'response' of type string
}
catch (ApiException<CancelRunError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Run.CancelRunAsResult(new CancelRunRequest { Id = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type string
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CancelRunRequest](src/AmazonHealthomics/Requests/Run/CancelRunRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonHealthomics/Core/Exceptions/ApiException.cs)&lt;[CancelRunError](src/AmazonHealthomics/Errors/CancelRunError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;string, CancelRunError&gt;&gt; CancelRunAsResult(CancelRunRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; DeleteRun(DeleteRunRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a run and returns a response with no body if the operation is successful. You can only delete a run that has reached a COMPLETED, FAILED, or CANCELLED stage. A completed run has delivered an output, or was cancelled and resulted in no output. When you delete a run, only the metadata associated with the run is deleted. The run outputs remain in Amazon S3 and logs remain in CloudWatch. To verify that the workflow is deleted: Use ListRuns to confirm the workflow no longer appears in the list. Use GetRun to verify the workflow cannot be found.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Run.DeleteRun(new DeleteRunRequest { Id = "some example string" });
    // TODO: Handle 'response' of type string
}
catch (ApiException<DeleteRunError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Run.DeleteRunAsResult(new DeleteRunRequest { Id = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type string
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteRunRequest](src/AmazonHealthomics/Requests/Run/DeleteRunRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonHealthomics/Core/Exceptions/ApiException.cs)&lt;[DeleteRunError](src/AmazonHealthomics/Errors/DeleteRunError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;string, DeleteRunError&gt;&gt; DeleteRunAsResult(DeleteRunRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetRunResponse&gt; GetRun(GetRunRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets detailed information about a specific run using its ID. Amazon Web Services HealthOmics stores a configurable number of runs, as determined by service limits, that are available to the console and API. If GetRun does not return the requested run, you can find all run logs in the CloudWatch logs. For more information about viewing the run logs, see CloudWatch logs in the Amazon Web Services HealthOmics User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Run.GetRun(new GetRunRequest { Id = "some example string" });
    // TODO: Handle 'response' of type GetRunResponse
}
catch (ApiException<GetRunError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Run.GetRunAsResult(new GetRunRequest { Id = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetRunResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetRunRequest](src/AmazonHealthomics/Requests/Run/GetRunRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetRunResponse](src/AmazonHealthomics/Models/GetRunResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonHealthomics/Core/Exceptions/ApiException.cs)&lt;[GetRunError](src/AmazonHealthomics/Errors/GetRunError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetRunResponse, GetRunError&gt;&gt; GetRunAsResult(GetRunRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetRunTaskResponse&gt; GetRunTask(GetRunTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets detailed information about a run task using its ID.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Run.GetRunTask(new GetRunTaskRequest
    {
        Id = "some example string",
        TaskId = "some example string",
    });
    // TODO: Handle 'response' of type GetRunTaskResponse
}
catch (ApiException<GetRunTaskError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Run.GetRunTaskAsResult(new GetRunTaskRequest
{
    Id = "some example string",
    TaskId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetRunTaskResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetRunTaskRequest](src/AmazonHealthomics/Requests/Run/GetRunTaskRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetRunTaskResponse](src/AmazonHealthomics/Models/GetRunTaskResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonHealthomics/Core/Exceptions/ApiException.cs)&lt;[GetRunTaskError](src/AmazonHealthomics/Errors/GetRunTaskError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetRunTaskResponse, GetRunTaskError&gt;&gt; GetRunTaskAsResult(GetRunTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListRunTasksResponse&gt; ListRunTasks(ListRunTasksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of tasks and status information within their specified run. Use this operation to monitor runs and to identify which specific tasks have failed.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Run.ListRunTasks(new ListRunTasksRequest { Id = "some example string" });
    // TODO: Handle 'response' of type ListRunTasksResponse
}
catch (ApiException<ListRunTasksError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Run.ListRunTasksAsResult(new ListRunTasksRequest { Id = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListRunTasksResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListRunTasksRequest](src/AmazonHealthomics/Requests/Run/ListRunTasksRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListRunTasksResponse](src/AmazonHealthomics/Models/ListRunTasksResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonHealthomics/Core/Exceptions/ApiException.cs)&lt;[ListRunTasksError](src/AmazonHealthomics/Errors/ListRunTasksError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListRunTasksResponse, ListRunTasksError&gt;&gt; ListRunTasksAsResult(ListRunTasksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListRunsResponse&gt; ListRuns(ListRunsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a list of runs and returns each run's metadata and status. Amazon Web Services HealthOmics stores a configurable number of runs, as determined by service limits, that are available to the console and API. If the ListRuns response doesn't include specific runs that you expected, you can find all run logs in the CloudWatch logs. For more information about viewing the run logs, see CloudWatch logs in the Amazon Web Services HealthOmics User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Run.ListRuns(new ListRunsRequest());
    // TODO: Handle 'response' of type ListRunsResponse
}
catch (ApiException<ListRunsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Run.ListRunsAsResult(new ListRunsRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListRunsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListRunsRequest](src/AmazonHealthomics/Requests/Run/ListRunsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListRunsResponse](src/AmazonHealthomics/Models/ListRunsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonHealthomics/Core/Exceptions/ApiException.cs)&lt;[ListRunsError](src/AmazonHealthomics/Errors/ListRunsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListRunsResponse, ListRunsError&gt;&gt; ListRunsAsResult(ListRunsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListRunsInBatchResponse&gt; ListRunsInBatch(ListRunsInBatchRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a paginated list of individual workflow runs within a specific batch. Use this operation to map each runSettingId to its HealthOmics-generated runId, and to check the submission status of each run. Only one filter per call is supported.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Run.ListRunsInBatch(new ListRunsInBatchRequest { BatchId = "some example string" });
    // TODO: Handle 'response' of type ListRunsInBatchResponse
}
catch (ApiException<ListRunsInBatchError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Run.ListRunsInBatchAsResult(new ListRunsInBatchRequest { BatchId = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListRunsInBatchResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListRunsInBatchRequest](src/AmazonHealthomics/Requests/Run/ListRunsInBatchRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListRunsInBatchResponse](src/AmazonHealthomics/Models/ListRunsInBatchResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonHealthomics/Core/Exceptions/ApiException.cs)&lt;[ListRunsInBatchError](src/AmazonHealthomics/Errors/ListRunsInBatchError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListRunsInBatchResponse, ListRunsInBatchError&gt;&gt; ListRunsInBatchAsResult(ListRunsInBatchRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;StartRunResponse&gt; StartRun(StartRunRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Starts a new run and returns details about the run, or duplicates an existing run. A run is a single invocation of a workflow. If you provide request IDs, Amazon Web Services HealthOmics identifies duplicate requests and starts the run only once. Monitor the progress of the run by calling the GetRun API operation. To start a new run, the following inputs are required: A service role ARN (roleArn). The run's workflow ID (workflowId, not the uuid or runId). An Amazon S3 location (outputUri) where the run outputs will be saved. All required workflow parameters (parameter), which can include optional parameters from the parameter template. The run cannot include any parameters that are not defined in the parameter template. To see all possible parameters, use the GetRun API operation. For runs with a STATIC (default) storage type, specify the required storage capacity (in gibibytes). A storage capacity value is not required for runs that use DYNAMIC storage. StartRun can also duplicate an existing run using the run's default values. You can modify these default values and/or add other optional inputs. To duplicate a run, the following inputs are required: A service role ARN (roleArn).

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Run.StartRun(new StartRunRequest());
    // TODO: Handle 'response' of type StartRunResponse
}
catch (ApiException<StartRunError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Run.StartRunAsResult(new StartRunRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type StartRunResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartRunRequest](src/AmazonHealthomics/Requests/Run/StartRunRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[StartRunResponse](src/AmazonHealthomics/Models/StartRunResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonHealthomics/Core/Exceptions/ApiException.cs)&lt;[StartRunError](src/AmazonHealthomics/Errors/StartRunError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;StartRunResponse, StartRunError&gt;&gt; StartRunAsResult(StartRunRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## RunGroup

> Source: [RunGroup](src/AmazonHealthomics/Api/RunGroup.cs)

<details>
<summary><code>Task&lt;CreateRunGroupResponse&gt; CreateRunGroup(CreateRunGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a run group to limit the compute resources for the runs that are added to the group. Returns an ARN, ID, and tags for the run group.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RunGroup.CreateRunGroup(new CreateRunGroupRequest());
    // TODO: Handle 'response' of type CreateRunGroupResponse
}
catch (ApiException<CreateRunGroupError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.RunGroup.CreateRunGroupAsResult(new CreateRunGroupRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateRunGroupResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateRunGroupRequest](src/AmazonHealthomics/Requests/RunGroup/CreateRunGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateRunGroupResponse](src/AmazonHealthomics/Models/CreateRunGroupResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonHealthomics/Core/Exceptions/ApiException.cs)&lt;[CreateRunGroupError](src/AmazonHealthomics/Errors/CreateRunGroupError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateRunGroupResponse, CreateRunGroupError&gt;&gt; CreateRunGroupAsResult(CreateRunGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; DeleteRunGroup(DeleteRunGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a run group and returns a response with no body if the operation is successful. To verify that the run group is deleted: Use ListRunGroups to confirm the workflow no longer appears in the list. Use GetRunGroup to verify the workflow cannot be found.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RunGroup.DeleteRunGroup(new DeleteRunGroupRequest { Id = "some example string" });
    // TODO: Handle 'response' of type string
}
catch (ApiException<DeleteRunGroupError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.RunGroup.DeleteRunGroupAsResult(new DeleteRunGroupRequest { Id = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type string
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteRunGroupRequest](src/AmazonHealthomics/Requests/RunGroup/DeleteRunGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonHealthomics/Core/Exceptions/ApiException.cs)&lt;[DeleteRunGroupError](src/AmazonHealthomics/Errors/DeleteRunGroupError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;string, DeleteRunGroupError&gt;&gt; DeleteRunGroupAsResult(DeleteRunGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetRunGroupResponse&gt; GetRunGroup(GetRunGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about a run group and returns its metadata.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RunGroup.GetRunGroup(new GetRunGroupRequest { Id = "some example string" });
    // TODO: Handle 'response' of type GetRunGroupResponse
}
catch (ApiException<GetRunGroupError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.RunGroup.GetRunGroupAsResult(new GetRunGroupRequest { Id = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetRunGroupResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetRunGroupRequest](src/AmazonHealthomics/Requests/RunGroup/GetRunGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetRunGroupResponse](src/AmazonHealthomics/Models/GetRunGroupResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonHealthomics/Core/Exceptions/ApiException.cs)&lt;[GetRunGroupError](src/AmazonHealthomics/Errors/GetRunGroupError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetRunGroupResponse, GetRunGroupError&gt;&gt; GetRunGroupAsResult(GetRunGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListRunGroupsResponse&gt; ListRunGroups(ListRunGroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a list of all run groups and returns the metadata for each run group.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RunGroup.ListRunGroups(new ListRunGroupsRequest());
    // TODO: Handle 'response' of type ListRunGroupsResponse
}
catch (ApiException<ListRunGroupsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.RunGroup.ListRunGroupsAsResult(new ListRunGroupsRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListRunGroupsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListRunGroupsRequest](src/AmazonHealthomics/Requests/RunGroup/ListRunGroupsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListRunGroupsResponse](src/AmazonHealthomics/Models/ListRunGroupsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonHealthomics/Core/Exceptions/ApiException.cs)&lt;[ListRunGroupsError](src/AmazonHealthomics/Errors/ListRunGroupsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListRunGroupsResponse, ListRunGroupsError&gt;&gt; ListRunGroupsAsResult(ListRunGroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; UpdateRunGroup(UpdateRunGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the settings of a run group and returns a response with no body if the operation is successful. You can update the following settings with UpdateRunGroup: Maximum number of CPUs Run time (measured in minutes) Number of GPUs Number of concurrent runs Group name To confirm that the settings have been successfully updated, use the ListRunGroups or GetRunGroup API operations to verify that the desired changes have been made.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RunGroup.UpdateRunGroup(new UpdateRunGroupRequest { Id = "some example string" });
    // TODO: Handle 'response' of type string
}
catch (ApiException<UpdateRunGroupError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.RunGroup.UpdateRunGroupAsResult(new UpdateRunGroupRequest { Id = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type string
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateRunGroupRequest](src/AmazonHealthomics/Requests/RunGroup/UpdateRunGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonHealthomics/Core/Exceptions/ApiException.cs)&lt;[UpdateRunGroupError](src/AmazonHealthomics/Errors/UpdateRunGroupError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;string, UpdateRunGroupError&gt;&gt; UpdateRunGroupAsResult(UpdateRunGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Runbatch

> Source: [Runbatch](src/AmazonHealthomics/Api/Runbatch.cs)

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; CancelRunBatch(CancelRunBatchRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Cancels all runs within a specified batch. This operation prevents not-yet-submitted runs from starting and submits CancelRun requests for runs that have already started. Cancel is only allowed on batches in PENDING, SUBMITTING, or INPROGRESS state. Cancel operations are non-atomic and may be partially successful. Use GetBatch to review successfulCancelSubmissionCount and failedCancelSubmissionCount in the submissionSummary. Only one cancel or delete operation per batch is allowed at a time.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Runbatch.CancelRunBatch(new CancelRunBatchRequest());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<CancelRunBatchError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Runbatch.CancelRunBatchAsResult(new CancelRunBatchRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CancelRunBatchRequest](src/AmazonHealthomics/Requests/Runbatch/CancelRunBatchRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonHealthomics/Core/Exceptions/ApiException.cs)&lt;[CancelRunBatchError](src/AmazonHealthomics/Errors/CancelRunBatchError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, CancelRunBatchError&gt;&gt; CancelRunBatchAsResult(CancelRunBatchRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; DeleteBatch(DeleteBatchRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a run batch resource and its associated metadata. This operation does not delete the individual workflow runs. To delete the runs, call DeleteRunBatch before calling DeleteBatch. DeleteBatch requires the batch to be in a terminal state: PROCESSED, FAILED, CANCELLED, RUNS_DELETE_FAILED, or RUNS_DELETED. After DeleteBatch completes, the batch metadata is no longer accessible. You cannot call GetBatch, ListRunsInBatch, DeleteRunBatch, or CancelRunBatch on a deleted batch.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Runbatch.DeleteBatch(new DeleteBatchRequest { BatchId = "some example string" });
    // TODO: Handle 'response' of type string
}
catch (ApiException<DeleteBatchError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Runbatch.DeleteBatchAsResult(new DeleteBatchRequest { BatchId = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type string
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteBatchRequest](src/AmazonHealthomics/Requests/Runbatch/DeleteBatchRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonHealthomics/Core/Exceptions/ApiException.cs)&lt;[DeleteBatchError](src/AmazonHealthomics/Errors/DeleteBatchError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;string, DeleteBatchError&gt;&gt; DeleteBatchAsResult(DeleteBatchRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteRunBatch(DeleteRunBatchRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the individual workflow runs within a batch. This operation is separate from DeleteBatch, which removes the batch metadata. Delete is only allowed on batches in PROCESSED or CANCELLED state. Delete operations are non-atomic and may be partially successful. Use GetBatch to review successfulDeleteSubmissionCount and failedDeleteSubmissionCount in the submissionSummary. Only one cancel or delete operation per batch is allowed at a time.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Runbatch.DeleteRunBatch(new DeleteRunBatchRequest());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteRunBatchError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Runbatch.DeleteRunBatchAsResult(new DeleteRunBatchRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteRunBatchRequest](src/AmazonHealthomics/Requests/Runbatch/DeleteRunBatchRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonHealthomics/Core/Exceptions/ApiException.cs)&lt;[DeleteRunBatchError](src/AmazonHealthomics/Errors/DeleteRunBatchError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, DeleteRunBatchError&gt;&gt; DeleteRunBatchAsResult(DeleteRunBatchRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetBatchResponse&gt; GetBatch(GetBatchRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves details and current status for a specific run batch, including submission progress and run execution counts.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Runbatch.GetBatch(new GetBatchRequest { BatchId = "some example string" });
    // TODO: Handle 'response' of type GetBatchResponse
}
catch (ApiException<GetBatchError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Runbatch.GetBatchAsResult(new GetBatchRequest { BatchId = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetBatchResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetBatchRequest](src/AmazonHealthomics/Requests/Runbatch/GetBatchRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetBatchResponse](src/AmazonHealthomics/Models/GetBatchResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonHealthomics/Core/Exceptions/ApiException.cs)&lt;[GetBatchError](src/AmazonHealthomics/Errors/GetBatchError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetBatchResponse, GetBatchError&gt;&gt; GetBatchAsResult(GetBatchRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListBatchResponse&gt; ListBatch(ListBatchRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of run batches in your account, with optional filtering by status, name, or run group. Results are paginated. Only one filter per call is supported.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Runbatch.ListBatch(new ListBatchRequest());
    // TODO: Handle 'response' of type ListBatchResponse
}
catch (ApiException<ListBatchError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Runbatch.ListBatchAsResult(new ListBatchRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListBatchResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListBatchRequest](src/AmazonHealthomics/Requests/Runbatch/ListBatchRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListBatchResponse](src/AmazonHealthomics/Models/ListBatchResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonHealthomics/Core/Exceptions/ApiException.cs)&lt;[ListBatchError](src/AmazonHealthomics/Errors/ListBatchError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListBatchResponse, ListBatchError&gt;&gt; ListBatchAsResult(ListBatchRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;StartRunBatchResponse&gt; StartRunBatch(StartRunBatchRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Starts a batch of workflow runs. You can group up to 100,000 runs into a single batch that share a common configuration defined in defaultRunSetting. Per-run overrides can be provided either inline via inlineSettings (up to 100 runs) or via a JSON file stored in Amazon S3 via s3UriSettings (up to 100,000 runs). StartRunBatch validates common fields synchronously and returns immediately with a batch ID and status CREATING. The batch transitions to PENDING once initial setup completes. Runs are then submitted gradually and asynchronously at a rate governed by your StartRun throughput quota.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Runbatch.StartRunBatch(new StartRunBatchRequest());
    // TODO: Handle 'response' of type StartRunBatchResponse
}
catch (ApiException<StartRunBatchError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Runbatch.StartRunBatchAsResult(new StartRunBatchRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type StartRunBatchResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartRunBatchRequest](src/AmazonHealthomics/Requests/Runbatch/StartRunBatchRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[StartRunBatchResponse](src/AmazonHealthomics/Models/StartRunBatchResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonHealthomics/Core/Exceptions/ApiException.cs)&lt;[StartRunBatchError](src/AmazonHealthomics/Errors/StartRunBatchError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;StartRunBatchResponse, StartRunBatchError&gt;&gt; StartRunBatchAsResult(StartRunBatchRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Runcache

> Source: [Runcache](src/AmazonHealthomics/Api/Runcache.cs)

<details>
<summary><code>Task&lt;CreateRunCacheResponse&gt; CreateRunCache(CreateRunCacheRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a run cache to store and reference task outputs from completed private runs. Specify an Amazon S3 location where Amazon Web Services HealthOmics saves the cached data. This data must be immediately accessible and not in an archived state. You can save intermediate task files to a run cache if they are declared as task outputs in the workflow definition file. For more information, see Call caching and Creating a run cache in the Amazon Web Services HealthOmics User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Runcache.CreateRunCache(new CreateRunCacheRequest());
    // TODO: Handle 'response' of type CreateRunCacheResponse
}
catch (ApiException<CreateRunCacheError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Runcache.CreateRunCacheAsResult(new CreateRunCacheRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateRunCacheResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateRunCacheRequest](src/AmazonHealthomics/Requests/Runcache/CreateRunCacheRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateRunCacheResponse](src/AmazonHealthomics/Models/CreateRunCacheResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonHealthomics/Core/Exceptions/ApiException.cs)&lt;[CreateRunCacheError](src/AmazonHealthomics/Errors/CreateRunCacheError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateRunCacheResponse, CreateRunCacheError&gt;&gt; CreateRunCacheAsResult(CreateRunCacheRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; DeleteRunCache(DeleteRunCacheRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a run cache and returns a response with no body if the operation is successful. This action removes the cache metadata stored in the service account, but does not delete the data in Amazon S3. You can access the cache data in Amazon S3, for inspection or to troubleshoot issues. You can remove old cache data using standard S3 Delete operations. For more information, see Deleting a run cache in the Amazon Web Services HealthOmics User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Runcache.DeleteRunCache(new DeleteRunCacheRequest { Id = "some example string" });
    // TODO: Handle 'response' of type string
}
catch (ApiException<DeleteRunCacheError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Runcache.DeleteRunCacheAsResult(new DeleteRunCacheRequest { Id = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type string
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteRunCacheRequest](src/AmazonHealthomics/Requests/Runcache/DeleteRunCacheRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonHealthomics/Core/Exceptions/ApiException.cs)&lt;[DeleteRunCacheError](src/AmazonHealthomics/Errors/DeleteRunCacheError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;string, DeleteRunCacheError&gt;&gt; DeleteRunCacheAsResult(DeleteRunCacheRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetRunCacheResponse&gt; GetRunCache(GetRunCacheRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves detailed information about the specified run cache using its ID. For more information, see Call caching for Amazon Web Services HealthOmics runs in the Amazon Web Services HealthOmics User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Runcache.GetRunCache(new GetRunCacheRequest { Id = "some example string" });
    // TODO: Handle 'response' of type GetRunCacheResponse
}
catch (ApiException<GetRunCacheError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Runcache.GetRunCacheAsResult(new GetRunCacheRequest { Id = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetRunCacheResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetRunCacheRequest](src/AmazonHealthomics/Requests/Runcache/GetRunCacheRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetRunCacheResponse](src/AmazonHealthomics/Models/GetRunCacheResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonHealthomics/Core/Exceptions/ApiException.cs)&lt;[GetRunCacheError](src/AmazonHealthomics/Errors/GetRunCacheError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetRunCacheResponse, GetRunCacheError&gt;&gt; GetRunCacheAsResult(GetRunCacheRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListRunCachesResponse&gt; ListRunCaches(ListRunCachesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a list of your run caches and the metadata for each cache.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Runcache.ListRunCaches(new ListRunCachesRequest());
    // TODO: Handle 'response' of type ListRunCachesResponse
}
catch (ApiException<ListRunCachesError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Runcache.ListRunCachesAsResult(new ListRunCachesRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListRunCachesResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListRunCachesRequest](src/AmazonHealthomics/Requests/Runcache/ListRunCachesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListRunCachesResponse](src/AmazonHealthomics/Models/ListRunCachesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonHealthomics/Core/Exceptions/ApiException.cs)&lt;[ListRunCachesError](src/AmazonHealthomics/Errors/ListRunCachesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListRunCachesResponse, ListRunCachesError&gt;&gt; ListRunCachesAsResult(ListRunCachesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; UpdateRunCache(UpdateRunCacheRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates a run cache using its ID and returns a response with no body if the operation is successful. You can update the run cache description, name, or the default run cache behavior with CACHE_ON_FAILURE or CACHE_ALWAYS. To confirm that your run cache settings have been properly updated, use the GetRunCache API operation. For more information, see How call caching works in the Amazon Web Services HealthOmics User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Runcache.UpdateRunCache(new UpdateRunCacheRequest { Id = "some example string" });
    // TODO: Handle 'response' of type string
}
catch (ApiException<UpdateRunCacheError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Runcache.UpdateRunCacheAsResult(new UpdateRunCacheRequest { Id = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type string
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateRunCacheRequest](src/AmazonHealthomics/Requests/Runcache/UpdateRunCacheRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonHealthomics/Core/Exceptions/ApiException.cs)&lt;[UpdateRunCacheError](src/AmazonHealthomics/Errors/UpdateRunCacheError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;string, UpdateRunCacheError&gt;&gt; UpdateRunCacheAsResult(UpdateRunCacheRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## S3Accesspolicy

> Source: [S3Accesspolicy](src/AmazonHealthomics/Api/S3Accesspolicy.cs)

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteS3AccessPolicy(DeleteS3AccessPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes an access policy for the specified store.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.S3Accesspolicy.DeleteS3AccessPolicy(new DeleteS3AccessPolicyRequest
    {
        S3AccessPointArn = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteS3AccessPolicyError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.S3Accesspolicy.DeleteS3AccessPolicyAsResult(new DeleteS3AccessPolicyRequest
{
    S3AccessPointArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteS3AccessPolicyRequest](src/AmazonHealthomics/Requests/S3Accesspolicy/DeleteS3AccessPolicyRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonHealthomics/Core/Exceptions/ApiException.cs)&lt;[DeleteS3AccessPolicyError](src/AmazonHealthomics/Errors/DeleteS3AccessPolicyError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, DeleteS3AccessPolicyError&gt;&gt; DeleteS3AccessPolicyAsResult(DeleteS3AccessPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetS3AccessPolicyResponse&gt; GetS3AccessPolicy(GetS3AccessPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves details about an access policy on a given store.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.S3Accesspolicy.GetS3AccessPolicy(new GetS3AccessPolicyRequest
    {
        S3AccessPointArn = "some example string",
    });
    // TODO: Handle 'response' of type GetS3AccessPolicyResponse
}
catch (ApiException<GetS3AccessPolicyError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.S3Accesspolicy.GetS3AccessPolicyAsResult(new GetS3AccessPolicyRequest
{
    S3AccessPointArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetS3AccessPolicyResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetS3AccessPolicyRequest](src/AmazonHealthomics/Requests/S3Accesspolicy/GetS3AccessPolicyRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetS3AccessPolicyResponse](src/AmazonHealthomics/Models/GetS3AccessPolicyResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonHealthomics/Core/Exceptions/ApiException.cs)&lt;[GetS3AccessPolicyError](src/AmazonHealthomics/Errors/GetS3AccessPolicyError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetS3AccessPolicyResponse, GetS3AccessPolicyError&gt;&gt; GetS3AccessPolicyAsResult(GetS3AccessPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PutS3AccessPolicyResponse&gt; PutS3AccessPolicy(PutS3AccessPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Adds an access policy to the specified store.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.S3Accesspolicy.PutS3AccessPolicy(new PutS3AccessPolicyRequest
    {
        S3AccessPointArn = "some example string",
    });
    // TODO: Handle 'response' of type PutS3AccessPolicyResponse
}
catch (ApiException<PutS3AccessPolicyError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.S3Accesspolicy.PutS3AccessPolicyAsResult(new PutS3AccessPolicyRequest
{
    S3AccessPointArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type PutS3AccessPolicyResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutS3AccessPolicyRequest](src/AmazonHealthomics/Requests/S3Accesspolicy/PutS3AccessPolicyRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PutS3AccessPolicyResponse](src/AmazonHealthomics/Models/PutS3AccessPolicyResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonHealthomics/Core/Exceptions/ApiException.cs)&lt;[PutS3AccessPolicyError](src/AmazonHealthomics/Errors/PutS3AccessPolicyError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;PutS3AccessPolicyResponse, PutS3AccessPolicyError&gt;&gt; PutS3AccessPolicyAsResult(PutS3AccessPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Sequencestore

> Source: [Sequencestore](src/AmazonHealthomics/Api/Sequencestore.cs)

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; AbortMultipartReadSetUpload(AbortMultipartReadSetUploadRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Stops a multipart read set upload into a sequence store and returns a response with no body if the operation is successful. To confirm that a multipart read set upload has been stopped, use the ListMultipartReadSetUploads API operation to view all active multipart read set uploads.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Sequencestore.AbortMultipartReadSetUpload(new AbortMultipartReadSetUploadRequest
    {
        SequenceStoreId = "some example string",
        UploadId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<AbortMultipartReadSetUploadError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Sequencestore.AbortMultipartReadSetUploadAsResult(new AbortMultipartReadSetUploadRequest
{
    SequenceStoreId = "some example string",
    UploadId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AbortMultipartReadSetUploadRequest](src/AmazonHealthomics/Requests/Sequencestore/AbortMultipartReadSetUploadRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonHealthomics/Core/Exceptions/ApiException.cs)&lt;[AbortMultipartReadSetUploadError](src/AmazonHealthomics/Errors/AbortMultipartReadSetUploadError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, AbortMultipartReadSetUploadError&gt;&gt; AbortMultipartReadSetUploadAsResult(AbortMultipartReadSetUploadRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;BatchDeleteReadSetResponse&gt; BatchDeleteReadSet(BatchDeleteReadSetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes one or more read sets. If the operation is successful, it returns a response with no body. If there is an error with deleting one of the read sets, the operation returns an error list. If the operation successfully deletes only a subset of files, it will return an error list for the remaining files that fail to be deleted. There is a limit of 100 read sets that can be deleted in each BatchDeleteReadSet API call.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Sequencestore.BatchDeleteReadSet(new BatchDeleteReadSetRequest
    {
        SequenceStoreId = "some example string",
    });
    // TODO: Handle 'response' of type BatchDeleteReadSetResponse
}
catch (ApiException<BatchDeleteReadSetError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Sequencestore.BatchDeleteReadSetAsResult(new BatchDeleteReadSetRequest
{
    SequenceStoreId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type BatchDeleteReadSetResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[BatchDeleteReadSetRequest](src/AmazonHealthomics/Requests/Sequencestore/BatchDeleteReadSetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[BatchDeleteReadSetResponse](src/AmazonHealthomics/Models/BatchDeleteReadSetResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonHealthomics/Core/Exceptions/ApiException.cs)&lt;[BatchDeleteReadSetError](src/AmazonHealthomics/Errors/BatchDeleteReadSetError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;BatchDeleteReadSetResponse, BatchDeleteReadSetError&gt;&gt; BatchDeleteReadSetAsResult(BatchDeleteReadSetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CompleteMultipartReadSetUploadResponse&gt; CompleteMultipartReadSetUpload(CompleteMultipartReadSetUploadRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Completes a multipart read set upload into a sequence store after you have initiated the upload process with CreateMultipartReadSetUpload and uploaded all read set parts using UploadReadSetPart. You must specify the parts you uploaded using the parts parameter. If the operation is successful, it returns the read set ID(s) of the uploaded read set(s). For more information, see Direct upload to a sequence store in the Amazon Web Services HealthOmics User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Sequencestore.CompleteMultipartReadSetUpload(new CompleteMultipartReadSetUploadRequest
    {
        SequenceStoreId = "some example string",
        UploadId = "some example string",
    });
    // TODO: Handle 'response' of type CompleteMultipartReadSetUploadResponse
}
catch (ApiException<CompleteMultipartReadSetUploadError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Sequencestore.CompleteMultipartReadSetUploadAsResult(new CompleteMultipartReadSetUploadRequest
{
    SequenceStoreId = "some example string",
    UploadId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CompleteMultipartReadSetUploadResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CompleteMultipartReadSetUploadRequest](src/AmazonHealthomics/Requests/Sequencestore/CompleteMultipartReadSetUploadRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CompleteMultipartReadSetUploadResponse](src/AmazonHealthomics/Models/CompleteMultipartReadSetUploadResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonHealthomics/Core/Exceptions/ApiException.cs)&lt;[CompleteMultipartReadSetUploadError](src/AmazonHealthomics/Errors/CompleteMultipartReadSetUploadError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CompleteMultipartReadSetUploadResponse, CompleteMultipartReadSetUploadError&gt;&gt; CompleteMultipartReadSetUploadAsResult(CompleteMultipartReadSetUploadRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreateMultipartReadSetUploadResponse&gt; CreateMultipartReadSetUpload(CreateMultipartReadSetUploadRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Initiates a multipart read set upload for uploading partitioned source files into a sequence store. You can directly import source files from an EC2 instance and other local compute, or from an S3 bucket. To separate these source files into parts, use the split operation. Each part cannot be larger than 100 MB. If the operation is successful, it provides an uploadId which is required by the UploadReadSetPart API operation to upload parts into a sequence store. To continue uploading a multipart read set into your sequence store, you must use the UploadReadSetPart API operation to upload each part individually following the steps below: Specify the uploadId obtained from the previous call to CreateMultipartReadSetUpload. Upload parts for that uploadId. When you have finished uploading parts, use the CompleteMultipartReadSetUpload API to complete the multipart read set upload and to retrieve the final read set IDs in the response. To learn more about creating parts and the split operation, see Direct upload to a sequence store in the Amazon Web Services HealthOmics User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Sequencestore.CreateMultipartReadSetUpload(new CreateMultipartReadSetUploadRequest
    {
        SequenceStoreId = "some example string",
    });
    // TODO: Handle 'response' of type CreateMultipartReadSetUploadResponse
}
catch (ApiException<CreateMultipartReadSetUploadError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Sequencestore.CreateMultipartReadSetUploadAsResult(new CreateMultipartReadSetUploadRequest
{
    SequenceStoreId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateMultipartReadSetUploadResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateMultipartReadSetUploadRequest](src/AmazonHealthomics/Requests/Sequencestore/CreateMultipartReadSetUploadRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateMultipartReadSetUploadResponse](src/AmazonHealthomics/Models/CreateMultipartReadSetUploadResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonHealthomics/Core/Exceptions/ApiException.cs)&lt;[CreateMultipartReadSetUploadError](src/AmazonHealthomics/Errors/CreateMultipartReadSetUploadError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateMultipartReadSetUploadResponse, CreateMultipartReadSetUploadError&gt;&gt; CreateMultipartReadSetUploadAsResult(CreateMultipartReadSetUploadRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreateSequenceStoreResponse&gt; CreateSequenceStore(CreateSequenceStoreRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a sequence store and returns its metadata. Sequence stores are used to store sequence data files called read sets that are saved in FASTQ, BAM, uBAM, or CRAM formats. For aligned formats (BAM and CRAM), a sequence store can only use one reference genome. For unaligned formats (FASTQ and uBAM), a reference genome is not required. You can create multiple sequence stores per region per account. The following are optional parameters you can specify for your sequence store: Use s3AccessConfig to configure your sequence store with S3 access logs (recommended). Use sseConfig to define your own KMS key for encryption. Use eTagAlgorithmFamily to define which algorithm to use for the HealthOmics eTag on objects. Use fallbackLocation to define a backup location for storing files that have failed a direct upload. Use propagatedSetLevelTags to configure tags that propagate to all objects in your store. For more information, see Creating a HealthOmics sequence store in the Amazon Web Services HealthOmics User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Sequencestore.CreateSequenceStore(new CreateSequenceStoreRequest());
    // TODO: Handle 'response' of type CreateSequenceStoreResponse
}
catch (ApiException<CreateSequenceStoreError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Sequencestore.CreateSequenceStoreAsResult(new CreateSequenceStoreRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateSequenceStoreResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateSequenceStoreRequest](src/AmazonHealthomics/Requests/Sequencestore/CreateSequenceStoreRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateSequenceStoreResponse](src/AmazonHealthomics/Models/CreateSequenceStoreResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonHealthomics/Core/Exceptions/ApiException.cs)&lt;[CreateSequenceStoreError](src/AmazonHealthomics/Errors/CreateSequenceStoreError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateSequenceStoreResponse, CreateSequenceStoreError&gt;&gt; CreateSequenceStoreAsResult(CreateSequenceStoreRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteSequenceStore(DeleteSequenceStoreRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a sequence store and returns a response with no body if the operation is successful. You can only delete a sequence store when it does not contain any read sets. Use the BatchDeleteReadSet API operation to ensure that all read sets in the sequence store are deleted. When a sequence store is deleted, all tags associated with the store are also deleted. For more information, see Deleting HealthOmics reference and sequence stores in the Amazon Web Services HealthOmics User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Sequencestore.DeleteSequenceStore(new DeleteSequenceStoreRequest
    {
        Id = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteSequenceStoreError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Sequencestore.DeleteSequenceStoreAsResult(new DeleteSequenceStoreRequest
{
    Id = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteSequenceStoreRequest](src/AmazonHealthomics/Requests/Sequencestore/DeleteSequenceStoreRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonHealthomics/Core/Exceptions/ApiException.cs)&lt;[DeleteSequenceStoreError](src/AmazonHealthomics/Errors/DeleteSequenceStoreError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, DeleteSequenceStoreError&gt;&gt; DeleteSequenceStoreAsResult(DeleteSequenceStoreRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetReadSetResponse&gt; GetReadSet(GetReadSetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves detailed information from parts of a read set and returns the read set in the same format that it was uploaded. You must have read sets uploaded to your sequence store in order to run this operation.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Sequencestore.GetReadSet(new GetReadSetRequest
    {
        Id = "some example string",
        SequenceStoreId = "some example string",
        PartNumber = 1,
    });
    // TODO: Handle 'response' of type GetReadSetResponse
}
catch (ApiException<GetReadSetError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Sequencestore.GetReadSetAsResult(new GetReadSetRequest
{
    Id = "some example string",
    SequenceStoreId = "some example string",
    PartNumber = 1,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetReadSetResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetReadSetRequest](src/AmazonHealthomics/Requests/Sequencestore/GetReadSetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetReadSetResponse](src/AmazonHealthomics/Models/GetReadSetResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonHealthomics/Core/Exceptions/ApiException.cs)&lt;[GetReadSetError](src/AmazonHealthomics/Errors/GetReadSetError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetReadSetResponse, GetReadSetError&gt;&gt; GetReadSetAsResult(GetReadSetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetReadSetActivationJobResponse&gt; GetReadSetActivationJob(GetReadSetActivationJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns detailed information about the status of a read set activation job in JSON format.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Sequencestore.GetReadSetActivationJob(new GetReadSetActivationJobRequest
    {
        Id = "some example string",
        SequenceStoreId = "some example string",
    });
    // TODO: Handle 'response' of type GetReadSetActivationJobResponse
}
catch (ApiException<GetReadSetActivationJobError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Sequencestore.GetReadSetActivationJobAsResult(new GetReadSetActivationJobRequest
{
    Id = "some example string",
    SequenceStoreId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetReadSetActivationJobResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetReadSetActivationJobRequest](src/AmazonHealthomics/Requests/Sequencestore/GetReadSetActivationJobRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetReadSetActivationJobResponse](src/AmazonHealthomics/Models/GetReadSetActivationJobResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonHealthomics/Core/Exceptions/ApiException.cs)&lt;[GetReadSetActivationJobError](src/AmazonHealthomics/Errors/GetReadSetActivationJobError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetReadSetActivationJobResponse, GetReadSetActivationJobError&gt;&gt; GetReadSetActivationJobAsResult(GetReadSetActivationJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetReadSetExportJobResponse&gt; GetReadSetExportJob(GetReadSetExportJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves status information about a read set export job and returns the data in JSON format. Use this operation to actively monitor the progress of an export job.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Sequencestore.GetReadSetExportJob(new GetReadSetExportJobRequest
    {
        SequenceStoreId = "some example string",
        Id = "some example string",
    });
    // TODO: Handle 'response' of type GetReadSetExportJobResponse
}
catch (ApiException<GetReadSetExportJobError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Sequencestore.GetReadSetExportJobAsResult(new GetReadSetExportJobRequest
{
    SequenceStoreId = "some example string",
    Id = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetReadSetExportJobResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetReadSetExportJobRequest](src/AmazonHealthomics/Requests/Sequencestore/GetReadSetExportJobRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetReadSetExportJobResponse](src/AmazonHealthomics/Models/GetReadSetExportJobResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonHealthomics/Core/Exceptions/ApiException.cs)&lt;[GetReadSetExportJobError](src/AmazonHealthomics/Errors/GetReadSetExportJobError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetReadSetExportJobResponse, GetReadSetExportJobError&gt;&gt; GetReadSetExportJobAsResult(GetReadSetExportJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetReadSetImportJobResponse&gt; GetReadSetImportJob(GetReadSetImportJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets detailed and status information about a read set import job and returns the data in JSON format.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Sequencestore.GetReadSetImportJob(new GetReadSetImportJobRequest
    {
        Id = "some example string",
        SequenceStoreId = "some example string",
    });
    // TODO: Handle 'response' of type GetReadSetImportJobResponse
}
catch (ApiException<GetReadSetImportJobError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Sequencestore.GetReadSetImportJobAsResult(new GetReadSetImportJobRequest
{
    Id = "some example string",
    SequenceStoreId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetReadSetImportJobResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetReadSetImportJobRequest](src/AmazonHealthomics/Requests/Sequencestore/GetReadSetImportJobRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetReadSetImportJobResponse](src/AmazonHealthomics/Models/GetReadSetImportJobResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonHealthomics/Core/Exceptions/ApiException.cs)&lt;[GetReadSetImportJobError](src/AmazonHealthomics/Errors/GetReadSetImportJobError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetReadSetImportJobResponse, GetReadSetImportJobError&gt;&gt; GetReadSetImportJobAsResult(GetReadSetImportJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetReadSetMetadataResponse&gt; GetReadSetMetadata(GetReadSetMetadataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves the metadata for a read set from a sequence store in JSON format. This operation does not return tags. To retrieve the list of tags for a read set, use the ListTagsForResource API operation.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Sequencestore.GetReadSetMetadata(new GetReadSetMetadataRequest
    {
        Id = "some example string",
        SequenceStoreId = "some example string",
    });
    // TODO: Handle 'response' of type GetReadSetMetadataResponse
}
catch (ApiException<GetReadSetMetadataError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Sequencestore.GetReadSetMetadataAsResult(new GetReadSetMetadataRequest
{
    Id = "some example string",
    SequenceStoreId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetReadSetMetadataResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetReadSetMetadataRequest](src/AmazonHealthomics/Requests/Sequencestore/GetReadSetMetadataRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetReadSetMetadataResponse](src/AmazonHealthomics/Models/GetReadSetMetadataResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonHealthomics/Core/Exceptions/ApiException.cs)&lt;[GetReadSetMetadataError](src/AmazonHealthomics/Errors/GetReadSetMetadataError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetReadSetMetadataResponse, GetReadSetMetadataError&gt;&gt; GetReadSetMetadataAsResult(GetReadSetMetadataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetSequenceStoreResponse&gt; GetSequenceStore(GetSequenceStoreRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves metadata for a sequence store using its ID and returns it in JSON format.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Sequencestore.GetSequenceStore(new GetSequenceStoreRequest
    {
        Id = "some example string",
    });
    // TODO: Handle 'response' of type GetSequenceStoreResponse
}
catch (ApiException<GetSequenceStoreError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Sequencestore.GetSequenceStoreAsResult(new GetSequenceStoreRequest
{
    Id = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetSequenceStoreResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetSequenceStoreRequest](src/AmazonHealthomics/Requests/Sequencestore/GetSequenceStoreRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetSequenceStoreResponse](src/AmazonHealthomics/Models/GetSequenceStoreResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonHealthomics/Core/Exceptions/ApiException.cs)&lt;[GetSequenceStoreError](src/AmazonHealthomics/Errors/GetSequenceStoreError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetSequenceStoreResponse, GetSequenceStoreError&gt;&gt; GetSequenceStoreAsResult(GetSequenceStoreRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListMultipartReadSetUploadsResponse&gt; ListMultipartReadSetUploads(ListMultipartReadSetUploadsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists in-progress multipart read set uploads for a sequence store and returns it in a JSON formatted output. Multipart read set uploads are initiated by the CreateMultipartReadSetUploads API operation. This operation returns a response with no body when the upload is complete.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Sequencestore.ListMultipartReadSetUploads(new ListMultipartReadSetUploadsRequest
    {
        SequenceStoreId = "some example string",
    });
    // TODO: Handle 'response' of type ListMultipartReadSetUploadsResponse
}
catch (ApiException<ListMultipartReadSetUploadsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Sequencestore.ListMultipartReadSetUploadsAsResult(new ListMultipartReadSetUploadsRequest
{
    SequenceStoreId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListMultipartReadSetUploadsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListMultipartReadSetUploadsRequest](src/AmazonHealthomics/Requests/Sequencestore/ListMultipartReadSetUploadsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListMultipartReadSetUploadsResponse](src/AmazonHealthomics/Models/ListMultipartReadSetUploadsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonHealthomics/Core/Exceptions/ApiException.cs)&lt;[ListMultipartReadSetUploadsError](src/AmazonHealthomics/Errors/ListMultipartReadSetUploadsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListMultipartReadSetUploadsResponse, ListMultipartReadSetUploadsError&gt;&gt; ListMultipartReadSetUploadsAsResult(ListMultipartReadSetUploadsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListReadSetActivationJobsResponse&gt; ListReadSetActivationJobs(ListReadSetActivationJobsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a list of read set activation jobs and returns the metadata in a JSON formatted output. To extract metadata from a read set activation job, use the GetReadSetActivationJob API operation.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Sequencestore.ListReadSetActivationJobs(new ListReadSetActivationJobsRequest
    {
        SequenceStoreId = "some example string",
    });
    // TODO: Handle 'response' of type ListReadSetActivationJobsResponse
}
catch (ApiException<ListReadSetActivationJobsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Sequencestore.ListReadSetActivationJobsAsResult(new ListReadSetActivationJobsRequest
{
    SequenceStoreId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListReadSetActivationJobsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListReadSetActivationJobsRequest](src/AmazonHealthomics/Requests/Sequencestore/ListReadSetActivationJobsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListReadSetActivationJobsResponse](src/AmazonHealthomics/Models/ListReadSetActivationJobsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonHealthomics/Core/Exceptions/ApiException.cs)&lt;[ListReadSetActivationJobsError](src/AmazonHealthomics/Errors/ListReadSetActivationJobsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListReadSetActivationJobsResponse, ListReadSetActivationJobsError&gt;&gt; ListReadSetActivationJobsAsResult(ListReadSetActivationJobsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListReadSetExportJobsResponse&gt; ListReadSetExportJobs(ListReadSetExportJobsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a list of read set export jobs in a JSON formatted response. This API operation is used to check the status of a read set export job initiated by the StartReadSetExportJob API operation.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Sequencestore.ListReadSetExportJobs(new ListReadSetExportJobsRequest
    {
        SequenceStoreId = "some example string",
    });
    // TODO: Handle 'response' of type ListReadSetExportJobsResponse
}
catch (ApiException<ListReadSetExportJobsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Sequencestore.ListReadSetExportJobsAsResult(new ListReadSetExportJobsRequest
{
    SequenceStoreId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListReadSetExportJobsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListReadSetExportJobsRequest](src/AmazonHealthomics/Requests/Sequencestore/ListReadSetExportJobsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListReadSetExportJobsResponse](src/AmazonHealthomics/Models/ListReadSetExportJobsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonHealthomics/Core/Exceptions/ApiException.cs)&lt;[ListReadSetExportJobsError](src/AmazonHealthomics/Errors/ListReadSetExportJobsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListReadSetExportJobsResponse, ListReadSetExportJobsError&gt;&gt; ListReadSetExportJobsAsResult(ListReadSetExportJobsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListReadSetImportJobsResponse&gt; ListReadSetImportJobs(ListReadSetImportJobsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a list of read set import jobs and returns the data in JSON format.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Sequencestore.ListReadSetImportJobs(new ListReadSetImportJobsRequest
    {
        SequenceStoreId = "some example string",
    });
    // TODO: Handle 'response' of type ListReadSetImportJobsResponse
}
catch (ApiException<ListReadSetImportJobsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Sequencestore.ListReadSetImportJobsAsResult(new ListReadSetImportJobsRequest
{
    SequenceStoreId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListReadSetImportJobsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListReadSetImportJobsRequest](src/AmazonHealthomics/Requests/Sequencestore/ListReadSetImportJobsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListReadSetImportJobsResponse](src/AmazonHealthomics/Models/ListReadSetImportJobsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonHealthomics/Core/Exceptions/ApiException.cs)&lt;[ListReadSetImportJobsError](src/AmazonHealthomics/Errors/ListReadSetImportJobsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListReadSetImportJobsResponse, ListReadSetImportJobsError&gt;&gt; ListReadSetImportJobsAsResult(ListReadSetImportJobsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListReadSetUploadPartsResponse&gt; ListReadSetUploadParts(ListReadSetUploadPartsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all parts in a multipart read set upload for a sequence store and returns the metadata in a JSON formatted output.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Sequencestore.ListReadSetUploadParts(new ListReadSetUploadPartsRequest
    {
        SequenceStoreId = "some example string",
        UploadId = "some example string",
    });
    // TODO: Handle 'response' of type ListReadSetUploadPartsResponse
}
catch (ApiException<ListReadSetUploadPartsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Sequencestore.ListReadSetUploadPartsAsResult(new ListReadSetUploadPartsRequest
{
    SequenceStoreId = "some example string",
    UploadId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListReadSetUploadPartsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListReadSetUploadPartsRequest](src/AmazonHealthomics/Requests/Sequencestore/ListReadSetUploadPartsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListReadSetUploadPartsResponse](src/AmazonHealthomics/Models/ListReadSetUploadPartsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonHealthomics/Core/Exceptions/ApiException.cs)&lt;[ListReadSetUploadPartsError](src/AmazonHealthomics/Errors/ListReadSetUploadPartsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListReadSetUploadPartsResponse, ListReadSetUploadPartsError&gt;&gt; ListReadSetUploadPartsAsResult(ListReadSetUploadPartsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListReadSetsResponse&gt; ListReadSets(ListReadSetsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a list of read sets from a sequence store ID and returns the metadata in JSON format.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Sequencestore.ListReadSets(new ListReadSetsRequest
    {
        SequenceStoreId = "some example string",
    });
    // TODO: Handle 'response' of type ListReadSetsResponse
}
catch (ApiException<ListReadSetsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Sequencestore.ListReadSetsAsResult(new ListReadSetsRequest
{
    SequenceStoreId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListReadSetsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListReadSetsRequest](src/AmazonHealthomics/Requests/Sequencestore/ListReadSetsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListReadSetsResponse](src/AmazonHealthomics/Models/ListReadSetsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonHealthomics/Core/Exceptions/ApiException.cs)&lt;[ListReadSetsError](src/AmazonHealthomics/Errors/ListReadSetsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListReadSetsResponse, ListReadSetsError&gt;&gt; ListReadSetsAsResult(ListReadSetsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;StartReadSetActivationJobResponse&gt; StartReadSetActivationJob(StartReadSetActivationJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Activates an archived read set and returns its metadata in a JSON formatted output. Amazon Web Services HealthOmics automatically archives unused read sets after 30 days. To monitor the status of your read set activation job, use the GetReadSetActivationJob operation. To learn more, see Activating read sets in the Amazon Web Services HealthOmics User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Sequencestore.StartReadSetActivationJob(new StartReadSetActivationJobRequest
    {
        SequenceStoreId = "some example string",
    });
    // TODO: Handle 'response' of type StartReadSetActivationJobResponse
}
catch (ApiException<StartReadSetActivationJobError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Sequencestore.StartReadSetActivationJobAsResult(new StartReadSetActivationJobRequest
{
    SequenceStoreId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type StartReadSetActivationJobResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartReadSetActivationJobRequest](src/AmazonHealthomics/Requests/Sequencestore/StartReadSetActivationJobRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[StartReadSetActivationJobResponse](src/AmazonHealthomics/Models/StartReadSetActivationJobResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonHealthomics/Core/Exceptions/ApiException.cs)&lt;[StartReadSetActivationJobError](src/AmazonHealthomics/Errors/StartReadSetActivationJobError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;StartReadSetActivationJobResponse, StartReadSetActivationJobError&gt;&gt; StartReadSetActivationJobAsResult(StartReadSetActivationJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;StartReadSetExportJobResponse&gt; StartReadSetExportJob(StartReadSetExportJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Starts a read set export job. When the export job is finished, the read set is exported to an Amazon S3 bucket which can be retrieved using the GetReadSetExportJob API operation. To monitor the status of the export job, use the ListReadSetExportJobs API operation.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Sequencestore.StartReadSetExportJob(new StartReadSetExportJobRequest
    {
        SequenceStoreId = "some example string",
    });
    // TODO: Handle 'response' of type StartReadSetExportJobResponse
}
catch (ApiException<StartReadSetExportJobError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Sequencestore.StartReadSetExportJobAsResult(new StartReadSetExportJobRequest
{
    SequenceStoreId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type StartReadSetExportJobResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartReadSetExportJobRequest](src/AmazonHealthomics/Requests/Sequencestore/StartReadSetExportJobRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[StartReadSetExportJobResponse](src/AmazonHealthomics/Models/StartReadSetExportJobResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonHealthomics/Core/Exceptions/ApiException.cs)&lt;[StartReadSetExportJobError](src/AmazonHealthomics/Errors/StartReadSetExportJobError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;StartReadSetExportJobResponse, StartReadSetExportJobError&gt;&gt; StartReadSetExportJobAsResult(StartReadSetExportJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;StartReadSetImportJobResponse&gt; StartReadSetImportJob(StartReadSetImportJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Imports a read set from the sequence store. Read set import jobs support a maximum of 100 read sets of different types. Monitor the progress of your read set import job by calling the GetReadSetImportJob API operation.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Sequencestore.StartReadSetImportJob(new StartReadSetImportJobRequest
    {
        SequenceStoreId = "some example string",
    });
    // TODO: Handle 'response' of type StartReadSetImportJobResponse
}
catch (ApiException<StartReadSetImportJobError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Sequencestore.StartReadSetImportJobAsResult(new StartReadSetImportJobRequest
{
    SequenceStoreId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type StartReadSetImportJobResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartReadSetImportJobRequest](src/AmazonHealthomics/Requests/Sequencestore/StartReadSetImportJobRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[StartReadSetImportJobResponse](src/AmazonHealthomics/Models/StartReadSetImportJobResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonHealthomics/Core/Exceptions/ApiException.cs)&lt;[StartReadSetImportJobError](src/AmazonHealthomics/Errors/StartReadSetImportJobError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;StartReadSetImportJobResponse, StartReadSetImportJobError&gt;&gt; StartReadSetImportJobAsResult(StartReadSetImportJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UploadReadSetPartResponse&gt; UploadReadSetPart(UploadReadSetPartRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Uploads a specific part of a read set into a sequence store. When you a upload a read set part with a part number that already exists, the new part replaces the existing one. This operation returns a JSON formatted response containing a string identifier that is used to confirm that parts are being added to the intended upload. For more information, see Direct upload to a sequence store in the Amazon Web Services HealthOmics User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Sequencestore.UploadReadSetPart(new UploadReadSetPartRequest
    {
        SequenceStoreId = "some example string",
        UploadId = "some example string",
        PartSource = "some example string",
        PartNumber = 1,
    });
    // TODO: Handle 'response' of type UploadReadSetPartResponse
}
catch (ApiException<UploadReadSetPartError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Sequencestore.UploadReadSetPartAsResult(new UploadReadSetPartRequest
{
    SequenceStoreId = "some example string",
    UploadId = "some example string",
    PartSource = "some example string",
    PartNumber = 1,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type UploadReadSetPartResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UploadReadSetPartRequest](src/AmazonHealthomics/Requests/Sequencestore/UploadReadSetPartRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UploadReadSetPartResponse](src/AmazonHealthomics/Models/UploadReadSetPartResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonHealthomics/Core/Exceptions/ApiException.cs)&lt;[UploadReadSetPartError](src/AmazonHealthomics/Errors/UploadReadSetPartError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;UploadReadSetPartResponse, UploadReadSetPartError&gt;&gt; UploadReadSetPartAsResult(UploadReadSetPartRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Sequencestores

> Source: [Sequencestores](src/AmazonHealthomics/Api/Sequencestores.cs)

<details>
<summary><code>Task&lt;CreateSequenceStoreResponse&gt; CreateSequenceStore2(CreateSequenceStore2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a sequence store and returns its metadata. Sequence stores are used to store sequence data files called read sets that are saved in FASTQ, BAM, uBAM, or CRAM formats. For aligned formats (BAM and CRAM), a sequence store can only use one reference genome. For unaligned formats (FASTQ and uBAM), a reference genome is not required. You can create multiple sequence stores per region per account. The following are optional parameters you can specify for your sequence store: Use s3AccessConfig to configure your sequence store with S3 access logs (recommended). Use sseConfig to define your own KMS key for encryption. Use eTagAlgorithmFamily to define which algorithm to use for the HealthOmics eTag on objects. Use fallbackLocation to define a backup location for storing files that have failed a direct upload. Use propagatedSetLevelTags to configure tags that propagate to all objects in your store. For more information, see Creating a HealthOmics sequence store in the Amazon Web Services HealthOmics User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Sequencestores.CreateSequenceStore2(new CreateSequenceStore2Request());
    // TODO: Handle 'response' of type CreateSequenceStoreResponse
}
catch (ApiException<CreateSequenceStore2Error> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Sequencestores.CreateSequenceStore2AsResult(new CreateSequenceStore2Request());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateSequenceStoreResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateSequenceStore2Request](src/AmazonHealthomics/Requests/Sequencestores/CreateSequenceStore2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateSequenceStoreResponse](src/AmazonHealthomics/Models/CreateSequenceStoreResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonHealthomics/Core/Exceptions/ApiException.cs)&lt;[CreateSequenceStore2Error](src/AmazonHealthomics/Errors/CreateSequenceStore2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateSequenceStoreResponse, CreateSequenceStore2Error&gt;&gt; CreateSequenceStore2AsResult(CreateSequenceStore2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteSequenceStore2(DeleteSequenceStore2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a sequence store and returns a response with no body if the operation is successful. You can only delete a sequence store when it does not contain any read sets. Use the BatchDeleteReadSet API operation to ensure that all read sets in the sequence store are deleted. When a sequence store is deleted, all tags associated with the store are also deleted. For more information, see Deleting HealthOmics reference and sequence stores in the Amazon Web Services HealthOmics User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Sequencestores.DeleteSequenceStore2(new DeleteSequenceStore2Request
    {
        Id = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteSequenceStore2Error> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Sequencestores.DeleteSequenceStore2AsResult(new DeleteSequenceStore2Request
{
    Id = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteSequenceStore2Request](src/AmazonHealthomics/Requests/Sequencestores/DeleteSequenceStore2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonHealthomics/Core/Exceptions/ApiException.cs)&lt;[DeleteSequenceStore2Error](src/AmazonHealthomics/Errors/DeleteSequenceStore2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, DeleteSequenceStore2Error&gt;&gt; DeleteSequenceStore2AsResult(DeleteSequenceStore2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetSequenceStoreResponse&gt; GetSequenceStore2(GetSequenceStore2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves metadata for a sequence store using its ID and returns it in JSON format.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Sequencestores.GetSequenceStore2(new GetSequenceStore2Request
    {
        Id = "some example string",
    });
    // TODO: Handle 'response' of type GetSequenceStoreResponse
}
catch (ApiException<GetSequenceStore2Error> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Sequencestores.GetSequenceStore2AsResult(new GetSequenceStore2Request
{
    Id = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetSequenceStoreResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetSequenceStore2Request](src/AmazonHealthomics/Requests/Sequencestores/GetSequenceStore2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetSequenceStoreResponse](src/AmazonHealthomics/Models/GetSequenceStoreResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonHealthomics/Core/Exceptions/ApiException.cs)&lt;[GetSequenceStore2Error](src/AmazonHealthomics/Errors/GetSequenceStore2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetSequenceStoreResponse, GetSequenceStore2Error&gt;&gt; GetSequenceStore2AsResult(GetSequenceStore2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListSequenceStoresResponse&gt; ListSequenceStores(ListSequenceStoresRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a list of sequence stores and returns each sequence store's metadata. For more information, see Creating a HealthOmics sequence store in the Amazon Web Services HealthOmics User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Sequencestores.ListSequenceStores(new ListSequenceStoresRequest());
    // TODO: Handle 'response' of type ListSequenceStoresResponse
}
catch (ApiException<ListSequenceStoresError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Sequencestores.ListSequenceStoresAsResult(new ListSequenceStoresRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListSequenceStoresResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListSequenceStoresRequest](src/AmazonHealthomics/Requests/Sequencestores/ListSequenceStoresRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListSequenceStoresResponse](src/AmazonHealthomics/Models/ListSequenceStoresResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonHealthomics/Core/Exceptions/ApiException.cs)&lt;[ListSequenceStoresError](src/AmazonHealthomics/Errors/ListSequenceStoresError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListSequenceStoresResponse, ListSequenceStoresError&gt;&gt; ListSequenceStoresAsResult(ListSequenceStoresRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateSequenceStoreResponse&gt; UpdateSequenceStore(UpdateSequenceStoreRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Update one or more parameters for the sequence store.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Sequencestores.UpdateSequenceStore(new UpdateSequenceStoreRequest
    {
        Id = "some example string",
    });
    // TODO: Handle 'response' of type UpdateSequenceStoreResponse
}
catch (ApiException<UpdateSequenceStoreError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Sequencestores.UpdateSequenceStoreAsResult(new UpdateSequenceStoreRequest
{
    Id = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type UpdateSequenceStoreResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateSequenceStoreRequest](src/AmazonHealthomics/Requests/Sequencestores/UpdateSequenceStoreRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateSequenceStoreResponse](src/AmazonHealthomics/Models/UpdateSequenceStoreResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonHealthomics/Core/Exceptions/ApiException.cs)&lt;[UpdateSequenceStoreError](src/AmazonHealthomics/Errors/UpdateSequenceStoreError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;UpdateSequenceStoreResponse, UpdateSequenceStoreError&gt;&gt; UpdateSequenceStoreAsResult(UpdateSequenceStoreRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Share

> Source: [Share](src/AmazonHealthomics/Api/Share.cs)

<details>
<summary><code>Task&lt;AcceptShareResponse&gt; AcceptShare(AcceptShareRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Accept a resource share request.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Share.AcceptShare(new AcceptShareRequest { ShareId = "some example string" });
    // TODO: Handle 'response' of type AcceptShareResponse
}
catch (ApiException<AcceptShareError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Share.AcceptShareAsResult(new AcceptShareRequest { ShareId = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type AcceptShareResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AcceptShareRequest](src/AmazonHealthomics/Requests/Share/AcceptShareRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AcceptShareResponse](src/AmazonHealthomics/Models/AcceptShareResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonHealthomics/Core/Exceptions/ApiException.cs)&lt;[AcceptShareError](src/AmazonHealthomics/Errors/AcceptShareError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;AcceptShareResponse, AcceptShareError&gt;&gt; AcceptShareAsResult(AcceptShareRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreateShareResponse&gt; CreateShare(CreateShareRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a cross-account shared resource. The resource owner makes an offer to share the resource with the principal subscriber (an Amazon Web Services user with a different account than the resource owner). The following resources support cross-account sharing: HealthOmics variant stores HealthOmics annotation stores Private workflows

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Share.CreateShare(new CreateShareRequest());
    // TODO: Handle 'response' of type CreateShareResponse
}
catch (ApiException<CreateShareError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Share.CreateShareAsResult(new CreateShareRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateShareResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateShareRequest](src/AmazonHealthomics/Requests/Share/CreateShareRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateShareResponse](src/AmazonHealthomics/Models/CreateShareResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonHealthomics/Core/Exceptions/ApiException.cs)&lt;[CreateShareError](src/AmazonHealthomics/Errors/CreateShareError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateShareResponse, CreateShareError&gt;&gt; CreateShareAsResult(CreateShareRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeleteShareResponse&gt; DeleteShare(DeleteShareRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a resource share. If you are the resource owner, the subscriber will no longer have access to the shared resource. If you are the subscriber, this operation deletes your access to the share.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Share.DeleteShare(new DeleteShareRequest { ShareId = "some example string" });
    // TODO: Handle 'response' of type DeleteShareResponse
}
catch (ApiException<DeleteShareError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Share.DeleteShareAsResult(new DeleteShareRequest { ShareId = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DeleteShareResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteShareRequest](src/AmazonHealthomics/Requests/Share/DeleteShareRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteShareResponse](src/AmazonHealthomics/Models/DeleteShareResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonHealthomics/Core/Exceptions/ApiException.cs)&lt;[DeleteShareError](src/AmazonHealthomics/Errors/DeleteShareError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DeleteShareResponse, DeleteShareError&gt;&gt; DeleteShareAsResult(DeleteShareRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetShareResponse&gt; GetShare(GetShareRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves the metadata for the specified resource share.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Share.GetShare(new GetShareRequest { ShareId = "some example string" });
    // TODO: Handle 'response' of type GetShareResponse
}
catch (ApiException<GetShareError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Share.GetShareAsResult(new GetShareRequest { ShareId = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetShareResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetShareRequest](src/AmazonHealthomics/Requests/Share/GetShareRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetShareResponse](src/AmazonHealthomics/Models/GetShareResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonHealthomics/Core/Exceptions/ApiException.cs)&lt;[GetShareError](src/AmazonHealthomics/Errors/GetShareError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetShareResponse, GetShareError&gt;&gt; GetShareAsResult(GetShareRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListSharesResponse&gt; ListShares2(ListShares2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves the resource shares associated with an account. Use the filter parameter to retrieve a specific subset of the shares.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Share.ListShares2(new ListShares2Request());
    // TODO: Handle 'response' of type ListSharesResponse
}
catch (ApiException<ListShares2Error> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Share.ListShares2AsResult(new ListShares2Request());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListSharesResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListShares2Request](src/AmazonHealthomics/Requests/Share/ListShares2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListSharesResponse](src/AmazonHealthomics/Models/ListSharesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonHealthomics/Core/Exceptions/ApiException.cs)&lt;[ListShares2Error](src/AmazonHealthomics/Errors/ListShares2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListSharesResponse, ListShares2Error&gt;&gt; ListShares2AsResult(ListShares2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Tags

> Source: [Tags](src/AmazonHealthomics/Api/Tags.cs)

<details>
<summary><code>Task&lt;ListTagsForResourceResponse&gt; ListTagsForResource(ListTagsForResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a list of tags for a resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tags.ListTagsForResource(new ListTagsForResourceRequest
    {
        ResourceArn = "some example string",
    });
    // TODO: Handle 'response' of type ListTagsForResourceResponse
}
catch (ApiException<ListTagsForResourceError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Tags.ListTagsForResourceAsResult(new ListTagsForResourceRequest
{
    ResourceArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListTagsForResourceResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListTagsForResourceRequest](src/AmazonHealthomics/Requests/Tags/ListTagsForResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListTagsForResourceResponse](src/AmazonHealthomics/Models/ListTagsForResourceResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonHealthomics/Core/Exceptions/ApiException.cs)&lt;[ListTagsForResourceError](src/AmazonHealthomics/Errors/ListTagsForResourceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListTagsForResourceResponse, ListTagsForResourceError&gt;&gt; ListTagsForResourceAsResult(ListTagsForResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; TagResource(TagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Tags a resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tags.TagResource(new TagResourceRequest { ResourceArn = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<TagResourceError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Tags.TagResourceAsResult(new TagResourceRequest { ResourceArn = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TagResourceRequest](src/AmazonHealthomics/Requests/Tags/TagResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonHealthomics/Core/Exceptions/ApiException.cs)&lt;[TagResourceError](src/AmazonHealthomics/Errors/TagResourceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, TagResourceError&gt;&gt; TagResourceAsResult(TagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UntagResource(UntagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes tags from a resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tags.UntagResource(new UntagResourceRequest
    {
        ResourceArn = "some example string",
        TagKeys = ["some example string"],
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UntagResourceError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Tags.UntagResourceAsResult(new UntagResourceRequest
{
    ResourceArn = "some example string",
    TagKeys = ["some example string"],
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UntagResourceRequest](src/AmazonHealthomics/Requests/Tags/UntagResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonHealthomics/Core/Exceptions/ApiException.cs)&lt;[UntagResourceError](src/AmazonHealthomics/Errors/UntagResourceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, UntagResourceError&gt;&gt; UntagResourceAsResult(UntagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## VariantStore

> Source: [VariantStore](src/AmazonHealthomics/Api/VariantStore.cs)

<details>
<summary><code>Task&lt;CreateVariantStoreResponse&gt; CreateVariantStore(CreateVariantStoreRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Amazon Web Services HealthOmics variant stores and annotation stores are no longer open to new customers. Existing customers can continue to use the service as normal. For more information, see Amazon Web Services HealthOmics variant store and annotation store availability change. Creates a variant store.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.VariantStore.CreateVariantStore(new CreateVariantStoreRequest());
    // TODO: Handle 'response' of type CreateVariantStoreResponse
}
catch (ApiException<CreateVariantStoreError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.VariantStore.CreateVariantStoreAsResult(new CreateVariantStoreRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateVariantStoreResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateVariantStoreRequest](src/AmazonHealthomics/Requests/VariantStore/CreateVariantStoreRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateVariantStoreResponse](src/AmazonHealthomics/Models/CreateVariantStoreResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonHealthomics/Core/Exceptions/ApiException.cs)&lt;[CreateVariantStoreError](src/AmazonHealthomics/Errors/CreateVariantStoreError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateVariantStoreResponse, CreateVariantStoreError&gt;&gt; CreateVariantStoreAsResult(CreateVariantStoreRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeleteVariantStoreResponse&gt; DeleteVariantStore(DeleteVariantStoreRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Amazon Web Services HealthOmics variant stores and annotation stores are no longer open to new customers. Existing customers can continue to use the service as normal. For more information, see Amazon Web Services HealthOmics variant store and annotation store availability change. Deletes a variant store.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.VariantStore.DeleteVariantStore(new DeleteVariantStoreRequest
    {
        Name = "some example string",
    });
    // TODO: Handle 'response' of type DeleteVariantStoreResponse
}
catch (ApiException<DeleteVariantStoreError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.VariantStore.DeleteVariantStoreAsResult(new DeleteVariantStoreRequest
{
    Name = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DeleteVariantStoreResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteVariantStoreRequest](src/AmazonHealthomics/Requests/VariantStore/DeleteVariantStoreRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteVariantStoreResponse](src/AmazonHealthomics/Models/DeleteVariantStoreResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonHealthomics/Core/Exceptions/ApiException.cs)&lt;[DeleteVariantStoreError](src/AmazonHealthomics/Errors/DeleteVariantStoreError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DeleteVariantStoreResponse, DeleteVariantStoreError&gt;&gt; DeleteVariantStoreAsResult(DeleteVariantStoreRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetVariantStoreResponse&gt; GetVariantStore(GetVariantStoreRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Amazon Web Services HealthOmics variant stores and annotation stores are no longer open to new customers. Existing customers can continue to use the service as normal. For more information, see Amazon Web Services HealthOmics variant store and annotation store availability change. Gets information about a variant store.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.VariantStore.GetVariantStore(new GetVariantStoreRequest
    {
        Name = "some example string",
    });
    // TODO: Handle 'response' of type GetVariantStoreResponse
}
catch (ApiException<GetVariantStoreError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.VariantStore.GetVariantStoreAsResult(new GetVariantStoreRequest
{
    Name = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetVariantStoreResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetVariantStoreRequest](src/AmazonHealthomics/Requests/VariantStore/GetVariantStoreRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetVariantStoreResponse](src/AmazonHealthomics/Models/GetVariantStoreResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonHealthomics/Core/Exceptions/ApiException.cs)&lt;[GetVariantStoreError](src/AmazonHealthomics/Errors/GetVariantStoreError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetVariantStoreResponse, GetVariantStoreError&gt;&gt; GetVariantStoreAsResult(GetVariantStoreRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateVariantStoreResponse&gt; UpdateVariantStore(UpdateVariantStoreRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Amazon Web Services HealthOmics variant stores and annotation stores are no longer open to new customers. Existing customers can continue to use the service as normal. For more information, see Amazon Web Services HealthOmics variant store and annotation store availability change. Updates a variant store.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.VariantStore.UpdateVariantStore(new UpdateVariantStoreRequest
    {
        Name = "some example string",
    });
    // TODO: Handle 'response' of type UpdateVariantStoreResponse
}
catch (ApiException<UpdateVariantStoreError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.VariantStore.UpdateVariantStoreAsResult(new UpdateVariantStoreRequest
{
    Name = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type UpdateVariantStoreResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateVariantStoreRequest](src/AmazonHealthomics/Requests/VariantStore/UpdateVariantStoreRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateVariantStoreResponse](src/AmazonHealthomics/Models/UpdateVariantStoreResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonHealthomics/Core/Exceptions/ApiException.cs)&lt;[UpdateVariantStoreError](src/AmazonHealthomics/Errors/UpdateVariantStoreError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;UpdateVariantStoreResponse, UpdateVariantStoreError&gt;&gt; UpdateVariantStoreAsResult(UpdateVariantStoreRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## VariantStores

> Source: [VariantStores](src/AmazonHealthomics/Api/VariantStores.cs)

<details>
<summary><code>Task&lt;CreateVariantStoreResponse&gt; CreateVariantStore2(CreateVariantStore2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Amazon Web Services HealthOmics variant stores and annotation stores are no longer open to new customers. Existing customers can continue to use the service as normal. For more information, see Amazon Web Services HealthOmics variant store and annotation store availability change. Creates a variant store.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.VariantStores.CreateVariantStore2(new CreateVariantStore2Request());
    // TODO: Handle 'response' of type CreateVariantStoreResponse
}
catch (ApiException<CreateVariantStore2Error> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.VariantStores.CreateVariantStore2AsResult(new CreateVariantStore2Request());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateVariantStoreResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateVariantStore2Request](src/AmazonHealthomics/Requests/VariantStores/CreateVariantStore2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateVariantStoreResponse](src/AmazonHealthomics/Models/CreateVariantStoreResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonHealthomics/Core/Exceptions/ApiException.cs)&lt;[CreateVariantStore2Error](src/AmazonHealthomics/Errors/CreateVariantStore2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateVariantStoreResponse, CreateVariantStore2Error&gt;&gt; CreateVariantStore2AsResult(CreateVariantStore2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeleteVariantStoreResponse&gt; DeleteVariantStore2(DeleteVariantStore2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Amazon Web Services HealthOmics variant stores and annotation stores are no longer open to new customers. Existing customers can continue to use the service as normal. For more information, see Amazon Web Services HealthOmics variant store and annotation store availability change. Deletes a variant store.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.VariantStores.DeleteVariantStore2(new DeleteVariantStore2Request
    {
        Name = "some example string",
    });
    // TODO: Handle 'response' of type DeleteVariantStoreResponse
}
catch (ApiException<DeleteVariantStore2Error> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.VariantStores.DeleteVariantStore2AsResult(new DeleteVariantStore2Request
{
    Name = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DeleteVariantStoreResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteVariantStore2Request](src/AmazonHealthomics/Requests/VariantStores/DeleteVariantStore2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteVariantStoreResponse](src/AmazonHealthomics/Models/DeleteVariantStoreResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonHealthomics/Core/Exceptions/ApiException.cs)&lt;[DeleteVariantStore2Error](src/AmazonHealthomics/Errors/DeleteVariantStore2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DeleteVariantStoreResponse, DeleteVariantStore2Error&gt;&gt; DeleteVariantStore2AsResult(DeleteVariantStore2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetVariantStoreResponse&gt; GetVariantStore2(GetVariantStore2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Amazon Web Services HealthOmics variant stores and annotation stores are no longer open to new customers. Existing customers can continue to use the service as normal. For more information, see Amazon Web Services HealthOmics variant store and annotation store availability change. Gets information about a variant store.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.VariantStores.GetVariantStore2(new GetVariantStore2Request
    {
        Name = "some example string",
    });
    // TODO: Handle 'response' of type GetVariantStoreResponse
}
catch (ApiException<GetVariantStore2Error> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.VariantStores.GetVariantStore2AsResult(new GetVariantStore2Request
{
    Name = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetVariantStoreResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetVariantStore2Request](src/AmazonHealthomics/Requests/VariantStores/GetVariantStore2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetVariantStoreResponse](src/AmazonHealthomics/Models/GetVariantStoreResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonHealthomics/Core/Exceptions/ApiException.cs)&lt;[GetVariantStore2Error](src/AmazonHealthomics/Errors/GetVariantStore2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetVariantStoreResponse, GetVariantStore2Error&gt;&gt; GetVariantStore2AsResult(GetVariantStore2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListVariantStoresResponse&gt; ListVariantStores(ListVariantStoresRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Amazon Web Services HealthOmics variant stores and annotation stores are no longer open to new customers. Existing customers can continue to use the service as normal. For more information, see Amazon Web Services HealthOmics variant store and annotation store availability change. Retrieves a list of variant stores.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.VariantStores.ListVariantStores(new ListVariantStoresRequest());
    // TODO: Handle 'response' of type ListVariantStoresResponse
}
catch (ApiException<ListVariantStoresError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.VariantStores.ListVariantStoresAsResult(new ListVariantStoresRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListVariantStoresResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListVariantStoresRequest](src/AmazonHealthomics/Requests/VariantStores/ListVariantStoresRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListVariantStoresResponse](src/AmazonHealthomics/Models/ListVariantStoresResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonHealthomics/Core/Exceptions/ApiException.cs)&lt;[ListVariantStoresError](src/AmazonHealthomics/Errors/ListVariantStoresError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListVariantStoresResponse, ListVariantStoresError&gt;&gt; ListVariantStoresAsResult(ListVariantStoresRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateVariantStoreResponse&gt; UpdateVariantStore2(UpdateVariantStore2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Amazon Web Services HealthOmics variant stores and annotation stores are no longer open to new customers. Existing customers can continue to use the service as normal. For more information, see Amazon Web Services HealthOmics variant store and annotation store availability change. Updates a variant store.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.VariantStores.UpdateVariantStore2(new UpdateVariantStore2Request
    {
        Name = "some example string",
    });
    // TODO: Handle 'response' of type UpdateVariantStoreResponse
}
catch (ApiException<UpdateVariantStore2Error> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.VariantStores.UpdateVariantStore2AsResult(new UpdateVariantStore2Request
{
    Name = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type UpdateVariantStoreResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateVariantStore2Request](src/AmazonHealthomics/Requests/VariantStores/UpdateVariantStore2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateVariantStoreResponse](src/AmazonHealthomics/Models/UpdateVariantStoreResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonHealthomics/Core/Exceptions/ApiException.cs)&lt;[UpdateVariantStore2Error](src/AmazonHealthomics/Errors/UpdateVariantStore2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;UpdateVariantStoreResponse, UpdateVariantStore2Error&gt;&gt; UpdateVariantStore2AsResult(UpdateVariantStore2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## VersionApi

> Source: [VersionApi](src/AmazonHealthomics/Api/VersionApi.cs)

<details>
<summary><code>Task&lt;CreateAnnotationStoreVersionResponse&gt; CreateAnnotationStoreVersion(CreateAnnotationStoreVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new version of an annotation store.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.VersionApi.CreateAnnotationStoreVersion(new CreateAnnotationStoreVersionRequest
    {
        Name = "some example string",
    });
    // TODO: Handle 'response' of type CreateAnnotationStoreVersionResponse
}
catch (ApiException<CreateAnnotationStoreVersionError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.VersionApi.CreateAnnotationStoreVersionAsResult(new CreateAnnotationStoreVersionRequest
{
    Name = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateAnnotationStoreVersionResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateAnnotationStoreVersionRequest](src/AmazonHealthomics/Requests/VersionApi/CreateAnnotationStoreVersionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateAnnotationStoreVersionResponse](src/AmazonHealthomics/Models/CreateAnnotationStoreVersionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonHealthomics/Core/Exceptions/ApiException.cs)&lt;[CreateAnnotationStoreVersionError](src/AmazonHealthomics/Errors/CreateAnnotationStoreVersionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateAnnotationStoreVersionResponse, CreateAnnotationStoreVersionError&gt;&gt; CreateAnnotationStoreVersionAsResult(CreateAnnotationStoreVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreateWorkflowVersionResponse&gt; CreateWorkflowVersion(CreateWorkflowVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new workflow version for the workflow that you specify with the workflowId parameter. When you create a new version of a workflow, you need to specify the configuration for the new version. It doesn't inherit any configuration values from the workflow. Provide a version name that is unique for this workflow. You cannot change the name after HealthOmics creates the version. Don't include any personally identifiable information (PII) in the version name. Version names appear in the workflow version ARN. For more information, see Workflow versioning in Amazon Web Services HealthOmics in the Amazon Web Services HealthOmics User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.VersionApi.CreateWorkflowVersion(new CreateWorkflowVersionRequest
    {
        WorkflowId = "some example string",
    });
    // TODO: Handle 'response' of type CreateWorkflowVersionResponse
}
catch (ApiException<CreateWorkflowVersionError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.VersionApi.CreateWorkflowVersionAsResult(new CreateWorkflowVersionRequest
{
    WorkflowId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateWorkflowVersionResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateWorkflowVersionRequest](src/AmazonHealthomics/Requests/VersionApi/CreateWorkflowVersionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateWorkflowVersionResponse](src/AmazonHealthomics/Models/CreateWorkflowVersionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonHealthomics/Core/Exceptions/ApiException.cs)&lt;[CreateWorkflowVersionError](src/AmazonHealthomics/Errors/CreateWorkflowVersionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateWorkflowVersionResponse, CreateWorkflowVersionError&gt;&gt; CreateWorkflowVersionAsResult(CreateWorkflowVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeleteAnnotationStoreVersionsResponse&gt; DeleteAnnotationStoreVersions2(DeleteAnnotationStoreVersions2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes one or multiple versions of an annotation store.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.VersionApi.DeleteAnnotationStoreVersions2(new DeleteAnnotationStoreVersions2Request
    {
        Name = "some example string",
    });
    // TODO: Handle 'response' of type DeleteAnnotationStoreVersionsResponse
}
catch (ApiException<DeleteAnnotationStoreVersions2Error> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.VersionApi.DeleteAnnotationStoreVersions2AsResult(new DeleteAnnotationStoreVersions2Request
{
    Name = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DeleteAnnotationStoreVersionsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteAnnotationStoreVersions2Request](src/AmazonHealthomics/Requests/VersionApi/DeleteAnnotationStoreVersions2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteAnnotationStoreVersionsResponse](src/AmazonHealthomics/Models/DeleteAnnotationStoreVersionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonHealthomics/Core/Exceptions/ApiException.cs)&lt;[DeleteAnnotationStoreVersions2Error](src/AmazonHealthomics/Errors/DeleteAnnotationStoreVersions2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DeleteAnnotationStoreVersionsResponse, DeleteAnnotationStoreVersions2Error&gt;&gt; DeleteAnnotationStoreVersions2AsResult(DeleteAnnotationStoreVersions2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; DeleteWorkflowVersion(DeleteWorkflowVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a workflow version. Deleting a workflow version doesn't affect any ongoing runs that are using the workflow version. For more information, see Workflow versioning in Amazon Web Services HealthOmics in the Amazon Web Services HealthOmics User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.VersionApi.DeleteWorkflowVersion(new DeleteWorkflowVersionRequest
    {
        WorkflowId = "some example string",
        VersionName = "some example string",
    });
    // TODO: Handle 'response' of type string
}
catch (ApiException<DeleteWorkflowVersionError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.VersionApi.DeleteWorkflowVersionAsResult(new DeleteWorkflowVersionRequest
{
    WorkflowId = "some example string",
    VersionName = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type string
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteWorkflowVersionRequest](src/AmazonHealthomics/Requests/VersionApi/DeleteWorkflowVersionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonHealthomics/Core/Exceptions/ApiException.cs)&lt;[DeleteWorkflowVersionError](src/AmazonHealthomics/Errors/DeleteWorkflowVersionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;string, DeleteWorkflowVersionError&gt;&gt; DeleteWorkflowVersionAsResult(DeleteWorkflowVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetAnnotationStoreVersionResponse&gt; GetAnnotationStoreVersion(GetAnnotationStoreVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves the metadata for an annotation store version.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.VersionApi.GetAnnotationStoreVersion(new GetAnnotationStoreVersionRequest
    {
        Name = "some example string",
        VersionName = "some example string",
    });
    // TODO: Handle 'response' of type GetAnnotationStoreVersionResponse
}
catch (ApiException<GetAnnotationStoreVersionError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.VersionApi.GetAnnotationStoreVersionAsResult(new GetAnnotationStoreVersionRequest
{
    Name = "some example string",
    VersionName = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetAnnotationStoreVersionResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetAnnotationStoreVersionRequest](src/AmazonHealthomics/Requests/VersionApi/GetAnnotationStoreVersionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetAnnotationStoreVersionResponse](src/AmazonHealthomics/Models/GetAnnotationStoreVersionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonHealthomics/Core/Exceptions/ApiException.cs)&lt;[GetAnnotationStoreVersionError](src/AmazonHealthomics/Errors/GetAnnotationStoreVersionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetAnnotationStoreVersionResponse, GetAnnotationStoreVersionError&gt;&gt; GetAnnotationStoreVersionAsResult(GetAnnotationStoreVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetWorkflowVersionResponse&gt; GetWorkflowVersion(GetWorkflowVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about a workflow version. For more information, see Workflow versioning in Amazon Web Services HealthOmics in the Amazon Web Services HealthOmics User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.VersionApi.GetWorkflowVersion(new GetWorkflowVersionRequest
    {
        WorkflowId = "some example string",
        VersionName = "some example string",
    });
    // TODO: Handle 'response' of type GetWorkflowVersionResponse
}
catch (ApiException<GetWorkflowVersionError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.VersionApi.GetWorkflowVersionAsResult(new GetWorkflowVersionRequest
{
    WorkflowId = "some example string",
    VersionName = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetWorkflowVersionResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetWorkflowVersionRequest](src/AmazonHealthomics/Requests/VersionApi/GetWorkflowVersionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetWorkflowVersionResponse](src/AmazonHealthomics/Models/GetWorkflowVersionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonHealthomics/Core/Exceptions/ApiException.cs)&lt;[GetWorkflowVersionError](src/AmazonHealthomics/Errors/GetWorkflowVersionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetWorkflowVersionResponse, GetWorkflowVersionError&gt;&gt; GetWorkflowVersionAsResult(GetWorkflowVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListAnnotationStoreVersionsResponse&gt; ListAnnotationStoreVersions2(ListAnnotationStoreVersions2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the versions of an annotation store.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.VersionApi.ListAnnotationStoreVersions2(new ListAnnotationStoreVersions2Request
    {
        Name = "some example string",
    });
    // TODO: Handle 'response' of type ListAnnotationStoreVersionsResponse
}
catch (ApiException<ListAnnotationStoreVersions2Error> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.VersionApi.ListAnnotationStoreVersions2AsResult(new ListAnnotationStoreVersions2Request
{
    Name = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListAnnotationStoreVersionsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListAnnotationStoreVersions2Request](src/AmazonHealthomics/Requests/VersionApi/ListAnnotationStoreVersions2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListAnnotationStoreVersionsResponse](src/AmazonHealthomics/Models/ListAnnotationStoreVersionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonHealthomics/Core/Exceptions/ApiException.cs)&lt;[ListAnnotationStoreVersions2Error](src/AmazonHealthomics/Errors/ListAnnotationStoreVersions2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListAnnotationStoreVersionsResponse, ListAnnotationStoreVersions2Error&gt;&gt; ListAnnotationStoreVersions2AsResult(ListAnnotationStoreVersions2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListWorkflowVersionsResponse&gt; ListWorkflowVersions(ListWorkflowVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the workflow versions for the specified workflow. For more information, see Workflow versioning in Amazon Web Services HealthOmics in the Amazon Web Services HealthOmics User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.VersionApi.ListWorkflowVersions(new ListWorkflowVersionsRequest
    {
        WorkflowId = "some example string",
    });
    // TODO: Handle 'response' of type ListWorkflowVersionsResponse
}
catch (ApiException<ListWorkflowVersionsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.VersionApi.ListWorkflowVersionsAsResult(new ListWorkflowVersionsRequest
{
    WorkflowId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListWorkflowVersionsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListWorkflowVersionsRequest](src/AmazonHealthomics/Requests/VersionApi/ListWorkflowVersionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListWorkflowVersionsResponse](src/AmazonHealthomics/Models/ListWorkflowVersionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonHealthomics/Core/Exceptions/ApiException.cs)&lt;[ListWorkflowVersionsError](src/AmazonHealthomics/Errors/ListWorkflowVersionsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListWorkflowVersionsResponse, ListWorkflowVersionsError&gt;&gt; ListWorkflowVersionsAsResult(ListWorkflowVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateAnnotationStoreVersionResponse&gt; UpdateAnnotationStoreVersion(UpdateAnnotationStoreVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the description of an annotation store version.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.VersionApi.UpdateAnnotationStoreVersion(new UpdateAnnotationStoreVersionRequest
    {
        Name = "some example string",
        VersionName = "some example string",
    });
    // TODO: Handle 'response' of type UpdateAnnotationStoreVersionResponse
}
catch (ApiException<UpdateAnnotationStoreVersionError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.VersionApi.UpdateAnnotationStoreVersionAsResult(new UpdateAnnotationStoreVersionRequest
{
    Name = "some example string",
    VersionName = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type UpdateAnnotationStoreVersionResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateAnnotationStoreVersionRequest](src/AmazonHealthomics/Requests/VersionApi/UpdateAnnotationStoreVersionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateAnnotationStoreVersionResponse](src/AmazonHealthomics/Models/UpdateAnnotationStoreVersionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonHealthomics/Core/Exceptions/ApiException.cs)&lt;[UpdateAnnotationStoreVersionError](src/AmazonHealthomics/Errors/UpdateAnnotationStoreVersionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;UpdateAnnotationStoreVersionResponse, UpdateAnnotationStoreVersionError&gt;&gt; UpdateAnnotationStoreVersionAsResult(UpdateAnnotationStoreVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; UpdateWorkflowVersion(UpdateWorkflowVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates information about the workflow version. For more information, see Workflow versioning in Amazon Web Services HealthOmics in the Amazon Web Services HealthOmics User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.VersionApi.UpdateWorkflowVersion(new UpdateWorkflowVersionRequest
    {
        WorkflowId = "some example string",
        VersionName = "some example string",
    });
    // TODO: Handle 'response' of type string
}
catch (ApiException<UpdateWorkflowVersionError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.VersionApi.UpdateWorkflowVersionAsResult(new UpdateWorkflowVersionRequest
{
    WorkflowId = "some example string",
    VersionName = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type string
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateWorkflowVersionRequest](src/AmazonHealthomics/Requests/VersionApi/UpdateWorkflowVersionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonHealthomics/Core/Exceptions/ApiException.cs)&lt;[UpdateWorkflowVersionError](src/AmazonHealthomics/Errors/UpdateWorkflowVersionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;string, UpdateWorkflowVersionError&gt;&gt; UpdateWorkflowVersionAsResult(UpdateWorkflowVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Workflow

> Source: [Workflow](src/AmazonHealthomics/Api/Workflow.cs)

<details>
<summary><code>Task&lt;CreateWorkflowResponse&gt; CreateWorkflow(CreateWorkflowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a private workflow. Before you create a private workflow, you must create and configure these required resources: Workflow definition file: A workflow definition file written in WDL, Nextflow, or CWL. The workflow definition specifies the inputs and outputs for runs that use the workflow. It also includes specifications for the runs and run tasks for your workflow, including compute and memory requirements. The workflow definition file must be in .zip format. For more information, see Workflow definition files in Amazon Web Services HealthOmics. You can use Amazon Q CLI to build and validate your workflow definition files in WDL, Nextflow, and CWL. For more information, see Example prompts for Amazon Q CLI and the Amazon Web Services HealthOmics Agentic generative AI tutorial on GitHub. (Optional) Parameter template file: A parameter template file written in JSON. Create the file to define the run parameters, or Amazon Web Services HealthOmics generates the parameter template for you. For more information, see Parameter template files for HealthOmics workflows. ECR container images: Create container images for the workflow in a private ECR repository, or synchronize images

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Workflow.CreateWorkflow(new CreateWorkflowRequest());
    // TODO: Handle 'response' of type CreateWorkflowResponse
}
catch (ApiException<CreateWorkflowError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Workflow.CreateWorkflowAsResult(new CreateWorkflowRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateWorkflowResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateWorkflowRequest](src/AmazonHealthomics/Requests/Workflow/CreateWorkflowRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateWorkflowResponse](src/AmazonHealthomics/Models/CreateWorkflowResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonHealthomics/Core/Exceptions/ApiException.cs)&lt;[CreateWorkflowError](src/AmazonHealthomics/Errors/CreateWorkflowError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateWorkflowResponse, CreateWorkflowError&gt;&gt; CreateWorkflowAsResult(CreateWorkflowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; DeleteWorkflow(DeleteWorkflowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a workflow by specifying its ID. This operation returns a response with no body if the deletion is successful. To verify that the workflow is deleted: Use ListWorkflows to confirm the workflow no longer appears in the list. Use GetWorkflow to verify the workflow cannot be found.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Workflow.DeleteWorkflow(new DeleteWorkflowRequest { Id = "some example string" });
    // TODO: Handle 'response' of type string
}
catch (ApiException<DeleteWorkflowError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Workflow.DeleteWorkflowAsResult(new DeleteWorkflowRequest { Id = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type string
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteWorkflowRequest](src/AmazonHealthomics/Requests/Workflow/DeleteWorkflowRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonHealthomics/Core/Exceptions/ApiException.cs)&lt;[DeleteWorkflowError](src/AmazonHealthomics/Errors/DeleteWorkflowError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;string, DeleteWorkflowError&gt;&gt; DeleteWorkflowAsResult(DeleteWorkflowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetWorkflowResponse&gt; GetWorkflow(GetWorkflowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets all information about a workflow using its ID. If a workflow is shared with you, you cannot export the workflow. For more information about your workflow status, see Verify the workflow status in the Amazon Web Services HealthOmics User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Workflow.GetWorkflow(new GetWorkflowRequest { Id = "some example string" });
    // TODO: Handle 'response' of type GetWorkflowResponse
}
catch (ApiException<GetWorkflowError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Workflow.GetWorkflowAsResult(new GetWorkflowRequest { Id = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetWorkflowResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetWorkflowRequest](src/AmazonHealthomics/Requests/Workflow/GetWorkflowRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetWorkflowResponse](src/AmazonHealthomics/Models/GetWorkflowResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonHealthomics/Core/Exceptions/ApiException.cs)&lt;[GetWorkflowError](src/AmazonHealthomics/Errors/GetWorkflowError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetWorkflowResponse, GetWorkflowError&gt;&gt; GetWorkflowAsResult(GetWorkflowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListWorkflowsResponse&gt; ListWorkflows(ListWorkflowsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a list of existing workflows. You can filter for specific workflows by their name and type. Using the type parameter, specify PRIVATE to retrieve a list of private workflows or specify READY2RUN for a list of all Ready2Run workflows. If you do not specify the type of workflow, this operation returns a list of existing workflows.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Workflow.ListWorkflows(new ListWorkflowsRequest());
    // TODO: Handle 'response' of type ListWorkflowsResponse
}
catch (ApiException<ListWorkflowsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Workflow.ListWorkflowsAsResult(new ListWorkflowsRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListWorkflowsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListWorkflowsRequest](src/AmazonHealthomics/Requests/Workflow/ListWorkflowsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListWorkflowsResponse](src/AmazonHealthomics/Models/ListWorkflowsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonHealthomics/Core/Exceptions/ApiException.cs)&lt;[ListWorkflowsError](src/AmazonHealthomics/Errors/ListWorkflowsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListWorkflowsResponse, ListWorkflowsError&gt;&gt; ListWorkflowsAsResult(ListWorkflowsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; UpdateWorkflow(UpdateWorkflowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates information about a workflow. You can update the following workflow information: Name Description Default storage type Default storage capacity (with workflow ID) This operation returns a response with no body if the operation is successful. You can check the workflow updates by calling the GetWorkflow API operation. For more information, see Update a private workflow in the Amazon Web Services HealthOmics User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Workflow.UpdateWorkflow(new UpdateWorkflowRequest { Id = "some example string" });
    // TODO: Handle 'response' of type string
}
catch (ApiException<UpdateWorkflowError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Workflow.UpdateWorkflowAsResult(new UpdateWorkflowRequest { Id = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type string
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateWorkflowRequest](src/AmazonHealthomics/Requests/Workflow/UpdateWorkflowRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonHealthomics/Core/Exceptions/ApiException.cs)&lt;[UpdateWorkflowError](src/AmazonHealthomics/Errors/UpdateWorkflowError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;string, UpdateWorkflowError&gt;&gt; UpdateWorkflowAsResult(UpdateWorkflowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

