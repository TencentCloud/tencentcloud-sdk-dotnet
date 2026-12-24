/*
 * Copyright (c) 2018 Tencent. All Rights Reserved.
 *
 * Licensed under the Apache License, Version 2.0 (the "License");
 * you may not use this file except in compliance with the License.
 * You may obtain a copy of the License at
 *
 *     http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing,
 * software distributed under the License is distributed on an
 * "AS IS" BASIS, WITHOUT WARRANTIES OR CONDITIONS OF ANY
 * KIND, either express or implied.  See the License for the
 * specific language governing permissions and limitations
 * under the License.
 */

namespace TencentCloud.Tcb.V20180608
{

   using System.Threading.Tasks;
   using TencentCloud.Tcb.V20180608.Models;

   public class TcbClient : TencentCloud.Common.AbstractClient{

       private const string endpoint = "tcb.tencentcloudapi.com";
       private const string version = "2018-06-08";
       private const string sdkVersion = "SDK_NET_3.0.1558";

        /// <summary>
        /// Client constructor.
        /// </summary>
        /// <param name="credential">Credentials.</param>
        /// <param name="region">Region name, such as "ap-guangzhou".</param>
        public TcbClient(TencentCloud.Common.Credential credential, string region)
            : this(credential, region, new TencentCloud.Common.Profile.ClientProfile { Language = TencentCloud.Common.Profile.Language.ZH_CN })
        {

        }

        /// <summary>
        /// Client Constructor.
        /// </summary>
        /// <param name="credential">Credentials.</param>
        /// <param name="region">Region name, such as "ap-guangzhou".</param>
        /// <param name="profile">Client profiles.</param>
        public TcbClient(TencentCloud.Common.Credential credential, string region, TencentCloud.Common.Profile.ClientProfile profile)
            : base(endpoint, version, credential, region, profile)
        {
            SdkVersion = sdkVersion;
        }

        /// <summary>
        /// 添加身份认证源。在指定云开发环境下创建一个新的身份认证源，支持 OAuth 2.0、OIDC、SAML 2.0 等标准协议，以及自定义登录和邮箱登录等多种认证方式。
        /// 创建时需指定身份源协议类型（ProviderType）并配置对应的协议连接参数（Config）。若身份源 ID 已存在将返回错误。
        /// 限制：一个环境最大可允许加入20个认证源。
        /// </summary>
        /// <param name="req"><see cref="AddProviderRequest"/></param>
        /// <returns><see cref="AddProviderResponse"/></returns>
        public Task<AddProviderResponse> AddProvider(AddProviderRequest req)
        {
            return InternalRequestAsync<AddProviderResponse>(req, "AddProvider");
        }

        /// <summary>
        /// 添加身份认证源。在指定云开发环境下创建一个新的身份认证源，支持 OAuth 2.0、OIDC、SAML 2.0 等标准协议，以及自定义登录和邮箱登录等多种认证方式。
        /// 创建时需指定身份源协议类型（ProviderType）并配置对应的协议连接参数（Config）。若身份源 ID 已存在将返回错误。
        /// 限制：一个环境最大可允许加入20个认证源。
        /// </summary>
        /// <param name="req"><see cref="AddProviderRequest"/></param>
        /// <returns><see cref="AddProviderResponse"/></returns>
        public AddProviderResponse AddProviderSync(AddProviderRequest req)
        {
            return InternalRequestAsync<AddProviderResponse>(req, "AddProvider")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 从环境池里立即取出1个环境
        /// </summary>
        /// <param name="req"><see cref="AllocateEnvRequest"/></param>
        /// <returns><see cref="AllocateEnvResponse"/></returns>
        public Task<AllocateEnvResponse> AllocateEnv(AllocateEnvRequest req)
        {
            return InternalRequestAsync<AllocateEnvResponse>(req, "AllocateEnv");
        }

        /// <summary>
        /// 从环境池里立即取出1个环境
        /// </summary>
        /// <param name="req"><see cref="AllocateEnvRequest"/></param>
        /// <returns><see cref="AllocateEnvResponse"/></returns>
        public AllocateEnvResponse AllocateEnvSync(AllocateEnvRequest req)
        {
            return InternalRequestAsync<AllocateEnvResponse>(req, "AllocateEnv")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 白名单接口，申请Tcb角色临时凭证
        /// </summary>
        /// <param name="req"><see cref="AssumeRoleForAllocatedEnvRequest"/></param>
        /// <returns><see cref="AssumeRoleForAllocatedEnvResponse"/></returns>
        public Task<AssumeRoleForAllocatedEnvResponse> AssumeRoleForAllocatedEnv(AssumeRoleForAllocatedEnvRequest req)
        {
            return InternalRequestAsync<AssumeRoleForAllocatedEnvResponse>(req, "AssumeRoleForAllocatedEnv");
        }

        /// <summary>
        /// 白名单接口，申请Tcb角色临时凭证
        /// </summary>
        /// <param name="req"><see cref="AssumeRoleForAllocatedEnvRequest"/></param>
        /// <returns><see cref="AssumeRoleForAllocatedEnvResponse"/></returns>
        public AssumeRoleForAllocatedEnvResponse AssumeRoleForAllocatedEnvSync(AssumeRoleForAllocatedEnvRequest req)
        {
            return InternalRequestAsync<AssumeRoleForAllocatedEnvResponse>(req, "AssumeRoleForAllocatedEnv")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 绑定自定义CLS日志主题
        /// 
        /// **绑定自定义 CLS 日志主题需调用腾讯云 CLS「[DescribeTopics](https://cloud.tencent.com/document/api/614/56454)」接口，按传入的 `Region` 拉取用户日志主题列表，仅筛选 `AssumerName` 为空的自有主题，并将其 `LogsetId`、`TopicId` 分别回填为绑定参数 `ClsLogsetId`、`ClsTopicId`（地域取请求参数 `Region` 作为 `ClsRegion`）。**
        /// </summary>
        /// <param name="req"><see cref="BindClsRequest"/></param>
        /// <returns><see cref="BindClsResponse"/></returns>
        public Task<BindClsResponse> BindCls(BindClsRequest req)
        {
            return InternalRequestAsync<BindClsResponse>(req, "BindCls");
        }

        /// <summary>
        /// 绑定自定义CLS日志主题
        /// 
        /// **绑定自定义 CLS 日志主题需调用腾讯云 CLS「[DescribeTopics](https://cloud.tencent.com/document/api/614/56454)」接口，按传入的 `Region` 拉取用户日志主题列表，仅筛选 `AssumerName` 为空的自有主题，并将其 `LogsetId`、`TopicId` 分别回填为绑定参数 `ClsLogsetId`、`ClsTopicId`（地域取请求参数 `Region` 作为 `ClsRegion`）。**
        /// </summary>
        /// <param name="req"><see cref="BindClsRequest"/></param>
        /// <returns><see cref="BindClsResponse"/></returns>
        public BindClsResponse BindClsSync(BindClsRequest req)
        {
            return InternalRequestAsync<BindClsResponse>(req, "BindCls")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 为云存储绑定外部云存储源。
        /// 将一个用户自有的 COS桶 作为外部存储源绑定到指定云开发环境的云存储。绑定后，该环境的云存储文件操作将指向此桶，通过 BasePath 路径前缀实现与其他环境的数据隔离。
        /// 每个环境仅允许绑定 1 个外部云存储源。
        /// </summary>
        /// <param name="req"><see cref="BindStorageSourceRequest"/></param>
        /// <returns><see cref="BindStorageSourceResponse"/></returns>
        public Task<BindStorageSourceResponse> BindStorageSource(BindStorageSourceRequest req)
        {
            return InternalRequestAsync<BindStorageSourceResponse>(req, "BindStorageSource");
        }

        /// <summary>
        /// 为云存储绑定外部云存储源。
        /// 将一个用户自有的 COS桶 作为外部存储源绑定到指定云开发环境的云存储。绑定后，该环境的云存储文件操作将指向此桶，通过 BasePath 路径前缀实现与其他环境的数据隔离。
        /// 每个环境仅允许绑定 1 个外部云存储源。
        /// </summary>
        /// <param name="req"><see cref="BindStorageSourceRequest"/></param>
        /// <returns><see cref="BindStorageSourceResponse"/></returns>
        public BindStorageSourceResponse BindStorageSourceSync(BindStorageSourceRequest req)
        {
            return InternalRequestAsync<BindStorageSourceResponse>(req, "BindStorageSource")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 检查是否开通Tcb服务
        /// </summary>
        /// <param name="req"><see cref="CheckTcbServiceRequest"/></param>
        /// <returns><see cref="CheckTcbServiceResponse"/></returns>
        public Task<CheckTcbServiceResponse> CheckTcbService(CheckTcbServiceRequest req)
        {
            return InternalRequestAsync<CheckTcbServiceResponse>(req, "CheckTcbService");
        }

        /// <summary>
        /// 检查是否开通Tcb服务
        /// </summary>
        /// <param name="req"><see cref="CheckTcbServiceRequest"/></param>
        /// <returns><see cref="CheckTcbServiceResponse"/></returns>
        public CheckTcbServiceResponse CheckTcbServiceSync(CheckTcbServiceRequest req)
        {
            return InternalRequestAsync<CheckTcbServiceResponse>(req, "CheckTcbService")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建 AI 模型配置分组。云开发标准版及以上套餐才可使用
        /// 
        /// 支持自定义类型（custom）：用户自行提供模型服务地址（baseUrl）和访问密钥，分组名可自由命名，适用于接入第三方或自建模型服务。
        /// 
        /// 注意：内置类型（builtin）分组由云开发平台统一创建和管理，不支持通过此接口创建。如需修改内置分组的模型列表或启用状态，请使用 [UpdateAIModel](https://cloud.tencent.com/document/product/876/131316) 接口。
        /// 
        /// 创建成功后，可通过 [DescribeAIModels](https://cloud.tencent.com/document/product/876/131318) 接口查询分组信息，并在云开发 AI+ 功能中使用所配置的模型。
        /// </summary>
        /// <param name="req"><see cref="CreateAIModelRequest"/></param>
        /// <returns><see cref="CreateAIModelResponse"/></returns>
        public Task<CreateAIModelResponse> CreateAIModel(CreateAIModelRequest req)
        {
            return InternalRequestAsync<CreateAIModelResponse>(req, "CreateAIModel");
        }

        /// <summary>
        /// 创建 AI 模型配置分组。云开发标准版及以上套餐才可使用
        /// 
        /// 支持自定义类型（custom）：用户自行提供模型服务地址（baseUrl）和访问密钥，分组名可自由命名，适用于接入第三方或自建模型服务。
        /// 
        /// 注意：内置类型（builtin）分组由云开发平台统一创建和管理，不支持通过此接口创建。如需修改内置分组的模型列表或启用状态，请使用 [UpdateAIModel](https://cloud.tencent.com/document/product/876/131316) 接口。
        /// 
        /// 创建成功后，可通过 [DescribeAIModels](https://cloud.tencent.com/document/product/876/131318) 接口查询分组信息，并在云开发 AI+ 功能中使用所配置的模型。
        /// </summary>
        /// <param name="req"><see cref="CreateAIModelRequest"/></param>
        /// <returns><see cref="CreateAIModelResponse"/></returns>
        public CreateAIModelResponse CreateAIModelSync(CreateAIModelRequest req)
        {
            return InternalRequestAsync<CreateAIModelResponse>(req, "CreateAIModel")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建云开发平台的API Key。在指定云开发环境下创建一个 API Key 访问凭证。支持两种类型：api_key（服务端管理员访问凭证，以管理员身份签发，可设置有效期，不设置有效期则永不过期，单个环境最多创建 5 个）和 publish_key（前端匿名访问凭证，固定有效期，每个环境仅保留一个）。创建成功后将返回 API Key 明文 Token，该值仅在创建时返回一次，请妥善保存。需要管理员权限。
        /// 权限范围与注意事项：
        ///  - api_key 是以"管理员身份"签发的访问凭证，持有该 Token 即拥有腾讯云云开发数据流（含数据库、云函数、云存储、托管等）资源的完整访问与操作权限。该凭证不区分子资源粒度，一旦泄露等同于环境管理员权限被泄露，请按"高敏感凭证"管理： 仅用于服务端调用、严禁下发到前端/客户端、严禁写入代码仓库或日志、定期轮换并回收闲置凭证。
        ///  - 在为子账号 / 协作者 / RAM 子用户授权该接口权限时，须先评估该子账号是否有资格获得该环境的管理员级数据流权限，能创建 api_key ≈ 能拥有环境管理员权限。
        /// </summary>
        /// <param name="req"><see cref="CreateApiKeyRequest"/></param>
        /// <returns><see cref="CreateApiKeyResponse"/></returns>
        public Task<CreateApiKeyResponse> CreateApiKey(CreateApiKeyRequest req)
        {
            return InternalRequestAsync<CreateApiKeyResponse>(req, "CreateApiKey");
        }

        /// <summary>
        /// 创建云开发平台的API Key。在指定云开发环境下创建一个 API Key 访问凭证。支持两种类型：api_key（服务端管理员访问凭证，以管理员身份签发，可设置有效期，不设置有效期则永不过期，单个环境最多创建 5 个）和 publish_key（前端匿名访问凭证，固定有效期，每个环境仅保留一个）。创建成功后将返回 API Key 明文 Token，该值仅在创建时返回一次，请妥善保存。需要管理员权限。
        /// 权限范围与注意事项：
        ///  - api_key 是以"管理员身份"签发的访问凭证，持有该 Token 即拥有腾讯云云开发数据流（含数据库、云函数、云存储、托管等）资源的完整访问与操作权限。该凭证不区分子资源粒度，一旦泄露等同于环境管理员权限被泄露，请按"高敏感凭证"管理： 仅用于服务端调用、严禁下发到前端/客户端、严禁写入代码仓库或日志、定期轮换并回收闲置凭证。
        ///  - 在为子账号 / 协作者 / RAM 子用户授权该接口权限时，须先评估该子账号是否有资格获得该环境的管理员级数据流权限，能创建 api_key ≈ 能拥有环境管理员权限。
        /// </summary>
        /// <param name="req"><see cref="CreateApiKeyRequest"/></param>
        /// <returns><see cref="CreateApiKeyResponse"/></returns>
        public CreateApiKeyResponse CreateApiKeySync(CreateApiKeyRequest req)
        {
            return InternalRequestAsync<CreateApiKeyResponse>(req, "CreateApiKey")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 增加安全域名。
        /// 云开发会校验网页应用请求的来源域名，您需要将来源域名加入到WEB安全域名列表中。
        /// 可以通过接口 [DescribeAuthDomains](https://cloud.tencent.com/document/product/876/42151) 获取当前已绑定生效的安全域名。
        /// 
        /// 注意⚠️
        ///   安全域名绑定成功之后，需要几分钟时间逐步生效。
        /// </summary>
        /// <param name="req"><see cref="CreateAuthDomainRequest"/></param>
        /// <returns><see cref="CreateAuthDomainResponse"/></returns>
        public Task<CreateAuthDomainResponse> CreateAuthDomain(CreateAuthDomainRequest req)
        {
            return InternalRequestAsync<CreateAuthDomainResponse>(req, "CreateAuthDomain");
        }

        /// <summary>
        /// 增加安全域名。
        /// 云开发会校验网页应用请求的来源域名，您需要将来源域名加入到WEB安全域名列表中。
        /// 可以通过接口 [DescribeAuthDomains](https://cloud.tencent.com/document/product/876/42151) 获取当前已绑定生效的安全域名。
        /// 
        /// 注意⚠️
        ///   安全域名绑定成功之后，需要几分钟时间逐步生效。
        /// </summary>
        /// <param name="req"><see cref="CreateAuthDomainRequest"/></param>
        /// <returns><see cref="CreateAuthDomainResponse"/></returns>
        public CreateAuthDomainResponse CreateAuthDomainSync(CreateAuthDomainRequest req)
        {
            return InternalRequestAsync<CreateAuthDomainResponse>(req, "CreateAuthDomain")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// [身份认证v4](https://docs.cloudbase.net/authentication-v4/introduce)-创建认证用户
        /// </summary>
        /// <param name="req"><see cref="CreateAuthUserRequest"/></param>
        /// <returns><see cref="CreateAuthUserResponse"/></returns>
        public Task<CreateAuthUserResponse> CreateAuthUser(CreateAuthUserRequest req)
        {
            return InternalRequestAsync<CreateAuthUserResponse>(req, "CreateAuthUser");
        }

        /// <summary>
        /// [身份认证v4](https://docs.cloudbase.net/authentication-v4/introduce)-创建认证用户
        /// </summary>
        /// <param name="req"><see cref="CreateAuthUserRequest"/></param>
        /// <returns><see cref="CreateAuthUserResponse"/></returns>
        public CreateAuthUserResponse CreateAuthUserSync(CreateAuthUserRequest req)
        {
            return InternalRequestAsync<CreateAuthUserResponse>(req, "CreateAuthUser")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建云开发产品计费订单，用于以下几种场景：
        /// 1. 购买云开发环境
        /// 2. 续费云开发环境
        /// 3. 变更云开发环境套餐
        /// 4. 购买云开发资源包
        /// 5. 购买云开发大促包
        /// 
        /// 该接口支持下单并支付(CreateAndPay=true时)，此时会自动在腾讯云账户中扣除余额（余额不足会下单失败）。
        /// 该接口支持自动扣除代金券（AutoVoucher=true时），符合条件的代金券会被自动扣除。
        /// </summary>
        /// <param name="req"><see cref="CreateBillDealRequest"/></param>
        /// <returns><see cref="CreateBillDealResponse"/></returns>
        public Task<CreateBillDealResponse> CreateBillDeal(CreateBillDealRequest req)
        {
            return InternalRequestAsync<CreateBillDealResponse>(req, "CreateBillDeal");
        }

        /// <summary>
        /// 创建云开发产品计费订单，用于以下几种场景：
        /// 1. 购买云开发环境
        /// 2. 续费云开发环境
        /// 3. 变更云开发环境套餐
        /// 4. 购买云开发资源包
        /// 5. 购买云开发大促包
        /// 
        /// 该接口支持下单并支付(CreateAndPay=true时)，此时会自动在腾讯云账户中扣除余额（余额不足会下单失败）。
        /// 该接口支持自动扣除代金券（AutoVoucher=true时），符合条件的代金券会被自动扣除。
        /// </summary>
        /// <param name="req"><see cref="CreateBillDealRequest"/></param>
        /// <returns><see cref="CreateBillDealResponse"/></returns>
        public CreateBillDealResponse CreateBillDealSync(CreateBillDealRequest req)
        {
            return InternalRequestAsync<CreateBillDealResponse>(req, "CreateBillDeal")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建云应用
        /// </summary>
        /// <param name="req"><see cref="CreateCloudAppRequest"/></param>
        /// <returns><see cref="CreateCloudAppResponse"/></returns>
        public Task<CreateCloudAppResponse> CreateCloudApp(CreateCloudAppRequest req)
        {
            return InternalRequestAsync<CreateCloudAppResponse>(req, "CreateCloudApp");
        }

        /// <summary>
        /// 创建云应用
        /// </summary>
        /// <param name="req"><see cref="CreateCloudAppRequest"/></param>
        /// <returns><see cref="CreateCloudAppResponse"/></returns>
        public CreateCloudAppResponse CreateCloudAppSync(CreateCloudAppRequest req)
        {
            return InternalRequestAsync<CreateCloudAppResponse>(req, "CreateCloudApp")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// [身份认证v4](https://docs.cloudbase.net/authentication-v4/introduce)-创建自定义OAuth2/OIDC Provider(需先打开CustomOauthEnabled)。
        /// 注：微信小程序、微信公众号、微信开放平台、钉钉和飞书的身份源使用AuthV3版本的[添加第三方身份源](https://cloud.tencent.com/document/api/876/129357)接口来创建。
        /// </summary>
        /// <param name="req"><see cref="CreateCustomAuthProviderRequest"/></param>
        /// <returns><see cref="CreateCustomAuthProviderResponse"/></returns>
        public Task<CreateCustomAuthProviderResponse> CreateCustomAuthProvider(CreateCustomAuthProviderRequest req)
        {
            return InternalRequestAsync<CreateCustomAuthProviderResponse>(req, "CreateCustomAuthProvider");
        }

        /// <summary>
        /// [身份认证v4](https://docs.cloudbase.net/authentication-v4/introduce)-创建自定义OAuth2/OIDC Provider(需先打开CustomOauthEnabled)。
        /// 注：微信小程序、微信公众号、微信开放平台、钉钉和飞书的身份源使用AuthV3版本的[添加第三方身份源](https://cloud.tencent.com/document/api/876/129357)接口来创建。
        /// </summary>
        /// <param name="req"><see cref="CreateCustomAuthProviderRequest"/></param>
        /// <returns><see cref="CreateCustomAuthProviderResponse"/></returns>
        public CreateCustomAuthProviderResponse CreateCustomAuthProviderSync(CreateCustomAuthProviderRequest req)
        {
            return InternalRequestAsync<CreateCustomAuthProviderResponse>(req, "CreateCustomAuthProvider")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建自定义登录密钥。在指定云开发环境下生成一对 RSA 1024 位非对称密钥对，系统仅存储公钥，私钥仅在创建时返回一次且不可恢复，请妥善保存。创建新密钥后，该环境下原有未设置过期时间的旧密钥将被自动标记为 2 小时后过期，请确保客户端及时更新密钥配置。
        /// 返回的 KeyID 和 PrivateKey 需与环境 ID 一起组装为 JSON 配置文件，供客户端 Admin SDK 初始化时使用，文件格式如下：
        /// {
        ///   "private_key_id": "<返回的 KeyID>",
        ///   "private_key": "<返回的 PrivateKey>",
        ///   "env_id": "<请求时传入的 EnvId>"
        /// }
        /// </summary>
        /// <param name="req"><see cref="CreateCustomLoginKeyRequest"/></param>
        /// <returns><see cref="CreateCustomLoginKeyResponse"/></returns>
        public Task<CreateCustomLoginKeyResponse> CreateCustomLoginKey(CreateCustomLoginKeyRequest req)
        {
            return InternalRequestAsync<CreateCustomLoginKeyResponse>(req, "CreateCustomLoginKey");
        }

        /// <summary>
        /// 创建自定义登录密钥。在指定云开发环境下生成一对 RSA 1024 位非对称密钥对，系统仅存储公钥，私钥仅在创建时返回一次且不可恢复，请妥善保存。创建新密钥后，该环境下原有未设置过期时间的旧密钥将被自动标记为 2 小时后过期，请确保客户端及时更新密钥配置。
        /// 返回的 KeyID 和 PrivateKey 需与环境 ID 一起组装为 JSON 配置文件，供客户端 Admin SDK 初始化时使用，文件格式如下：
        /// {
        ///   "private_key_id": "<返回的 KeyID>",
        ///   "private_key": "<返回的 PrivateKey>",
        ///   "env_id": "<请求时传入的 EnvId>"
        /// }
        /// </summary>
        /// <param name="req"><see cref="CreateCustomLoginKeyRequest"/></param>
        /// <returns><see cref="CreateCustomLoginKeyResponse"/></returns>
        public CreateCustomLoginKeyResponse CreateCustomLoginKeySync(CreateCustomLoginKeyRequest req)
        {
            return InternalRequestAsync<CreateCustomLoginKeyResponse>(req, "CreateCustomLoginKey")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口用于购买云开发环境。
        /// 该接口会自动下单并支付，会在腾讯云账户中扣除余额（余额不足会下单失败）。
        /// 该接口支持自动扣除代金券（AutoVoucher=true时），符合条件的代金券会被自动扣除。
        /// 环境下单成功之后会返回EnvId。EnvId是全局唯一表示。
        /// 环境发货是异步行为，后续可以通过接口 [DescribeEnvs ](https://cloud.tencent.com/document/product/876/34820) 查询环境状态和各项资源信息；通过 [DescribeBillingInfo](https://cloud.tencent.com/document/product/876/94390) 查询环境套餐信息，包括 到期时间、当前套餐等。
        /// </summary>
        /// <param name="req"><see cref="CreateEnvRequest"/></param>
        /// <returns><see cref="CreateEnvResponse"/></returns>
        public Task<CreateEnvResponse> CreateEnv(CreateEnvRequest req)
        {
            return InternalRequestAsync<CreateEnvResponse>(req, "CreateEnv");
        }

        /// <summary>
        /// 本接口用于购买云开发环境。
        /// 该接口会自动下单并支付，会在腾讯云账户中扣除余额（余额不足会下单失败）。
        /// 该接口支持自动扣除代金券（AutoVoucher=true时），符合条件的代金券会被自动扣除。
        /// 环境下单成功之后会返回EnvId。EnvId是全局唯一表示。
        /// 环境发货是异步行为，后续可以通过接口 [DescribeEnvs ](https://cloud.tencent.com/document/product/876/34820) 查询环境状态和各项资源信息；通过 [DescribeBillingInfo](https://cloud.tencent.com/document/product/876/94390) 查询环境套餐信息，包括 到期时间、当前套餐等。
        /// </summary>
        /// <param name="req"><see cref="CreateEnvRequest"/></param>
        /// <returns><see cref="CreateEnvResponse"/></returns>
        public CreateEnvResponse CreateEnvSync(CreateEnvRequest req)
        {
            return InternalRequestAsync<CreateEnvResponse>(req, "CreateEnv")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// **创建环境日志资源**
        /// 
        /// 环境开通后，若用户需要开启检索日志功能，需调用此接口进行日志资源的开通。
        /// 
        /// > **注意**：日志资源的开通为**异步操作**，接口调用成功后并不代表日志资源已立即可用。
        /// 
        /// **如何确认日志开通状态：**
        /// 
        /// 可通过 [DescribeEnvs](https://cloud.tencent.com/document/product/876/34820) 接口轮询查询日志开通结果，建议每 5 秒轮询一次，最长等待 5 分钟。在返回的数据结构 [EnvInfo](https://cloud.tencent.com/document/api/876/34822#EnvInfo) 中，检查 `LogServices` 字段下 `LogServiceInfo` 是否包含有效的日志主题（Topic）等相关信息，以此判断日志资源是否已成功开通：
        /// 
        /// - **已开通**：`LogServiceInfo` 中存在日志主题 ID 等有效信息
        /// - **未开通 / 开通中**：`LogServiceInfo` 为空或相关字段缺失
        /// </summary>
        /// <param name="req"><see cref="CreateEnvResourceRequest"/></param>
        /// <returns><see cref="CreateEnvResourceResponse"/></returns>
        public Task<CreateEnvResourceResponse> CreateEnvResource(CreateEnvResourceRequest req)
        {
            return InternalRequestAsync<CreateEnvResourceResponse>(req, "CreateEnvResource");
        }

        /// <summary>
        /// **创建环境日志资源**
        /// 
        /// 环境开通后，若用户需要开启检索日志功能，需调用此接口进行日志资源的开通。
        /// 
        /// > **注意**：日志资源的开通为**异步操作**，接口调用成功后并不代表日志资源已立即可用。
        /// 
        /// **如何确认日志开通状态：**
        /// 
        /// 可通过 [DescribeEnvs](https://cloud.tencent.com/document/product/876/34820) 接口轮询查询日志开通结果，建议每 5 秒轮询一次，最长等待 5 分钟。在返回的数据结构 [EnvInfo](https://cloud.tencent.com/document/api/876/34822#EnvInfo) 中，检查 `LogServices` 字段下 `LogServiceInfo` 是否包含有效的日志主题（Topic）等相关信息，以此判断日志资源是否已成功开通：
        /// 
        /// - **已开通**：`LogServiceInfo` 中存在日志主题 ID 等有效信息
        /// - **未开通 / 开通中**：`LogServiceInfo` 为空或相关字段缺失
        /// </summary>
        /// <param name="req"><see cref="CreateEnvResourceRequest"/></param>
        /// <returns><see cref="CreateEnvResourceResponse"/></returns>
        public CreateEnvResourceResponse CreateEnvResourceSync(CreateEnvResourceRequest req)
        {
            return InternalRequestAsync<CreateEnvResourceResponse>(req, "CreateEnvResource")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建云函数
        /// </summary>
        /// <param name="req"><see cref="CreateFunctionRequest"/></param>
        /// <returns><see cref="CreateFunctionResponse"/></returns>
        public Task<CreateFunctionResponse> CreateFunction(CreateFunctionRequest req)
        {
            return InternalRequestAsync<CreateFunctionResponse>(req, "CreateFunction");
        }

        /// <summary>
        /// 创建云函数
        /// </summary>
        /// <param name="req"><see cref="CreateFunctionRequest"/></param>
        /// <returns><see cref="CreateFunctionResponse"/></returns>
        public CreateFunctionResponse CreateFunctionSync(CreateFunctionRequest req)
        {
            return InternalRequestAsync<CreateFunctionResponse>(req, "CreateFunction")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口CreateHTTPServiceRoute用于创建HTTP访问服务路由。如果不传Domain.Routes，仅创建域名信息。首次创建域名后需要调用DescribeHTTPServiceRoute查询域名状态，如果状态是PROCESSING，需要轮询查询域名状态直到SUCCESS或者FAIL。如果状态是FAIL，可以删除后重新创建。创建成功后域名可能无法访问，原因是异步下发的路由，可通过http或者https探测路由是否下发，如果http访问返回404或者https访问握手失败，可等待一会再试，直到访问正常。此外HTTP访问服务提供了默认域名，通过DescribeHTTPServiceRoute接口可直接获取默认域名。
        /// </summary>
        /// <param name="req"><see cref="CreateHTTPServiceRouteRequest"/></param>
        /// <returns><see cref="CreateHTTPServiceRouteResponse"/></returns>
        public Task<CreateHTTPServiceRouteResponse> CreateHTTPServiceRoute(CreateHTTPServiceRouteRequest req)
        {
            return InternalRequestAsync<CreateHTTPServiceRouteResponse>(req, "CreateHTTPServiceRoute");
        }

        /// <summary>
        /// 本接口CreateHTTPServiceRoute用于创建HTTP访问服务路由。如果不传Domain.Routes，仅创建域名信息。首次创建域名后需要调用DescribeHTTPServiceRoute查询域名状态，如果状态是PROCESSING，需要轮询查询域名状态直到SUCCESS或者FAIL。如果状态是FAIL，可以删除后重新创建。创建成功后域名可能无法访问，原因是异步下发的路由，可通过http或者https探测路由是否下发，如果http访问返回404或者https访问握手失败，可等待一会再试，直到访问正常。此外HTTP访问服务提供了默认域名，通过DescribeHTTPServiceRoute接口可直接获取默认域名。
        /// </summary>
        /// <param name="req"><see cref="CreateHTTPServiceRouteRequest"/></param>
        /// <returns><see cref="CreateHTTPServiceRouteResponse"/></returns>
        public CreateHTTPServiceRouteResponse CreateHTTPServiceRouteSync(CreateHTTPServiceRouteRequest req)
        {
            return InternalRequestAsync<CreateHTTPServiceRouteResponse>(req, "CreateHTTPServiceRoute")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建托管域名
        /// </summary>
        /// <param name="req"><see cref="CreateHostingDomainRequest"/></param>
        /// <returns><see cref="CreateHostingDomainResponse"/></returns>
        public Task<CreateHostingDomainResponse> CreateHostingDomain(CreateHostingDomainRequest req)
        {
            return InternalRequestAsync<CreateHostingDomainResponse>(req, "CreateHostingDomain");
        }

        /// <summary>
        /// 创建托管域名
        /// </summary>
        /// <param name="req"><see cref="CreateHostingDomainRequest"/></param>
        /// <returns><see cref="CreateHostingDomainResponse"/></returns>
        public CreateHostingDomainResponse CreateHostingDomainSync(CreateHostingDomainRequest req)
        {
            return InternalRequestAsync<CreateHostingDomainResponse>(req, "CreateHostingDomain")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（CreateMySQL）用于开通Mysql型数据库。
        /// 
        /// 开通后，可通过 [DescribeCreateMySQLResult ](https://cloud.tencent.com/document/api/876/128185) 查询开通结果，Mysql开通成功后，可通过接口设置数据库账号相关功能包括但不限于【创建账号、删除账号、查询可授权权限列表、查询账号已有权限、修改主机、修改配置、修改账号库表权限】、集群操作相关【查询集群参数、修改集群参数】，连接设置相关【关闭外网、开通外网、查询集群信息】，备份回档相关【创建手动回档、删除手动回档、修改自动备份配置信息、查询备份文件列表、集群回档、查询任务列表、获取table列表、获取集群数据库列表、查询备份下载地址】，相关功能接口文档：[TDSQL-C MySQL API文档](https://cloud.tencent.com/document/product/1003/48106)，可以通过 [RunSql](https://cloud.tencent.com/document/api/876/127880) 接口来执行 sql 命令，比如创建表格、插入数据、删除表格等 sql 命令。
        /// </summary>
        /// <param name="req"><see cref="CreateMySQLRequest"/></param>
        /// <returns><see cref="CreateMySQLResponse"/></returns>
        public Task<CreateMySQLResponse> CreateMySQL(CreateMySQLRequest req)
        {
            return InternalRequestAsync<CreateMySQLResponse>(req, "CreateMySQL");
        }

        /// <summary>
        /// 本接口（CreateMySQL）用于开通Mysql型数据库。
        /// 
        /// 开通后，可通过 [DescribeCreateMySQLResult ](https://cloud.tencent.com/document/api/876/128185) 查询开通结果，Mysql开通成功后，可通过接口设置数据库账号相关功能包括但不限于【创建账号、删除账号、查询可授权权限列表、查询账号已有权限、修改主机、修改配置、修改账号库表权限】、集群操作相关【查询集群参数、修改集群参数】，连接设置相关【关闭外网、开通外网、查询集群信息】，备份回档相关【创建手动回档、删除手动回档、修改自动备份配置信息、查询备份文件列表、集群回档、查询任务列表、获取table列表、获取集群数据库列表、查询备份下载地址】，相关功能接口文档：[TDSQL-C MySQL API文档](https://cloud.tencent.com/document/product/1003/48106)，可以通过 [RunSql](https://cloud.tencent.com/document/api/876/127880) 接口来执行 sql 命令，比如创建表格、插入数据、删除表格等 sql 命令。
        /// </summary>
        /// <param name="req"><see cref="CreateMySQLRequest"/></param>
        /// <returns><see cref="CreateMySQLResponse"/></returns>
        public CreateMySQLResponse CreateMySQLSync(CreateMySQLRequest req)
        {
            return InternalRequestAsync<CreateMySQLResponse>(req, "CreateMySQL")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 用户在购买平台版套餐后，可调用此接口创建平台版套餐环境，将产生一个平台版套餐环境。
        /// </summary>
        /// <param name="req"><see cref="CreatePlatformEnvRequest"/></param>
        /// <returns><see cref="CreatePlatformEnvResponse"/></returns>
        public Task<CreatePlatformEnvResponse> CreatePlatformEnv(CreatePlatformEnvRequest req)
        {
            return InternalRequestAsync<CreatePlatformEnvResponse>(req, "CreatePlatformEnv");
        }

        /// <summary>
        /// 用户在购买平台版套餐后，可调用此接口创建平台版套餐环境，将产生一个平台版套餐环境。
        /// </summary>
        /// <param name="req"><see cref="CreatePlatformEnvRequest"/></param>
        /// <returns><see cref="CreatePlatformEnvResponse"/></returns>
        public CreatePlatformEnvResponse CreatePlatformEnvSync(CreatePlatformEnvRequest req)
        {
            return InternalRequestAsync<CreatePlatformEnvResponse>(req, "CreatePlatformEnv")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口CreateHTTPServiceRoute用于创建平台版HTTP访问服务路由。如果不传Domain.Routes，仅创建域名信息。首次创建域名后需要调用DescribeHTTPServiceRoute查询域名状态，如果状态是PROCESSING，需要轮询查询域名状态直到SUCCESS或者FAIL。如果状态是FAIL，可以删除后重新创建。创建成功后域名可能无法访问，原因是异步下发的路由，可通过http或者https探测路由是否下发，如果http访问返回404或者https访问握手失败，可等待一会再试，直到访问正常。此外HTTP访问服务提供了默认域名，通过DescribeHTTPServiceRoute接口可直接获取默认域名。
        /// </summary>
        /// <param name="req"><see cref="CreatePlatformHTTPServiceRouteRequest"/></param>
        /// <returns><see cref="CreatePlatformHTTPServiceRouteResponse"/></returns>
        public Task<CreatePlatformHTTPServiceRouteResponse> CreatePlatformHTTPServiceRoute(CreatePlatformHTTPServiceRouteRequest req)
        {
            return InternalRequestAsync<CreatePlatformHTTPServiceRouteResponse>(req, "CreatePlatformHTTPServiceRoute");
        }

        /// <summary>
        /// 本接口CreateHTTPServiceRoute用于创建平台版HTTP访问服务路由。如果不传Domain.Routes，仅创建域名信息。首次创建域名后需要调用DescribeHTTPServiceRoute查询域名状态，如果状态是PROCESSING，需要轮询查询域名状态直到SUCCESS或者FAIL。如果状态是FAIL，可以删除后重新创建。创建成功后域名可能无法访问，原因是异步下发的路由，可通过http或者https探测路由是否下发，如果http访问返回404或者https访问握手失败，可等待一会再试，直到访问正常。此外HTTP访问服务提供了默认域名，通过DescribeHTTPServiceRoute接口可直接获取默认域名。
        /// </summary>
        /// <param name="req"><see cref="CreatePlatformHTTPServiceRouteRequest"/></param>
        /// <returns><see cref="CreatePlatformHTTPServiceRouteResponse"/></returns>
        public CreatePlatformHTTPServiceRouteResponse CreatePlatformHTTPServiceRouteSync(CreatePlatformHTTPServiceRouteRequest req)
        {
            return InternalRequestAsync<CreatePlatformHTTPServiceRouteResponse>(req, "CreatePlatformHTTPServiceRoute")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建静态托管资源，包括COS和CDN，异步任务创建，查看创建结果需要根据DescribeStaticStore接口来查看
        /// </summary>
        /// <param name="req"><see cref="CreateStaticStoreRequest"/></param>
        /// <returns><see cref="CreateStaticStoreResponse"/></returns>
        public Task<CreateStaticStoreResponse> CreateStaticStore(CreateStaticStoreRequest req)
        {
            return InternalRequestAsync<CreateStaticStoreResponse>(req, "CreateStaticStore");
        }

        /// <summary>
        /// 创建静态托管资源，包括COS和CDN，异步任务创建，查看创建结果需要根据DescribeStaticStore接口来查看
        /// </summary>
        /// <param name="req"><see cref="CreateStaticStoreRequest"/></param>
        /// <returns><see cref="CreateStaticStoreResponse"/></returns>
        public CreateStaticStoreResponse CreateStaticStoreSync(CreateStaticStoreRequest req)
        {
            return InternalRequestAsync<CreateStaticStoreResponse>(req, "CreateStaticStore")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口(CreateTable)用于创建文档型数据库表，支持创建capped类型集合，暂时不支持分片表。
        /// </summary>
        /// <param name="req"><see cref="CreateTableRequest"/></param>
        /// <returns><see cref="CreateTableResponse"/></returns>
        public Task<CreateTableResponse> CreateTable(CreateTableRequest req)
        {
            return InternalRequestAsync<CreateTableResponse>(req, "CreateTable");
        }

        /// <summary>
        /// 本接口(CreateTable)用于创建文档型数据库表，支持创建capped类型集合，暂时不支持分片表。
        /// </summary>
        /// <param name="req"><see cref="CreateTableRequest"/></param>
        /// <returns><see cref="CreateTableResponse"/></returns>
        public CreateTableResponse CreateTableSync(CreateTableRequest req)
        {
            return InternalRequestAsync<CreateTableResponse>(req, "CreateTable")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建tcb用户
        /// </summary>
        /// <param name="req"><see cref="CreateUserRequest"/></param>
        /// <returns><see cref="CreateUserResponse"/></returns>
        public Task<CreateUserResponse> CreateUser(CreateUserRequest req)
        {
            return InternalRequestAsync<CreateUserResponse>(req, "CreateUser");
        }

        /// <summary>
        /// 创建tcb用户
        /// </summary>
        /// <param name="req"><see cref="CreateUserRequest"/></param>
        /// <returns><see cref="CreateUserResponse"/></returns>
        public CreateUserResponse CreateUserSync(CreateUserRequest req)
        {
            return InternalRequestAsync<CreateUserResponse>(req, "CreateUser")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除 AI 模型配置分组，支持批量删除。内置分组无法删除。分组删除后，该分组下的所有模型配置将同步移除，针对该分组模型的请求将会失败，请在删除前确认业务侧已停止对该分组的调用。
        /// 
        /// 注意：
        /// 此操作不可逆，删除后数据无法恢复，请谨慎操作。
        /// 
        /// 删除前建议通过 [DescribeAIModelList]() 接口确认分组当前状态。
        /// </summary>
        /// <param name="req"><see cref="DeleteAIModelRequest"/></param>
        /// <returns><see cref="DeleteAIModelResponse"/></returns>
        public Task<DeleteAIModelResponse> DeleteAIModel(DeleteAIModelRequest req)
        {
            return InternalRequestAsync<DeleteAIModelResponse>(req, "DeleteAIModel");
        }

        /// <summary>
        /// 删除 AI 模型配置分组，支持批量删除。内置分组无法删除。分组删除后，该分组下的所有模型配置将同步移除，针对该分组模型的请求将会失败，请在删除前确认业务侧已停止对该分组的调用。
        /// 
        /// 注意：
        /// 此操作不可逆，删除后数据无法恢复，请谨慎操作。
        /// 
        /// 删除前建议通过 [DescribeAIModelList]() 接口确认分组当前状态。
        /// </summary>
        /// <param name="req"><see cref="DeleteAIModelRequest"/></param>
        /// <returns><see cref="DeleteAIModelResponse"/></returns>
        public DeleteAIModelResponse DeleteAIModelSync(DeleteAIModelRequest req)
        {
            return InternalRequestAsync<DeleteAIModelResponse>(req, "DeleteAIModel")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除指定云开发环境下的某个 API Key 服务端访问凭证。删除后，该 API Key 对应的 Token 将被吊销，已使用该 Key 发起的请求将失败。该操作具有幂等性，若指定的 API Key 不存在则直接返回成功。需要管理员权限。
        /// </summary>
        /// <param name="req"><see cref="DeleteApiKeyRequest"/></param>
        /// <returns><see cref="DeleteApiKeyResponse"/></returns>
        public Task<DeleteApiKeyResponse> DeleteApiKey(DeleteApiKeyRequest req)
        {
            return InternalRequestAsync<DeleteApiKeyResponse>(req, "DeleteApiKey");
        }

        /// <summary>
        /// 删除指定云开发环境下的某个 API Key 服务端访问凭证。删除后，该 API Key 对应的 Token 将被吊销，已使用该 Key 发起的请求将失败。该操作具有幂等性，若指定的 API Key 不存在则直接返回成功。需要管理员权限。
        /// </summary>
        /// <param name="req"><see cref="DeleteApiKeyRequest"/></param>
        /// <returns><see cref="DeleteApiKeyResponse"/></returns>
        public DeleteApiKeyResponse DeleteApiKeySync(DeleteApiKeyRequest req)
        {
            return InternalRequestAsync<DeleteApiKeyResponse>(req, "DeleteApiKey")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除合法域名。
        /// 云开发会校验网页应用请求的来源域名，您需要将来源域名加入到WEB安全域名列表中。
        /// 可以通过接口 [DescribeAuthDomains](https://cloud.tencent.com/document/product/876/42151) 获取当前已绑定生效的安全域名，将对应安全域名的id填入Domainlds中
        /// 
        /// 注意⚠️
        /// 安全域名被删除之后，可能会引起跨域问题，请谨慎操作。
        /// </summary>
        /// <param name="req"><see cref="DeleteAuthDomainRequest"/></param>
        /// <returns><see cref="DeleteAuthDomainResponse"/></returns>
        public Task<DeleteAuthDomainResponse> DeleteAuthDomain(DeleteAuthDomainRequest req)
        {
            return InternalRequestAsync<DeleteAuthDomainResponse>(req, "DeleteAuthDomain");
        }

        /// <summary>
        /// 删除合法域名。
        /// 云开发会校验网页应用请求的来源域名，您需要将来源域名加入到WEB安全域名列表中。
        /// 可以通过接口 [DescribeAuthDomains](https://cloud.tencent.com/document/product/876/42151) 获取当前已绑定生效的安全域名，将对应安全域名的id填入Domainlds中
        /// 
        /// 注意⚠️
        /// 安全域名被删除之后，可能会引起跨域问题，请谨慎操作。
        /// </summary>
        /// <param name="req"><see cref="DeleteAuthDomainRequest"/></param>
        /// <returns><see cref="DeleteAuthDomainResponse"/></returns>
        public DeleteAuthDomainResponse DeleteAuthDomainSync(DeleteAuthDomainRequest req)
        {
            return InternalRequestAsync<DeleteAuthDomainResponse>(req, "DeleteAuthDomain")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// [身份认证v4](https://docs.cloudbase.net/authentication-v4/introduce)-删除认证用户，支持批量Id及软删除
        /// </summary>
        /// <param name="req"><see cref="DeleteAuthUserRequest"/></param>
        /// <returns><see cref="DeleteAuthUserResponse"/></returns>
        public Task<DeleteAuthUserResponse> DeleteAuthUser(DeleteAuthUserRequest req)
        {
            return InternalRequestAsync<DeleteAuthUserResponse>(req, "DeleteAuthUser");
        }

        /// <summary>
        /// [身份认证v4](https://docs.cloudbase.net/authentication-v4/introduce)-删除认证用户，支持批量Id及软删除
        /// </summary>
        /// <param name="req"><see cref="DeleteAuthUserRequest"/></param>
        /// <returns><see cref="DeleteAuthUserResponse"/></returns>
        public DeleteAuthUserResponse DeleteAuthUserSync(DeleteAuthUserRequest req)
        {
            return InternalRequestAsync<DeleteAuthUserResponse>(req, "DeleteAuthUser")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除云应用服务
        /// </summary>
        /// <param name="req"><see cref="DeleteCloudAppRequest"/></param>
        /// <returns><see cref="DeleteCloudAppResponse"/></returns>
        public Task<DeleteCloudAppResponse> DeleteCloudApp(DeleteCloudAppRequest req)
        {
            return InternalRequestAsync<DeleteCloudAppResponse>(req, "DeleteCloudApp");
        }

        /// <summary>
        /// 删除云应用服务
        /// </summary>
        /// <param name="req"><see cref="DeleteCloudAppRequest"/></param>
        /// <returns><see cref="DeleteCloudAppResponse"/></returns>
        public DeleteCloudAppResponse DeleteCloudAppSync(DeleteCloudAppRequest req)
        {
            return InternalRequestAsync<DeleteCloudAppResponse>(req, "DeleteCloudApp")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除云应用服务版本
        /// </summary>
        /// <param name="req"><see cref="DeleteCloudAppVersionRequest"/></param>
        /// <returns><see cref="DeleteCloudAppVersionResponse"/></returns>
        public Task<DeleteCloudAppVersionResponse> DeleteCloudAppVersion(DeleteCloudAppVersionRequest req)
        {
            return InternalRequestAsync<DeleteCloudAppVersionResponse>(req, "DeleteCloudAppVersion");
        }

        /// <summary>
        /// 删除云应用服务版本
        /// </summary>
        /// <param name="req"><see cref="DeleteCloudAppVersionRequest"/></param>
        /// <returns><see cref="DeleteCloudAppVersionResponse"/></returns>
        public DeleteCloudAppVersionResponse DeleteCloudAppVersionSync(DeleteCloudAppVersionRequest req)
        {
            return InternalRequestAsync<DeleteCloudAppVersionResponse>(req, "DeleteCloudAppVersion")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// [身份认证v4](https://docs.cloudbase.net/authentication-v4/introduce)-删除指定自定义OAuth Provider。
        /// 注：微信小程序、微信公众号、微信开放平台、钉钉和飞书的身份源使用AuthV3版本的[删除第三方身份源](https://cloud.tencent.com/document/api/876/129356)接口来删除。
        /// </summary>
        /// <param name="req"><see cref="DeleteCustomAuthProviderRequest"/></param>
        /// <returns><see cref="DeleteCustomAuthProviderResponse"/></returns>
        public Task<DeleteCustomAuthProviderResponse> DeleteCustomAuthProvider(DeleteCustomAuthProviderRequest req)
        {
            return InternalRequestAsync<DeleteCustomAuthProviderResponse>(req, "DeleteCustomAuthProvider");
        }

        /// <summary>
        /// [身份认证v4](https://docs.cloudbase.net/authentication-v4/introduce)-删除指定自定义OAuth Provider。
        /// 注：微信小程序、微信公众号、微信开放平台、钉钉和飞书的身份源使用AuthV3版本的[删除第三方身份源](https://cloud.tencent.com/document/api/876/129356)接口来删除。
        /// </summary>
        /// <param name="req"><see cref="DeleteCustomAuthProviderRequest"/></param>
        /// <returns><see cref="DeleteCustomAuthProviderResponse"/></returns>
        public DeleteCustomAuthProviderResponse DeleteCustomAuthProviderSync(DeleteCustomAuthProviderRequest req)
        {
            return InternalRequestAsync<DeleteCustomAuthProviderResponse>(req, "DeleteCustomAuthProvider")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除云函数。
        /// 
        /// 删除指定环境下的云函数。调用接口后，若通过 GetFunction 接口查询不到该函数，则表示删除成功。
        /// </summary>
        /// <param name="req"><see cref="DeleteFunctionRequest"/></param>
        /// <returns><see cref="DeleteFunctionResponse"/></returns>
        public Task<DeleteFunctionResponse> DeleteFunction(DeleteFunctionRequest req)
        {
            return InternalRequestAsync<DeleteFunctionResponse>(req, "DeleteFunction");
        }

        /// <summary>
        /// 删除云函数。
        /// 
        /// 删除指定环境下的云函数。调用接口后，若通过 GetFunction 接口查询不到该函数，则表示删除成功。
        /// </summary>
        /// <param name="req"><see cref="DeleteFunctionRequest"/></param>
        /// <returns><see cref="DeleteFunctionResponse"/></returns>
        public DeleteFunctionResponse DeleteFunctionSync(DeleteFunctionRequest req)
        {
            return InternalRequestAsync<DeleteFunctionResponse>(req, "DeleteFunction")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口DeleteHTTPServiceRoute用于删除HTTP访问服务域名或者路由。可批量删除多条path路由、删除域名及所有path路由，如果Paths字段为空则删除域名及所有path路由，如果Paths不为空则仅删除path路由。
        /// </summary>
        /// <param name="req"><see cref="DeleteHTTPServiceRouteRequest"/></param>
        /// <returns><see cref="DeleteHTTPServiceRouteResponse"/></returns>
        public Task<DeleteHTTPServiceRouteResponse> DeleteHTTPServiceRoute(DeleteHTTPServiceRouteRequest req)
        {
            return InternalRequestAsync<DeleteHTTPServiceRouteResponse>(req, "DeleteHTTPServiceRoute");
        }

        /// <summary>
        /// 本接口DeleteHTTPServiceRoute用于删除HTTP访问服务域名或者路由。可批量删除多条path路由、删除域名及所有path路由，如果Paths字段为空则删除域名及所有path路由，如果Paths不为空则仅删除path路由。
        /// </summary>
        /// <param name="req"><see cref="DeleteHTTPServiceRouteRequest"/></param>
        /// <returns><see cref="DeleteHTTPServiceRouteResponse"/></returns>
        public DeleteHTTPServiceRouteResponse DeleteHTTPServiceRouteSync(DeleteHTTPServiceRouteRequest req)
        {
            return InternalRequestAsync<DeleteHTTPServiceRouteResponse>(req, "DeleteHTTPServiceRoute")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口DeleteHTTPServiceRoute用于删除平台版HTTP访问服务域名或者路由。可批量删除多条path路由、删除域名及所有path路由，如果Paths字段为空则删除域名及所有path路由，如果Paths不为空则仅删除path路由。
        /// </summary>
        /// <param name="req"><see cref="DeletePlatformHTTPServiceRouteRequest"/></param>
        /// <returns><see cref="DeletePlatformHTTPServiceRouteResponse"/></returns>
        public Task<DeletePlatformHTTPServiceRouteResponse> DeletePlatformHTTPServiceRoute(DeletePlatformHTTPServiceRouteRequest req)
        {
            return InternalRequestAsync<DeletePlatformHTTPServiceRouteResponse>(req, "DeletePlatformHTTPServiceRoute");
        }

        /// <summary>
        /// 本接口DeleteHTTPServiceRoute用于删除平台版HTTP访问服务域名或者路由。可批量删除多条path路由、删除域名及所有path路由，如果Paths字段为空则删除域名及所有path路由，如果Paths不为空则仅删除path路由。
        /// </summary>
        /// <param name="req"><see cref="DeletePlatformHTTPServiceRouteRequest"/></param>
        /// <returns><see cref="DeletePlatformHTTPServiceRouteResponse"/></returns>
        public DeletePlatformHTTPServiceRouteResponse DeletePlatformHTTPServiceRouteSync(DeletePlatformHTTPServiceRouteRequest req)
        {
            return InternalRequestAsync<DeletePlatformHTTPServiceRouteResponse>(req, "DeletePlatformHTTPServiceRoute")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除认证源
        /// </summary>
        /// <param name="req"><see cref="DeleteProviderRequest"/></param>
        /// <returns><see cref="DeleteProviderResponse"/></returns>
        public Task<DeleteProviderResponse> DeleteProvider(DeleteProviderRequest req)
        {
            return InternalRequestAsync<DeleteProviderResponse>(req, "DeleteProvider");
        }

        /// <summary>
        /// 删除认证源
        /// </summary>
        /// <param name="req"><see cref="DeleteProviderRequest"/></param>
        /// <returns><see cref="DeleteProviderResponse"/></returns>
        public DeleteProviderResponse DeleteProviderSync(DeleteProviderRequest req)
        {
            return InternalRequestAsync<DeleteProviderResponse>(req, "DeleteProvider")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口(DeleteTable)用于删除文档型数据库表，删除表后表中数据将会被删除且无法恢复，请谨慎操作。
        /// 
        /// 接口入参中的 Tag 为文档型数据库的实例 Id，可以通过 [DescribeEnvs](https://cloud.tencent.com/document/api/876/34820) 接口返回的 EnvList[0].Databases[0].InstanceId 获取。
        /// </summary>
        /// <param name="req"><see cref="DeleteTableRequest"/></param>
        /// <returns><see cref="DeleteTableResponse"/></returns>
        public Task<DeleteTableResponse> DeleteTable(DeleteTableRequest req)
        {
            return InternalRequestAsync<DeleteTableResponse>(req, "DeleteTable");
        }

        /// <summary>
        /// 本接口(DeleteTable)用于删除文档型数据库表，删除表后表中数据将会被删除且无法恢复，请谨慎操作。
        /// 
        /// 接口入参中的 Tag 为文档型数据库的实例 Id，可以通过 [DescribeEnvs](https://cloud.tencent.com/document/api/876/34820) 接口返回的 EnvList[0].Databases[0].InstanceId 获取。
        /// </summary>
        /// <param name="req"><see cref="DeleteTableRequest"/></param>
        /// <returns><see cref="DeleteTableResponse"/></returns>
        public DeleteTableResponse DeleteTableSync(DeleteTableRequest req)
        {
            return InternalRequestAsync<DeleteTableResponse>(req, "DeleteTable")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除tcb用户
        /// </summary>
        /// <param name="req"><see cref="DeleteUsersRequest"/></param>
        /// <returns><see cref="DeleteUsersResponse"/></returns>
        public Task<DeleteUsersResponse> DeleteUsers(DeleteUsersRequest req)
        {
            return InternalRequestAsync<DeleteUsersResponse>(req, "DeleteUsers");
        }

        /// <summary>
        /// 删除tcb用户
        /// </summary>
        /// <param name="req"><see cref="DeleteUsersRequest"/></param>
        /// <returns><see cref="DeleteUsersResponse"/></returns>
        public DeleteUsersResponse DeleteUsersSync(DeleteUsersRequest req)
        {
            return InternalRequestAsync<DeleteUsersResponse>(req, "DeleteUsers")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询指定云开发环境下已配置的 AI 模型分组列表。返回结果包含该环境下所有类型的模型分组（自定义类型 custom、内置类型 builtin），以及各分组下的模型列表、服务地址、启用状态等配置信息。
        /// 
        /// 通常在以下场景中使用：
        /// 
        /// 控制台展示：在云开发控制台 AI+ 功能 → 模型管理页面，展示当前环境已配置的模型分组列表。
        /// 
        /// 模型管理：在调用 [UpdateAIModel]() 或 [DeleteAIModel]() 接口前，通过本接口查询当前分组配置。
        /// 
        /// 业务集成：开发者查询可用模型列表，用于选择合适的模型接入 AI+ 功能。
        /// </summary>
        /// <param name="req"><see cref="DescribeAIModelsRequest"/></param>
        /// <returns><see cref="DescribeAIModelsResponse"/></returns>
        public Task<DescribeAIModelsResponse> DescribeAIModels(DescribeAIModelsRequest req)
        {
            return InternalRequestAsync<DescribeAIModelsResponse>(req, "DescribeAIModels");
        }

        /// <summary>
        /// 查询指定云开发环境下已配置的 AI 模型分组列表。返回结果包含该环境下所有类型的模型分组（自定义类型 custom、内置类型 builtin），以及各分组下的模型列表、服务地址、启用状态等配置信息。
        /// 
        /// 通常在以下场景中使用：
        /// 
        /// 控制台展示：在云开发控制台 AI+ 功能 → 模型管理页面，展示当前环境已配置的模型分组列表。
        /// 
        /// 模型管理：在调用 [UpdateAIModel]() 或 [DeleteAIModel]() 接口前，通过本接口查询当前分组配置。
        /// 
        /// 业务集成：开发者查询可用模型列表，用于选择合适的模型接入 AI+ 功能。
        /// </summary>
        /// <param name="req"><see cref="DescribeAIModelsRequest"/></param>
        /// <returns><see cref="DescribeAIModelsResponse"/></returns>
        public DescribeAIModelsResponse DescribeAIModelsSync(DescribeAIModelsRequest req)
        {
            return InternalRequestAsync<DescribeAIModelsResponse>(req, "DescribeAIModels")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询 API Key 列表。分页查询指定云开发环境下的 API Key 访问凭证列表。支持按类型过滤（api_key 或 publish_key）。未指定类型时，默认仅返回 api_key 类型的记录。列表查询中 api_key 类型的令牌值将进行脱敏处理（仅保留前后各 6 位字符）；publish_key 类型始终返回完整明文。接口需要管理员权限。
        /// </summary>
        /// <param name="req"><see cref="DescribeApiKeyListRequest"/></param>
        /// <returns><see cref="DescribeApiKeyListResponse"/></returns>
        public Task<DescribeApiKeyListResponse> DescribeApiKeyList(DescribeApiKeyListRequest req)
        {
            return InternalRequestAsync<DescribeApiKeyListResponse>(req, "DescribeApiKeyList");
        }

        /// <summary>
        /// 查询 API Key 列表。分页查询指定云开发环境下的 API Key 访问凭证列表。支持按类型过滤（api_key 或 publish_key）。未指定类型时，默认仅返回 api_key 类型的记录。列表查询中 api_key 类型的令牌值将进行脱敏处理（仅保留前后各 6 位字符）；publish_key 类型始终返回完整明文。接口需要管理员权限。
        /// </summary>
        /// <param name="req"><see cref="DescribeApiKeyListRequest"/></param>
        /// <returns><see cref="DescribeApiKeyListResponse"/></returns>
        public DescribeApiKeyListResponse DescribeApiKeyListSync(DescribeApiKeyListRequest req)
        {
            return InternalRequestAsync<DescribeApiKeyListResponse>(req, "DescribeApiKeyList")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// [身份认证v4](https://docs.cloudbase.net/authentication-v4/introduce)-查询当前环境Auth服务配置(敏感字段掩码)
        /// </summary>
        /// <param name="req"><see cref="DescribeAuthConfigRequest"/></param>
        /// <returns><see cref="DescribeAuthConfigResponse"/></returns>
        public Task<DescribeAuthConfigResponse> DescribeAuthConfig(DescribeAuthConfigRequest req)
        {
            return InternalRequestAsync<DescribeAuthConfigResponse>(req, "DescribeAuthConfig");
        }

        /// <summary>
        /// [身份认证v4](https://docs.cloudbase.net/authentication-v4/introduce)-查询当前环境Auth服务配置(敏感字段掩码)
        /// </summary>
        /// <param name="req"><see cref="DescribeAuthConfigRequest"/></param>
        /// <returns><see cref="DescribeAuthConfigResponse"/></returns>
        public DescribeAuthConfigResponse DescribeAuthConfigSync(DescribeAuthConfigRequest req)
        {
            return InternalRequestAsync<DescribeAuthConfigResponse>(req, "DescribeAuthConfig")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口用于获取当前环境的安全域名列表。
        /// 云开发会校验网页应用请求的来源域名，您需要将来源域名加入到WEB安全域名列表中。
        /// 可以通过接口 [CreateAuthDomain](https://cloud.tencent.com/document/product/876/42764) 增加安全域名。
        /// </summary>
        /// <param name="req"><see cref="DescribeAuthDomainsRequest"/></param>
        /// <returns><see cref="DescribeAuthDomainsResponse"/></returns>
        public Task<DescribeAuthDomainsResponse> DescribeAuthDomains(DescribeAuthDomainsRequest req)
        {
            return InternalRequestAsync<DescribeAuthDomainsResponse>(req, "DescribeAuthDomains");
        }

        /// <summary>
        /// 本接口用于获取当前环境的安全域名列表。
        /// 云开发会校验网页应用请求的来源域名，您需要将来源域名加入到WEB安全域名列表中。
        /// 可以通过接口 [CreateAuthDomain](https://cloud.tencent.com/document/product/876/42764) 增加安全域名。
        /// </summary>
        /// <param name="req"><see cref="DescribeAuthDomainsRequest"/></param>
        /// <returns><see cref="DescribeAuthDomainsResponse"/></returns>
        public DescribeAuthDomainsResponse DescribeAuthDomainsSync(DescribeAuthDomainsRequest req)
        {
            return InternalRequestAsync<DescribeAuthDomainsResponse>(req, "DescribeAuthDomains")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// [身份认证v4](https://docs.cloudbase.net/authentication-v4/introduce)-查询认证用户详情，返回包含Factors/Identities的完整用户对象
        /// </summary>
        /// <param name="req"><see cref="DescribeAuthUserRequest"/></param>
        /// <returns><see cref="DescribeAuthUserResponse"/></returns>
        public Task<DescribeAuthUserResponse> DescribeAuthUser(DescribeAuthUserRequest req)
        {
            return InternalRequestAsync<DescribeAuthUserResponse>(req, "DescribeAuthUser");
        }

        /// <summary>
        /// [身份认证v4](https://docs.cloudbase.net/authentication-v4/introduce)-查询认证用户详情，返回包含Factors/Identities的完整用户对象
        /// </summary>
        /// <param name="req"><see cref="DescribeAuthUserRequest"/></param>
        /// <returns><see cref="DescribeAuthUserResponse"/></returns>
        public DescribeAuthUserResponse DescribeAuthUserSync(DescribeAuthUserRequest req)
        {
            return InternalRequestAsync<DescribeAuthUserResponse>(req, "DescribeAuthUser")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// [身份认证v4](https://docs.cloudbase.net/authentication-v4/introduce)-用于查询某环境下的认证用户，常出现在用户管理列表场景
        /// </summary>
        /// <param name="req"><see cref="DescribeAuthUsersRequest"/></param>
        /// <returns><see cref="DescribeAuthUsersResponse"/></returns>
        public Task<DescribeAuthUsersResponse> DescribeAuthUsers(DescribeAuthUsersRequest req)
        {
            return InternalRequestAsync<DescribeAuthUsersResponse>(req, "DescribeAuthUsers");
        }

        /// <summary>
        /// [身份认证v4](https://docs.cloudbase.net/authentication-v4/introduce)-用于查询某环境下的认证用户，常出现在用户管理列表场景
        /// </summary>
        /// <param name="req"><see cref="DescribeAuthUsersRequest"/></param>
        /// <returns><see cref="DescribeAuthUsersResponse"/></returns>
        public DescribeAuthUsersResponse DescribeAuthUsersSync(DescribeAuthUsersRequest req)
        {
            return InternalRequestAsync<DescribeAuthUsersResponse>(req, "DescribeAuthUsers")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取新套餐列表，含详情，如果传了PackageId，则只获取指定套餐详情
        /// </summary>
        /// <param name="req"><see cref="DescribeBaasPackageListRequest"/></param>
        /// <returns><see cref="DescribeBaasPackageListResponse"/></returns>
        public Task<DescribeBaasPackageListResponse> DescribeBaasPackageList(DescribeBaasPackageListRequest req)
        {
            return InternalRequestAsync<DescribeBaasPackageListResponse>(req, "DescribeBaasPackageList");
        }

        /// <summary>
        /// 获取新套餐列表，含详情，如果传了PackageId，则只获取指定套餐详情
        /// </summary>
        /// <param name="req"><see cref="DescribeBaasPackageListRequest"/></param>
        /// <returns><see cref="DescribeBaasPackageListResponse"/></returns>
        public DescribeBaasPackageListResponse DescribeBaasPackageListSync(DescribeBaasPackageListRequest req)
        {
            return InternalRequestAsync<DescribeBaasPackageListResponse>(req, "DescribeBaasPackageList")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取云开发环境的计费相关信息。
        /// 包括环境的 状态、当前套餐、购买时间、到期时间 等。
        /// </summary>
        /// <param name="req"><see cref="DescribeBillingInfoRequest"/></param>
        /// <returns><see cref="DescribeBillingInfoResponse"/></returns>
        public Task<DescribeBillingInfoResponse> DescribeBillingInfo(DescribeBillingInfoRequest req)
        {
            return InternalRequestAsync<DescribeBillingInfoResponse>(req, "DescribeBillingInfo");
        }

        /// <summary>
        /// 获取云开发环境的计费相关信息。
        /// 包括环境的 状态、当前套餐、购买时间、到期时间 等。
        /// </summary>
        /// <param name="req"><see cref="DescribeBillingInfoRequest"/></param>
        /// <returns><see cref="DescribeBillingInfoResponse"/></returns>
        public DescribeBillingInfoResponse DescribeBillingInfoSync(DescribeBillingInfoRequest req)
        {
            return InternalRequestAsync<DescribeBillingInfoResponse>(req, "DescribeBillingInfo")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询客户端详情。获取指定云开发环境下某个客户端的配置信息，包括客户端基本信息（名称、图标、描述）、OAuth 凭证（ClientId、ClientSecret）、安全域名、允许的 Scope 列表、Token 有效期、会话控制策略等。当客户端 ID 等于环境 ID 时，返回该环境的默认客户端配置。
        /// </summary>
        /// <param name="req"><see cref="DescribeClientRequest"/></param>
        /// <returns><see cref="DescribeClientResponse"/></returns>
        public Task<DescribeClientResponse> DescribeClient(DescribeClientRequest req)
        {
            return InternalRequestAsync<DescribeClientResponse>(req, "DescribeClient");
        }

        /// <summary>
        /// 查询客户端详情。获取指定云开发环境下某个客户端的配置信息，包括客户端基本信息（名称、图标、描述）、OAuth 凭证（ClientId、ClientSecret）、安全域名、允许的 Scope 列表、Token 有效期、会话控制策略等。当客户端 ID 等于环境 ID 时，返回该环境的默认客户端配置。
        /// </summary>
        /// <param name="req"><see cref="DescribeClientRequest"/></param>
        /// <returns><see cref="DescribeClientResponse"/></returns>
        public DescribeClientResponse DescribeClientSync(DescribeClientRequest req)
        {
            return InternalRequestAsync<DescribeClientResponse>(req, "DescribeClient")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取云应用cos信息
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudAppCosInfoRequest"/></param>
        /// <returns><see cref="DescribeCloudAppCosInfoResponse"/></returns>
        public Task<DescribeCloudAppCosInfoResponse> DescribeCloudAppCosInfo(DescribeCloudAppCosInfoRequest req)
        {
            return InternalRequestAsync<DescribeCloudAppCosInfoResponse>(req, "DescribeCloudAppCosInfo");
        }

        /// <summary>
        /// 获取云应用cos信息
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudAppCosInfoRequest"/></param>
        /// <returns><see cref="DescribeCloudAppCosInfoResponse"/></returns>
        public DescribeCloudAppCosInfoResponse DescribeCloudAppCosInfoSync(DescribeCloudAppCosInfoRequest req)
        {
            return InternalRequestAsync<DescribeCloudAppCosInfoResponse>(req, "DescribeCloudAppCosInfo")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询应用服务信息
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudAppInfoRequest"/></param>
        /// <returns><see cref="DescribeCloudAppInfoResponse"/></returns>
        public Task<DescribeCloudAppInfoResponse> DescribeCloudAppInfo(DescribeCloudAppInfoRequest req)
        {
            return InternalRequestAsync<DescribeCloudAppInfoResponse>(req, "DescribeCloudAppInfo");
        }

        /// <summary>
        /// 查询应用服务信息
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudAppInfoRequest"/></param>
        /// <returns><see cref="DescribeCloudAppInfoResponse"/></returns>
        public DescribeCloudAppInfoResponse DescribeCloudAppInfoSync(DescribeCloudAppInfoRequest req)
        {
            return InternalRequestAsync<DescribeCloudAppInfoResponse>(req, "DescribeCloudAppInfo")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询云应用服务列表信息
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudAppListRequest"/></param>
        /// <returns><see cref="DescribeCloudAppListResponse"/></returns>
        public Task<DescribeCloudAppListResponse> DescribeCloudAppList(DescribeCloudAppListRequest req)
        {
            return InternalRequestAsync<DescribeCloudAppListResponse>(req, "DescribeCloudAppList");
        }

        /// <summary>
        /// 查询云应用服务列表信息
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudAppListRequest"/></param>
        /// <returns><see cref="DescribeCloudAppListResponse"/></returns>
        public DescribeCloudAppListResponse DescribeCloudAppListSync(DescribeCloudAppListRequest req)
        {
            return InternalRequestAsync<DescribeCloudAppListResponse>(req, "DescribeCloudAppList")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询云应用服务版本信息
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudAppVersionRequest"/></param>
        /// <returns><see cref="DescribeCloudAppVersionResponse"/></returns>
        public Task<DescribeCloudAppVersionResponse> DescribeCloudAppVersion(DescribeCloudAppVersionRequest req)
        {
            return InternalRequestAsync<DescribeCloudAppVersionResponse>(req, "DescribeCloudAppVersion");
        }

        /// <summary>
        /// 查询云应用服务版本信息
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudAppVersionRequest"/></param>
        /// <returns><see cref="DescribeCloudAppVersionResponse"/></returns>
        public DescribeCloudAppVersionResponse DescribeCloudAppVersionSync(DescribeCloudAppVersionRequest req)
        {
            return InternalRequestAsync<DescribeCloudAppVersionResponse>(req, "DescribeCloudAppVersion")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询云应用服务版本列表信息
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudAppVersionListRequest"/></param>
        /// <returns><see cref="DescribeCloudAppVersionListResponse"/></returns>
        public Task<DescribeCloudAppVersionListResponse> DescribeCloudAppVersionList(DescribeCloudAppVersionListRequest req)
        {
            return InternalRequestAsync<DescribeCloudAppVersionListResponse>(req, "DescribeCloudAppVersionList");
        }

        /// <summary>
        /// 查询云应用服务版本列表信息
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudAppVersionListRequest"/></param>
        /// <returns><see cref="DescribeCloudAppVersionListResponse"/></returns>
        public DescribeCloudAppVersionListResponse DescribeCloudAppVersionListSync(DescribeCloudAppVersionListRequest req)
        {
            return InternalRequestAsync<DescribeCloudAppVersionListResponse>(req, "DescribeCloudAppVersionList")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取云托管代码上传url
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudBaseBuildServiceRequest"/></param>
        /// <returns><see cref="DescribeCloudBaseBuildServiceResponse"/></returns>
        public Task<DescribeCloudBaseBuildServiceResponse> DescribeCloudBaseBuildService(DescribeCloudBaseBuildServiceRequest req)
        {
            return InternalRequestAsync<DescribeCloudBaseBuildServiceResponse>(req, "DescribeCloudBaseBuildService");
        }

        /// <summary>
        /// 获取云托管代码上传url
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudBaseBuildServiceRequest"/></param>
        /// <returns><see cref="DescribeCloudBaseBuildServiceResponse"/></returns>
        public DescribeCloudBaseBuildServiceResponse DescribeCloudBaseBuildServiceSync(DescribeCloudBaseBuildServiceRequest req)
        {
            return InternalRequestAsync<DescribeCloudBaseBuildServiceResponse>(req, "DescribeCloudBaseBuildService")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询构建日志
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudBaseRunBuildLogRequest"/></param>
        /// <returns><see cref="DescribeCloudBaseRunBuildLogResponse"/></returns>
        public Task<DescribeCloudBaseRunBuildLogResponse> DescribeCloudBaseRunBuildLog(DescribeCloudBaseRunBuildLogRequest req)
        {
            return InternalRequestAsync<DescribeCloudBaseRunBuildLogResponse>(req, "DescribeCloudBaseRunBuildLog");
        }

        /// <summary>
        /// 查询构建日志
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudBaseRunBuildLogRequest"/></param>
        /// <returns><see cref="DescribeCloudBaseRunBuildLogResponse"/></returns>
        public DescribeCloudBaseRunBuildLogResponse DescribeCloudBaseRunBuildLogSync(DescribeCloudBaseRunBuildLogRequest req)
        {
            return InternalRequestAsync<DescribeCloudBaseRunBuildLogResponse>(req, "DescribeCloudBaseRunBuildLog")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询服务版本的详情，CPU和MEM  请使用CPUSize和MemSize
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudBaseRunServerVersionRequest"/></param>
        /// <returns><see cref="DescribeCloudBaseRunServerVersionResponse"/></returns>
        public Task<DescribeCloudBaseRunServerVersionResponse> DescribeCloudBaseRunServerVersion(DescribeCloudBaseRunServerVersionRequest req)
        {
            return InternalRequestAsync<DescribeCloudBaseRunServerVersionResponse>(req, "DescribeCloudBaseRunServerVersion");
        }

        /// <summary>
        /// 查询服务版本的详情，CPU和MEM  请使用CPUSize和MemSize
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudBaseRunServerVersionRequest"/></param>
        /// <returns><see cref="DescribeCloudBaseRunServerVersionResponse"/></returns>
        public DescribeCloudBaseRunServerVersionResponse DescribeCloudBaseRunServerVersionSync(DescribeCloudBaseRunServerVersionRequest req)
        {
            return InternalRequestAsync<DescribeCloudBaseRunServerVersionResponse>(req, "DescribeCloudBaseRunServerVersion")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（DescribeCreateMySQLResult）用于查询开通Mysql结果。
        /// 
        /// `Response.Data.Status = "notexist"` 表示未开通，如果未开通，可以调用 [CreateMySQL](https://cloud.tencent.com/document/api/876/128186) 来开通
        ///  `Response.Data. Status = "success"` 表示开通成功，Mysql开通成功后，可通过接口设置数据库账号相关功能包括但不限于【创建账号、删除账号、查询可授权权限列表、查询账号已有权限、修改主机、修改配置、修改账号库表权限】、集群操作相关【查询集群参数、修改集群参数】，连接设置相关【关闭外网、开通外网、查询集群信息】，备份回档相关【创建手动回档、删除手动回档、修改自动备份配置信息、查询备份文件列表、集群回档、查询任务列表、获取table列表、获取集群数据库列表、查询备份下载地址】，相关功能接口文档：[TDSQL-C MySQL API文档](https://cloud.tencent.com/document/product/1003/48106)，可以通过 [RunSql](https://cloud.tencent.com/document/api/876/127880) 接口来执行 sql 命令，比如创建表格、插入数据、删除表格等 MySql 命令。
        /// </summary>
        /// <param name="req"><see cref="DescribeCreateMySQLResultRequest"/></param>
        /// <returns><see cref="DescribeCreateMySQLResultResponse"/></returns>
        public Task<DescribeCreateMySQLResultResponse> DescribeCreateMySQLResult(DescribeCreateMySQLResultRequest req)
        {
            return InternalRequestAsync<DescribeCreateMySQLResultResponse>(req, "DescribeCreateMySQLResult");
        }

        /// <summary>
        /// 本接口（DescribeCreateMySQLResult）用于查询开通Mysql结果。
        /// 
        /// `Response.Data.Status = "notexist"` 表示未开通，如果未开通，可以调用 [CreateMySQL](https://cloud.tencent.com/document/api/876/128186) 来开通
        ///  `Response.Data. Status = "success"` 表示开通成功，Mysql开通成功后，可通过接口设置数据库账号相关功能包括但不限于【创建账号、删除账号、查询可授权权限列表、查询账号已有权限、修改主机、修改配置、修改账号库表权限】、集群操作相关【查询集群参数、修改集群参数】，连接设置相关【关闭外网、开通外网、查询集群信息】，备份回档相关【创建手动回档、删除手动回档、修改自动备份配置信息、查询备份文件列表、集群回档、查询任务列表、获取table列表、获取集群数据库列表、查询备份下载地址】，相关功能接口文档：[TDSQL-C MySQL API文档](https://cloud.tencent.com/document/product/1003/48106)，可以通过 [RunSql](https://cloud.tencent.com/document/api/876/127880) 接口来执行 sql 命令，比如创建表格、插入数据、删除表格等 MySql 命令。
        /// </summary>
        /// <param name="req"><see cref="DescribeCreateMySQLResultRequest"/></param>
        /// <returns><see cref="DescribeCreateMySQLResultResponse"/></returns>
        public DescribeCreateMySQLResultResponse DescribeCreateMySQLResultSync(DescribeCreateMySQLResultRequest req)
        {
            return InternalRequestAsync<DescribeCreateMySQLResultResponse>(req, "DescribeCreateMySQLResult")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询资源点模式下的资源点用量
        /// </summary>
        /// <param name="req"><see cref="DescribeCreditsUsageRequest"/></param>
        /// <returns><see cref="DescribeCreditsUsageResponse"/></returns>
        public Task<DescribeCreditsUsageResponse> DescribeCreditsUsage(DescribeCreditsUsageRequest req)
        {
            return InternalRequestAsync<DescribeCreditsUsageResponse>(req, "DescribeCreditsUsage");
        }

        /// <summary>
        /// 查询资源点模式下的资源点用量
        /// </summary>
        /// <param name="req"><see cref="DescribeCreditsUsageRequest"/></param>
        /// <returns><see cref="DescribeCreditsUsageResponse"/></returns>
        public DescribeCreditsUsageResponse DescribeCreditsUsageSync(DescribeCreditsUsageRequest req)
        {
            return InternalRequestAsync<DescribeCreditsUsageResponse>(req, "DescribeCreditsUsage")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询资源点模式下的资源点用量及原始用量明细
        /// </summary>
        /// <param name="req"><see cref="DescribeCreditsUsageDetailRequest"/></param>
        /// <returns><see cref="DescribeCreditsUsageDetailResponse"/></returns>
        public Task<DescribeCreditsUsageDetailResponse> DescribeCreditsUsageDetail(DescribeCreditsUsageDetailRequest req)
        {
            return InternalRequestAsync<DescribeCreditsUsageDetailResponse>(req, "DescribeCreditsUsageDetail");
        }

        /// <summary>
        /// 查询资源点模式下的资源点用量及原始用量明细
        /// </summary>
        /// <param name="req"><see cref="DescribeCreditsUsageDetailRequest"/></param>
        /// <returns><see cref="DescribeCreditsUsageDetailResponse"/></returns>
        public DescribeCreditsUsageDetailResponse DescribeCreditsUsageDetailSync(DescribeCreditsUsageDetailRequest req)
        {
            return InternalRequestAsync<DescribeCreditsUsageDetailResponse>(req, "DescribeCreditsUsageDetail")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 根据指定指标名称，查询某环境在指定时间范围内的监控数据，返回按统计粒度聚合后的时序数据。
        /// 指标时效性说明：
        /// 本接口返回的指标均为基于采集上报的准实时监控数据，最小统计粒度 5 分钟，单点上报延迟一般为分钟级，并非按天或按小时结算的用量账单，二者口径不可混用。
        /// 请求数、调用次数、流量、QPS、响应时间、错误数、并发与资源用量等运行类指标（如数据库读写、云函数调用、云托管服务、身份认证与网关调用、大模型 Token 消耗、环境总 QPS 等），均为运行时实时计数或采样，按 5 分钟粒度聚合上报，延迟通常为分钟级。
        /// 容量类指标（如数据库容量、关系型数据库容量、内存使用量、存储容量、知识库容量等）为当前占用的准实时快照，反映的是周期内的资源占用情况。
        /// 用户登录日活（DayActive* 系列）为按天聚合指标，当天数值随登录行为持续累积，跨天后趋于稳定，不以 5 分钟粒度细分为瞬时值。
        /// </summary>
        /// <param name="req"><see cref="DescribeCurveDataRequest"/></param>
        /// <returns><see cref="DescribeCurveDataResponse"/></returns>
        public Task<DescribeCurveDataResponse> DescribeCurveData(DescribeCurveDataRequest req)
        {
            return InternalRequestAsync<DescribeCurveDataResponse>(req, "DescribeCurveData");
        }

        /// <summary>
        /// 根据指定指标名称，查询某环境在指定时间范围内的监控数据，返回按统计粒度聚合后的时序数据。
        /// 指标时效性说明：
        /// 本接口返回的指标均为基于采集上报的准实时监控数据，最小统计粒度 5 分钟，单点上报延迟一般为分钟级，并非按天或按小时结算的用量账单，二者口径不可混用。
        /// 请求数、调用次数、流量、QPS、响应时间、错误数、并发与资源用量等运行类指标（如数据库读写、云函数调用、云托管服务、身份认证与网关调用、大模型 Token 消耗、环境总 QPS 等），均为运行时实时计数或采样，按 5 分钟粒度聚合上报，延迟通常为分钟级。
        /// 容量类指标（如数据库容量、关系型数据库容量、内存使用量、存储容量、知识库容量等）为当前占用的准实时快照，反映的是周期内的资源占用情况。
        /// 用户登录日活（DayActive* 系列）为按天聚合指标，当天数值随登录行为持续累积，跨天后趋于稳定，不以 5 分钟粒度细分为瞬时值。
        /// </summary>
        /// <param name="req"><see cref="DescribeCurveDataRequest"/></param>
        /// <returns><see cref="DescribeCurveDataResponse"/></returns>
        public DescribeCurveDataResponse DescribeCurveDataSync(DescribeCurveDataRequest req)
        {
            return InternalRequestAsync<DescribeCurveDataResponse>(req, "DescribeCurveData")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// [身份认证v4](https://docs.cloudbase.net/authentication-v4/introduce)-查询指定自定义OAuth Provider详情
        /// </summary>
        /// <param name="req"><see cref="DescribeCustomAuthProviderRequest"/></param>
        /// <returns><see cref="DescribeCustomAuthProviderResponse"/></returns>
        public Task<DescribeCustomAuthProviderResponse> DescribeCustomAuthProvider(DescribeCustomAuthProviderRequest req)
        {
            return InternalRequestAsync<DescribeCustomAuthProviderResponse>(req, "DescribeCustomAuthProvider");
        }

        /// <summary>
        /// [身份认证v4](https://docs.cloudbase.net/authentication-v4/introduce)-查询指定自定义OAuth Provider详情
        /// </summary>
        /// <param name="req"><see cref="DescribeCustomAuthProviderRequest"/></param>
        /// <returns><see cref="DescribeCustomAuthProviderResponse"/></returns>
        public DescribeCustomAuthProviderResponse DescribeCustomAuthProviderSync(DescribeCustomAuthProviderRequest req)
        {
            return InternalRequestAsync<DescribeCustomAuthProviderResponse>(req, "DescribeCustomAuthProvider")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// [身份认证v4](https://docs.cloudbase.net/authentication-v4/introduce)-查询当前环境已配置的自定义OAuth Provider，可按Type过滤。
        /// 注：微信小程序、微信公众号、微信开放平台、钉钉和飞书的身份源使用AuthV3版本的[获取第三方身份源列表](https://cloud.tencent.com/document/api/876/129353)接口查询。
        /// </summary>
        /// <param name="req"><see cref="DescribeCustomAuthProvidersRequest"/></param>
        /// <returns><see cref="DescribeCustomAuthProvidersResponse"/></returns>
        public Task<DescribeCustomAuthProvidersResponse> DescribeCustomAuthProviders(DescribeCustomAuthProvidersRequest req)
        {
            return InternalRequestAsync<DescribeCustomAuthProvidersResponse>(req, "DescribeCustomAuthProviders");
        }

        /// <summary>
        /// [身份认证v4](https://docs.cloudbase.net/authentication-v4/introduce)-查询当前环境已配置的自定义OAuth Provider，可按Type过滤。
        /// 注：微信小程序、微信公众号、微信开放平台、钉钉和飞书的身份源使用AuthV3版本的[获取第三方身份源列表](https://cloud.tencent.com/document/api/876/129353)接口查询。
        /// </summary>
        /// <param name="req"><see cref="DescribeCustomAuthProvidersRequest"/></param>
        /// <returns><see cref="DescribeCustomAuthProvidersResponse"/></returns>
        public DescribeCustomAuthProvidersResponse DescribeCustomAuthProvidersSync(DescribeCustomAuthProvidersRequest req)
        {
            return InternalRequestAsync<DescribeCustomAuthProvidersResponse>(req, "DescribeCustomAuthProviders")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（DescribeDatabaseACL）获取文档型数据库权限。
        /// </summary>
        /// <param name="req"><see cref="DescribeDatabaseACLRequest"/></param>
        /// <returns><see cref="DescribeDatabaseACLResponse"/></returns>
        public Task<DescribeDatabaseACLResponse> DescribeDatabaseACL(DescribeDatabaseACLRequest req)
        {
            return InternalRequestAsync<DescribeDatabaseACLResponse>(req, "DescribeDatabaseACL");
        }

        /// <summary>
        /// 本接口（DescribeDatabaseACL）获取文档型数据库权限。
        /// </summary>
        /// <param name="req"><see cref="DescribeDatabaseACLRequest"/></param>
        /// <returns><see cref="DescribeDatabaseACLResponse"/></returns>
        public DescribeDatabaseACLResponse DescribeDatabaseACLSync(DescribeDatabaseACLRequest req)
        {
            return InternalRequestAsync<DescribeDatabaseACLResponse>(req, "DescribeDatabaseACL")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询云开发域名访问限制配置，返回指定环境下公网、VPC 两种来源的当前访问策略
        /// （1）可以通过控制台调用查询域名访问控制。响应  Current 返回各来源（PUBLIC/VPC）当前生效的配置
        /// （2）不产生写副作用
        /// </summary>
        /// <param name="req"><see cref="DescribeEnvAccessControlRequest"/></param>
        /// <returns><see cref="DescribeEnvAccessControlResponse"/></returns>
        public Task<DescribeEnvAccessControlResponse> DescribeEnvAccessControl(DescribeEnvAccessControlRequest req)
        {
            return InternalRequestAsync<DescribeEnvAccessControlResponse>(req, "DescribeEnvAccessControl");
        }

        /// <summary>
        /// 查询云开发域名访问限制配置，返回指定环境下公网、VPC 两种来源的当前访问策略
        /// （1）可以通过控制台调用查询域名访问控制。响应  Current 返回各来源（PUBLIC/VPC）当前生效的配置
        /// （2）不产生写副作用
        /// </summary>
        /// <param name="req"><see cref="DescribeEnvAccessControlRequest"/></param>
        /// <returns><see cref="DescribeEnvAccessControlResponse"/></returns>
        public DescribeEnvAccessControlResponse DescribeEnvAccessControlSync(DescribeEnvAccessControlRequest req)
        {
            return InternalRequestAsync<DescribeEnvAccessControlResponse>(req, "DescribeEnvAccessControl")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询环境计费周期。
        /// 云开发环境的资源点都是按月结算的，每个月都有一定的抵扣额度。
        /// 
        /// 例如：
        ///   某个环境在 2026-01-05 购买了3个月个人版(到期时间: 2026-04-05)，则他可以在以下3个周期内，分别享有40000资源点的额度：
        ///   1. 2026-01-05 ~ 2026-02-05 23:59:59
        ///   2. 2026-02-06 ~ 2026-03-05 23:59:59
        ///   3. 2026-03-06 ~ 2026-04-05 23:59:59
        /// 
        /// 本接口，用于获取环境当前属于哪个计费周期内。
        /// </summary>
        /// <param name="req"><see cref="DescribeEnvAccountCircleRequest"/></param>
        /// <returns><see cref="DescribeEnvAccountCircleResponse"/></returns>
        public Task<DescribeEnvAccountCircleResponse> DescribeEnvAccountCircle(DescribeEnvAccountCircleRequest req)
        {
            return InternalRequestAsync<DescribeEnvAccountCircleResponse>(req, "DescribeEnvAccountCircle");
        }

        /// <summary>
        /// 查询环境计费周期。
        /// 云开发环境的资源点都是按月结算的，每个月都有一定的抵扣额度。
        /// 
        /// 例如：
        ///   某个环境在 2026-01-05 购买了3个月个人版(到期时间: 2026-04-05)，则他可以在以下3个周期内，分别享有40000资源点的额度：
        ///   1. 2026-01-05 ~ 2026-02-05 23:59:59
        ///   2. 2026-02-06 ~ 2026-03-05 23:59:59
        ///   3. 2026-03-06 ~ 2026-04-05 23:59:59
        /// 
        /// 本接口，用于获取环境当前属于哪个计费周期内。
        /// </summary>
        /// <param name="req"><see cref="DescribeEnvAccountCircleRequest"/></param>
        /// <returns><see cref="DescribeEnvAccountCircleResponse"/></returns>
        public DescribeEnvAccountCircleResponse DescribeEnvAccountCircleSync(DescribeEnvAccountCircleRequest req)
        {
            return InternalRequestAsync<DescribeEnvAccountCircleResponse>(req, "DescribeEnvAccountCircle")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询环境详细信息
        /// </summary>
        /// <param name="req"><see cref="DescribeEnvInfoRequest"/></param>
        /// <returns><see cref="DescribeEnvInfoResponse"/></returns>
        public Task<DescribeEnvInfoResponse> DescribeEnvInfo(DescribeEnvInfoRequest req)
        {
            return InternalRequestAsync<DescribeEnvInfoResponse>(req, "DescribeEnvInfo");
        }

        /// <summary>
        /// 查询环境详细信息
        /// </summary>
        /// <param name="req"><see cref="DescribeEnvInfoRequest"/></param>
        /// <returns><see cref="DescribeEnvInfoResponse"/></returns>
        public DescribeEnvInfoResponse DescribeEnvInfoSync(DescribeEnvInfoRequest req)
        {
            return InternalRequestAsync<DescribeEnvInfoResponse>(req, "DescribeEnvInfo")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询环境个数上限
        /// </summary>
        /// <param name="req"><see cref="DescribeEnvLimitRequest"/></param>
        /// <returns><see cref="DescribeEnvLimitResponse"/></returns>
        public Task<DescribeEnvLimitResponse> DescribeEnvLimit(DescribeEnvLimitRequest req)
        {
            return InternalRequestAsync<DescribeEnvLimitResponse>(req, "DescribeEnvLimit");
        }

        /// <summary>
        /// 查询环境个数上限
        /// </summary>
        /// <param name="req"><see cref="DescribeEnvLimitRequest"/></param>
        /// <returns><see cref="DescribeEnvLimitResponse"/></returns>
        public DescribeEnvLimitResponse DescribeEnvLimitSync(DescribeEnvLimitRequest req)
        {
            return InternalRequestAsync<DescribeEnvLimitResponse>(req, "DescribeEnvLimit")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取可售卖的新套餐列表，含详情，如果传了PackageId，则只获取指定套餐详情
        /// </summary>
        /// <param name="req"><see cref="DescribeEnvPlansRequest"/></param>
        /// <returns><see cref="DescribeEnvPlansResponse"/></returns>
        public Task<DescribeEnvPlansResponse> DescribeEnvPlans(DescribeEnvPlansRequest req)
        {
            return InternalRequestAsync<DescribeEnvPlansResponse>(req, "DescribeEnvPlans");
        }

        /// <summary>
        /// 获取可售卖的新套餐列表，含详情，如果传了PackageId，则只获取指定套餐详情
        /// </summary>
        /// <param name="req"><see cref="DescribeEnvPlansRequest"/></param>
        /// <returns><see cref="DescribeEnvPlansResponse"/></returns>
        public DescribeEnvPlansResponse DescribeEnvPlansSync(DescribeEnvPlansRequest req)
        {
            return InternalRequestAsync<DescribeEnvPlansResponse>(req, "DescribeEnvPlans")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取环境列表，含环境下的各个资源信息。尤其是各资源的唯一标识，是请求各资源的关键参数
        /// </summary>
        /// <param name="req"><see cref="DescribeEnvsRequest"/></param>
        /// <returns><see cref="DescribeEnvsResponse"/></returns>
        public Task<DescribeEnvsResponse> DescribeEnvs(DescribeEnvsRequest req)
        {
            return InternalRequestAsync<DescribeEnvsResponse>(req, "DescribeEnvs");
        }

        /// <summary>
        /// 获取环境列表，含环境下的各个资源信息。尤其是各资源的唯一标识，是请求各资源的关键参数
        /// </summary>
        /// <param name="req"><see cref="DescribeEnvsRequest"/></param>
        /// <returns><see cref="DescribeEnvsResponse"/></returns>
        public DescribeEnvsResponse DescribeEnvsSync(DescribeEnvsRequest req)
        {
            return InternalRequestAsync<DescribeEnvsResponse>(req, "DescribeEnvs")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询网关版本信息
        /// 暂不鉴权
        /// </summary>
        /// <param name="req"><see cref="DescribeGatewayVersionsRequest"/></param>
        /// <returns><see cref="DescribeGatewayVersionsResponse"/></returns>
        public Task<DescribeGatewayVersionsResponse> DescribeGatewayVersions(DescribeGatewayVersionsRequest req)
        {
            return InternalRequestAsync<DescribeGatewayVersionsResponse>(req, "DescribeGatewayVersions");
        }

        /// <summary>
        /// 查询网关版本信息
        /// 暂不鉴权
        /// </summary>
        /// <param name="req"><see cref="DescribeGatewayVersionsRequest"/></param>
        /// <returns><see cref="DescribeGatewayVersionsResponse"/></returns>
        public DescribeGatewayVersionsResponse DescribeGatewayVersionsSync(DescribeGatewayVersionsRequest req)
        {
            return InternalRequestAsync<DescribeGatewayVersionsResponse>(req, "DescribeGatewayVersions")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口DescribeHTTPServiceCachePurgeTask为只读查询，不修改任何缓存或环境资源，仅返回指定环境下域名缓存刷新任务的状态与时间等信息。通过PurgeHTTPServiceCache清除域名缓存后，可通过此接口传入任务id可查询清除任务状态、时间、缓存类型等信息。也可通过此接口查询历史任务记录。
        /// </summary>
        /// <param name="req"><see cref="DescribeHTTPServiceCachePurgeTaskRequest"/></param>
        /// <returns><see cref="DescribeHTTPServiceCachePurgeTaskResponse"/></returns>
        public Task<DescribeHTTPServiceCachePurgeTaskResponse> DescribeHTTPServiceCachePurgeTask(DescribeHTTPServiceCachePurgeTaskRequest req)
        {
            return InternalRequestAsync<DescribeHTTPServiceCachePurgeTaskResponse>(req, "DescribeHTTPServiceCachePurgeTask");
        }

        /// <summary>
        /// 本接口DescribeHTTPServiceCachePurgeTask为只读查询，不修改任何缓存或环境资源，仅返回指定环境下域名缓存刷新任务的状态与时间等信息。通过PurgeHTTPServiceCache清除域名缓存后，可通过此接口传入任务id可查询清除任务状态、时间、缓存类型等信息。也可通过此接口查询历史任务记录。
        /// </summary>
        /// <param name="req"><see cref="DescribeHTTPServiceCachePurgeTaskRequest"/></param>
        /// <returns><see cref="DescribeHTTPServiceCachePurgeTaskResponse"/></returns>
        public DescribeHTTPServiceCachePurgeTaskResponse DescribeHTTPServiceCachePurgeTaskSync(DescribeHTTPServiceCachePurgeTaskRequest req)
        {
            return InternalRequestAsync<DescribeHTTPServiceCachePurgeTaskResponse>(req, "DescribeHTTPServiceCachePurgeTask")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口DescribeHTTPServiceRoute用于查询环境下HTTP访问服务路由信息。可通过Filters过滤。如果不存在不会返回错误。HTTP访问服务提供了默认域名，通过本接口可直接获取默认域名。前置需已开通 HTTP 访问服务；调用CreateHTTPServiceRoute或者ModifyHTTPServiceRoute后可使用本接口查询创建或者修改结果
        /// </summary>
        /// <param name="req"><see cref="DescribeHTTPServiceRouteRequest"/></param>
        /// <returns><see cref="DescribeHTTPServiceRouteResponse"/></returns>
        public Task<DescribeHTTPServiceRouteResponse> DescribeHTTPServiceRoute(DescribeHTTPServiceRouteRequest req)
        {
            return InternalRequestAsync<DescribeHTTPServiceRouteResponse>(req, "DescribeHTTPServiceRoute");
        }

        /// <summary>
        /// 本接口DescribeHTTPServiceRoute用于查询环境下HTTP访问服务路由信息。可通过Filters过滤。如果不存在不会返回错误。HTTP访问服务提供了默认域名，通过本接口可直接获取默认域名。前置需已开通 HTTP 访问服务；调用CreateHTTPServiceRoute或者ModifyHTTPServiceRoute后可使用本接口查询创建或者修改结果
        /// </summary>
        /// <param name="req"><see cref="DescribeHTTPServiceRouteRequest"/></param>
        /// <returns><see cref="DescribeHTTPServiceRouteResponse"/></returns>
        public DescribeHTTPServiceRouteResponse DescribeHTTPServiceRouteSync(DescribeHTTPServiceRouteRequest req)
        {
            return InternalRequestAsync<DescribeHTTPServiceRouteResponse>(req, "DescribeHTTPServiceRoute")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询静态托管域名任务状态
        /// </summary>
        /// <param name="req"><see cref="DescribeHostingDomainTaskRequest"/></param>
        /// <returns><see cref="DescribeHostingDomainTaskResponse"/></returns>
        public Task<DescribeHostingDomainTaskResponse> DescribeHostingDomainTask(DescribeHostingDomainTaskRequest req)
        {
            return InternalRequestAsync<DescribeHostingDomainTaskResponse>(req, "DescribeHostingDomainTask");
        }

        /// <summary>
        /// 查询静态托管域名任务状态
        /// </summary>
        /// <param name="req"><see cref="DescribeHostingDomainTaskRequest"/></param>
        /// <returns><see cref="DescribeHostingDomainTaskResponse"/></returns>
        public DescribeHostingDomainTaskResponse DescribeHostingDomainTaskSync(DescribeHostingDomainTaskRequest req)
        {
            return InternalRequestAsync<DescribeHostingDomainTaskResponse>(req, "DescribeHostingDomainTask")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询指定云开发环境的登录策略配置。包括手机号短信登录、邮箱登录、用户名密码登录和匿名登录方式的开启状态，同时包含短信验证码发送通道、MFA 多因子认证和密码的更新策略。
        /// </summary>
        /// <param name="req"><see cref="DescribeLoginConfigRequest"/></param>
        /// <returns><see cref="DescribeLoginConfigResponse"/></returns>
        public Task<DescribeLoginConfigResponse> DescribeLoginConfig(DescribeLoginConfigRequest req)
        {
            return InternalRequestAsync<DescribeLoginConfigResponse>(req, "DescribeLoginConfig");
        }

        /// <summary>
        /// 查询指定云开发环境的登录策略配置。包括手机号短信登录、邮箱登录、用户名密码登录和匿名登录方式的开启状态，同时包含短信验证码发送通道、MFA 多因子认证和密码的更新策略。
        /// </summary>
        /// <param name="req"><see cref="DescribeLoginConfigRequest"/></param>
        /// <returns><see cref="DescribeLoginConfigResponse"/></returns>
        public DescribeLoginConfigResponse DescribeLoginConfigSync(DescribeLoginConfigRequest req)
        {
            return InternalRequestAsync<DescribeLoginConfigResponse>(req, "DescribeLoginConfig")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询云开发平台支持的托管类型 AI 模型列表。
        /// 
        /// 托管类型模型由云开发平台统一接入和管理，用户无需自行配置模型服务地址和访问密钥，开通后即可直接使用。返回结果按模型分组（Group）组织，包含各模型的规格参数（ModelSpec）和计费信息（ModelChargingInfo）。
        /// 
        /// 通常在以下场景中使用：
        /// 
        /// 开通托管模型前：通过本接口查询平台支持的托管模型及其规格，结合 [UpdateAIModel](https://cloud.tencent.com/document/product/876/131316) 接口完成模型配置。
        /// </summary>
        /// <param name="req"><see cref="DescribeManagedAIModelListRequest"/></param>
        /// <returns><see cref="DescribeManagedAIModelListResponse"/></returns>
        public Task<DescribeManagedAIModelListResponse> DescribeManagedAIModelList(DescribeManagedAIModelListRequest req)
        {
            return InternalRequestAsync<DescribeManagedAIModelListResponse>(req, "DescribeManagedAIModelList");
        }

        /// <summary>
        /// 查询云开发平台支持的托管类型 AI 模型列表。
        /// 
        /// 托管类型模型由云开发平台统一接入和管理，用户无需自行配置模型服务地址和访问密钥，开通后即可直接使用。返回结果按模型分组（Group）组织，包含各模型的规格参数（ModelSpec）和计费信息（ModelChargingInfo）。
        /// 
        /// 通常在以下场景中使用：
        /// 
        /// 开通托管模型前：通过本接口查询平台支持的托管模型及其规格，结合 [UpdateAIModel](https://cloud.tencent.com/document/product/876/131316) 接口完成模型配置。
        /// </summary>
        /// <param name="req"><see cref="DescribeManagedAIModelListRequest"/></param>
        /// <returns><see cref="DescribeManagedAIModelListResponse"/></returns>
        public DescribeManagedAIModelListResponse DescribeManagedAIModelListSync(DescribeManagedAIModelListRequest req)
        {
            return InternalRequestAsync<DescribeManagedAIModelListResponse>(req, "DescribeManagedAIModelList")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（DescribeMySQLClusterDetail）查询Mysql集群信息。
        /// 
        /// 调用该接口前需要先查询Mysql是否开通，可通过 [DescribeCreateMySQLResult ](https://cloud.tencent.com/document/api/876/128185) 查询，只有已开通的才能查到集群信息，Mysql开通成功后，可通过接口设置数据库账号相关功能包括但不限于【创建账号、删除账号、查询可授权权限列表、查询账号已有权限、修改主机、修改配置、修改账号库表权限】、集群操作相关【查询集群参数、修改集群参数】，连接设置相关【关闭外网、开通外网、查询集群信息】，备份回档相关【创建手动回档、删除手动回档、修改自动备份配置信息、查询备份文件列表、集群回档、查询任务列表、获取table列表、获取集群数据库列表、查询备份下载地址】，相关功能接口文档：[TDSQL-C MySQL API文档](https://cloud.tencent.com/document/product/1003/48106)，可以通过 [RunSql](https://cloud.tencent.com/document/api/876/127880) 接口来执行 MySql 命令，比如创建表格、插入数据、删除表格等 MySql 命令。
        /// </summary>
        /// <param name="req"><see cref="DescribeMySQLClusterDetailRequest"/></param>
        /// <returns><see cref="DescribeMySQLClusterDetailResponse"/></returns>
        public Task<DescribeMySQLClusterDetailResponse> DescribeMySQLClusterDetail(DescribeMySQLClusterDetailRequest req)
        {
            return InternalRequestAsync<DescribeMySQLClusterDetailResponse>(req, "DescribeMySQLClusterDetail");
        }

        /// <summary>
        /// 本接口（DescribeMySQLClusterDetail）查询Mysql集群信息。
        /// 
        /// 调用该接口前需要先查询Mysql是否开通，可通过 [DescribeCreateMySQLResult ](https://cloud.tencent.com/document/api/876/128185) 查询，只有已开通的才能查到集群信息，Mysql开通成功后，可通过接口设置数据库账号相关功能包括但不限于【创建账号、删除账号、查询可授权权限列表、查询账号已有权限、修改主机、修改配置、修改账号库表权限】、集群操作相关【查询集群参数、修改集群参数】，连接设置相关【关闭外网、开通外网、查询集群信息】，备份回档相关【创建手动回档、删除手动回档、修改自动备份配置信息、查询备份文件列表、集群回档、查询任务列表、获取table列表、获取集群数据库列表、查询备份下载地址】，相关功能接口文档：[TDSQL-C MySQL API文档](https://cloud.tencent.com/document/product/1003/48106)，可以通过 [RunSql](https://cloud.tencent.com/document/api/876/127880) 接口来执行 MySql 命令，比如创建表格、插入数据、删除表格等 MySql 命令。
        /// </summary>
        /// <param name="req"><see cref="DescribeMySQLClusterDetailRequest"/></param>
        /// <returns><see cref="DescribeMySQLClusterDetailResponse"/></returns>
        public DescribeMySQLClusterDetailResponse DescribeMySQLClusterDetailSync(DescribeMySQLClusterDetailRequest req)
        {
            return InternalRequestAsync<DescribeMySQLClusterDetailResponse>(req, "DescribeMySQLClusterDetail")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（DescribeMySQLTaskStatus）用于查询Mysql任务状态。
        /// </summary>
        /// <param name="req"><see cref="DescribeMySQLTaskStatusRequest"/></param>
        /// <returns><see cref="DescribeMySQLTaskStatusResponse"/></returns>
        public Task<DescribeMySQLTaskStatusResponse> DescribeMySQLTaskStatus(DescribeMySQLTaskStatusRequest req)
        {
            return InternalRequestAsync<DescribeMySQLTaskStatusResponse>(req, "DescribeMySQLTaskStatus");
        }

        /// <summary>
        /// 本接口（DescribeMySQLTaskStatus）用于查询Mysql任务状态。
        /// </summary>
        /// <param name="req"><see cref="DescribeMySQLTaskStatusRequest"/></param>
        /// <returns><see cref="DescribeMySQLTaskStatusResponse"/></returns>
        public DescribeMySQLTaskStatusResponse DescribeMySQLTaskStatusSync(DescribeMySQLTaskStatusRequest req)
        {
            return InternalRequestAsync<DescribeMySQLTaskStatusResponse>(req, "DescribeMySQLTaskStatus")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询 Realtime 配置信息，包括冻结状态，连接数量、消息频率、消息大小等设置
        /// </summary>
        /// <param name="req"><see cref="DescribePGRealtimeSettingsRequest"/></param>
        /// <returns><see cref="DescribePGRealtimeSettingsResponse"/></returns>
        public Task<DescribePGRealtimeSettingsResponse> DescribePGRealtimeSettings(DescribePGRealtimeSettingsRequest req)
        {
            return InternalRequestAsync<DescribePGRealtimeSettingsResponse>(req, "DescribePGRealtimeSettings");
        }

        /// <summary>
        /// 查询 Realtime 配置信息，包括冻结状态，连接数量、消息频率、消息大小等设置
        /// </summary>
        /// <param name="req"><see cref="DescribePGRealtimeSettingsRequest"/></param>
        /// <returns><see cref="DescribePGRealtimeSettingsResponse"/></returns>
        public DescribePGRealtimeSettingsResponse DescribePGRealtimeSettingsSync(DescribePGRealtimeSettingsRequest req)
        {
            return InternalRequestAsync<DescribePGRealtimeSettingsResponse>(req, "DescribePGRealtimeSettings")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（DescribePGUserMigration）用于查询目标环境指定 migration 详情。
        /// </summary>
        /// <param name="req"><see cref="DescribePGUserMigrationRequest"/></param>
        /// <returns><see cref="DescribePGUserMigrationResponse"/></returns>
        public Task<DescribePGUserMigrationResponse> DescribePGUserMigration(DescribePGUserMigrationRequest req)
        {
            return InternalRequestAsync<DescribePGUserMigrationResponse>(req, "DescribePGUserMigration");
        }

        /// <summary>
        /// 本接口（DescribePGUserMigration）用于查询目标环境指定 migration 详情。
        /// </summary>
        /// <param name="req"><see cref="DescribePGUserMigrationRequest"/></param>
        /// <returns><see cref="DescribePGUserMigrationResponse"/></returns>
        public DescribePGUserMigrationResponse DescribePGUserMigrationSync(DescribePGUserMigrationRequest req)
        {
            return InternalRequestAsync<DescribePGUserMigrationResponse>(req, "DescribePGUserMigration")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询平台版资源计费周期。
        /// 云开发平台版资源点都是按月结算的，每个月都有一定的抵扣额度。
        /// 
        /// 例如：
        ///   某个平台版在 2026-01-05 购买了3个月(到期时间: 2026-04-05)，则他可以在以下3个周期内，分别享有40000资源点的额度：
        ///   1. 2026-01-05 ~ 2026-02-05 23:59:59
        ///   2. 2026-02-06 ~ 2026-03-05 23:59:59
        ///   3. 2026-03-06 ~ 2026-04-05 23:59:59
        /// 
        /// 本接口，用于获取平台版当前属于哪个计费周期内。
        /// 
        /// 影响范围：只读查询，不影响平台版资源
        /// 使用场景：控制台资源用量页面/API 主动查询当前计费周期等
        /// </summary>
        /// <param name="req"><see cref="DescribePlatformAccountCircleRequest"/></param>
        /// <returns><see cref="DescribePlatformAccountCircleResponse"/></returns>
        public Task<DescribePlatformAccountCircleResponse> DescribePlatformAccountCircle(DescribePlatformAccountCircleRequest req)
        {
            return InternalRequestAsync<DescribePlatformAccountCircleResponse>(req, "DescribePlatformAccountCircle");
        }

        /// <summary>
        /// 查询平台版资源计费周期。
        /// 云开发平台版资源点都是按月结算的，每个月都有一定的抵扣额度。
        /// 
        /// 例如：
        ///   某个平台版在 2026-01-05 购买了3个月(到期时间: 2026-04-05)，则他可以在以下3个周期内，分别享有40000资源点的额度：
        ///   1. 2026-01-05 ~ 2026-02-05 23:59:59
        ///   2. 2026-02-06 ~ 2026-03-05 23:59:59
        ///   3. 2026-03-06 ~ 2026-04-05 23:59:59
        /// 
        /// 本接口，用于获取平台版当前属于哪个计费周期内。
        /// 
        /// 影响范围：只读查询，不影响平台版资源
        /// 使用场景：控制台资源用量页面/API 主动查询当前计费周期等
        /// </summary>
        /// <param name="req"><see cref="DescribePlatformAccountCircleRequest"/></param>
        /// <returns><see cref="DescribePlatformAccountCircleResponse"/></returns>
        public DescribePlatformAccountCircleResponse DescribePlatformAccountCircleSync(DescribePlatformAccountCircleRequest req)
        {
            return InternalRequestAsync<DescribePlatformAccountCircleResponse>(req, "DescribePlatformAccountCircle")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询平台版本资源点模式下的资源点用量
        /// </summary>
        /// <param name="req"><see cref="DescribePlatformCreditsUsageRequest"/></param>
        /// <returns><see cref="DescribePlatformCreditsUsageResponse"/></returns>
        public Task<DescribePlatformCreditsUsageResponse> DescribePlatformCreditsUsage(DescribePlatformCreditsUsageRequest req)
        {
            return InternalRequestAsync<DescribePlatformCreditsUsageResponse>(req, "DescribePlatformCreditsUsage");
        }

        /// <summary>
        /// 查询平台版本资源点模式下的资源点用量
        /// </summary>
        /// <param name="req"><see cref="DescribePlatformCreditsUsageRequest"/></param>
        /// <returns><see cref="DescribePlatformCreditsUsageResponse"/></returns>
        public DescribePlatformCreditsUsageResponse DescribePlatformCreditsUsageSync(DescribePlatformCreditsUsageRequest req)
        {
            return InternalRequestAsync<DescribePlatformCreditsUsageResponse>(req, "DescribePlatformCreditsUsage")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询平台版资源点模式下的资源点用量及原始用量明细
        /// </summary>
        /// <param name="req"><see cref="DescribePlatformCreditsUsageDetailRequest"/></param>
        /// <returns><see cref="DescribePlatformCreditsUsageDetailResponse"/></returns>
        public Task<DescribePlatformCreditsUsageDetailResponse> DescribePlatformCreditsUsageDetail(DescribePlatformCreditsUsageDetailRequest req)
        {
            return InternalRequestAsync<DescribePlatformCreditsUsageDetailResponse>(req, "DescribePlatformCreditsUsageDetail");
        }

        /// <summary>
        /// 查询平台版资源点模式下的资源点用量及原始用量明细
        /// </summary>
        /// <param name="req"><see cref="DescribePlatformCreditsUsageDetailRequest"/></param>
        /// <returns><see cref="DescribePlatformCreditsUsageDetailResponse"/></returns>
        public DescribePlatformCreditsUsageDetailResponse DescribePlatformCreditsUsageDetailSync(DescribePlatformCreditsUsageDetailRequest req)
        {
            return InternalRequestAsync<DescribePlatformCreditsUsageDetailResponse>(req, "DescribePlatformCreditsUsageDetail")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询指定平台版（云开发）环境的资源使用情况。支持指定查询时间范围（起始/结束日期），按资源类型返回各资源指标的用量及用量明细（按天）。
        /// 用量信息包含：
        /// 资源点用量（Credits）：该指标/资源折算后的计费资源点数；
        /// 原始用量值（UsageValue）：如流量、调用次数、容量等实际用量；
        /// 原始用量单位（UsageUnit）：如次、Byte、MB、GBs、核秒、QPS 等；
        /// 按天用量明细（DailyUsageList）：包含每天日期、当日用量值及当日资源点。
        /// 影响范围 只读查询，不改变任何资源状态。
        /// 使用场景 控制台「用量」页面 / 开放 API 查询平台版环境用量。
        /// **数据实时性说明** 本接口返回的是已结算用量，并非秒级实时监控数据，各指标的更新粒度与数据延迟如下：
        /// 存储容量类指标（如 Capacity、EnvAllocatedCapacity、Storage）按"自然日"统计，通常在次日凌晨完成前一日核算后才刷新；查询当日的值往往还未最终结算或显示为预估/0，需次日才能查询到完整数据。
        /// 计算与调用类指标（如 Invocation、ReadRequests、WriteRequests、MemoryUse、Ccu、CPU、Mem 等）按小时聚合，隔天进行计算落库；查询范围的汇总值可能包含当日实时累计，而按天明细只包含已结算的历史完整日。
        /// 流量类指标（如 Flux、Outflow、CDN/CI 流量等）中，云存储、CDN 流量多按天结算，云函数外网出流量按小时，均存在最多约 1 天的对账延迟。
        /// 资源点（Credits）不是独立实时计数，而是由原始用量按 CreditsScale 换算而来，折算随底层原始指标一起更新；免费额度内的消耗通常显示为 0。
        /// 按天用量明细（DailyUsageList）只返回已结算的完整日数据，当前进行中的当日一般不会完整出现在列表中；而指标层级的汇总字段 UsageValue 可能已包含当日实时累计，二者统计口径不同，不能简单相加比对。
        /// </summary>
        /// <param name="req"><see cref="DescribePlatformEnvUsageRequest"/></param>
        /// <returns><see cref="DescribePlatformEnvUsageResponse"/></returns>
        public Task<DescribePlatformEnvUsageResponse> DescribePlatformEnvUsage(DescribePlatformEnvUsageRequest req)
        {
            return InternalRequestAsync<DescribePlatformEnvUsageResponse>(req, "DescribePlatformEnvUsage");
        }

        /// <summary>
        /// 查询指定平台版（云开发）环境的资源使用情况。支持指定查询时间范围（起始/结束日期），按资源类型返回各资源指标的用量及用量明细（按天）。
        /// 用量信息包含：
        /// 资源点用量（Credits）：该指标/资源折算后的计费资源点数；
        /// 原始用量值（UsageValue）：如流量、调用次数、容量等实际用量；
        /// 原始用量单位（UsageUnit）：如次、Byte、MB、GBs、核秒、QPS 等；
        /// 按天用量明细（DailyUsageList）：包含每天日期、当日用量值及当日资源点。
        /// 影响范围 只读查询，不改变任何资源状态。
        /// 使用场景 控制台「用量」页面 / 开放 API 查询平台版环境用量。
        /// **数据实时性说明** 本接口返回的是已结算用量，并非秒级实时监控数据，各指标的更新粒度与数据延迟如下：
        /// 存储容量类指标（如 Capacity、EnvAllocatedCapacity、Storage）按"自然日"统计，通常在次日凌晨完成前一日核算后才刷新；查询当日的值往往还未最终结算或显示为预估/0，需次日才能查询到完整数据。
        /// 计算与调用类指标（如 Invocation、ReadRequests、WriteRequests、MemoryUse、Ccu、CPU、Mem 等）按小时聚合，隔天进行计算落库；查询范围的汇总值可能包含当日实时累计，而按天明细只包含已结算的历史完整日。
        /// 流量类指标（如 Flux、Outflow、CDN/CI 流量等）中，云存储、CDN 流量多按天结算，云函数外网出流量按小时，均存在最多约 1 天的对账延迟。
        /// 资源点（Credits）不是独立实时计数，而是由原始用量按 CreditsScale 换算而来，折算随底层原始指标一起更新；免费额度内的消耗通常显示为 0。
        /// 按天用量明细（DailyUsageList）只返回已结算的完整日数据，当前进行中的当日一般不会完整出现在列表中；而指标层级的汇总字段 UsageValue 可能已包含当日实时累计，二者统计口径不同，不能简单相加比对。
        /// </summary>
        /// <param name="req"><see cref="DescribePlatformEnvUsageRequest"/></param>
        /// <returns><see cref="DescribePlatformEnvUsageResponse"/></returns>
        public DescribePlatformEnvUsageResponse DescribePlatformEnvUsageSync(DescribePlatformEnvUsageRequest req)
        {
            return InternalRequestAsync<DescribePlatformEnvUsageResponse>(req, "DescribePlatformEnvUsage")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口DescribePlatformHTTPServiceCachePurgeTask为只读查询，不修改任何缓存或平台资源，仅返回指定平台下域名缓存刷新任务的状态与时间等信息。通过PurgePlatformHTTPServiceCache清除域名缓存后，可通过此接口传入任务id可查询清除任务状态、时间、缓存类型等信息。也可通过此接口查询历史任务记录。
        /// </summary>
        /// <param name="req"><see cref="DescribePlatformHTTPServiceCachePurgeTaskRequest"/></param>
        /// <returns><see cref="DescribePlatformHTTPServiceCachePurgeTaskResponse"/></returns>
        public Task<DescribePlatformHTTPServiceCachePurgeTaskResponse> DescribePlatformHTTPServiceCachePurgeTask(DescribePlatformHTTPServiceCachePurgeTaskRequest req)
        {
            return InternalRequestAsync<DescribePlatformHTTPServiceCachePurgeTaskResponse>(req, "DescribePlatformHTTPServiceCachePurgeTask");
        }

        /// <summary>
        /// 本接口DescribePlatformHTTPServiceCachePurgeTask为只读查询，不修改任何缓存或平台资源，仅返回指定平台下域名缓存刷新任务的状态与时间等信息。通过PurgePlatformHTTPServiceCache清除域名缓存后，可通过此接口传入任务id可查询清除任务状态、时间、缓存类型等信息。也可通过此接口查询历史任务记录。
        /// </summary>
        /// <param name="req"><see cref="DescribePlatformHTTPServiceCachePurgeTaskRequest"/></param>
        /// <returns><see cref="DescribePlatformHTTPServiceCachePurgeTaskResponse"/></returns>
        public DescribePlatformHTTPServiceCachePurgeTaskResponse DescribePlatformHTTPServiceCachePurgeTaskSync(DescribePlatformHTTPServiceCachePurgeTaskRequest req)
        {
            return InternalRequestAsync<DescribePlatformHTTPServiceCachePurgeTaskResponse>(req, "DescribePlatformHTTPServiceCachePurgeTask")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口DescribeHTTPServiceRoute用于查询平台版下HTTP访问服务路由信息。可通过Filters过滤。如果不存在不会返回错误。HTTP访问服务提供了默认域名，通过本接口可直接获取默认域名。前置需已开通 HTTP 访问服务；调用CreateHTTPServiceRoute或者ModifyHTTPServiceRoute后可使用本接口查询创建或者修改结果
        /// </summary>
        /// <param name="req"><see cref="DescribePlatformHTTPServiceRouteRequest"/></param>
        /// <returns><see cref="DescribePlatformHTTPServiceRouteResponse"/></returns>
        public Task<DescribePlatformHTTPServiceRouteResponse> DescribePlatformHTTPServiceRoute(DescribePlatformHTTPServiceRouteRequest req)
        {
            return InternalRequestAsync<DescribePlatformHTTPServiceRouteResponse>(req, "DescribePlatformHTTPServiceRoute");
        }

        /// <summary>
        /// 本接口DescribeHTTPServiceRoute用于查询平台版下HTTP访问服务路由信息。可通过Filters过滤。如果不存在不会返回错误。HTTP访问服务提供了默认域名，通过本接口可直接获取默认域名。前置需已开通 HTTP 访问服务；调用CreateHTTPServiceRoute或者ModifyHTTPServiceRoute后可使用本接口查询创建或者修改结果
        /// </summary>
        /// <param name="req"><see cref="DescribePlatformHTTPServiceRouteRequest"/></param>
        /// <returns><see cref="DescribePlatformHTTPServiceRouteResponse"/></returns>
        public DescribePlatformHTTPServiceRouteResponse DescribePlatformHTTPServiceRouteSync(DescribePlatformHTTPServiceRouteRequest req)
        {
            return InternalRequestAsync<DescribePlatformHTTPServiceRouteResponse>(req, "DescribePlatformHTTPServiceRoute")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询平台版资源信息列表，返回信息包括
        /// 
        /// 1.平台版基础信息如资源id，所属地域等;
        /// 2.计费相关信息如：购买/过期时间，资源规格，计费状态等; 
        /// 3.底层资源信息如：存储，日志，静态托管等资源信息等;
        /// 
        /// 入参支持platformIds，可查询指定平台版套餐信息
        /// 
        /// 影响范围：查询接口，返回当前用户账号下平台版资源信息
        /// 使用场景：控制台展示平台版套餐信息/查平台版资源详情/资源状态
        /// </summary>
        /// <param name="req"><see cref="DescribePlatformsRequest"/></param>
        /// <returns><see cref="DescribePlatformsResponse"/></returns>
        public Task<DescribePlatformsResponse> DescribePlatforms(DescribePlatformsRequest req)
        {
            return InternalRequestAsync<DescribePlatformsResponse>(req, "DescribePlatforms");
        }

        /// <summary>
        /// 查询平台版资源信息列表，返回信息包括
        /// 
        /// 1.平台版基础信息如资源id，所属地域等;
        /// 2.计费相关信息如：购买/过期时间，资源规格，计费状态等; 
        /// 3.底层资源信息如：存储，日志，静态托管等资源信息等;
        /// 
        /// 入参支持platformIds，可查询指定平台版套餐信息
        /// 
        /// 影响范围：查询接口，返回当前用户账号下平台版资源信息
        /// 使用场景：控制台展示平台版套餐信息/查平台版资源详情/资源状态
        /// </summary>
        /// <param name="req"><see cref="DescribePlatformsRequest"/></param>
        /// <returns><see cref="DescribePlatformsResponse"/></returns>
        public DescribePlatformsResponse DescribePlatformsSync(DescribePlatformsRequest req)
        {
            return InternalRequestAsync<DescribePlatformsResponse>(req, "DescribePlatforms")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询指定指标的配额使用量
        /// </summary>
        /// <param name="req"><see cref="DescribeQuotaDataRequest"/></param>
        /// <returns><see cref="DescribeQuotaDataResponse"/></returns>
        public Task<DescribeQuotaDataResponse> DescribeQuotaData(DescribeQuotaDataRequest req)
        {
            return InternalRequestAsync<DescribeQuotaDataResponse>(req, "DescribeQuotaData");
        }

        /// <summary>
        /// 查询指定指标的配额使用量
        /// </summary>
        /// <param name="req"><see cref="DescribeQuotaDataRequest"/></param>
        /// <returns><see cref="DescribeQuotaDataResponse"/></returns>
        public DescribeQuotaDataResponse DescribeQuotaDataSync(DescribeQuotaDataRequest req)
        {
            return InternalRequestAsync<DescribeQuotaDataResponse>(req, "DescribeQuotaData")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询资源基础权限。
        /// 
        /// 查询云函数、云存储和数据库表的基础权限配置。支持单个资源查询和批量查询。
        /// </summary>
        /// <param name="req"><see cref="DescribeResourcePermissionRequest"/></param>
        /// <returns><see cref="DescribeResourcePermissionResponse"/></returns>
        public Task<DescribeResourcePermissionResponse> DescribeResourcePermission(DescribeResourcePermissionRequest req)
        {
            return InternalRequestAsync<DescribeResourcePermissionResponse>(req, "DescribeResourcePermission");
        }

        /// <summary>
        /// 查询资源基础权限。
        /// 
        /// 查询云函数、云存储和数据库表的基础权限配置。支持单个资源查询和批量查询。
        /// </summary>
        /// <param name="req"><see cref="DescribeResourcePermissionRequest"/></param>
        /// <returns><see cref="DescribeResourcePermissionResponse"/></returns>
        public DescribeResourcePermissionResponse DescribeResourcePermissionSync(DescribeResourcePermissionRequest req)
        {
            return InternalRequestAsync<DescribeResourcePermissionResponse>(req, "DescribeResourcePermission")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询数据库安全规则。
        /// 安全规则，用于控制C端用户的访问权限。详见 [安全规则介绍](https://cloud.tencent.com/document/product/876/123478) 。
        /// </summary>
        /// <param name="req"><see cref="DescribeSafeRuleRequest"/></param>
        /// <returns><see cref="DescribeSafeRuleResponse"/></returns>
        public Task<DescribeSafeRuleResponse> DescribeSafeRule(DescribeSafeRuleRequest req)
        {
            return InternalRequestAsync<DescribeSafeRuleResponse>(req, "DescribeSafeRule");
        }

        /// <summary>
        /// 查询数据库安全规则。
        /// 安全规则，用于控制C端用户的访问权限。详见 [安全规则介绍](https://cloud.tencent.com/document/product/876/123478) 。
        /// </summary>
        /// <param name="req"><see cref="DescribeSafeRuleRequest"/></param>
        /// <returns><see cref="DescribeSafeRuleResponse"/></returns>
        public DescribeSafeRuleResponse DescribeSafeRuleSync(DescribeSafeRuleRequest req)
        {
            return InternalRequestAsync<DescribeSafeRuleResponse>(req, "DescribeSafeRule")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查看当前环境下静态托管资源信息，根据返回结果判断静态资源的状态
        /// </summary>
        /// <param name="req"><see cref="DescribeStaticStoreRequest"/></param>
        /// <returns><see cref="DescribeStaticStoreResponse"/></returns>
        public Task<DescribeStaticStoreResponse> DescribeStaticStore(DescribeStaticStoreRequest req)
        {
            return InternalRequestAsync<DescribeStaticStoreResponse>(req, "DescribeStaticStore");
        }

        /// <summary>
        /// 查看当前环境下静态托管资源信息，根据返回结果判断静态资源的状态
        /// </summary>
        /// <param name="req"><see cref="DescribeStaticStoreRequest"/></param>
        /// <returns><see cref="DescribeStaticStoreResponse"/></returns>
        public DescribeStaticStoreResponse DescribeStaticStoreSync(DescribeStaticStoreRequest req)
        {
            return InternalRequestAsync<DescribeStaticStoreResponse>(req, "DescribeStaticStore")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（DescribeTable）用于查询文档型数据库表的相关信息，包括索引等信息。
        /// 
        /// 接口入参中的 Tag 为文档型数据库的实例 Id，可以通过 [DescribeEnvs](https://cloud.tencent.com/document/api/876/34820) 接口返回的 EnvList[0].Databases[0].InstanceId 获取。
        /// </summary>
        /// <param name="req"><see cref="DescribeTableRequest"/></param>
        /// <returns><see cref="DescribeTableResponse"/></returns>
        public Task<DescribeTableResponse> DescribeTable(DescribeTableRequest req)
        {
            return InternalRequestAsync<DescribeTableResponse>(req, "DescribeTable");
        }

        /// <summary>
        /// 本接口（DescribeTable）用于查询文档型数据库表的相关信息，包括索引等信息。
        /// 
        /// 接口入参中的 Tag 为文档型数据库的实例 Id，可以通过 [DescribeEnvs](https://cloud.tencent.com/document/api/876/34820) 接口返回的 EnvList[0].Databases[0].InstanceId 获取。
        /// </summary>
        /// <param name="req"><see cref="DescribeTableRequest"/></param>
        /// <returns><see cref="DescribeTableResponse"/></returns>
        public DescribeTableResponse DescribeTableSync(DescribeTableRequest req)
        {
            return InternalRequestAsync<DescribeTableResponse>(req, "DescribeTable")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口(DescribeTables)用于查询文档型数据库所有表信息，包括表名、表中数据条数、表中数据量、索引个数及索引的大小等。
        /// </summary>
        /// <param name="req"><see cref="DescribeTablesRequest"/></param>
        /// <returns><see cref="DescribeTablesResponse"/></returns>
        public Task<DescribeTablesResponse> DescribeTables(DescribeTablesRequest req)
        {
            return InternalRequestAsync<DescribeTablesResponse>(req, "DescribeTables");
        }

        /// <summary>
        /// 本接口(DescribeTables)用于查询文档型数据库所有表信息，包括表名、表中数据条数、表中数据量、索引个数及索引的大小等。
        /// </summary>
        /// <param name="req"><see cref="DescribeTablesRequest"/></param>
        /// <returns><see cref="DescribeTablesResponse"/></returns>
        public DescribeTablesResponse DescribeTablesSync(DescribeTablesRequest req)
        {
            return InternalRequestAsync<DescribeTablesResponse>(req, "DescribeTables")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（DescribeTaskResult）用于查询任务结果。
        /// </summary>
        /// <param name="req"><see cref="DescribeTaskResultRequest"/></param>
        /// <returns><see cref="DescribeTaskResultResponse"/></returns>
        public Task<DescribeTaskResultResponse> DescribeTaskResult(DescribeTaskResultRequest req)
        {
            return InternalRequestAsync<DescribeTaskResultResponse>(req, "DescribeTaskResult");
        }

        /// <summary>
        /// 本接口（DescribeTaskResult）用于查询任务结果。
        /// </summary>
        /// <param name="req"><see cref="DescribeTaskResultRequest"/></param>
        /// <returns><see cref="DescribeTaskResultResponse"/></returns>
        public DescribeTaskResultResponse DescribeTaskResultSync(DescribeTaskResultRequest req)
        {
            return InternalRequestAsync<DescribeTaskResultResponse>(req, "DescribeTaskResult")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询tcb用户列表
        /// </summary>
        /// <param name="req"><see cref="DescribeUserListRequest"/></param>
        /// <returns><see cref="DescribeUserListResponse"/></returns>
        public Task<DescribeUserListResponse> DescribeUserList(DescribeUserListRequest req)
        {
            return InternalRequestAsync<DescribeUserListResponse>(req, "DescribeUserList");
        }

        /// <summary>
        /// 查询tcb用户列表
        /// </summary>
        /// <param name="req"><see cref="DescribeUserListRequest"/></param>
        /// <returns><see cref="DescribeUserListResponse"/></returns>
        public DescribeUserListResponse DescribeUserListSync(DescribeUserListRequest req)
        {
            return InternalRequestAsync<DescribeUserListResponse>(req, "DescribeUserList")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口用于销毁云开发环境。
        /// 云开发环境遵循腾讯云包年包月预付费产品生命周期，因此环境销毁需要分两步：
        /// 1. 资源退费。此时会根据当前环境剩余有效期，自动退还相关费用(代金券不退)。退款后，环境进入隔离期。
        /// 2. 环境删除。环境在进入隔离期后15天会自动删除。也可以通过本接口，指定 IsForce=true 来强制删除隔离期环境。
        /// 
        /// **注意**⚠️
        ///   1. 环境退费后进入隔离期，则所有资源均无法访问，控制台无法操作和管理。
        ///   2. 环境被彻底删除后，所有数据均无法找回。请谨慎操作。
        /// 
        /// 可以通过接口 [tcb:DescribeBillingInfo](https://cloud.tencent.com/document/product/876/94390) 查询环境计费状态。
        /// </summary>
        /// <param name="req"><see cref="DestroyEnvRequest"/></param>
        /// <returns><see cref="DestroyEnvResponse"/></returns>
        public Task<DestroyEnvResponse> DestroyEnv(DestroyEnvRequest req)
        {
            return InternalRequestAsync<DestroyEnvResponse>(req, "DestroyEnv");
        }

        /// <summary>
        /// 本接口用于销毁云开发环境。
        /// 云开发环境遵循腾讯云包年包月预付费产品生命周期，因此环境销毁需要分两步：
        /// 1. 资源退费。此时会根据当前环境剩余有效期，自动退还相关费用(代金券不退)。退款后，环境进入隔离期。
        /// 2. 环境删除。环境在进入隔离期后15天会自动删除。也可以通过本接口，指定 IsForce=true 来强制删除隔离期环境。
        /// 
        /// **注意**⚠️
        ///   1. 环境退费后进入隔离期，则所有资源均无法访问，控制台无法操作和管理。
        ///   2. 环境被彻底删除后，所有数据均无法找回。请谨慎操作。
        /// 
        /// 可以通过接口 [tcb:DescribeBillingInfo](https://cloud.tencent.com/document/product/876/94390) 查询环境计费状态。
        /// </summary>
        /// <param name="req"><see cref="DestroyEnvRequest"/></param>
        /// <returns><see cref="DestroyEnvResponse"/></returns>
        public DestroyEnvResponse DestroyEnvSync(DestroyEnvRequest req)
        {
            return InternalRequestAsync<DestroyEnvResponse>(req, "DestroyEnv")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（DestroyMySQL）用于销毁Mysql。
        /// 
        /// 销毁后可以通过 [DescribeMySQLTaskStatus](https://cloud.tencent.com/document/api/876/128183) 接口查询销毁结果，如果 `Response.Data. Status = FAILED ` 表示销毁失败，可以重新调用销毁接口重试。
        /// </summary>
        /// <param name="req"><see cref="DestroyMySQLRequest"/></param>
        /// <returns><see cref="DestroyMySQLResponse"/></returns>
        public Task<DestroyMySQLResponse> DestroyMySQL(DestroyMySQLRequest req)
        {
            return InternalRequestAsync<DestroyMySQLResponse>(req, "DestroyMySQL");
        }

        /// <summary>
        /// 本接口（DestroyMySQL）用于销毁Mysql。
        /// 
        /// 销毁后可以通过 [DescribeMySQLTaskStatus](https://cloud.tencent.com/document/api/876/128183) 接口查询销毁结果，如果 `Response.Data. Status = FAILED ` 表示销毁失败，可以重新调用销毁接口重试。
        /// </summary>
        /// <param name="req"><see cref="DestroyMySQLRequest"/></param>
        /// <returns><see cref="DestroyMySQLResponse"/></returns>
        public DestroyMySQLResponse DestroyMySQLSync(DestroyMySQLRequest req)
        {
            return InternalRequestAsync<DestroyMySQLResponse>(req, "DestroyMySQL")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 用户可以调用本接口，删除平台版套餐下的指定平台版环境。
        /// </summary>
        /// <param name="req"><see cref="DestroyPlatformEnvRequest"/></param>
        /// <returns><see cref="DestroyPlatformEnvResponse"/></returns>
        public Task<DestroyPlatformEnvResponse> DestroyPlatformEnv(DestroyPlatformEnvRequest req)
        {
            return InternalRequestAsync<DestroyPlatformEnvResponse>(req, "DestroyPlatformEnv");
        }

        /// <summary>
        /// 用户可以调用本接口，删除平台版套餐下的指定平台版环境。
        /// </summary>
        /// <param name="req"><see cref="DestroyPlatformEnvRequest"/></param>
        /// <returns><see cref="DestroyPlatformEnvResponse"/></returns>
        public DestroyPlatformEnvResponse DestroyPlatformEnvSync(DestroyPlatformEnvRequest req)
        {
            return InternalRequestAsync<DestroyPlatformEnvResponse>(req, "DestroyPlatformEnv")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 销毁静态托管资源，该接口创建异步销毁任务，资源最终状态可从DestroyStaticStore接口查看
        /// </summary>
        /// <param name="req"><see cref="DestroyStaticStoreRequest"/></param>
        /// <returns><see cref="DestroyStaticStoreResponse"/></returns>
        public Task<DestroyStaticStoreResponse> DestroyStaticStore(DestroyStaticStoreRequest req)
        {
            return InternalRequestAsync<DestroyStaticStoreResponse>(req, "DestroyStaticStore");
        }

        /// <summary>
        /// 销毁静态托管资源，该接口创建异步销毁任务，资源最终状态可从DestroyStaticStore接口查看
        /// </summary>
        /// <param name="req"><see cref="DestroyStaticStoreRequest"/></param>
        /// <returns><see cref="DestroyStaticStoreResponse"/></returns>
        public DestroyStaticStoreResponse DestroyStaticStoreSync(DestroyStaticStoreRequest req)
        {
            return InternalRequestAsync<DestroyStaticStoreResponse>(req, "DestroyStaticStore")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取云函数地址并下载zip包
        /// </summary>
        /// <param name="req"><see cref="DownloadFunctionRequest"/></param>
        /// <returns><see cref="DownloadFunctionResponse"/></returns>
        public Task<DownloadFunctionResponse> DownloadFunction(DownloadFunctionRequest req)
        {
            return InternalRequestAsync<DownloadFunctionResponse>(req, "DownloadFunction");
        }

        /// <summary>
        /// 获取云函数地址并下载zip包
        /// </summary>
        /// <param name="req"><see cref="DownloadFunctionRequest"/></param>
        /// <returns><see cref="DownloadFunctionResponse"/></returns>
        public DownloadFunctionResponse DownloadFunctionSync(DownloadFunctionRequest req)
        {
            return InternalRequestAsync<DownloadFunctionResponse>(req, "DownloadFunction")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 当前环境下开启 Postgresql 数据库文档插件能力，开启后会在指定  EnvId 的 PostgreSQL 实例下自动生成  pgdoc schema 以提供文档能力，不会额外产生费用，可以云开发控制或云 API 开启使用。
        /// 当前支持地域已环境开通时所在地域为准。
        /// </summary>
        /// <param name="req"><see cref="EnablePGDocumentExtRequest"/></param>
        /// <returns><see cref="EnablePGDocumentExtResponse"/></returns>
        public Task<EnablePGDocumentExtResponse> EnablePGDocumentExt(EnablePGDocumentExtRequest req)
        {
            return InternalRequestAsync<EnablePGDocumentExtResponse>(req, "EnablePGDocumentExt");
        }

        /// <summary>
        /// 当前环境下开启 Postgresql 数据库文档插件能力，开启后会在指定  EnvId 的 PostgreSQL 实例下自动生成  pgdoc schema 以提供文档能力，不会额外产生费用，可以云开发控制或云 API 开启使用。
        /// 当前支持地域已环境开通时所在地域为准。
        /// </summary>
        /// <param name="req"><see cref="EnablePGDocumentExtRequest"/></param>
        /// <returns><see cref="EnablePGDocumentExtResponse"/></returns>
        public EnablePGDocumentExtResponse EnablePGDocumentExtSync(EnablePGDocumentExtRequest req)
        {
            return InternalRequestAsync<EnablePGDocumentExtResponse>(req, "EnablePGDocumentExt")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 在Postgres数据库上执行SQL
        /// </summary>
        /// <param name="req"><see cref="ExecutePGSqlRequest"/></param>
        /// <returns><see cref="ExecutePGSqlResponse"/></returns>
        public Task<ExecutePGSqlResponse> ExecutePGSql(ExecutePGSqlRequest req)
        {
            return InternalRequestAsync<ExecutePGSqlResponse>(req, "ExecutePGSql");
        }

        /// <summary>
        /// 在Postgres数据库上执行SQL
        /// </summary>
        /// <param name="req"><see cref="ExecutePGSqlRequest"/></param>
        /// <returns><see cref="ExecutePGSqlResponse"/></returns>
        public ExecutePGSqlResponse ExecutePGSqlSync(ExecutePGSqlRequest req)
        {
            return InternalRequestAsync<ExecutePGSqlResponse>(req, "ExecutePGSql")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取云函数详情
        /// </summary>
        /// <param name="req"><see cref="GetFunctionRequest"/></param>
        /// <returns><see cref="GetFunctionResponse"/></returns>
        public Task<GetFunctionResponse> GetFunction(GetFunctionRequest req)
        {
            return InternalRequestAsync<GetFunctionResponse>(req, "GetFunction");
        }

        /// <summary>
        /// 获取云函数详情
        /// </summary>
        /// <param name="req"><see cref="GetFunctionRequest"/></param>
        /// <returns><see cref="GetFunctionResponse"/></returns>
        public GetFunctionResponse GetFunctionSync(GetFunctionRequest req)
        {
            return InternalRequestAsync<GetFunctionResponse>(req, "GetFunction")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询指定云开发环境下的身份认证源列表。返回该环境已配置的所有身份认证源信息，包括第三方登录（OAuth、OIDC、SAML）、微信小程序登录、自定义登录和邮箱登录等。返回结果包含认证源基本信息、关联应用、配置状态及启用情况。若自定义登录或邮箱登录的身份源尚未创建，接口会自动追加一个默认关闭状态的身份源记录。
        /// </summary>
        /// <param name="req"><see cref="GetProvidersRequest"/></param>
        /// <returns><see cref="GetProvidersResponse"/></returns>
        public Task<GetProvidersResponse> GetProviders(GetProvidersRequest req)
        {
            return InternalRequestAsync<GetProvidersResponse>(req, "GetProviders");
        }

        /// <summary>
        /// 查询指定云开发环境下的身份认证源列表。返回该环境已配置的所有身份认证源信息，包括第三方登录（OAuth、OIDC、SAML）、微信小程序登录、自定义登录和邮箱登录等。返回结果包含认证源基本信息、关联应用、配置状态及启用情况。若自定义登录或邮箱登录的身份源尚未创建，接口会自动追加一个默认关闭状态的身份源记录。
        /// </summary>
        /// <param name="req"><see cref="GetProvidersRequest"/></param>
        /// <returns><see cref="GetProvidersResponse"/></returns>
        public GetProvidersResponse GetProvidersSync(GetProvidersRequest req)
        {
            return InternalRequestAsync<GetProvidersResponse>(req, "GetProviders")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 该接口根据传入的查询参数返回相关函数信息。
        /// </summary>
        /// <param name="req"><see cref="ListFunctionsRequest"/></param>
        /// <returns><see cref="ListFunctionsResponse"/></returns>
        public Task<ListFunctionsResponse> ListFunctions(ListFunctionsRequest req)
        {
            return InternalRequestAsync<ListFunctionsResponse>(req, "ListFunctions");
        }

        /// <summary>
        /// 该接口根据传入的查询参数返回相关函数信息。
        /// </summary>
        /// <param name="req"><see cref="ListFunctionsRequest"/></param>
        /// <returns><see cref="ListFunctionsResponse"/></returns>
        public ListFunctionsResponse ListFunctionsSync(ListFunctionsRequest req)
        {
            return InternalRequestAsync<ListFunctionsResponse>(req, "ListFunctions")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（ListPGUserMigrations）用于查询目标环境已应用的用户 migration 列表。
        /// </summary>
        /// <param name="req"><see cref="ListPGUserMigrationsRequest"/></param>
        /// <returns><see cref="ListPGUserMigrationsResponse"/></returns>
        public Task<ListPGUserMigrationsResponse> ListPGUserMigrations(ListPGUserMigrationsRequest req)
        {
            return InternalRequestAsync<ListPGUserMigrationsResponse>(req, "ListPGUserMigrations");
        }

        /// <summary>
        /// 本接口（ListPGUserMigrations）用于查询目标环境已应用的用户 migration 列表。
        /// </summary>
        /// <param name="req"><see cref="ListPGUserMigrationsRequest"/></param>
        /// <returns><see cref="ListPGUserMigrationsResponse"/></returns>
        public ListPGUserMigrationsResponse ListPGUserMigrationsSync(ListPGUserMigrationsRequest req)
        {
            return InternalRequestAsync<ListPGUserMigrationsResponse>(req, "ListPGUserMigrations")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口(ListTables)用于查询文档型数据库所有表信息，包括表名、表中数据条数、表中数据量、索引个数及索引的大小等。
        /// 
        /// 该接口跟 [DescribeTables](https://cloud.tencent.com/document/api/876/127962) 接口功能一致，后续该接口可能会下线，请使用 [DescribeTable](https://cloud.tencent.com/document/api/876/127962)接口。
        /// </summary>
        /// <param name="req"><see cref="ListTablesRequest"/></param>
        /// <returns><see cref="ListTablesResponse"/></returns>
        public Task<ListTablesResponse> ListTables(ListTablesRequest req)
        {
            return InternalRequestAsync<ListTablesResponse>(req, "ListTables");
        }

        /// <summary>
        /// 本接口(ListTables)用于查询文档型数据库所有表信息，包括表名、表中数据条数、表中数据量、索引个数及索引的大小等。
        /// 
        /// 该接口跟 [DescribeTables](https://cloud.tencent.com/document/api/876/127962) 接口功能一致，后续该接口可能会下线，请使用 [DescribeTable](https://cloud.tencent.com/document/api/876/127962)接口。
        /// </summary>
        /// <param name="req"><see cref="ListTablesRequest"/></param>
        /// <returns><see cref="ListTablesResponse"/></returns>
        public ListTablesResponse ListTablesSync(ListTablesRequest req)
        {
            return InternalRequestAsync<ListTablesResponse>(req, "ListTables")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 启停AI模型，只支持内置分组 cloudbase 和 hunyuan-image
        /// </summary>
        /// <param name="req"><see cref="ModifyAIModelStatusRequest"/></param>
        /// <returns><see cref="ModifyAIModelStatusResponse"/></returns>
        public Task<ModifyAIModelStatusResponse> ModifyAIModelStatus(ModifyAIModelStatusRequest req)
        {
            return InternalRequestAsync<ModifyAIModelStatusResponse>(req, "ModifyAIModelStatus");
        }

        /// <summary>
        /// 启停AI模型，只支持内置分组 cloudbase 和 hunyuan-image
        /// </summary>
        /// <param name="req"><see cref="ModifyAIModelStatusRequest"/></param>
        /// <returns><see cref="ModifyAIModelStatusResponse"/></returns>
        public ModifyAIModelStatusResponse ModifyAIModelStatusSync(ModifyAIModelStatusRequest req)
        {
            return InternalRequestAsync<ModifyAIModelStatusResponse>(req, "ModifyAIModelStatus")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// [身份认证v4](https://docs.cloudbase.net/authentication-v4/introduce)-增量修改当前环境Auth服务配置(PATCH语义，未传字段保持不变)
        /// </summary>
        /// <param name="req"><see cref="ModifyAuthConfigRequest"/></param>
        /// <returns><see cref="ModifyAuthConfigResponse"/></returns>
        public Task<ModifyAuthConfigResponse> ModifyAuthConfig(ModifyAuthConfigRequest req)
        {
            return InternalRequestAsync<ModifyAuthConfigResponse>(req, "ModifyAuthConfig");
        }

        /// <summary>
        /// [身份认证v4](https://docs.cloudbase.net/authentication-v4/introduce)-增量修改当前环境Auth服务配置(PATCH语义，未传字段保持不变)
        /// </summary>
        /// <param name="req"><see cref="ModifyAuthConfigRequest"/></param>
        /// <returns><see cref="ModifyAuthConfigResponse"/></returns>
        public ModifyAuthConfigResponse ModifyAuthConfigSync(ModifyAuthConfigRequest req)
        {
            return InternalRequestAsync<ModifyAuthConfigResponse>(req, "ModifyAuthConfig")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// [身份认证v4](https://docs.cloudbase.net/authentication-v4/introduce)-把指定Auth邮件模板正文置空以恢复内置默认模板
        /// </summary>
        /// <param name="req"><see cref="ModifyAuthEmailTemplateRequest"/></param>
        /// <returns><see cref="ModifyAuthEmailTemplateResponse"/></returns>
        public Task<ModifyAuthEmailTemplateResponse> ModifyAuthEmailTemplate(ModifyAuthEmailTemplateRequest req)
        {
            return InternalRequestAsync<ModifyAuthEmailTemplateResponse>(req, "ModifyAuthEmailTemplate");
        }

        /// <summary>
        /// [身份认证v4](https://docs.cloudbase.net/authentication-v4/introduce)-把指定Auth邮件模板正文置空以恢复内置默认模板
        /// </summary>
        /// <param name="req"><see cref="ModifyAuthEmailTemplateRequest"/></param>
        /// <returns><see cref="ModifyAuthEmailTemplateResponse"/></returns>
        public ModifyAuthEmailTemplateResponse ModifyAuthEmailTemplateSync(ModifyAuthEmailTemplateRequest req)
        {
            return InternalRequestAsync<ModifyAuthEmailTemplateResponse>(req, "ModifyAuthEmailTemplate")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// [身份认证v4](https://docs.cloudbase.net/authentication-v4/introduce)-更新认证用户，支持增量PATCH语义、封禁/解封
        /// </summary>
        /// <param name="req"><see cref="ModifyAuthUserRequest"/></param>
        /// <returns><see cref="ModifyAuthUserResponse"/></returns>
        public Task<ModifyAuthUserResponse> ModifyAuthUser(ModifyAuthUserRequest req)
        {
            return InternalRequestAsync<ModifyAuthUserResponse>(req, "ModifyAuthUser");
        }

        /// <summary>
        /// [身份认证v4](https://docs.cloudbase.net/authentication-v4/introduce)-更新认证用户，支持增量PATCH语义、封禁/解封
        /// </summary>
        /// <param name="req"><see cref="ModifyAuthUserRequest"/></param>
        /// <returns><see cref="ModifyAuthUserResponse"/></returns>
        public ModifyAuthUserResponse ModifyAuthUserSync(ModifyAuthUserRequest req)
        {
            return InternalRequestAsync<ModifyAuthUserResponse>(req, "ModifyAuthUser")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改客户端配置。采用增量更新策略，仅更新请求中传入的非空字段，未传入的字段保持原值不变。支持修改客户端基本信息（名称、图标、描述、主页地址）、安全域名、允许的 Scope 列表、Token 有效期、会话控制策略及启用状态等配置。
        /// Id、Secret、CreatedAt、Meta 等字段在该接口中不可修改，当客户端 ID 等于环境 ID 且客户端尚未创建时，将自动创建默认客户端配置。
        /// </summary>
        /// <param name="req"><see cref="ModifyClientRequest"/></param>
        /// <returns><see cref="ModifyClientResponse"/></returns>
        public Task<ModifyClientResponse> ModifyClient(ModifyClientRequest req)
        {
            return InternalRequestAsync<ModifyClientResponse>(req, "ModifyClient");
        }

        /// <summary>
        /// 修改客户端配置。采用增量更新策略，仅更新请求中传入的非空字段，未传入的字段保持原值不变。支持修改客户端基本信息（名称、图标、描述、主页地址）、安全域名、允许的 Scope 列表、Token 有效期、会话控制策略及启用状态等配置。
        /// Id、Secret、CreatedAt、Meta 等字段在该接口中不可修改，当客户端 ID 等于环境 ID 且客户端尚未创建时，将自动创建默认客户端配置。
        /// </summary>
        /// <param name="req"><see cref="ModifyClientRequest"/></param>
        /// <returns><see cref="ModifyClientResponse"/></returns>
        public ModifyClientResponse ModifyClientSync(ModifyClientRequest req)
        {
            return InternalRequestAsync<ModifyClientResponse>(req, "ModifyClient")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改日志主题
        /// </summary>
        /// <param name="req"><see cref="ModifyClsTopicRequest"/></param>
        /// <returns><see cref="ModifyClsTopicResponse"/></returns>
        public Task<ModifyClsTopicResponse> ModifyClsTopic(ModifyClsTopicRequest req)
        {
            return InternalRequestAsync<ModifyClsTopicResponse>(req, "ModifyClsTopic");
        }

        /// <summary>
        /// 修改日志主题
        /// </summary>
        /// <param name="req"><see cref="ModifyClsTopicRequest"/></param>
        /// <returns><see cref="ModifyClsTopicResponse"/></returns>
        public ModifyClsTopicResponse ModifyClsTopicSync(ModifyClsTopicRequest req)
        {
            return InternalRequestAsync<ModifyClsTopicResponse>(req, "ModifyClsTopic")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// [身份认证v4](https://docs.cloudbase.net/authentication-v4/introduce)-增量修改自定义OAuth Provider(PATCH语义)。
        /// 注：微信小程序、微信公众号、微信开放平台、钉钉和飞书的身份源可使用AuthV3版本的[修改第三方身份源](https://cloud.tencent.com/document/api/876/129350)接口来修改。
        /// </summary>
        /// <param name="req"><see cref="ModifyCustomAuthProviderRequest"/></param>
        /// <returns><see cref="ModifyCustomAuthProviderResponse"/></returns>
        public Task<ModifyCustomAuthProviderResponse> ModifyCustomAuthProvider(ModifyCustomAuthProviderRequest req)
        {
            return InternalRequestAsync<ModifyCustomAuthProviderResponse>(req, "ModifyCustomAuthProvider");
        }

        /// <summary>
        /// [身份认证v4](https://docs.cloudbase.net/authentication-v4/introduce)-增量修改自定义OAuth Provider(PATCH语义)。
        /// 注：微信小程序、微信公众号、微信开放平台、钉钉和飞书的身份源可使用AuthV3版本的[修改第三方身份源](https://cloud.tencent.com/document/api/876/129350)接口来修改。
        /// </summary>
        /// <param name="req"><see cref="ModifyCustomAuthProviderRequest"/></param>
        /// <returns><see cref="ModifyCustomAuthProviderResponse"/></returns>
        public ModifyCustomAuthProviderResponse ModifyCustomAuthProviderSync(ModifyCustomAuthProviderRequest req)
        {
            return InternalRequestAsync<ModifyCustomAuthProviderResponse>(req, "ModifyCustomAuthProvider")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（ModifyDatabaseACL）用于修改文档型数据库权限。
        /// </summary>
        /// <param name="req"><see cref="ModifyDatabaseACLRequest"/></param>
        /// <returns><see cref="ModifyDatabaseACLResponse"/></returns>
        public Task<ModifyDatabaseACLResponse> ModifyDatabaseACL(ModifyDatabaseACLRequest req)
        {
            return InternalRequestAsync<ModifyDatabaseACLResponse>(req, "ModifyDatabaseACL");
        }

        /// <summary>
        /// 本接口（ModifyDatabaseACL）用于修改文档型数据库权限。
        /// </summary>
        /// <param name="req"><see cref="ModifyDatabaseACLRequest"/></param>
        /// <returns><see cref="ModifyDatabaseACLResponse"/></returns>
        public ModifyDatabaseACLResponse ModifyDatabaseACLSync(ModifyDatabaseACLRequest req)
        {
            return InternalRequestAsync<ModifyDatabaseACLResponse>(req, "ModifyDatabaseACL")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 更新环境信息
        /// </summary>
        /// <param name="req"><see cref="ModifyEnvRequest"/></param>
        /// <returns><see cref="ModifyEnvResponse"/></returns>
        public Task<ModifyEnvResponse> ModifyEnv(ModifyEnvRequest req)
        {
            return InternalRequestAsync<ModifyEnvResponse>(req, "ModifyEnv");
        }

        /// <summary>
        /// 更新环境信息
        /// </summary>
        /// <param name="req"><see cref="ModifyEnvRequest"/></param>
        /// <returns><see cref="ModifyEnvResponse"/></returns>
        public ModifyEnvResponse ModifyEnvSync(ModifyEnvRequest req)
        {
            return InternalRequestAsync<ModifyEnvResponse>(req, "ModifyEnv")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 云开发域名访问限制配置
        /// （1）影响指定环境下域名来源访问策略，包含公网与 VPC 白名单
        /// （2）可以通过配置 VPC 白名单指定放通特定 VPC 来源的请求
        /// （3）可以通过云开发控制台调用修改访问配置，修改后可通过查询接口核对生效配置
        /// </summary>
        /// <param name="req"><see cref="ModifyEnvAccessControlRequest"/></param>
        /// <returns><see cref="ModifyEnvAccessControlResponse"/></returns>
        public Task<ModifyEnvAccessControlResponse> ModifyEnvAccessControl(ModifyEnvAccessControlRequest req)
        {
            return InternalRequestAsync<ModifyEnvAccessControlResponse>(req, "ModifyEnvAccessControl");
        }

        /// <summary>
        /// 云开发域名访问限制配置
        /// （1）影响指定环境下域名来源访问策略，包含公网与 VPC 白名单
        /// （2）可以通过配置 VPC 白名单指定放通特定 VPC 来源的请求
        /// （3）可以通过云开发控制台调用修改访问配置，修改后可通过查询接口核对生效配置
        /// </summary>
        /// <param name="req"><see cref="ModifyEnvAccessControlRequest"/></param>
        /// <returns><see cref="ModifyEnvAccessControlResponse"/></returns>
        public ModifyEnvAccessControlResponse ModifyEnvAccessControlSync(ModifyEnvAccessControlRequest req)
        {
            return InternalRequestAsync<ModifyEnvAccessControlResponse>(req, "ModifyEnvAccessControl")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改环境额外配置
        /// </summary>
        /// <param name="req"><see cref="ModifyEnvExtraRequest"/></param>
        /// <returns><see cref="ModifyEnvExtraResponse"/></returns>
        public Task<ModifyEnvExtraResponse> ModifyEnvExtra(ModifyEnvExtraRequest req)
        {
            return InternalRequestAsync<ModifyEnvExtraResponse>(req, "ModifyEnvExtra");
        }

        /// <summary>
        /// 修改环境额外配置
        /// </summary>
        /// <param name="req"><see cref="ModifyEnvExtraRequest"/></param>
        /// <returns><see cref="ModifyEnvExtraResponse"/></returns>
        public ModifyEnvExtraResponse ModifyEnvExtraSync(ModifyEnvExtraRequest req)
        {
            return InternalRequestAsync<ModifyEnvExtraResponse>(req, "ModifyEnvExtra")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口用于变更云开发环境套餐。
        /// 该接口会自动下单并支付，会在腾讯云账户中扣除余额（余额不足会下单失败）。
        /// 该接口支持自动扣除代金券（AutoVoucher=true时），符合条件的代金券会被自动扣除。
        /// </summary>
        /// <param name="req"><see cref="ModifyEnvPlanRequest"/></param>
        /// <returns><see cref="ModifyEnvPlanResponse"/></returns>
        public Task<ModifyEnvPlanResponse> ModifyEnvPlan(ModifyEnvPlanRequest req)
        {
            return InternalRequestAsync<ModifyEnvPlanResponse>(req, "ModifyEnvPlan");
        }

        /// <summary>
        /// 本接口用于变更云开发环境套餐。
        /// 该接口会自动下单并支付，会在腾讯云账户中扣除余额（余额不足会下单失败）。
        /// 该接口支持自动扣除代金券（AutoVoucher=true时），符合条件的代金券会被自动扣除。
        /// </summary>
        /// <param name="req"><see cref="ModifyEnvPlanRequest"/></param>
        /// <returns><see cref="ModifyEnvPlanResponse"/></returns>
        public ModifyEnvPlanResponse ModifyEnvPlanSync(ModifyEnvPlanRequest req)
        {
            return InternalRequestAsync<ModifyEnvPlanResponse>(req, "ModifyEnvPlan")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口ModifyHTTPServiceRoute用于修改HTTP访问服务路由。支持增量修改，对应字段不传参数则不修改
        /// </summary>
        /// <param name="req"><see cref="ModifyHTTPServiceRouteRequest"/></param>
        /// <returns><see cref="ModifyHTTPServiceRouteResponse"/></returns>
        public Task<ModifyHTTPServiceRouteResponse> ModifyHTTPServiceRoute(ModifyHTTPServiceRouteRequest req)
        {
            return InternalRequestAsync<ModifyHTTPServiceRouteResponse>(req, "ModifyHTTPServiceRoute");
        }

        /// <summary>
        /// 本接口ModifyHTTPServiceRoute用于修改HTTP访问服务路由。支持增量修改，对应字段不传参数则不修改
        /// </summary>
        /// <param name="req"><see cref="ModifyHTTPServiceRouteRequest"/></param>
        /// <returns><see cref="ModifyHTTPServiceRouteResponse"/></returns>
        public ModifyHTTPServiceRouteResponse ModifyHTTPServiceRouteSync(ModifyHTTPServiceRouteRequest req)
        {
            return InternalRequestAsync<ModifyHTTPServiceRouteResponse>(req, "ModifyHTTPServiceRoute")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改指定云开发环境的登录策略配置。支持开启或关闭手机号短信登录、邮箱登录、用户名密码登录和匿名登录，同时可配置短信验证码发送通道、MFA 多因子认证和密码更新策略。
        /// 修改后立即生效，影响该环境下所有终端用户的登录行为。
        /// </summary>
        /// <param name="req"><see cref="ModifyLoginConfigRequest"/></param>
        /// <returns><see cref="ModifyLoginConfigResponse"/></returns>
        public Task<ModifyLoginConfigResponse> ModifyLoginConfig(ModifyLoginConfigRequest req)
        {
            return InternalRequestAsync<ModifyLoginConfigResponse>(req, "ModifyLoginConfig");
        }

        /// <summary>
        /// 修改指定云开发环境的登录策略配置。支持开启或关闭手机号短信登录、邮箱登录、用户名密码登录和匿名登录，同时可配置短信验证码发送通道、MFA 多因子认证和密码更新策略。
        /// 修改后立即生效，影响该环境下所有终端用户的登录行为。
        /// </summary>
        /// <param name="req"><see cref="ModifyLoginConfigRequest"/></param>
        /// <returns><see cref="ModifyLoginConfigResponse"/></returns>
        public ModifyLoginConfigResponse ModifyLoginConfigSync(ModifyLoginConfigRequest req)
        {
            return InternalRequestAsync<ModifyLoginConfigResponse>(req, "ModifyLoginConfig")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 对 PG 独享实例变配
        /// </summary>
        /// <param name="req"><see cref="ModifyPGInstanceSpecRequest"/></param>
        /// <returns><see cref="ModifyPGInstanceSpecResponse"/></returns>
        public Task<ModifyPGInstanceSpecResponse> ModifyPGInstanceSpec(ModifyPGInstanceSpecRequest req)
        {
            return InternalRequestAsync<ModifyPGInstanceSpecResponse>(req, "ModifyPGInstanceSpec");
        }

        /// <summary>
        /// 对 PG 独享实例变配
        /// </summary>
        /// <param name="req"><see cref="ModifyPGInstanceSpecRequest"/></param>
        /// <returns><see cref="ModifyPGInstanceSpecResponse"/></returns>
        public ModifyPGInstanceSpecResponse ModifyPGInstanceSpecSync(ModifyPGInstanceSpecRequest req)
        {
            return InternalRequestAsync<ModifyPGInstanceSpecResponse>(req, "ModifyPGInstanceSpec")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改 Realtime 配置信息，可开启/关闭 Realtime 能力，关闭后断开所有已有连接。可更改 连接数、消息频率、消息体积等限制。
        /// 
        /// 使用时可配合 DescribePGRealtimeSettings 获取目前配置，基于当前配置可按需增量调整。
        /// 
        /// 资源描述六段式为 `qcs::tcb:${Region}:uin/:env/${EnvId}`
        /// </summary>
        /// <param name="req"><see cref="ModifyPGRealtimeSettingsRequest"/></param>
        /// <returns><see cref="ModifyPGRealtimeSettingsResponse"/></returns>
        public Task<ModifyPGRealtimeSettingsResponse> ModifyPGRealtimeSettings(ModifyPGRealtimeSettingsRequest req)
        {
            return InternalRequestAsync<ModifyPGRealtimeSettingsResponse>(req, "ModifyPGRealtimeSettings");
        }

        /// <summary>
        /// 修改 Realtime 配置信息，可开启/关闭 Realtime 能力，关闭后断开所有已有连接。可更改 连接数、消息频率、消息体积等限制。
        /// 
        /// 使用时可配合 DescribePGRealtimeSettings 获取目前配置，基于当前配置可按需增量调整。
        /// 
        /// 资源描述六段式为 `qcs::tcb:${Region}:uin/:env/${EnvId}`
        /// </summary>
        /// <param name="req"><see cref="ModifyPGRealtimeSettingsRequest"/></param>
        /// <returns><see cref="ModifyPGRealtimeSettingsResponse"/></returns>
        public ModifyPGRealtimeSettingsResponse ModifyPGRealtimeSettingsSync(ModifyPGRealtimeSettingsRequest req)
        {
            return InternalRequestAsync<ModifyPGRealtimeSettingsResponse>(req, "ModifyPGRealtimeSettings")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改平台版环境信息
        /// </summary>
        /// <param name="req"><see cref="ModifyPlatformEnvRequest"/></param>
        /// <returns><see cref="ModifyPlatformEnvResponse"/></returns>
        public Task<ModifyPlatformEnvResponse> ModifyPlatformEnv(ModifyPlatformEnvRequest req)
        {
            return InternalRequestAsync<ModifyPlatformEnvResponse>(req, "ModifyPlatformEnv");
        }

        /// <summary>
        /// 修改平台版环境信息
        /// </summary>
        /// <param name="req"><see cref="ModifyPlatformEnvRequest"/></param>
        /// <returns><see cref="ModifyPlatformEnvResponse"/></returns>
        public ModifyPlatformEnvResponse ModifyPlatformEnvSync(ModifyPlatformEnvRequest req)
        {
            return InternalRequestAsync<ModifyPlatformEnvResponse>(req, "ModifyPlatformEnv")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口ModifyHTTPServiceRoute用于修改平台版HTTP访问服务路由。支持增量修改，对应字段不传参数则不修改
        /// </summary>
        /// <param name="req"><see cref="ModifyPlatformHTTPServiceRouteRequest"/></param>
        /// <returns><see cref="ModifyPlatformHTTPServiceRouteResponse"/></returns>
        public Task<ModifyPlatformHTTPServiceRouteResponse> ModifyPlatformHTTPServiceRoute(ModifyPlatformHTTPServiceRouteRequest req)
        {
            return InternalRequestAsync<ModifyPlatformHTTPServiceRouteResponse>(req, "ModifyPlatformHTTPServiceRoute");
        }

        /// <summary>
        /// 本接口ModifyHTTPServiceRoute用于修改平台版HTTP访问服务路由。支持增量修改，对应字段不传参数则不修改
        /// </summary>
        /// <param name="req"><see cref="ModifyPlatformHTTPServiceRouteRequest"/></param>
        /// <returns><see cref="ModifyPlatformHTTPServiceRouteResponse"/></returns>
        public ModifyPlatformHTTPServiceRouteResponse ModifyPlatformHTTPServiceRouteSync(ModifyPlatformHTTPServiceRouteRequest req)
        {
            return InternalRequestAsync<ModifyPlatformHTTPServiceRouteResponse>(req, "ModifyPlatformHTTPServiceRoute")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改身份认证源。更新指定云开发环境下已有身份认证源的配置信息，支持修改基本信息（名称、图标、描述）、协议连接配置（ClientId、ClientSecret、端点地址等）、登录行为控制（透传模式、自动注册、邮箱/手机号自动关联）以及启用状态。
        /// 对于 OIDC 类型身份源，修改 Issuer 后将自动通过 OpenID Connect Discovery 重新获取端点配置。
        /// 若自定义登录（CUSTOM）或邮箱登录（EMAIL）身份源尚不存在，调用该接口时将自动创建。
        /// </summary>
        /// <param name="req"><see cref="ModifyProviderRequest"/></param>
        /// <returns><see cref="ModifyProviderResponse"/></returns>
        public Task<ModifyProviderResponse> ModifyProvider(ModifyProviderRequest req)
        {
            return InternalRequestAsync<ModifyProviderResponse>(req, "ModifyProvider");
        }

        /// <summary>
        /// 修改身份认证源。更新指定云开发环境下已有身份认证源的配置信息，支持修改基本信息（名称、图标、描述）、协议连接配置（ClientId、ClientSecret、端点地址等）、登录行为控制（透传模式、自动注册、邮箱/手机号自动关联）以及启用状态。
        /// 对于 OIDC 类型身份源，修改 Issuer 后将自动通过 OpenID Connect Discovery 重新获取端点配置。
        /// 若自定义登录（CUSTOM）或邮箱登录（EMAIL）身份源尚不存在，调用该接口时将自动创建。
        /// </summary>
        /// <param name="req"><see cref="ModifyProviderRequest"/></param>
        /// <returns><see cref="ModifyProviderResponse"/></returns>
        public ModifyProviderResponse ModifyProviderSync(ModifyProviderRequest req)
        {
            return InternalRequestAsync<ModifyProviderResponse>(req, "ModifyProvider")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改资源基础权限。
        /// 
        /// 修改云函数、云存储和数据库表的基础权限配置。支持预定义权限级别和自定义安全规则两种方式配置资源访问权限。
        /// </summary>
        /// <param name="req"><see cref="ModifyResourcePermissionRequest"/></param>
        /// <returns><see cref="ModifyResourcePermissionResponse"/></returns>
        public Task<ModifyResourcePermissionResponse> ModifyResourcePermission(ModifyResourcePermissionRequest req)
        {
            return InternalRequestAsync<ModifyResourcePermissionResponse>(req, "ModifyResourcePermission");
        }

        /// <summary>
        /// 修改资源基础权限。
        /// 
        /// 修改云函数、云存储和数据库表的基础权限配置。支持预定义权限级别和自定义安全规则两种方式配置资源访问权限。
        /// </summary>
        /// <param name="req"><see cref="ModifyResourcePermissionRequest"/></param>
        /// <returns><see cref="ModifyResourcePermissionResponse"/></returns>
        public ModifyResourcePermissionResponse ModifyResourcePermissionSync(ModifyResourcePermissionRequest req)
        {
            return InternalRequestAsync<ModifyResourcePermissionResponse>(req, "ModifyResourcePermission")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 设置数据库安全规则。
        /// 安全规则，用于控制C端用户的访问权限。详见 [安全规则介绍 ](https://cloud.tencent.com/document/product/876/123478)。
        /// </summary>
        /// <param name="req"><see cref="ModifySafeRuleRequest"/></param>
        /// <returns><see cref="ModifySafeRuleResponse"/></returns>
        public Task<ModifySafeRuleResponse> ModifySafeRule(ModifySafeRuleRequest req)
        {
            return InternalRequestAsync<ModifySafeRuleResponse>(req, "ModifySafeRule");
        }

        /// <summary>
        /// 设置数据库安全规则。
        /// 安全规则，用于控制C端用户的访问权限。详见 [安全规则介绍 ](https://cloud.tencent.com/document/product/876/123478)。
        /// </summary>
        /// <param name="req"><see cref="ModifySafeRuleRequest"/></param>
        /// <returns><see cref="ModifySafeRuleResponse"/></returns>
        public ModifySafeRuleResponse ModifySafeRuleSync(ModifySafeRuleRequest req)
        {
            return InternalRequestAsync<ModifySafeRuleResponse>(req, "ModifySafeRule")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改指定云开发环境已绑定的外部云存储源配置。
        /// 修改之后，大约3~5分钟生效。
        /// 
        /// 注意⚠️
        /// 本接口仅更新存储源绑定关系，不会迁移您的数据。
        /// </summary>
        /// <param name="req"><see cref="ModifyStorageSourceRequest"/></param>
        /// <returns><see cref="ModifyStorageSourceResponse"/></returns>
        public Task<ModifyStorageSourceResponse> ModifyStorageSource(ModifyStorageSourceRequest req)
        {
            return InternalRequestAsync<ModifyStorageSourceResponse>(req, "ModifyStorageSource");
        }

        /// <summary>
        /// 修改指定云开发环境已绑定的外部云存储源配置。
        /// 修改之后，大约3~5分钟生效。
        /// 
        /// 注意⚠️
        /// 本接口仅更新存储源绑定关系，不会迁移您的数据。
        /// </summary>
        /// <param name="req"><see cref="ModifyStorageSourceRequest"/></param>
        /// <returns><see cref="ModifyStorageSourceResponse"/></returns>
        public ModifyStorageSourceResponse ModifyStorageSourceSync(ModifyStorageSourceRequest req)
        {
            return InternalRequestAsync<ModifyStorageSourceResponse>(req, "ModifyStorageSource")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改tcb用户
        /// </summary>
        /// <param name="req"><see cref="ModifyUserRequest"/></param>
        /// <returns><see cref="ModifyUserResponse"/></returns>
        public Task<ModifyUserResponse> ModifyUser(ModifyUserRequest req)
        {
            return InternalRequestAsync<ModifyUserResponse>(req, "ModifyUser");
        }

        /// <summary>
        /// 修改tcb用户
        /// </summary>
        /// <param name="req"><see cref="ModifyUserRequest"/></param>
        /// <returns><see cref="ModifyUserResponse"/></returns>
        public ModifyUserResponse ModifyUserSync(ModifyUserRequest req)
        {
            return InternalRequestAsync<ModifyUserResponse>(req, "ModifyUser")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（PreviewPGUserMigrations）用于预览SQL migrations 在远端的执行计划，不实际执行SQL。
        /// </summary>
        /// <param name="req"><see cref="PreviewPGUserMigrationsRequest"/></param>
        /// <returns><see cref="PreviewPGUserMigrationsResponse"/></returns>
        public Task<PreviewPGUserMigrationsResponse> PreviewPGUserMigrations(PreviewPGUserMigrationsRequest req)
        {
            return InternalRequestAsync<PreviewPGUserMigrationsResponse>(req, "PreviewPGUserMigrations");
        }

        /// <summary>
        /// 本接口（PreviewPGUserMigrations）用于预览SQL migrations 在远端的执行计划，不实际执行SQL。
        /// </summary>
        /// <param name="req"><see cref="PreviewPGUserMigrationsRequest"/></param>
        /// <returns><see cref="PreviewPGUserMigrationsResponse"/></returns>
        public PreviewPGUserMigrationsResponse PreviewPGUserMigrationsSync(PreviewPGUserMigrationsRequest req)
        {
            return InternalRequestAsync<PreviewPGUserMigrationsResponse>(req, "PreviewPGUserMigrations")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口PurgeHTTPServiceCache为异步操作，清除指定环境下 HTTPService 域名的缓存，操作不可逆，仅影响指定 Domain 的缓存命中，不影响源站数据。用于清除HTTP访问服务域名缓存。支持刷新CDN和EO两种类型。清除缓存后会生成任务id，通过DescribeHTTPServiceCachePurgeTask传入任务id可查询任务进度和详细信息。
        /// </summary>
        /// <param name="req"><see cref="PurgeHTTPServiceCacheRequest"/></param>
        /// <returns><see cref="PurgeHTTPServiceCacheResponse"/></returns>
        public Task<PurgeHTTPServiceCacheResponse> PurgeHTTPServiceCache(PurgeHTTPServiceCacheRequest req)
        {
            return InternalRequestAsync<PurgeHTTPServiceCacheResponse>(req, "PurgeHTTPServiceCache");
        }

        /// <summary>
        /// 本接口PurgeHTTPServiceCache为异步操作，清除指定环境下 HTTPService 域名的缓存，操作不可逆，仅影响指定 Domain 的缓存命中，不影响源站数据。用于清除HTTP访问服务域名缓存。支持刷新CDN和EO两种类型。清除缓存后会生成任务id，通过DescribeHTTPServiceCachePurgeTask传入任务id可查询任务进度和详细信息。
        /// </summary>
        /// <param name="req"><see cref="PurgeHTTPServiceCacheRequest"/></param>
        /// <returns><see cref="PurgeHTTPServiceCacheResponse"/></returns>
        public PurgeHTTPServiceCacheResponse PurgeHTTPServiceCacheSync(PurgeHTTPServiceCacheRequest req)
        {
            return InternalRequestAsync<PurgeHTTPServiceCacheResponse>(req, "PurgeHTTPServiceCache")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口PurgePlatformHTTPServiceCache为异步操作，清除指定平台下 HTTPService 域名的缓存，操作不可逆，仅影响指定 Domain 的缓存命中，不影响源站数据。用于清除HTTP访问服务域名缓存。支持刷新CDN和EO两种类型。清除缓存后会生成任务id，通过DescribePlatformHTTPServiceCachePurgeTask传入任务id可查询任务进度和详细信息。
        /// </summary>
        /// <param name="req"><see cref="PurgePlatformHTTPServiceCacheRequest"/></param>
        /// <returns><see cref="PurgePlatformHTTPServiceCacheResponse"/></returns>
        public Task<PurgePlatformHTTPServiceCacheResponse> PurgePlatformHTTPServiceCache(PurgePlatformHTTPServiceCacheRequest req)
        {
            return InternalRequestAsync<PurgePlatformHTTPServiceCacheResponse>(req, "PurgePlatformHTTPServiceCache");
        }

        /// <summary>
        /// 本接口PurgePlatformHTTPServiceCache为异步操作，清除指定平台下 HTTPService 域名的缓存，操作不可逆，仅影响指定 Domain 的缓存命中，不影响源站数据。用于清除HTTP访问服务域名缓存。支持刷新CDN和EO两种类型。清除缓存后会生成任务id，通过DescribePlatformHTTPServiceCachePurgeTask传入任务id可查询任务进度和详细信息。
        /// </summary>
        /// <param name="req"><see cref="PurgePlatformHTTPServiceCacheRequest"/></param>
        /// <returns><see cref="PurgePlatformHTTPServiceCacheResponse"/></returns>
        public PurgePlatformHTTPServiceCacheResponse PurgePlatformHTTPServiceCacheSync(PurgePlatformHTTPServiceCacheRequest req)
        {
            return InternalRequestAsync<PurgePlatformHTTPServiceCacheResponse>(req, "PurgePlatformHTTPServiceCache")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（PushPGUserMigrations）用于批量应用Migrations。
        /// </summary>
        /// <param name="req"><see cref="PushPGUserMigrationsRequest"/></param>
        /// <returns><see cref="PushPGUserMigrationsResponse"/></returns>
        public Task<PushPGUserMigrationsResponse> PushPGUserMigrations(PushPGUserMigrationsRequest req)
        {
            return InternalRequestAsync<PushPGUserMigrationsResponse>(req, "PushPGUserMigrations");
        }

        /// <summary>
        /// 本接口（PushPGUserMigrations）用于批量应用Migrations。
        /// </summary>
        /// <param name="req"><see cref="PushPGUserMigrationsRequest"/></param>
        /// <returns><see cref="PushPGUserMigrationsResponse"/></returns>
        public PushPGUserMigrationsResponse PushPGUserMigrationsSync(PushPGUserMigrationsRequest req)
        {
            return InternalRequestAsync<PushPGUserMigrationsResponse>(req, "PushPGUserMigrations")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 从环境池里立即取出1个环境
        /// </summary>
        /// <param name="req"><see cref="ReleaseEnvRequest"/></param>
        /// <returns><see cref="ReleaseEnvResponse"/></returns>
        public Task<ReleaseEnvResponse> ReleaseEnv(ReleaseEnvRequest req)
        {
            return InternalRequestAsync<ReleaseEnvResponse>(req, "ReleaseEnv");
        }

        /// <summary>
        /// 从环境池里立即取出1个环境
        /// </summary>
        /// <param name="req"><see cref="ReleaseEnvRequest"/></param>
        /// <returns><see cref="ReleaseEnvResponse"/></returns>
        public ReleaseEnvResponse ReleaseEnvSync(ReleaseEnvRequest req)
        {
            return InternalRequestAsync<ReleaseEnvResponse>(req, "ReleaseEnv")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口用于云开发环境套餐续费。
        /// 该接口会自动下单并支付，会在腾讯云账户中扣除余额（余额不足会下单失败）。
        /// 该接口支持自动扣除代金券（AutoVoucher=true时），符合条件的代金券会被自动扣除。
        /// </summary>
        /// <param name="req"><see cref="RenewEnvRequest"/></param>
        /// <returns><see cref="RenewEnvResponse"/></returns>
        public Task<RenewEnvResponse> RenewEnv(RenewEnvRequest req)
        {
            return InternalRequestAsync<RenewEnvResponse>(req, "RenewEnv");
        }

        /// <summary>
        /// 本接口用于云开发环境套餐续费。
        /// 该接口会自动下单并支付，会在腾讯云账户中扣除余额（余额不足会下单失败）。
        /// 该接口支持自动扣除代金券（AutoVoucher=true时），符合条件的代金券会被自动扣除。
        /// </summary>
        /// <param name="req"><see cref="RenewEnvRequest"/></param>
        /// <returns><see cref="RenewEnvResponse"/></returns>
        public RenewEnvResponse RenewEnvSync(RenewEnvRequest req)
        {
            return InternalRequestAsync<RenewEnvResponse>(req, "RenewEnv")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（RepairPGUserMigrationHistory）用于受控修复 history，只修改 user_schema_migrations，不执行 SQL。
        /// </summary>
        /// <param name="req"><see cref="RepairPGUserMigrationHistoryRequest"/></param>
        /// <returns><see cref="RepairPGUserMigrationHistoryResponse"/></returns>
        public Task<RepairPGUserMigrationHistoryResponse> RepairPGUserMigrationHistory(RepairPGUserMigrationHistoryRequest req)
        {
            return InternalRequestAsync<RepairPGUserMigrationHistoryResponse>(req, "RepairPGUserMigrationHistory");
        }

        /// <summary>
        /// 本接口（RepairPGUserMigrationHistory）用于受控修复 history，只修改 user_schema_migrations，不执行 SQL。
        /// </summary>
        /// <param name="req"><see cref="RepairPGUserMigrationHistoryRequest"/></param>
        /// <returns><see cref="RepairPGUserMigrationHistoryResponse"/></returns>
        public RepairPGUserMigrationHistoryResponse RepairPGUserMigrationHistorySync(RepairPGUserMigrationHistoryRequest req)
        {
            return InternalRequestAsync<RepairPGUserMigrationHistoryResponse>(req, "RepairPGUserMigrationHistory")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改 PG 实例用户角色密码。
        /// </summary>
        /// <param name="req"><see cref="ResetPGAccountPasswordRequest"/></param>
        /// <returns><see cref="ResetPGAccountPasswordResponse"/></returns>
        public Task<ResetPGAccountPasswordResponse> ResetPGAccountPassword(ResetPGAccountPasswordRequest req)
        {
            return InternalRequestAsync<ResetPGAccountPasswordResponse>(req, "ResetPGAccountPassword");
        }

        /// <summary>
        /// 修改 PG 实例用户角色密码。
        /// </summary>
        /// <param name="req"><see cref="ResetPGAccountPasswordRequest"/></param>
        /// <returns><see cref="ResetPGAccountPasswordResponse"/></returns>
        public ResetPGAccountPasswordResponse ResetPGAccountPasswordSync(ResetPGAccountPasswordRequest req)
        {
            return InternalRequestAsync<ResetPGAccountPasswordResponse>(req, "ResetPGAccountPassword")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（RunCommands）用于执行文档型数据库命令。
        /// </summary>
        /// <param name="req"><see cref="RunCommandsRequest"/></param>
        /// <returns><see cref="RunCommandsResponse"/></returns>
        public Task<RunCommandsResponse> RunCommands(RunCommandsRequest req)
        {
            return InternalRequestAsync<RunCommandsResponse>(req, "RunCommands");
        }

        /// <summary>
        /// 本接口（RunCommands）用于执行文档型数据库命令。
        /// </summary>
        /// <param name="req"><see cref="RunCommandsRequest"/></param>
        /// <returns><see cref="RunCommandsResponse"/></returns>
        public RunCommandsResponse RunCommandsSync(RunCommandsRequest req)
        {
            return InternalRequestAsync<RunCommandsResponse>(req, "RunCommands")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（RunSql）用于执行MySQL语句。
        /// 
        /// 该接口用来执行 MySql 语句，比如创建表格、插入数据、修改数据、删除字段、添加索引等可以通过sql 语句实现的都可以使用该接口。
        /// 
        /// 调用该接口前需要先查询Mysql是否开通，可通过 [DescribeCreateMySQLResult ](https://cloud.tencent.com/document/api/876/128185) 查询，只有开通成功才能操作。
        /// </summary>
        /// <param name="req"><see cref="RunSqlRequest"/></param>
        /// <returns><see cref="RunSqlResponse"/></returns>
        public Task<RunSqlResponse> RunSql(RunSqlRequest req)
        {
            return InternalRequestAsync<RunSqlResponse>(req, "RunSql");
        }

        /// <summary>
        /// 本接口（RunSql）用于执行MySQL语句。
        /// 
        /// 该接口用来执行 MySql 语句，比如创建表格、插入数据、修改数据、删除字段、添加索引等可以通过sql 语句实现的都可以使用该接口。
        /// 
        /// 调用该接口前需要先查询Mysql是否开通，可通过 [DescribeCreateMySQLResult ](https://cloud.tencent.com/document/api/876/128185) 查询，只有开通成功才能操作。
        /// </summary>
        /// <param name="req"><see cref="RunSqlRequest"/></param>
        /// <returns><see cref="RunSqlResponse"/></returns>
        public RunSqlResponse RunSqlSync(RunSqlRequest req)
        {
            return InternalRequestAsync<RunSqlResponse>(req, "RunSql")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 搜索用户调用日志
        /// </summary>
        /// <param name="req"><see cref="SearchClsLogRequest"/></param>
        /// <returns><see cref="SearchClsLogResponse"/></returns>
        public Task<SearchClsLogResponse> SearchClsLog(SearchClsLogRequest req)
        {
            return InternalRequestAsync<SearchClsLogResponse>(req, "SearchClsLog");
        }

        /// <summary>
        /// 搜索用户调用日志
        /// </summary>
        /// <param name="req"><see cref="SearchClsLogRequest"/></param>
        /// <returns><see cref="SearchClsLogResponse"/></returns>
        public SearchClsLogResponse SearchClsLogSync(SearchClsLogRequest req)
        {
            return InternalRequestAsync<SearchClsLogResponse>(req, "SearchClsLog")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 从指定云开发环境中解绑已绑定的外部云存储源。解绑后，该环境将不再关联外部 存储源，云存储功能恢复为未绑定状态。
        /// 解绑操作仅移除 CloudBase 侧的绑定关系，不会删除桶本身及桶内数据，桶仍由用户自行管理。
        /// 
        /// 注意⚠️
        /// 解绑之后，会导致云存储不可用，请谨慎操作。
        /// </summary>
        /// <param name="req"><see cref="UnbindStorageSourceRequest"/></param>
        /// <returns><see cref="UnbindStorageSourceResponse"/></returns>
        public Task<UnbindStorageSourceResponse> UnbindStorageSource(UnbindStorageSourceRequest req)
        {
            return InternalRequestAsync<UnbindStorageSourceResponse>(req, "UnbindStorageSource");
        }

        /// <summary>
        /// 从指定云开发环境中解绑已绑定的外部云存储源。解绑后，该环境将不再关联外部 存储源，云存储功能恢复为未绑定状态。
        /// 解绑操作仅移除 CloudBase 侧的绑定关系，不会删除桶本身及桶内数据，桶仍由用户自行管理。
        /// 
        /// 注意⚠️
        /// 解绑之后，会导致云存储不可用，请谨慎操作。
        /// </summary>
        /// <param name="req"><see cref="UnbindStorageSourceRequest"/></param>
        /// <returns><see cref="UnbindStorageSourceResponse"/></returns>
        public UnbindStorageSourceResponse UnbindStorageSourceSync(UnbindStorageSourceRequest req)
        {
            return InternalRequestAsync<UnbindStorageSourceResponse>(req, "UnbindStorageSource")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 更新 AI 模型配置分组。支持修改分组的模型列表、服务地址、访问密钥、备注及启用状态。
        /// 
        /// 不同分组类型支持的更新操作如下：
        /// 自定义类型（custom）：可更新模型服务地址（BaseUrl）、访问密钥（Secret）、模型列表及分组备注。
        /// 内置类型（builtin）：默认由云开发平台统一管理服务地址和密钥。若同时传入自定义 BaseURL 和 Secret，该分组将自动转换为自定义类型（custom），后续使用用户自行提供的服务地址和访问密钥，平台不再托管其凭证。
        /// 
        /// 分组类型转换说明:
        /// 调用本接口时，可通过传入 BaseURL 与 Secret 参数触发分组类型的自动转换，规则如下：
        /// (1) builtin → custom（内置转自定义）
        /// 当分组当前类型（Type）为 builtin 时，若请求中同时传入有效的 BaseURL（非 http://default.tcb）和 Secret，系统将自动将该分组转换为自定义类型（Type = custom）。转换后，平台不再托管该分组的服务地址和访问密钥，后续将使用用户自行提供的 BaseUrl 与 Secret 对模型服务发起请求。
        /// 
        /// (2) custom → builtin（自定义恢复内置托管）
        /// 仅当分组的原始类型（OriginType）为 builtin 时，支持将分组恢复为内置托管类型。将 BaseUrl 传入固定值 http://default.tcb，且不传入 Secret，系统将自动将该分组转换回内置托管类型（Type = builtin），平台重新接管其服务地址和访问密钥。
        /// 若 OriginType 为 CUSTOM（即用户通过 [CreateAIModel](https://cloud.tencent.com/document/product/876/131320) 接口自行创建的自定义分组），不支持恢复为内置托管类型。
        /// 
        /// 更新成功后，可通过 [DescribeAIModels](https://cloud.tencent.com/document/product/876/131318) 接口查询最新分组配置。
        /// </summary>
        /// <param name="req"><see cref="UpdateAIModelRequest"/></param>
        /// <returns><see cref="UpdateAIModelResponse"/></returns>
        public Task<UpdateAIModelResponse> UpdateAIModel(UpdateAIModelRequest req)
        {
            return InternalRequestAsync<UpdateAIModelResponse>(req, "UpdateAIModel");
        }

        /// <summary>
        /// 更新 AI 模型配置分组。支持修改分组的模型列表、服务地址、访问密钥、备注及启用状态。
        /// 
        /// 不同分组类型支持的更新操作如下：
        /// 自定义类型（custom）：可更新模型服务地址（BaseUrl）、访问密钥（Secret）、模型列表及分组备注。
        /// 内置类型（builtin）：默认由云开发平台统一管理服务地址和密钥。若同时传入自定义 BaseURL 和 Secret，该分组将自动转换为自定义类型（custom），后续使用用户自行提供的服务地址和访问密钥，平台不再托管其凭证。
        /// 
        /// 分组类型转换说明:
        /// 调用本接口时，可通过传入 BaseURL 与 Secret 参数触发分组类型的自动转换，规则如下：
        /// (1) builtin → custom（内置转自定义）
        /// 当分组当前类型（Type）为 builtin 时，若请求中同时传入有效的 BaseURL（非 http://default.tcb）和 Secret，系统将自动将该分组转换为自定义类型（Type = custom）。转换后，平台不再托管该分组的服务地址和访问密钥，后续将使用用户自行提供的 BaseUrl 与 Secret 对模型服务发起请求。
        /// 
        /// (2) custom → builtin（自定义恢复内置托管）
        /// 仅当分组的原始类型（OriginType）为 builtin 时，支持将分组恢复为内置托管类型。将 BaseUrl 传入固定值 http://default.tcb，且不传入 Secret，系统将自动将该分组转换回内置托管类型（Type = builtin），平台重新接管其服务地址和访问密钥。
        /// 若 OriginType 为 CUSTOM（即用户通过 [CreateAIModel](https://cloud.tencent.com/document/product/876/131320) 接口自行创建的自定义分组），不支持恢复为内置托管类型。
        /// 
        /// 更新成功后，可通过 [DescribeAIModels](https://cloud.tencent.com/document/product/876/131318) 接口查询最新分组配置。
        /// </summary>
        /// <param name="req"><see cref="UpdateAIModelRequest"/></param>
        /// <returns><see cref="UpdateAIModelResponse"/></returns>
        public UpdateAIModelResponse UpdateAIModelSync(UpdateAIModelRequest req)
        {
            return InternalRequestAsync<UpdateAIModelResponse>(req, "UpdateAIModel")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 更新云函数代码
        /// </summary>
        /// <param name="req"><see cref="UpdateFunctionCodeRequest"/></param>
        /// <returns><see cref="UpdateFunctionCodeResponse"/></returns>
        public Task<UpdateFunctionCodeResponse> UpdateFunctionCode(UpdateFunctionCodeRequest req)
        {
            return InternalRequestAsync<UpdateFunctionCodeResponse>(req, "UpdateFunctionCode");
        }

        /// <summary>
        /// 更新云函数代码
        /// </summary>
        /// <param name="req"><see cref="UpdateFunctionCodeRequest"/></param>
        /// <returns><see cref="UpdateFunctionCodeResponse"/></returns>
        public UpdateFunctionCodeResponse UpdateFunctionCodeSync(UpdateFunctionCodeRequest req)
        {
            return InternalRequestAsync<UpdateFunctionCodeResponse>(req, "UpdateFunctionCode")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 该接口根据传入参数更新函数配置。
        /// </summary>
        /// <param name="req"><see cref="UpdateFunctionConfigurationRequest"/></param>
        /// <returns><see cref="UpdateFunctionConfigurationResponse"/></returns>
        public Task<UpdateFunctionConfigurationResponse> UpdateFunctionConfiguration(UpdateFunctionConfigurationRequest req)
        {
            return InternalRequestAsync<UpdateFunctionConfigurationResponse>(req, "UpdateFunctionConfiguration");
        }

        /// <summary>
        /// 该接口根据传入参数更新函数配置。
        /// </summary>
        /// <param name="req"><see cref="UpdateFunctionConfigurationRequest"/></param>
        /// <returns><see cref="UpdateFunctionConfigurationResponse"/></returns>
        public UpdateFunctionConfigurationResponse UpdateFunctionConfigurationSync(UpdateFunctionConfigurationRequest req)
        {
            return InternalRequestAsync<UpdateFunctionConfigurationResponse>(req, "UpdateFunctionConfiguration")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口(UpdateTable)用于修改文档型数据库表信息，当前可以支持创建和删除索引。
        /// </summary>
        /// <param name="req"><see cref="UpdateTableRequest"/></param>
        /// <returns><see cref="UpdateTableResponse"/></returns>
        public Task<UpdateTableResponse> UpdateTable(UpdateTableRequest req)
        {
            return InternalRequestAsync<UpdateTableResponse>(req, "UpdateTable");
        }

        /// <summary>
        /// 本接口(UpdateTable)用于修改文档型数据库表信息，当前可以支持创建和删除索引。
        /// </summary>
        /// <param name="req"><see cref="UpdateTableRequest"/></param>
        /// <returns><see cref="UpdateTableResponse"/></returns>
        public UpdateTableResponse UpdateTableSync(UpdateTableRequest req)
        {
            return InternalRequestAsync<UpdateTableResponse>(req, "UpdateTable")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（UpgradePGInstanceToDedicated）用于共享PG升级独享PG。
        /// </summary>
        /// <param name="req"><see cref="UpgradePGInstanceToDedicatedRequest"/></param>
        /// <returns><see cref="UpgradePGInstanceToDedicatedResponse"/></returns>
        public Task<UpgradePGInstanceToDedicatedResponse> UpgradePGInstanceToDedicated(UpgradePGInstanceToDedicatedRequest req)
        {
            return InternalRequestAsync<UpgradePGInstanceToDedicatedResponse>(req, "UpgradePGInstanceToDedicated");
        }

        /// <summary>
        /// 本接口（UpgradePGInstanceToDedicated）用于共享PG升级独享PG。
        /// </summary>
        /// <param name="req"><see cref="UpgradePGInstanceToDedicatedRequest"/></param>
        /// <returns><see cref="UpgradePGInstanceToDedicatedResponse"/></returns>
        public UpgradePGInstanceToDedicatedResponse UpgradePGInstanceToDedicatedSync(UpgradePGInstanceToDedicatedRequest req)
        {
            return InternalRequestAsync<UpgradePGInstanceToDedicatedResponse>(req, "UpgradePGInstanceToDedicated")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 覆盖的校验项包括：
        /// 1. Ownership：域名所有权（TXT/CNAME 记录）；
        /// 2. Cert：证书与域名匹配（CertId 为空时跳过）；
        /// 3. Quota：环境下域名/路径数量配额；
        /// 4. RouteConflict：同域名下路由路径冲突；
        /// 5. DomainConflict：域名被其他环境占用；
        /// 6. InternalAccount：内部域名且非内部账号；
        /// 7. Blacklist：域名黑名单；
        /// 8. CDNResource：AccessType=CDN 时 CDN 资源存在性 / 状态（含 ICP 未备案提示）；
        /// 9. EO：AccessType=EO 时 EdgeOne 侧域名冲突 / 备案 / 归属权预检。
        /// 
        /// 使用方式：
        /// - 调用本接口前置校验，若 Passed=true 表示所有启用检查项均通过，可继续调用 CreateHTTPServiceRoute 正式创建；
        /// - 若 Passed=false，前端应根据各 CheckItem 的 Code 精确渲染对应的错误提示与用户操作指引（如 DNS 归属权配置、ICP 备案指引等），用户修正参数后可重复调用本接口，直到通过后再进行创建。
        /// 
        /// 注意：本接口为只读 dry-run 操作，不落库、不创建任何资源，仅返回各项检查的详细结果。本接口通过不代表 CreateHTTPServiceRoute 必然成功（例如证书运行时状态、并发抢占等仍需创建时最终判定），但本接口不通过则 CreateHTTPServiceRoute 必然不通过。
        /// </summary>
        /// <param name="req"><see cref="VerifyHTTPServiceRouteRequest"/></param>
        /// <returns><see cref="VerifyHTTPServiceRouteResponse"/></returns>
        public Task<VerifyHTTPServiceRouteResponse> VerifyHTTPServiceRoute(VerifyHTTPServiceRouteRequest req)
        {
            return InternalRequestAsync<VerifyHTTPServiceRouteResponse>(req, "VerifyHTTPServiceRoute");
        }

        /// <summary>
        /// 覆盖的校验项包括：
        /// 1. Ownership：域名所有权（TXT/CNAME 记录）；
        /// 2. Cert：证书与域名匹配（CertId 为空时跳过）；
        /// 3. Quota：环境下域名/路径数量配额；
        /// 4. RouteConflict：同域名下路由路径冲突；
        /// 5. DomainConflict：域名被其他环境占用；
        /// 6. InternalAccount：内部域名且非内部账号；
        /// 7. Blacklist：域名黑名单；
        /// 8. CDNResource：AccessType=CDN 时 CDN 资源存在性 / 状态（含 ICP 未备案提示）；
        /// 9. EO：AccessType=EO 时 EdgeOne 侧域名冲突 / 备案 / 归属权预检。
        /// 
        /// 使用方式：
        /// - 调用本接口前置校验，若 Passed=true 表示所有启用检查项均通过，可继续调用 CreateHTTPServiceRoute 正式创建；
        /// - 若 Passed=false，前端应根据各 CheckItem 的 Code 精确渲染对应的错误提示与用户操作指引（如 DNS 归属权配置、ICP 备案指引等），用户修正参数后可重复调用本接口，直到通过后再进行创建。
        /// 
        /// 注意：本接口为只读 dry-run 操作，不落库、不创建任何资源，仅返回各项检查的详细结果。本接口通过不代表 CreateHTTPServiceRoute 必然成功（例如证书运行时状态、并发抢占等仍需创建时最终判定），但本接口不通过则 CreateHTTPServiceRoute 必然不通过。
        /// </summary>
        /// <param name="req"><see cref="VerifyHTTPServiceRouteRequest"/></param>
        /// <returns><see cref="VerifyHTTPServiceRouteResponse"/></returns>
        public VerifyHTTPServiceRouteResponse VerifyHTTPServiceRouteSync(VerifyHTTPServiceRouteRequest req)
        {
            return InternalRequestAsync<VerifyHTTPServiceRouteResponse>(req, "VerifyHTTPServiceRoute")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口VerifyPlatformHTTPServiceRoute用于前置校验平台版HTTP访问服务域名或者路由。覆盖的校验项包括：
        /// 1. Ownership：域名所有权（TXT/CNAME 记录）；
        /// 2. Cert：证书与域名匹配（CertId 为空时跳过）；
        /// 3. Quota：环境下域名/路径数量配额；
        /// 4. RouteConflict：同域名下路由路径冲突；
        /// 5. DomainConflict：域名被其他环境占用；
        /// 6. InternalAccount：内部域名且非内部账号；
        /// 7. Blacklist：域名黑名单；
        /// 8. CDNResource：AccessType=CDN 时 CDN 资源存在性 / 状态（含 ICP 未备案提示）；
        /// 9. EO：AccessType=EO 时 EdgeOne 侧域名冲突 / 备案 / 归属权预检。
        /// 
        /// 使用方式：
        /// - 调用本接口前置校验，若 Passed=true 表示所有启用检查项均通过，可继续调用 CreateHTTPServiceRoute 正式创建；
        /// - 若 Passed=false，前端应根据各 CheckItem 的 Code 精确渲染对应的错误提示与用户操作指引（如 DNS 归属权配置、ICP 备案指引等），用户修正参数后可重复调用本接口，直到通过后再进行创建。
        /// 
        /// 注意：本接口为只读 dry-run 操作，不落库、不创建任何资源，仅返回各项检查的详细结果。本接口通过不代表 CreateHTTPServiceRoute 必然成功（例如证书运行时状态、并发抢占等仍需创建时最终判定），但本接口不通过则 CreateHTTPServiceRoute 必然不通过。
        /// </summary>
        /// <param name="req"><see cref="VerifyPlatformHTTPServiceRouteRequest"/></param>
        /// <returns><see cref="VerifyPlatformHTTPServiceRouteResponse"/></returns>
        public Task<VerifyPlatformHTTPServiceRouteResponse> VerifyPlatformHTTPServiceRoute(VerifyPlatformHTTPServiceRouteRequest req)
        {
            return InternalRequestAsync<VerifyPlatformHTTPServiceRouteResponse>(req, "VerifyPlatformHTTPServiceRoute");
        }

        /// <summary>
        /// 本接口VerifyPlatformHTTPServiceRoute用于前置校验平台版HTTP访问服务域名或者路由。覆盖的校验项包括：
        /// 1. Ownership：域名所有权（TXT/CNAME 记录）；
        /// 2. Cert：证书与域名匹配（CertId 为空时跳过）；
        /// 3. Quota：环境下域名/路径数量配额；
        /// 4. RouteConflict：同域名下路由路径冲突；
        /// 5. DomainConflict：域名被其他环境占用；
        /// 6. InternalAccount：内部域名且非内部账号；
        /// 7. Blacklist：域名黑名单；
        /// 8. CDNResource：AccessType=CDN 时 CDN 资源存在性 / 状态（含 ICP 未备案提示）；
        /// 9. EO：AccessType=EO 时 EdgeOne 侧域名冲突 / 备案 / 归属权预检。
        /// 
        /// 使用方式：
        /// - 调用本接口前置校验，若 Passed=true 表示所有启用检查项均通过，可继续调用 CreateHTTPServiceRoute 正式创建；
        /// - 若 Passed=false，前端应根据各 CheckItem 的 Code 精确渲染对应的错误提示与用户操作指引（如 DNS 归属权配置、ICP 备案指引等），用户修正参数后可重复调用本接口，直到通过后再进行创建。
        /// 
        /// 注意：本接口为只读 dry-run 操作，不落库、不创建任何资源，仅返回各项检查的详细结果。本接口通过不代表 CreateHTTPServiceRoute 必然成功（例如证书运行时状态、并发抢占等仍需创建时最终判定），但本接口不通过则 CreateHTTPServiceRoute 必然不通过。
        /// </summary>
        /// <param name="req"><see cref="VerifyPlatformHTTPServiceRouteRequest"/></param>
        /// <returns><see cref="VerifyPlatformHTTPServiceRouteResponse"/></returns>
        public VerifyPlatformHTTPServiceRouteResponse VerifyPlatformHTTPServiceRouteSync(VerifyPlatformHTTPServiceRouteRequest req)
        {
            return InternalRequestAsync<VerifyPlatformHTTPServiceRouteResponse>(req, "VerifyPlatformHTTPServiceRoute")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

    }
}
