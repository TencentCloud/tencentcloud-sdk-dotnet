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

namespace TencentCloud.Tse.V20201207
{

   using System.Threading.Tasks;
   using TencentCloud.Tse.V20201207.Models;

   public class TseClient : TencentCloud.Common.AbstractClient{

       private const string endpoint = "tse.tencentcloudapi.com";
       private const string version = "2020-12-07";
       private const string sdkVersion = "SDK_NET_3.0.1551";

        /// <summary>
        /// Client constructor.
        /// </summary>
        /// <param name="credential">Credentials.</param>
        /// <param name="region">Region name, such as "ap-guangzhou".</param>
        public TseClient(TencentCloud.Common.Credential credential, string region)
            : this(credential, region, new TencentCloud.Common.Profile.ClientProfile { Language = TencentCloud.Common.Profile.Language.ZH_CN })
        {

        }

        /// <summary>
        /// Client Constructor.
        /// </summary>
        /// <param name="credential">Credentials.</param>
        /// <param name="region">Region name, such as "ap-guangzhou".</param>
        /// <param name="profile">Client profiles.</param>
        public TseClient(TencentCloud.Common.Credential credential, string region, TencentCloud.Common.Profile.ClientProfile profile)
            : base(endpoint, version, credential, region, profile)
        {
            SdkVersion = sdkVersion;
        }

        /// <summary>
        /// 为资源（模型 API / MCP Server）添加消费者组授权。
        /// </summary>
        /// <param name="req"><see cref="AddCloudNativeAPIGatewayConsumerGroupAuthRequest"/></param>
        /// <returns><see cref="AddCloudNativeAPIGatewayConsumerGroupAuthResponse"/></returns>
        public Task<AddCloudNativeAPIGatewayConsumerGroupAuthResponse> AddCloudNativeAPIGatewayConsumerGroupAuth(AddCloudNativeAPIGatewayConsumerGroupAuthRequest req)
        {
            return InternalRequestAsync<AddCloudNativeAPIGatewayConsumerGroupAuthResponse>(req, "AddCloudNativeAPIGatewayConsumerGroupAuth");
        }

        /// <summary>
        /// 为资源（模型 API / MCP Server）添加消费者组授权。
        /// </summary>
        /// <param name="req"><see cref="AddCloudNativeAPIGatewayConsumerGroupAuthRequest"/></param>
        /// <returns><see cref="AddCloudNativeAPIGatewayConsumerGroupAuthResponse"/></returns>
        public AddCloudNativeAPIGatewayConsumerGroupAuthResponse AddCloudNativeAPIGatewayConsumerGroupAuthSync(AddCloudNativeAPIGatewayConsumerGroupAuthRequest req)
        {
            return InternalRequestAsync<AddCloudNativeAPIGatewayConsumerGroupAuthResponse>(req, "AddCloudNativeAPIGatewayConsumerGroupAuth")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 将消费者添加到消费者组。
        /// </summary>
        /// <param name="req"><see cref="AddCloudNativeAPIGatewayConsumerInGroupRequest"/></param>
        /// <returns><see cref="AddCloudNativeAPIGatewayConsumerInGroupResponse"/></returns>
        public Task<AddCloudNativeAPIGatewayConsumerInGroupResponse> AddCloudNativeAPIGatewayConsumerInGroup(AddCloudNativeAPIGatewayConsumerInGroupRequest req)
        {
            return InternalRequestAsync<AddCloudNativeAPIGatewayConsumerInGroupResponse>(req, "AddCloudNativeAPIGatewayConsumerInGroup");
        }

        /// <summary>
        /// 将消费者添加到消费者组。
        /// </summary>
        /// <param name="req"><see cref="AddCloudNativeAPIGatewayConsumerInGroupRequest"/></param>
        /// <returns><see cref="AddCloudNativeAPIGatewayConsumerInGroupResponse"/></returns>
        public AddCloudNativeAPIGatewayConsumerInGroupResponse AddCloudNativeAPIGatewayConsumerInGroupSync(AddCloudNativeAPIGatewayConsumerInGroupRequest req)
        {
            return InternalRequestAsync<AddCloudNativeAPIGatewayConsumerInGroupResponse>(req, "AddCloudNativeAPIGatewayConsumerInGroup")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 弹性伸缩策略批量绑定网关分组
        /// </summary>
        /// <param name="req"><see cref="BindAutoScalerResourceStrategyToGroupsRequest"/></param>
        /// <returns><see cref="BindAutoScalerResourceStrategyToGroupsResponse"/></returns>
        public Task<BindAutoScalerResourceStrategyToGroupsResponse> BindAutoScalerResourceStrategyToGroups(BindAutoScalerResourceStrategyToGroupsRequest req)
        {
            return InternalRequestAsync<BindAutoScalerResourceStrategyToGroupsResponse>(req, "BindAutoScalerResourceStrategyToGroups");
        }

        /// <summary>
        /// 弹性伸缩策略批量绑定网关分组
        /// </summary>
        /// <param name="req"><see cref="BindAutoScalerResourceStrategyToGroupsRequest"/></param>
        /// <returns><see cref="BindAutoScalerResourceStrategyToGroupsResponse"/></returns>
        public BindAutoScalerResourceStrategyToGroupsResponse BindAutoScalerResourceStrategyToGroupsSync(BindAutoScalerResourceStrategyToGroupsRequest req)
        {
            return InternalRequestAsync<BindAutoScalerResourceStrategyToGroupsResponse>(req, "BindAutoScalerResourceStrategyToGroups")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 关闭 WAF 防护
        /// </summary>
        /// <param name="req"><see cref="CloseWafProtectionRequest"/></param>
        /// <returns><see cref="CloseWafProtectionResponse"/></returns>
        public Task<CloseWafProtectionResponse> CloseWafProtection(CloseWafProtectionRequest req)
        {
            return InternalRequestAsync<CloseWafProtectionResponse>(req, "CloseWafProtection");
        }

        /// <summary>
        /// 关闭 WAF 防护
        /// </summary>
        /// <param name="req"><see cref="CloseWafProtectionRequest"/></param>
        /// <returns><see cref="CloseWafProtectionResponse"/></returns>
        public CloseWafProtectionResponse CloseWafProtectionSync(CloseWafProtectionRequest req)
        {
            return InternalRequestAsync<CloseWafProtectionResponse>(req, "CloseWafProtection")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建自定义安全服务策略。支持按方向审核、外部鉴权、送审窗口与优先级。3.9.9 起每个资源每项能力合计最多绑定 50 条策略，PII 按日志和转发分别计数。相同资源与策略重复绑定不重复占用。超过上限返回 LimitExceeded.LimitExceeded。
        /// </summary>
        /// <param name="req"><see cref="CreateAIGWCustomGuardrailPolicyRequest"/></param>
        /// <returns><see cref="CreateAIGWCustomGuardrailPolicyResponse"/></returns>
        public Task<CreateAIGWCustomGuardrailPolicyResponse> CreateAIGWCustomGuardrailPolicy(CreateAIGWCustomGuardrailPolicyRequest req)
        {
            return InternalRequestAsync<CreateAIGWCustomGuardrailPolicyResponse>(req, "CreateAIGWCustomGuardrailPolicy");
        }

        /// <summary>
        /// 创建自定义安全服务策略。支持按方向审核、外部鉴权、送审窗口与优先级。3.9.9 起每个资源每项能力合计最多绑定 50 条策略，PII 按日志和转发分别计数。相同资源与策略重复绑定不重复占用。超过上限返回 LimitExceeded.LimitExceeded。
        /// </summary>
        /// <param name="req"><see cref="CreateAIGWCustomGuardrailPolicyRequest"/></param>
        /// <returns><see cref="CreateAIGWCustomGuardrailPolicyResponse"/></returns>
        public CreateAIGWCustomGuardrailPolicyResponse CreateAIGWCustomGuardrailPolicySync(CreateAIGWCustomGuardrailPolicyRequest req)
        {
            return InternalRequestAsync<CreateAIGWCustomGuardrailPolicyResponse>(req, "CreateAIGWCustomGuardrailPolicy")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建弹性伸缩策略
        /// </summary>
        /// <param name="req"><see cref="CreateAutoScalerResourceStrategyRequest"/></param>
        /// <returns><see cref="CreateAutoScalerResourceStrategyResponse"/></returns>
        public Task<CreateAutoScalerResourceStrategyResponse> CreateAutoScalerResourceStrategy(CreateAutoScalerResourceStrategyRequest req)
        {
            return InternalRequestAsync<CreateAutoScalerResourceStrategyResponse>(req, "CreateAutoScalerResourceStrategy");
        }

        /// <summary>
        /// 创建弹性伸缩策略
        /// </summary>
        /// <param name="req"><see cref="CreateAutoScalerResourceStrategyRequest"/></param>
        /// <returns><see cref="CreateAutoScalerResourceStrategyResponse"/></returns>
        public CreateAutoScalerResourceStrategyResponse CreateAutoScalerResourceStrategySync(CreateAutoScalerResourceStrategyRequest req)
        {
            return InternalRequestAsync<CreateAutoScalerResourceStrategyResponse>(req, "CreateAutoScalerResourceStrategy")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建云原生API网关实例
        /// </summary>
        /// <param name="req"><see cref="CreateCloudNativeAPIGatewayRequest"/></param>
        /// <returns><see cref="CreateCloudNativeAPIGatewayResponse"/></returns>
        public Task<CreateCloudNativeAPIGatewayResponse> CreateCloudNativeAPIGateway(CreateCloudNativeAPIGatewayRequest req)
        {
            return InternalRequestAsync<CreateCloudNativeAPIGatewayResponse>(req, "CreateCloudNativeAPIGateway");
        }

        /// <summary>
        /// 创建云原生API网关实例
        /// </summary>
        /// <param name="req"><see cref="CreateCloudNativeAPIGatewayRequest"/></param>
        /// <returns><see cref="CreateCloudNativeAPIGatewayResponse"/></returns>
        public CreateCloudNativeAPIGatewayResponse CreateCloudNativeAPIGatewaySync(CreateCloudNativeAPIGatewayRequest req)
        {
            return InternalRequestAsync<CreateCloudNativeAPIGatewayResponse>(req, "CreateCloudNativeAPIGateway")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建云原生网关的灰度规则
        /// </summary>
        /// <param name="req"><see cref="CreateCloudNativeAPIGatewayCanaryRuleRequest"/></param>
        /// <returns><see cref="CreateCloudNativeAPIGatewayCanaryRuleResponse"/></returns>
        public Task<CreateCloudNativeAPIGatewayCanaryRuleResponse> CreateCloudNativeAPIGatewayCanaryRule(CreateCloudNativeAPIGatewayCanaryRuleRequest req)
        {
            return InternalRequestAsync<CreateCloudNativeAPIGatewayCanaryRuleResponse>(req, "CreateCloudNativeAPIGatewayCanaryRule");
        }

        /// <summary>
        /// 创建云原生网关的灰度规则
        /// </summary>
        /// <param name="req"><see cref="CreateCloudNativeAPIGatewayCanaryRuleRequest"/></param>
        /// <returns><see cref="CreateCloudNativeAPIGatewayCanaryRuleResponse"/></returns>
        public CreateCloudNativeAPIGatewayCanaryRuleResponse CreateCloudNativeAPIGatewayCanaryRuleSync(CreateCloudNativeAPIGatewayCanaryRuleRequest req)
        {
            return InternalRequestAsync<CreateCloudNativeAPIGatewayCanaryRuleResponse>(req, "CreateCloudNativeAPIGatewayCanaryRule")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建云原生网关证书
        /// </summary>
        /// <param name="req"><see cref="CreateCloudNativeAPIGatewayCertificateRequest"/></param>
        /// <returns><see cref="CreateCloudNativeAPIGatewayCertificateResponse"/></returns>
        public Task<CreateCloudNativeAPIGatewayCertificateResponse> CreateCloudNativeAPIGatewayCertificate(CreateCloudNativeAPIGatewayCertificateRequest req)
        {
            return InternalRequestAsync<CreateCloudNativeAPIGatewayCertificateResponse>(req, "CreateCloudNativeAPIGatewayCertificate");
        }

        /// <summary>
        /// 创建云原生网关证书
        /// </summary>
        /// <param name="req"><see cref="CreateCloudNativeAPIGatewayCertificateRequest"/></param>
        /// <returns><see cref="CreateCloudNativeAPIGatewayCertificateResponse"/></returns>
        public CreateCloudNativeAPIGatewayCertificateResponse CreateCloudNativeAPIGatewayCertificateSync(CreateCloudNativeAPIGatewayCertificateRequest req)
        {
            return InternalRequestAsync<CreateCloudNativeAPIGatewayCertificateResponse>(req, "CreateCloudNativeAPIGatewayCertificate")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建AI网关消费者。
        /// 【消费者 API Key 有效期 v1.0.7】SecretBindType=AutoGenerate 时 AutoSecretKey 支持可选 Validity，期限规则与单条创建一致。Explicit Existing/None 禁止传 AutoSecretKey；省略 SecretBindType 沿用旧绑定推断，不处理 AutoSecretKey。返回 ID 为消费者 ID，不是密钥 ID。
        /// </summary>
        /// <param name="req"><see cref="CreateCloudNativeAPIGatewayConsumerRequest"/></param>
        /// <returns><see cref="CreateCloudNativeAPIGatewayConsumerResponse"/></returns>
        public Task<CreateCloudNativeAPIGatewayConsumerResponse> CreateCloudNativeAPIGatewayConsumer(CreateCloudNativeAPIGatewayConsumerRequest req)
        {
            return InternalRequestAsync<CreateCloudNativeAPIGatewayConsumerResponse>(req, "CreateCloudNativeAPIGatewayConsumer");
        }

        /// <summary>
        /// 创建AI网关消费者。
        /// 【消费者 API Key 有效期 v1.0.7】SecretBindType=AutoGenerate 时 AutoSecretKey 支持可选 Validity，期限规则与单条创建一致。Explicit Existing/None 禁止传 AutoSecretKey；省略 SecretBindType 沿用旧绑定推断，不处理 AutoSecretKey。返回 ID 为消费者 ID，不是密钥 ID。
        /// </summary>
        /// <param name="req"><see cref="CreateCloudNativeAPIGatewayConsumerRequest"/></param>
        /// <returns><see cref="CreateCloudNativeAPIGatewayConsumerResponse"/></returns>
        public CreateCloudNativeAPIGatewayConsumerResponse CreateCloudNativeAPIGatewayConsumerSync(CreateCloudNativeAPIGatewayConsumerRequest req)
        {
            return InternalRequestAsync<CreateCloudNativeAPIGatewayConsumerResponse>(req, "CreateCloudNativeAPIGatewayConsumer")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建消费者组。
        /// </summary>
        /// <param name="req"><see cref="CreateCloudNativeAPIGatewayConsumerGroupRequest"/></param>
        /// <returns><see cref="CreateCloudNativeAPIGatewayConsumerGroupResponse"/></returns>
        public Task<CreateCloudNativeAPIGatewayConsumerGroupResponse> CreateCloudNativeAPIGatewayConsumerGroup(CreateCloudNativeAPIGatewayConsumerGroupRequest req)
        {
            return InternalRequestAsync<CreateCloudNativeAPIGatewayConsumerGroupResponse>(req, "CreateCloudNativeAPIGatewayConsumerGroup");
        }

        /// <summary>
        /// 创建消费者组。
        /// </summary>
        /// <param name="req"><see cref="CreateCloudNativeAPIGatewayConsumerGroupRequest"/></param>
        /// <returns><see cref="CreateCloudNativeAPIGatewayConsumerGroupResponse"/></returns>
        public CreateCloudNativeAPIGatewayConsumerGroupResponse CreateCloudNativeAPIGatewayConsumerGroupSync(CreateCloudNativeAPIGatewayConsumerGroupRequest req)
        {
            return InternalRequestAsync<CreateCloudNativeAPIGatewayConsumerGroupResponse>(req, "CreateCloudNativeAPIGatewayConsumerGroup")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建 LLM 模型 API。AUTO 智能路由可通过 ModelServiceRoute.AutoRouteConfig.CompressionEnabled 开启智能压缩，要求 Chat 场景、网关不低于 3.9.9 且具备上下文压缩能力。CompressionStatus、CompressionError 为只读查询字段，提交时忽略。敏感信息路由可通过 SensitiveWordRoute.PolicyIds 引用已启用且覆盖该模型 API 的内容安全策略。
        /// </summary>
        /// <param name="req"><see cref="CreateCloudNativeAPIGatewayLLMModelAPIRequest"/></param>
        /// <returns><see cref="CreateCloudNativeAPIGatewayLLMModelAPIResponse"/></returns>
        public Task<CreateCloudNativeAPIGatewayLLMModelAPIResponse> CreateCloudNativeAPIGatewayLLMModelAPI(CreateCloudNativeAPIGatewayLLMModelAPIRequest req)
        {
            return InternalRequestAsync<CreateCloudNativeAPIGatewayLLMModelAPIResponse>(req, "CreateCloudNativeAPIGatewayLLMModelAPI");
        }

        /// <summary>
        /// 创建 LLM 模型 API。AUTO 智能路由可通过 ModelServiceRoute.AutoRouteConfig.CompressionEnabled 开启智能压缩，要求 Chat 场景、网关不低于 3.9.9 且具备上下文压缩能力。CompressionStatus、CompressionError 为只读查询字段，提交时忽略。敏感信息路由可通过 SensitiveWordRoute.PolicyIds 引用已启用且覆盖该模型 API 的内容安全策略。
        /// </summary>
        /// <param name="req"><see cref="CreateCloudNativeAPIGatewayLLMModelAPIRequest"/></param>
        /// <returns><see cref="CreateCloudNativeAPIGatewayLLMModelAPIResponse"/></returns>
        public CreateCloudNativeAPIGatewayLLMModelAPIResponse CreateCloudNativeAPIGatewayLLMModelAPISync(CreateCloudNativeAPIGatewayLLMModelAPIRequest req)
        {
            return InternalRequestAsync<CreateCloudNativeAPIGatewayLLMModelAPIResponse>(req, "CreateCloudNativeAPIGatewayLLMModelAPI")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建指定网关实例内的 LLM 模型服务。同一网关下 Name 唯一。可为明确请求 gzip 的供应商选择是否关闭上游压缩协商。
        /// </summary>
        /// <param name="req"><see cref="CreateCloudNativeAPIGatewayLLMModelServiceRequest"/></param>
        /// <returns><see cref="CreateCloudNativeAPIGatewayLLMModelServiceResponse"/></returns>
        public Task<CreateCloudNativeAPIGatewayLLMModelServiceResponse> CreateCloudNativeAPIGatewayLLMModelService(CreateCloudNativeAPIGatewayLLMModelServiceRequest req)
        {
            return InternalRequestAsync<CreateCloudNativeAPIGatewayLLMModelServiceResponse>(req, "CreateCloudNativeAPIGatewayLLMModelService");
        }

        /// <summary>
        /// 创建指定网关实例内的 LLM 模型服务。同一网关下 Name 唯一。可为明确请求 gzip 的供应商选择是否关闭上游压缩协商。
        /// </summary>
        /// <param name="req"><see cref="CreateCloudNativeAPIGatewayLLMModelServiceRequest"/></param>
        /// <returns><see cref="CreateCloudNativeAPIGatewayLLMModelServiceResponse"/></returns>
        public CreateCloudNativeAPIGatewayLLMModelServiceResponse CreateCloudNativeAPIGatewayLLMModelServiceSync(CreateCloudNativeAPIGatewayLLMModelServiceRequest req)
        {
            return InternalRequestAsync<CreateCloudNativeAPIGatewayLLMModelServiceResponse>(req, "CreateCloudNativeAPIGatewayLLMModelService")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建公网网络配置
        /// </summary>
        /// <param name="req"><see cref="CreateCloudNativeAPIGatewayPublicNetworkRequest"/></param>
        /// <returns><see cref="CreateCloudNativeAPIGatewayPublicNetworkResponse"/></returns>
        public Task<CreateCloudNativeAPIGatewayPublicNetworkResponse> CreateCloudNativeAPIGatewayPublicNetwork(CreateCloudNativeAPIGatewayPublicNetworkRequest req)
        {
            return InternalRequestAsync<CreateCloudNativeAPIGatewayPublicNetworkResponse>(req, "CreateCloudNativeAPIGatewayPublicNetwork");
        }

        /// <summary>
        /// 创建公网网络配置
        /// </summary>
        /// <param name="req"><see cref="CreateCloudNativeAPIGatewayPublicNetworkRequest"/></param>
        /// <returns><see cref="CreateCloudNativeAPIGatewayPublicNetworkResponse"/></returns>
        public CreateCloudNativeAPIGatewayPublicNetworkResponse CreateCloudNativeAPIGatewayPublicNetworkSync(CreateCloudNativeAPIGatewayPublicNetworkRequest req)
        {
            return InternalRequestAsync<CreateCloudNativeAPIGatewayPublicNetworkResponse>(req, "CreateCloudNativeAPIGatewayPublicNetwork")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建云原生网关路由
        /// </summary>
        /// <param name="req"><see cref="CreateCloudNativeAPIGatewayRouteRequest"/></param>
        /// <returns><see cref="CreateCloudNativeAPIGatewayRouteResponse"/></returns>
        public Task<CreateCloudNativeAPIGatewayRouteResponse> CreateCloudNativeAPIGatewayRoute(CreateCloudNativeAPIGatewayRouteRequest req)
        {
            return InternalRequestAsync<CreateCloudNativeAPIGatewayRouteResponse>(req, "CreateCloudNativeAPIGatewayRoute");
        }

        /// <summary>
        /// 创建云原生网关路由
        /// </summary>
        /// <param name="req"><see cref="CreateCloudNativeAPIGatewayRouteRequest"/></param>
        /// <returns><see cref="CreateCloudNativeAPIGatewayRouteResponse"/></returns>
        public CreateCloudNativeAPIGatewayRouteResponse CreateCloudNativeAPIGatewayRouteSync(CreateCloudNativeAPIGatewayRouteRequest req)
        {
            return InternalRequestAsync<CreateCloudNativeAPIGatewayRouteResponse>(req, "CreateCloudNativeAPIGatewayRoute")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建云原生网关限流插件(路由)
        /// </summary>
        /// <param name="req"><see cref="CreateCloudNativeAPIGatewayRouteRateLimitRequest"/></param>
        /// <returns><see cref="CreateCloudNativeAPIGatewayRouteRateLimitResponse"/></returns>
        public Task<CreateCloudNativeAPIGatewayRouteRateLimitResponse> CreateCloudNativeAPIGatewayRouteRateLimit(CreateCloudNativeAPIGatewayRouteRateLimitRequest req)
        {
            return InternalRequestAsync<CreateCloudNativeAPIGatewayRouteRateLimitResponse>(req, "CreateCloudNativeAPIGatewayRouteRateLimit");
        }

        /// <summary>
        /// 创建云原生网关限流插件(路由)
        /// </summary>
        /// <param name="req"><see cref="CreateCloudNativeAPIGatewayRouteRateLimitRequest"/></param>
        /// <returns><see cref="CreateCloudNativeAPIGatewayRouteRateLimitResponse"/></returns>
        public CreateCloudNativeAPIGatewayRouteRateLimitResponse CreateCloudNativeAPIGatewayRouteRateLimitSync(CreateCloudNativeAPIGatewayRouteRateLimitRequest req)
        {
            return InternalRequestAsync<CreateCloudNativeAPIGatewayRouteRateLimitResponse>(req, "CreateCloudNativeAPIGatewayRouteRateLimit")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建消费者密钥。
        /// 【消费者批量自动分配 API Key｜修改：内部并发/配额逻辑，字段不变】消费者密钥单条创建在事务中使用与批量预留相同的实例写锁，配额检查使用当前锁定读，避免单条与批量并发绕过配额。仍是单条创建；原 GenerateType、请求字段、既有配额错误语义及 Result.Success/ID 不变，不增加 ConsumerIds/ClientToken。
        /// 【消费者 API Key 有效期 v1.0.7】私有消费者 ApiKey 新增可选 Validity。网关版本 >=3.9.9 省略时默认 90 个自然日、Asia/Shanghai；显式 Permanent 表示永久，旧版本省略保持永久、显式传入拒绝。System 新 Key 初始化一次性明文展示机会；Custom/KMS 不授予展示机会。有限期 KMS 依赖服务端同步能力。
        /// </summary>
        /// <param name="req"><see cref="CreateCloudNativeAPIGatewaySecretKeyRequest"/></param>
        /// <returns><see cref="CreateCloudNativeAPIGatewaySecretKeyResponse"/></returns>
        public Task<CreateCloudNativeAPIGatewaySecretKeyResponse> CreateCloudNativeAPIGatewaySecretKey(CreateCloudNativeAPIGatewaySecretKeyRequest req)
        {
            return InternalRequestAsync<CreateCloudNativeAPIGatewaySecretKeyResponse>(req, "CreateCloudNativeAPIGatewaySecretKey");
        }

        /// <summary>
        /// 创建消费者密钥。
        /// 【消费者批量自动分配 API Key｜修改：内部并发/配额逻辑，字段不变】消费者密钥单条创建在事务中使用与批量预留相同的实例写锁，配额检查使用当前锁定读，避免单条与批量并发绕过配额。仍是单条创建；原 GenerateType、请求字段、既有配额错误语义及 Result.Success/ID 不变，不增加 ConsumerIds/ClientToken。
        /// 【消费者 API Key 有效期 v1.0.7】私有消费者 ApiKey 新增可选 Validity。网关版本 >=3.9.9 省略时默认 90 个自然日、Asia/Shanghai；显式 Permanent 表示永久，旧版本省略保持永久、显式传入拒绝。System 新 Key 初始化一次性明文展示机会；Custom/KMS 不授予展示机会。有限期 KMS 依赖服务端同步能力。
        /// </summary>
        /// <param name="req"><see cref="CreateCloudNativeAPIGatewaySecretKeyRequest"/></param>
        /// <returns><see cref="CreateCloudNativeAPIGatewaySecretKeyResponse"/></returns>
        public CreateCloudNativeAPIGatewaySecretKeyResponse CreateCloudNativeAPIGatewaySecretKeySync(CreateCloudNativeAPIGatewaySecretKeyRequest req)
        {
            return InternalRequestAsync<CreateCloudNativeAPIGatewaySecretKeyResponse>(req, "CreateCloudNativeAPIGatewaySecretKey")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建云原生网关服务
        /// </summary>
        /// <param name="req"><see cref="CreateCloudNativeAPIGatewayServiceRequest"/></param>
        /// <returns><see cref="CreateCloudNativeAPIGatewayServiceResponse"/></returns>
        public Task<CreateCloudNativeAPIGatewayServiceResponse> CreateCloudNativeAPIGatewayService(CreateCloudNativeAPIGatewayServiceRequest req)
        {
            return InternalRequestAsync<CreateCloudNativeAPIGatewayServiceResponse>(req, "CreateCloudNativeAPIGatewayService");
        }

        /// <summary>
        /// 创建云原生网关服务
        /// </summary>
        /// <param name="req"><see cref="CreateCloudNativeAPIGatewayServiceRequest"/></param>
        /// <returns><see cref="CreateCloudNativeAPIGatewayServiceResponse"/></returns>
        public CreateCloudNativeAPIGatewayServiceResponse CreateCloudNativeAPIGatewayServiceSync(CreateCloudNativeAPIGatewayServiceRequest req)
        {
            return InternalRequestAsync<CreateCloudNativeAPIGatewayServiceResponse>(req, "CreateCloudNativeAPIGatewayService")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建云原生网关限流插件(服务)
        /// </summary>
        /// <param name="req"><see cref="CreateCloudNativeAPIGatewayServiceRateLimitRequest"/></param>
        /// <returns><see cref="CreateCloudNativeAPIGatewayServiceRateLimitResponse"/></returns>
        public Task<CreateCloudNativeAPIGatewayServiceRateLimitResponse> CreateCloudNativeAPIGatewayServiceRateLimit(CreateCloudNativeAPIGatewayServiceRateLimitRequest req)
        {
            return InternalRequestAsync<CreateCloudNativeAPIGatewayServiceRateLimitResponse>(req, "CreateCloudNativeAPIGatewayServiceRateLimit");
        }

        /// <summary>
        /// 创建云原生网关限流插件(服务)
        /// </summary>
        /// <param name="req"><see cref="CreateCloudNativeAPIGatewayServiceRateLimitRequest"/></param>
        /// <returns><see cref="CreateCloudNativeAPIGatewayServiceRateLimitResponse"/></returns>
        public CreateCloudNativeAPIGatewayServiceRateLimitResponse CreateCloudNativeAPIGatewayServiceRateLimitSync(CreateCloudNativeAPIGatewayServiceRateLimitRequest req)
        {
            return InternalRequestAsync<CreateCloudNativeAPIGatewayServiceRateLimitResponse>(req, "CreateCloudNativeAPIGatewayServiceRateLimit")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建配置文件
        /// </summary>
        /// <param name="req"><see cref="CreateConfigFileRequest"/></param>
        /// <returns><see cref="CreateConfigFileResponse"/></returns>
        public Task<CreateConfigFileResponse> CreateConfigFile(CreateConfigFileRequest req)
        {
            return InternalRequestAsync<CreateConfigFileResponse>(req, "CreateConfigFile");
        }

        /// <summary>
        /// 创建配置文件
        /// </summary>
        /// <param name="req"><see cref="CreateConfigFileRequest"/></param>
        /// <returns><see cref="CreateConfigFileResponse"/></returns>
        public CreateConfigFileResponse CreateConfigFileSync(CreateConfigFileRequest req)
        {
            return InternalRequestAsync<CreateConfigFileResponse>(req, "CreateConfigFile")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建服务治理中心配置文件组
        /// </summary>
        /// <param name="req"><see cref="CreateConfigFileGroupRequest"/></param>
        /// <returns><see cref="CreateConfigFileGroupResponse"/></returns>
        public Task<CreateConfigFileGroupResponse> CreateConfigFileGroup(CreateConfigFileGroupRequest req)
        {
            return InternalRequestAsync<CreateConfigFileGroupResponse>(req, "CreateConfigFileGroup");
        }

        /// <summary>
        /// 创建服务治理中心配置文件组
        /// </summary>
        /// <param name="req"><see cref="CreateConfigFileGroupRequest"/></param>
        /// <returns><see cref="CreateConfigFileGroupResponse"/></returns>
        public CreateConfigFileGroupResponse CreateConfigFileGroupSync(CreateConfigFileGroupRequest req)
        {
            return InternalRequestAsync<CreateConfigFileGroupResponse>(req, "CreateConfigFileGroup")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建引擎实例
        /// </summary>
        /// <param name="req"><see cref="CreateEngineRequest"/></param>
        /// <returns><see cref="CreateEngineResponse"/></returns>
        public Task<CreateEngineResponse> CreateEngine(CreateEngineRequest req)
        {
            return InternalRequestAsync<CreateEngineResponse>(req, "CreateEngine");
        }

        /// <summary>
        /// 创建引擎实例
        /// </summary>
        /// <param name="req"><see cref="CreateEngineRequest"/></param>
        /// <returns><see cref="CreateEngineResponse"/></returns>
        public CreateEngineResponse CreateEngineSync(CreateEngineRequest req)
        {
            return InternalRequestAsync<CreateEngineResponse>(req, "CreateEngine")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建治理中心服务别名
        /// </summary>
        /// <param name="req"><see cref="CreateGovernanceAliasRequest"/></param>
        /// <returns><see cref="CreateGovernanceAliasResponse"/></returns>
        public Task<CreateGovernanceAliasResponse> CreateGovernanceAlias(CreateGovernanceAliasRequest req)
        {
            return InternalRequestAsync<CreateGovernanceAliasResponse>(req, "CreateGovernanceAlias");
        }

        /// <summary>
        /// 创建治理中心服务别名
        /// </summary>
        /// <param name="req"><see cref="CreateGovernanceAliasRequest"/></param>
        /// <returns><see cref="CreateGovernanceAliasResponse"/></returns>
        public CreateGovernanceAliasResponse CreateGovernanceAliasSync(CreateGovernanceAliasRequest req)
        {
            return InternalRequestAsync<CreateGovernanceAliasResponse>(req, "CreateGovernanceAlias")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建服务实例
        /// </summary>
        /// <param name="req"><see cref="CreateGovernanceInstancesRequest"/></param>
        /// <returns><see cref="CreateGovernanceInstancesResponse"/></returns>
        public Task<CreateGovernanceInstancesResponse> CreateGovernanceInstances(CreateGovernanceInstancesRequest req)
        {
            return InternalRequestAsync<CreateGovernanceInstancesResponse>(req, "CreateGovernanceInstances");
        }

        /// <summary>
        /// 创建服务实例
        /// </summary>
        /// <param name="req"><see cref="CreateGovernanceInstancesRequest"/></param>
        /// <returns><see cref="CreateGovernanceInstancesResponse"/></returns>
        public CreateGovernanceInstancesResponse CreateGovernanceInstancesSync(CreateGovernanceInstancesRequest req)
        {
            return InternalRequestAsync<CreateGovernanceInstancesResponse>(req, "CreateGovernanceInstances")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建泳道组
        /// </summary>
        /// <param name="req"><see cref="CreateGovernanceLaneGroupsRequest"/></param>
        /// <returns><see cref="CreateGovernanceLaneGroupsResponse"/></returns>
        public Task<CreateGovernanceLaneGroupsResponse> CreateGovernanceLaneGroups(CreateGovernanceLaneGroupsRequest req)
        {
            return InternalRequestAsync<CreateGovernanceLaneGroupsResponse>(req, "CreateGovernanceLaneGroups");
        }

        /// <summary>
        /// 创建泳道组
        /// </summary>
        /// <param name="req"><see cref="CreateGovernanceLaneGroupsRequest"/></param>
        /// <returns><see cref="CreateGovernanceLaneGroupsResponse"/></returns>
        public CreateGovernanceLaneGroupsResponse CreateGovernanceLaneGroupsSync(CreateGovernanceLaneGroupsRequest req)
        {
            return InternalRequestAsync<CreateGovernanceLaneGroupsResponse>(req, "CreateGovernanceLaneGroups")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建治理中心命名空间
        /// </summary>
        /// <param name="req"><see cref="CreateGovernanceNamespacesRequest"/></param>
        /// <returns><see cref="CreateGovernanceNamespacesResponse"/></returns>
        public Task<CreateGovernanceNamespacesResponse> CreateGovernanceNamespaces(CreateGovernanceNamespacesRequest req)
        {
            return InternalRequestAsync<CreateGovernanceNamespacesResponse>(req, "CreateGovernanceNamespaces");
        }

        /// <summary>
        /// 创建治理中心命名空间
        /// </summary>
        /// <param name="req"><see cref="CreateGovernanceNamespacesRequest"/></param>
        /// <returns><see cref="CreateGovernanceNamespacesResponse"/></returns>
        public CreateGovernanceNamespacesResponse CreateGovernanceNamespacesSync(CreateGovernanceNamespacesRequest req)
        {
            return InternalRequestAsync<CreateGovernanceNamespacesResponse>(req, "CreateGovernanceNamespaces")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建治理中心服务
        /// </summary>
        /// <param name="req"><see cref="CreateGovernanceServicesRequest"/></param>
        /// <returns><see cref="CreateGovernanceServicesResponse"/></returns>
        public Task<CreateGovernanceServicesResponse> CreateGovernanceServices(CreateGovernanceServicesRequest req)
        {
            return InternalRequestAsync<CreateGovernanceServicesResponse>(req, "CreateGovernanceServices");
        }

        /// <summary>
        /// 创建治理中心服务
        /// </summary>
        /// <param name="req"><see cref="CreateGovernanceServicesRequest"/></param>
        /// <returns><see cref="CreateGovernanceServicesResponse"/></returns>
        public CreateGovernanceServicesResponse CreateGovernanceServicesSync(CreateGovernanceServicesRequest req)
        {
            return InternalRequestAsync<CreateGovernanceServicesResponse>(req, "CreateGovernanceServices")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建云原生网关引擎分组
        /// </summary>
        /// <param name="req"><see cref="CreateNativeGatewayServerGroupRequest"/></param>
        /// <returns><see cref="CreateNativeGatewayServerGroupResponse"/></returns>
        public Task<CreateNativeGatewayServerGroupResponse> CreateNativeGatewayServerGroup(CreateNativeGatewayServerGroupRequest req)
        {
            return InternalRequestAsync<CreateNativeGatewayServerGroupResponse>(req, "CreateNativeGatewayServerGroup");
        }

        /// <summary>
        /// 创建云原生网关引擎分组
        /// </summary>
        /// <param name="req"><see cref="CreateNativeGatewayServerGroupRequest"/></param>
        /// <returns><see cref="CreateNativeGatewayServerGroupResponse"/></returns>
        public CreateNativeGatewayServerGroupResponse CreateNativeGatewayServerGroupSync(CreateNativeGatewayServerGroupRequest req)
        {
            return InternalRequestAsync<CreateNativeGatewayServerGroupResponse>(req, "CreateNativeGatewayServerGroup")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建网关服务来源
        /// </summary>
        /// <param name="req"><see cref="CreateNativeGatewayServiceSourceRequest"/></param>
        /// <returns><see cref="CreateNativeGatewayServiceSourceResponse"/></returns>
        public Task<CreateNativeGatewayServiceSourceResponse> CreateNativeGatewayServiceSource(CreateNativeGatewayServiceSourceRequest req)
        {
            return InternalRequestAsync<CreateNativeGatewayServiceSourceResponse>(req, "CreateNativeGatewayServiceSource");
        }

        /// <summary>
        /// 创建网关服务来源
        /// </summary>
        /// <param name="req"><see cref="CreateNativeGatewayServiceSourceRequest"/></param>
        /// <returns><see cref="CreateNativeGatewayServiceSourceResponse"/></returns>
        public CreateNativeGatewayServiceSourceResponse CreateNativeGatewayServiceSourceSync(CreateNativeGatewayServiceSourceRequest req)
        {
            return InternalRequestAsync<CreateNativeGatewayServiceSourceResponse>(req, "CreateNativeGatewayServiceSource")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建或编辑云原生网关跨域配置
        /// </summary>
        /// <param name="req"><see cref="CreateOrModifyCloudNativeAPIGatewayCORSRequest"/></param>
        /// <returns><see cref="CreateOrModifyCloudNativeAPIGatewayCORSResponse"/></returns>
        public Task<CreateOrModifyCloudNativeAPIGatewayCORSResponse> CreateOrModifyCloudNativeAPIGatewayCORS(CreateOrModifyCloudNativeAPIGatewayCORSRequest req)
        {
            return InternalRequestAsync<CreateOrModifyCloudNativeAPIGatewayCORSResponse>(req, "CreateOrModifyCloudNativeAPIGatewayCORS");
        }

        /// <summary>
        /// 创建或编辑云原生网关跨域配置
        /// </summary>
        /// <param name="req"><see cref="CreateOrModifyCloudNativeAPIGatewayCORSRequest"/></param>
        /// <returns><see cref="CreateOrModifyCloudNativeAPIGatewayCORSResponse"/></returns>
        public CreateOrModifyCloudNativeAPIGatewayCORSResponse CreateOrModifyCloudNativeAPIGatewayCORSSync(CreateOrModifyCloudNativeAPIGatewayCORSRequest req)
        {
            return InternalRequestAsync<CreateOrModifyCloudNativeAPIGatewayCORSResponse>(req, "CreateOrModifyCloudNativeAPIGatewayCORS")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建或编辑云原生网关访问控制
        /// </summary>
        /// <param name="req"><see cref="CreateOrModifyCloudNativeAPIGatewayIPRestrictionRequest"/></param>
        /// <returns><see cref="CreateOrModifyCloudNativeAPIGatewayIPRestrictionResponse"/></returns>
        public Task<CreateOrModifyCloudNativeAPIGatewayIPRestrictionResponse> CreateOrModifyCloudNativeAPIGatewayIPRestriction(CreateOrModifyCloudNativeAPIGatewayIPRestrictionRequest req)
        {
            return InternalRequestAsync<CreateOrModifyCloudNativeAPIGatewayIPRestrictionResponse>(req, "CreateOrModifyCloudNativeAPIGatewayIPRestriction");
        }

        /// <summary>
        /// 创建或编辑云原生网关访问控制
        /// </summary>
        /// <param name="req"><see cref="CreateOrModifyCloudNativeAPIGatewayIPRestrictionRequest"/></param>
        /// <returns><see cref="CreateOrModifyCloudNativeAPIGatewayIPRestrictionResponse"/></returns>
        public CreateOrModifyCloudNativeAPIGatewayIPRestrictionResponse CreateOrModifyCloudNativeAPIGatewayIPRestrictionSync(CreateOrModifyCloudNativeAPIGatewayIPRestrictionRequest req)
        {
            return InternalRequestAsync<CreateOrModifyCloudNativeAPIGatewayIPRestrictionResponse>(req, "CreateOrModifyCloudNativeAPIGatewayIPRestriction")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建或更新配置文件并发布配置
        /// </summary>
        /// <param name="req"><see cref="CreateOrUpdateConfigFileAndReleaseRequest"/></param>
        /// <returns><see cref="CreateOrUpdateConfigFileAndReleaseResponse"/></returns>
        public Task<CreateOrUpdateConfigFileAndReleaseResponse> CreateOrUpdateConfigFileAndRelease(CreateOrUpdateConfigFileAndReleaseRequest req)
        {
            return InternalRequestAsync<CreateOrUpdateConfigFileAndReleaseResponse>(req, "CreateOrUpdateConfigFileAndRelease");
        }

        /// <summary>
        /// 创建或更新配置文件并发布配置
        /// </summary>
        /// <param name="req"><see cref="CreateOrUpdateConfigFileAndReleaseRequest"/></param>
        /// <returns><see cref="CreateOrUpdateConfigFileAndReleaseResponse"/></returns>
        public CreateOrUpdateConfigFileAndReleaseResponse CreateOrUpdateConfigFileAndReleaseSync(CreateOrUpdateConfigFileAndReleaseRequest req)
        {
            return InternalRequestAsync<CreateOrUpdateConfigFileAndReleaseResponse>(req, "CreateOrUpdateConfigFileAndRelease")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 新建 WAF 防护域名
        /// </summary>
        /// <param name="req"><see cref="CreateWafDomainsRequest"/></param>
        /// <returns><see cref="CreateWafDomainsResponse"/></returns>
        public Task<CreateWafDomainsResponse> CreateWafDomains(CreateWafDomainsRequest req)
        {
            return InternalRequestAsync<CreateWafDomainsResponse>(req, "CreateWafDomains");
        }

        /// <summary>
        /// 新建 WAF 防护域名
        /// </summary>
        /// <param name="req"><see cref="CreateWafDomainsRequest"/></param>
        /// <returns><see cref="CreateWafDomainsResponse"/></returns>
        public CreateWafDomainsResponse CreateWafDomainsSync(CreateWafDomainsRequest req)
        {
            return InternalRequestAsync<CreateWafDomainsResponse>(req, "CreateWafDomains")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 先清理该策略的 Route 插件投影，再删除策略和绑定。清理失败返回 Result.Success=false，保留策略供排障后重试；不删除绑定的模型、MCP、Agent 或审核引擎服务。网关需满足最低版本 3.9.6，且已安装、启用并加载 cngw-ai-custom-guardrail。创建、修改、删除要求网关处于稳定 Running 状态，升级/回滚/撤销升级期间不能修改策略。
        /// 
        /// 本产品为 tse，版本为 2020-12-07。公共参数及签名按云 API 规范配置；在 API Explorer 选择目标环境，示例正文仅为业务参数，中文诊断示例以公共参数 Language=zh-CN 为前提。响应业务字段统一位于 Response.Result，Response.RequestId 为云 API 请求 ID；HTTP 成功不代表 Result.Success=true。示例 ID、域名和鉴权值均为占位内容，须替换为实际值。
        /// </summary>
        /// <param name="req"><see cref="DeleteAIGWCustomGuardrailPolicyRequest"/></param>
        /// <returns><see cref="DeleteAIGWCustomGuardrailPolicyResponse"/></returns>
        public Task<DeleteAIGWCustomGuardrailPolicyResponse> DeleteAIGWCustomGuardrailPolicy(DeleteAIGWCustomGuardrailPolicyRequest req)
        {
            return InternalRequestAsync<DeleteAIGWCustomGuardrailPolicyResponse>(req, "DeleteAIGWCustomGuardrailPolicy");
        }

        /// <summary>
        /// 先清理该策略的 Route 插件投影，再删除策略和绑定。清理失败返回 Result.Success=false，保留策略供排障后重试；不删除绑定的模型、MCP、Agent 或审核引擎服务。网关需满足最低版本 3.9.6，且已安装、启用并加载 cngw-ai-custom-guardrail。创建、修改、删除要求网关处于稳定 Running 状态，升级/回滚/撤销升级期间不能修改策略。
        /// 
        /// 本产品为 tse，版本为 2020-12-07。公共参数及签名按云 API 规范配置；在 API Explorer 选择目标环境，示例正文仅为业务参数，中文诊断示例以公共参数 Language=zh-CN 为前提。响应业务字段统一位于 Response.Result，Response.RequestId 为云 API 请求 ID；HTTP 成功不代表 Result.Success=true。示例 ID、域名和鉴权值均为占位内容，须替换为实际值。
        /// </summary>
        /// <param name="req"><see cref="DeleteAIGWCustomGuardrailPolicyRequest"/></param>
        /// <returns><see cref="DeleteAIGWCustomGuardrailPolicyResponse"/></returns>
        public DeleteAIGWCustomGuardrailPolicyResponse DeleteAIGWCustomGuardrailPolicySync(DeleteAIGWCustomGuardrailPolicyRequest req)
        {
            return InternalRequestAsync<DeleteAIGWCustomGuardrailPolicyResponse>(req, "DeleteAIGWCustomGuardrailPolicy")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除弹性伸缩策略
        /// </summary>
        /// <param name="req"><see cref="DeleteAutoScalerResourceStrategyRequest"/></param>
        /// <returns><see cref="DeleteAutoScalerResourceStrategyResponse"/></returns>
        public Task<DeleteAutoScalerResourceStrategyResponse> DeleteAutoScalerResourceStrategy(DeleteAutoScalerResourceStrategyRequest req)
        {
            return InternalRequestAsync<DeleteAutoScalerResourceStrategyResponse>(req, "DeleteAutoScalerResourceStrategy");
        }

        /// <summary>
        /// 删除弹性伸缩策略
        /// </summary>
        /// <param name="req"><see cref="DeleteAutoScalerResourceStrategyRequest"/></param>
        /// <returns><see cref="DeleteAutoScalerResourceStrategyResponse"/></returns>
        public DeleteAutoScalerResourceStrategyResponse DeleteAutoScalerResourceStrategySync(DeleteAutoScalerResourceStrategyRequest req)
        {
            return InternalRequestAsync<DeleteAutoScalerResourceStrategyResponse>(req, "DeleteAutoScalerResourceStrategy")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除云原生API网关实例
        /// </summary>
        /// <param name="req"><see cref="DeleteCloudNativeAPIGatewayRequest"/></param>
        /// <returns><see cref="DeleteCloudNativeAPIGatewayResponse"/></returns>
        public Task<DeleteCloudNativeAPIGatewayResponse> DeleteCloudNativeAPIGateway(DeleteCloudNativeAPIGatewayRequest req)
        {
            return InternalRequestAsync<DeleteCloudNativeAPIGatewayResponse>(req, "DeleteCloudNativeAPIGateway");
        }

        /// <summary>
        /// 删除云原生API网关实例
        /// </summary>
        /// <param name="req"><see cref="DeleteCloudNativeAPIGatewayRequest"/></param>
        /// <returns><see cref="DeleteCloudNativeAPIGatewayResponse"/></returns>
        public DeleteCloudNativeAPIGatewayResponse DeleteCloudNativeAPIGatewaySync(DeleteCloudNativeAPIGatewayRequest req)
        {
            return InternalRequestAsync<DeleteCloudNativeAPIGatewayResponse>(req, "DeleteCloudNativeAPIGateway")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除云原生网关跨域插件
        /// </summary>
        /// <param name="req"><see cref="DeleteCloudNativeAPIGatewayCORSRequest"/></param>
        /// <returns><see cref="DeleteCloudNativeAPIGatewayCORSResponse"/></returns>
        public Task<DeleteCloudNativeAPIGatewayCORSResponse> DeleteCloudNativeAPIGatewayCORS(DeleteCloudNativeAPIGatewayCORSRequest req)
        {
            return InternalRequestAsync<DeleteCloudNativeAPIGatewayCORSResponse>(req, "DeleteCloudNativeAPIGatewayCORS");
        }

        /// <summary>
        /// 删除云原生网关跨域插件
        /// </summary>
        /// <param name="req"><see cref="DeleteCloudNativeAPIGatewayCORSRequest"/></param>
        /// <returns><see cref="DeleteCloudNativeAPIGatewayCORSResponse"/></returns>
        public DeleteCloudNativeAPIGatewayCORSResponse DeleteCloudNativeAPIGatewayCORSSync(DeleteCloudNativeAPIGatewayCORSRequest req)
        {
            return InternalRequestAsync<DeleteCloudNativeAPIGatewayCORSResponse>(req, "DeleteCloudNativeAPIGatewayCORS")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除云原生网关的灰度规则
        /// </summary>
        /// <param name="req"><see cref="DeleteCloudNativeAPIGatewayCanaryRuleRequest"/></param>
        /// <returns><see cref="DeleteCloudNativeAPIGatewayCanaryRuleResponse"/></returns>
        public Task<DeleteCloudNativeAPIGatewayCanaryRuleResponse> DeleteCloudNativeAPIGatewayCanaryRule(DeleteCloudNativeAPIGatewayCanaryRuleRequest req)
        {
            return InternalRequestAsync<DeleteCloudNativeAPIGatewayCanaryRuleResponse>(req, "DeleteCloudNativeAPIGatewayCanaryRule");
        }

        /// <summary>
        /// 删除云原生网关的灰度规则
        /// </summary>
        /// <param name="req"><see cref="DeleteCloudNativeAPIGatewayCanaryRuleRequest"/></param>
        /// <returns><see cref="DeleteCloudNativeAPIGatewayCanaryRuleResponse"/></returns>
        public DeleteCloudNativeAPIGatewayCanaryRuleResponse DeleteCloudNativeAPIGatewayCanaryRuleSync(DeleteCloudNativeAPIGatewayCanaryRuleRequest req)
        {
            return InternalRequestAsync<DeleteCloudNativeAPIGatewayCanaryRuleResponse>(req, "DeleteCloudNativeAPIGatewayCanaryRule")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除云原生网关证书
        /// </summary>
        /// <param name="req"><see cref="DeleteCloudNativeAPIGatewayCertificateRequest"/></param>
        /// <returns><see cref="DeleteCloudNativeAPIGatewayCertificateResponse"/></returns>
        public Task<DeleteCloudNativeAPIGatewayCertificateResponse> DeleteCloudNativeAPIGatewayCertificate(DeleteCloudNativeAPIGatewayCertificateRequest req)
        {
            return InternalRequestAsync<DeleteCloudNativeAPIGatewayCertificateResponse>(req, "DeleteCloudNativeAPIGatewayCertificate");
        }

        /// <summary>
        /// 删除云原生网关证书
        /// </summary>
        /// <param name="req"><see cref="DeleteCloudNativeAPIGatewayCertificateRequest"/></param>
        /// <returns><see cref="DeleteCloudNativeAPIGatewayCertificateResponse"/></returns>
        public DeleteCloudNativeAPIGatewayCertificateResponse DeleteCloudNativeAPIGatewayCertificateSync(DeleteCloudNativeAPIGatewayCertificateRequest req)
        {
            return InternalRequestAsync<DeleteCloudNativeAPIGatewayCertificateResponse>(req, "DeleteCloudNativeAPIGatewayCertificate")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除消费者（被绑定到消费者组/密钥时需先解绑）。
        /// </summary>
        /// <param name="req"><see cref="DeleteCloudNativeAPIGatewayConsumerRequest"/></param>
        /// <returns><see cref="DeleteCloudNativeAPIGatewayConsumerResponse"/></returns>
        public Task<DeleteCloudNativeAPIGatewayConsumerResponse> DeleteCloudNativeAPIGatewayConsumer(DeleteCloudNativeAPIGatewayConsumerRequest req)
        {
            return InternalRequestAsync<DeleteCloudNativeAPIGatewayConsumerResponse>(req, "DeleteCloudNativeAPIGatewayConsumer");
        }

        /// <summary>
        /// 删除消费者（被绑定到消费者组/密钥时需先解绑）。
        /// </summary>
        /// <param name="req"><see cref="DeleteCloudNativeAPIGatewayConsumerRequest"/></param>
        /// <returns><see cref="DeleteCloudNativeAPIGatewayConsumerResponse"/></returns>
        public DeleteCloudNativeAPIGatewayConsumerResponse DeleteCloudNativeAPIGatewayConsumerSync(DeleteCloudNativeAPIGatewayConsumerRequest req)
        {
            return InternalRequestAsync<DeleteCloudNativeAPIGatewayConsumerResponse>(req, "DeleteCloudNativeAPIGatewayConsumer")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除消费者组（被授权资源占用时返回 CheckItems）。
        /// </summary>
        /// <param name="req"><see cref="DeleteCloudNativeAPIGatewayConsumerGroupRequest"/></param>
        /// <returns><see cref="DeleteCloudNativeAPIGatewayConsumerGroupResponse"/></returns>
        public Task<DeleteCloudNativeAPIGatewayConsumerGroupResponse> DeleteCloudNativeAPIGatewayConsumerGroup(DeleteCloudNativeAPIGatewayConsumerGroupRequest req)
        {
            return InternalRequestAsync<DeleteCloudNativeAPIGatewayConsumerGroupResponse>(req, "DeleteCloudNativeAPIGatewayConsumerGroup");
        }

        /// <summary>
        /// 删除消费者组（被授权资源占用时返回 CheckItems）。
        /// </summary>
        /// <param name="req"><see cref="DeleteCloudNativeAPIGatewayConsumerGroupRequest"/></param>
        /// <returns><see cref="DeleteCloudNativeAPIGatewayConsumerGroupResponse"/></returns>
        public DeleteCloudNativeAPIGatewayConsumerGroupResponse DeleteCloudNativeAPIGatewayConsumerGroupSync(DeleteCloudNativeAPIGatewayConsumerGroupRequest req)
        {
            return InternalRequestAsync<DeleteCloudNativeAPIGatewayConsumerGroupResponse>(req, "DeleteCloudNativeAPIGatewayConsumerGroup")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除云原生网关访问控制
        /// </summary>
        /// <param name="req"><see cref="DeleteCloudNativeAPIGatewayIPRestrictionRequest"/></param>
        /// <returns><see cref="DeleteCloudNativeAPIGatewayIPRestrictionResponse"/></returns>
        public Task<DeleteCloudNativeAPIGatewayIPRestrictionResponse> DeleteCloudNativeAPIGatewayIPRestriction(DeleteCloudNativeAPIGatewayIPRestrictionRequest req)
        {
            return InternalRequestAsync<DeleteCloudNativeAPIGatewayIPRestrictionResponse>(req, "DeleteCloudNativeAPIGatewayIPRestriction");
        }

        /// <summary>
        /// 删除云原生网关访问控制
        /// </summary>
        /// <param name="req"><see cref="DeleteCloudNativeAPIGatewayIPRestrictionRequest"/></param>
        /// <returns><see cref="DeleteCloudNativeAPIGatewayIPRestrictionResponse"/></returns>
        public DeleteCloudNativeAPIGatewayIPRestrictionResponse DeleteCloudNativeAPIGatewayIPRestrictionSync(DeleteCloudNativeAPIGatewayIPRestrictionRequest req)
        {
            return InternalRequestAsync<DeleteCloudNativeAPIGatewayIPRestrictionResponse>(req, "DeleteCloudNativeAPIGatewayIPRestriction")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除 LLM 模型 API。
        /// </summary>
        /// <param name="req"><see cref="DeleteCloudNativeAPIGatewayLLMModelAPIRequest"/></param>
        /// <returns><see cref="DeleteCloudNativeAPIGatewayLLMModelAPIResponse"/></returns>
        public Task<DeleteCloudNativeAPIGatewayLLMModelAPIResponse> DeleteCloudNativeAPIGatewayLLMModelAPI(DeleteCloudNativeAPIGatewayLLMModelAPIRequest req)
        {
            return InternalRequestAsync<DeleteCloudNativeAPIGatewayLLMModelAPIResponse>(req, "DeleteCloudNativeAPIGatewayLLMModelAPI");
        }

        /// <summary>
        /// 删除 LLM 模型 API。
        /// </summary>
        /// <param name="req"><see cref="DeleteCloudNativeAPIGatewayLLMModelAPIRequest"/></param>
        /// <returns><see cref="DeleteCloudNativeAPIGatewayLLMModelAPIResponse"/></returns>
        public DeleteCloudNativeAPIGatewayLLMModelAPIResponse DeleteCloudNativeAPIGatewayLLMModelAPISync(DeleteCloudNativeAPIGatewayLLMModelAPIRequest req)
        {
            return InternalRequestAsync<DeleteCloudNativeAPIGatewayLLMModelAPIResponse>(req, "DeleteCloudNativeAPIGatewayLLMModelAPI")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除 LLM 模型服务（被模型 API 绑定时需先解绑）。
        /// </summary>
        /// <param name="req"><see cref="DeleteCloudNativeAPIGatewayLLMModelServiceRequest"/></param>
        /// <returns><see cref="DeleteCloudNativeAPIGatewayLLMModelServiceResponse"/></returns>
        public Task<DeleteCloudNativeAPIGatewayLLMModelServiceResponse> DeleteCloudNativeAPIGatewayLLMModelService(DeleteCloudNativeAPIGatewayLLMModelServiceRequest req)
        {
            return InternalRequestAsync<DeleteCloudNativeAPIGatewayLLMModelServiceResponse>(req, "DeleteCloudNativeAPIGatewayLLMModelService");
        }

        /// <summary>
        /// 删除 LLM 模型服务（被模型 API 绑定时需先解绑）。
        /// </summary>
        /// <param name="req"><see cref="DeleteCloudNativeAPIGatewayLLMModelServiceRequest"/></param>
        /// <returns><see cref="DeleteCloudNativeAPIGatewayLLMModelServiceResponse"/></returns>
        public DeleteCloudNativeAPIGatewayLLMModelServiceResponse DeleteCloudNativeAPIGatewayLLMModelServiceSync(DeleteCloudNativeAPIGatewayLLMModelServiceRequest req)
        {
            return InternalRequestAsync<DeleteCloudNativeAPIGatewayLLMModelServiceResponse>(req, "DeleteCloudNativeAPIGatewayLLMModelService")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除公网网络配置
        /// </summary>
        /// <param name="req"><see cref="DeleteCloudNativeAPIGatewayPublicNetworkRequest"/></param>
        /// <returns><see cref="DeleteCloudNativeAPIGatewayPublicNetworkResponse"/></returns>
        public Task<DeleteCloudNativeAPIGatewayPublicNetworkResponse> DeleteCloudNativeAPIGatewayPublicNetwork(DeleteCloudNativeAPIGatewayPublicNetworkRequest req)
        {
            return InternalRequestAsync<DeleteCloudNativeAPIGatewayPublicNetworkResponse>(req, "DeleteCloudNativeAPIGatewayPublicNetwork");
        }

        /// <summary>
        /// 删除公网网络配置
        /// </summary>
        /// <param name="req"><see cref="DeleteCloudNativeAPIGatewayPublicNetworkRequest"/></param>
        /// <returns><see cref="DeleteCloudNativeAPIGatewayPublicNetworkResponse"/></returns>
        public DeleteCloudNativeAPIGatewayPublicNetworkResponse DeleteCloudNativeAPIGatewayPublicNetworkSync(DeleteCloudNativeAPIGatewayPublicNetworkRequest req)
        {
            return InternalRequestAsync<DeleteCloudNativeAPIGatewayPublicNetworkResponse>(req, "DeleteCloudNativeAPIGatewayPublicNetwork")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除云原生网关路由
        /// </summary>
        /// <param name="req"><see cref="DeleteCloudNativeAPIGatewayRouteRequest"/></param>
        /// <returns><see cref="DeleteCloudNativeAPIGatewayRouteResponse"/></returns>
        public Task<DeleteCloudNativeAPIGatewayRouteResponse> DeleteCloudNativeAPIGatewayRoute(DeleteCloudNativeAPIGatewayRouteRequest req)
        {
            return InternalRequestAsync<DeleteCloudNativeAPIGatewayRouteResponse>(req, "DeleteCloudNativeAPIGatewayRoute");
        }

        /// <summary>
        /// 删除云原生网关路由
        /// </summary>
        /// <param name="req"><see cref="DeleteCloudNativeAPIGatewayRouteRequest"/></param>
        /// <returns><see cref="DeleteCloudNativeAPIGatewayRouteResponse"/></returns>
        public DeleteCloudNativeAPIGatewayRouteResponse DeleteCloudNativeAPIGatewayRouteSync(DeleteCloudNativeAPIGatewayRouteRequest req)
        {
            return InternalRequestAsync<DeleteCloudNativeAPIGatewayRouteResponse>(req, "DeleteCloudNativeAPIGatewayRoute")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除云原生网关的限流插件(路由)
        /// </summary>
        /// <param name="req"><see cref="DeleteCloudNativeAPIGatewayRouteRateLimitRequest"/></param>
        /// <returns><see cref="DeleteCloudNativeAPIGatewayRouteRateLimitResponse"/></returns>
        public Task<DeleteCloudNativeAPIGatewayRouteRateLimitResponse> DeleteCloudNativeAPIGatewayRouteRateLimit(DeleteCloudNativeAPIGatewayRouteRateLimitRequest req)
        {
            return InternalRequestAsync<DeleteCloudNativeAPIGatewayRouteRateLimitResponse>(req, "DeleteCloudNativeAPIGatewayRouteRateLimit");
        }

        /// <summary>
        /// 删除云原生网关的限流插件(路由)
        /// </summary>
        /// <param name="req"><see cref="DeleteCloudNativeAPIGatewayRouteRateLimitRequest"/></param>
        /// <returns><see cref="DeleteCloudNativeAPIGatewayRouteRateLimitResponse"/></returns>
        public DeleteCloudNativeAPIGatewayRouteRateLimitResponse DeleteCloudNativeAPIGatewayRouteRateLimitSync(DeleteCloudNativeAPIGatewayRouteRateLimitRequest req)
        {
            return InternalRequestAsync<DeleteCloudNativeAPIGatewayRouteRateLimitResponse>(req, "DeleteCloudNativeAPIGatewayRouteRateLimit")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除消费者密钥（被绑定时需先解绑）。
        /// 【消费者批量自动分配 API Key｜修改：新增未完成批次保护，字段不变】目标密钥属于批次且对应项处于 Pending/Running/Reconciling 时，删除返回 OperationDenied.BatchKeyPending。完成后仍执行原绑定/依赖删除检查；原 GatewayId/SecretKeyId 不变，成功不新增业务 Result。删除已生成密钥不改写批次历史成功，
        /// 【消费者 API Key 有效期 v1.0.7】删除私有消费者 ApiKey 后取消尚未发布的临期提醒；不重置一次性明文展示状态。批次历史成功不改写；批次查询仅脱敏，IncludeSecretValues=true 已停用。
        /// </summary>
        /// <param name="req"><see cref="DeleteCloudNativeAPIGatewaySecretKeyRequest"/></param>
        /// <returns><see cref="DeleteCloudNativeAPIGatewaySecretKeyResponse"/></returns>
        public Task<DeleteCloudNativeAPIGatewaySecretKeyResponse> DeleteCloudNativeAPIGatewaySecretKey(DeleteCloudNativeAPIGatewaySecretKeyRequest req)
        {
            return InternalRequestAsync<DeleteCloudNativeAPIGatewaySecretKeyResponse>(req, "DeleteCloudNativeAPIGatewaySecretKey");
        }

        /// <summary>
        /// 删除消费者密钥（被绑定时需先解绑）。
        /// 【消费者批量自动分配 API Key｜修改：新增未完成批次保护，字段不变】目标密钥属于批次且对应项处于 Pending/Running/Reconciling 时，删除返回 OperationDenied.BatchKeyPending。完成后仍执行原绑定/依赖删除检查；原 GatewayId/SecretKeyId 不变，成功不新增业务 Result。删除已生成密钥不改写批次历史成功，
        /// 【消费者 API Key 有效期 v1.0.7】删除私有消费者 ApiKey 后取消尚未发布的临期提醒；不重置一次性明文展示状态。批次历史成功不改写；批次查询仅脱敏，IncludeSecretValues=true 已停用。
        /// </summary>
        /// <param name="req"><see cref="DeleteCloudNativeAPIGatewaySecretKeyRequest"/></param>
        /// <returns><see cref="DeleteCloudNativeAPIGatewaySecretKeyResponse"/></returns>
        public DeleteCloudNativeAPIGatewaySecretKeyResponse DeleteCloudNativeAPIGatewaySecretKeySync(DeleteCloudNativeAPIGatewaySecretKeyRequest req)
        {
            return InternalRequestAsync<DeleteCloudNativeAPIGatewaySecretKeyResponse>(req, "DeleteCloudNativeAPIGatewaySecretKey")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除云原生网关服务
        /// </summary>
        /// <param name="req"><see cref="DeleteCloudNativeAPIGatewayServiceRequest"/></param>
        /// <returns><see cref="DeleteCloudNativeAPIGatewayServiceResponse"/></returns>
        public Task<DeleteCloudNativeAPIGatewayServiceResponse> DeleteCloudNativeAPIGatewayService(DeleteCloudNativeAPIGatewayServiceRequest req)
        {
            return InternalRequestAsync<DeleteCloudNativeAPIGatewayServiceResponse>(req, "DeleteCloudNativeAPIGatewayService");
        }

        /// <summary>
        /// 删除云原生网关服务
        /// </summary>
        /// <param name="req"><see cref="DeleteCloudNativeAPIGatewayServiceRequest"/></param>
        /// <returns><see cref="DeleteCloudNativeAPIGatewayServiceResponse"/></returns>
        public DeleteCloudNativeAPIGatewayServiceResponse DeleteCloudNativeAPIGatewayServiceSync(DeleteCloudNativeAPIGatewayServiceRequest req)
        {
            return InternalRequestAsync<DeleteCloudNativeAPIGatewayServiceResponse>(req, "DeleteCloudNativeAPIGatewayService")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除云原生网关的限流插件(服务)
        /// </summary>
        /// <param name="req"><see cref="DeleteCloudNativeAPIGatewayServiceRateLimitRequest"/></param>
        /// <returns><see cref="DeleteCloudNativeAPIGatewayServiceRateLimitResponse"/></returns>
        public Task<DeleteCloudNativeAPIGatewayServiceRateLimitResponse> DeleteCloudNativeAPIGatewayServiceRateLimit(DeleteCloudNativeAPIGatewayServiceRateLimitRequest req)
        {
            return InternalRequestAsync<DeleteCloudNativeAPIGatewayServiceRateLimitResponse>(req, "DeleteCloudNativeAPIGatewayServiceRateLimit");
        }

        /// <summary>
        /// 删除云原生网关的限流插件(服务)
        /// </summary>
        /// <param name="req"><see cref="DeleteCloudNativeAPIGatewayServiceRateLimitRequest"/></param>
        /// <returns><see cref="DeleteCloudNativeAPIGatewayServiceRateLimitResponse"/></returns>
        public DeleteCloudNativeAPIGatewayServiceRateLimitResponse DeleteCloudNativeAPIGatewayServiceRateLimitSync(DeleteCloudNativeAPIGatewayServiceRateLimitRequest req)
        {
            return InternalRequestAsync<DeleteCloudNativeAPIGatewayServiceRateLimitResponse>(req, "DeleteCloudNativeAPIGatewayServiceRateLimit")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除配置文件分组
        /// </summary>
        /// <param name="req"><see cref="DeleteConfigFileGroupRequest"/></param>
        /// <returns><see cref="DeleteConfigFileGroupResponse"/></returns>
        public Task<DeleteConfigFileGroupResponse> DeleteConfigFileGroup(DeleteConfigFileGroupRequest req)
        {
            return InternalRequestAsync<DeleteConfigFileGroupResponse>(req, "DeleteConfigFileGroup");
        }

        /// <summary>
        /// 删除配置文件分组
        /// </summary>
        /// <param name="req"><see cref="DeleteConfigFileGroupRequest"/></param>
        /// <returns><see cref="DeleteConfigFileGroupResponse"/></returns>
        public DeleteConfigFileGroupResponse DeleteConfigFileGroupSync(DeleteConfigFileGroupRequest req)
        {
            return InternalRequestAsync<DeleteConfigFileGroupResponse>(req, "DeleteConfigFileGroup")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除配置发布
        /// </summary>
        /// <param name="req"><see cref="DeleteConfigFileReleasesRequest"/></param>
        /// <returns><see cref="DeleteConfigFileReleasesResponse"/></returns>
        public Task<DeleteConfigFileReleasesResponse> DeleteConfigFileReleases(DeleteConfigFileReleasesRequest req)
        {
            return InternalRequestAsync<DeleteConfigFileReleasesResponse>(req, "DeleteConfigFileReleases");
        }

        /// <summary>
        /// 删除配置发布
        /// </summary>
        /// <param name="req"><see cref="DeleteConfigFileReleasesRequest"/></param>
        /// <returns><see cref="DeleteConfigFileReleasesResponse"/></returns>
        public DeleteConfigFileReleasesResponse DeleteConfigFileReleasesSync(DeleteConfigFileReleasesRequest req)
        {
            return InternalRequestAsync<DeleteConfigFileReleasesResponse>(req, "DeleteConfigFileReleases")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除配置文件
        /// </summary>
        /// <param name="req"><see cref="DeleteConfigFilesRequest"/></param>
        /// <returns><see cref="DeleteConfigFilesResponse"/></returns>
        public Task<DeleteConfigFilesResponse> DeleteConfigFiles(DeleteConfigFilesRequest req)
        {
            return InternalRequestAsync<DeleteConfigFilesResponse>(req, "DeleteConfigFiles");
        }

        /// <summary>
        /// 删除配置文件
        /// </summary>
        /// <param name="req"><see cref="DeleteConfigFilesRequest"/></param>
        /// <returns><see cref="DeleteConfigFilesResponse"/></returns>
        public DeleteConfigFilesResponse DeleteConfigFilesSync(DeleteConfigFilesRequest req)
        {
            return InternalRequestAsync<DeleteConfigFilesResponse>(req, "DeleteConfigFiles")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除引擎实例
        /// </summary>
        /// <param name="req"><see cref="DeleteEngineRequest"/></param>
        /// <returns><see cref="DeleteEngineResponse"/></returns>
        public Task<DeleteEngineResponse> DeleteEngine(DeleteEngineRequest req)
        {
            return InternalRequestAsync<DeleteEngineResponse>(req, "DeleteEngine");
        }

        /// <summary>
        /// 删除引擎实例
        /// </summary>
        /// <param name="req"><see cref="DeleteEngineRequest"/></param>
        /// <returns><see cref="DeleteEngineResponse"/></returns>
        public DeleteEngineResponse DeleteEngineSync(DeleteEngineRequest req)
        {
            return InternalRequestAsync<DeleteEngineResponse>(req, "DeleteEngine")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除治理中心服务别名
        /// </summary>
        /// <param name="req"><see cref="DeleteGovernanceAliasesRequest"/></param>
        /// <returns><see cref="DeleteGovernanceAliasesResponse"/></returns>
        public Task<DeleteGovernanceAliasesResponse> DeleteGovernanceAliases(DeleteGovernanceAliasesRequest req)
        {
            return InternalRequestAsync<DeleteGovernanceAliasesResponse>(req, "DeleteGovernanceAliases");
        }

        /// <summary>
        /// 删除治理中心服务别名
        /// </summary>
        /// <param name="req"><see cref="DeleteGovernanceAliasesRequest"/></param>
        /// <returns><see cref="DeleteGovernanceAliasesResponse"/></returns>
        public DeleteGovernanceAliasesResponse DeleteGovernanceAliasesSync(DeleteGovernanceAliasesRequest req)
        {
            return InternalRequestAsync<DeleteGovernanceAliasesResponse>(req, "DeleteGovernanceAliases")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除服务实例
        /// </summary>
        /// <param name="req"><see cref="DeleteGovernanceInstancesRequest"/></param>
        /// <returns><see cref="DeleteGovernanceInstancesResponse"/></returns>
        public Task<DeleteGovernanceInstancesResponse> DeleteGovernanceInstances(DeleteGovernanceInstancesRequest req)
        {
            return InternalRequestAsync<DeleteGovernanceInstancesResponse>(req, "DeleteGovernanceInstances");
        }

        /// <summary>
        /// 删除服务实例
        /// </summary>
        /// <param name="req"><see cref="DeleteGovernanceInstancesRequest"/></param>
        /// <returns><see cref="DeleteGovernanceInstancesResponse"/></returns>
        public DeleteGovernanceInstancesResponse DeleteGovernanceInstancesSync(DeleteGovernanceInstancesRequest req)
        {
            return InternalRequestAsync<DeleteGovernanceInstancesResponse>(req, "DeleteGovernanceInstances")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除治理中心服务实例
        /// </summary>
        /// <param name="req"><see cref="DeleteGovernanceInstancesByHostRequest"/></param>
        /// <returns><see cref="DeleteGovernanceInstancesByHostResponse"/></returns>
        public Task<DeleteGovernanceInstancesByHostResponse> DeleteGovernanceInstancesByHost(DeleteGovernanceInstancesByHostRequest req)
        {
            return InternalRequestAsync<DeleteGovernanceInstancesByHostResponse>(req, "DeleteGovernanceInstancesByHost");
        }

        /// <summary>
        /// 删除治理中心服务实例
        /// </summary>
        /// <param name="req"><see cref="DeleteGovernanceInstancesByHostRequest"/></param>
        /// <returns><see cref="DeleteGovernanceInstancesByHostResponse"/></returns>
        public DeleteGovernanceInstancesByHostResponse DeleteGovernanceInstancesByHostSync(DeleteGovernanceInstancesByHostRequest req)
        {
            return InternalRequestAsync<DeleteGovernanceInstancesByHostResponse>(req, "DeleteGovernanceInstancesByHost")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除泳道组
        /// </summary>
        /// <param name="req"><see cref="DeleteGovernanceLaneGroupsRequest"/></param>
        /// <returns><see cref="DeleteGovernanceLaneGroupsResponse"/></returns>
        public Task<DeleteGovernanceLaneGroupsResponse> DeleteGovernanceLaneGroups(DeleteGovernanceLaneGroupsRequest req)
        {
            return InternalRequestAsync<DeleteGovernanceLaneGroupsResponse>(req, "DeleteGovernanceLaneGroups");
        }

        /// <summary>
        /// 删除泳道组
        /// </summary>
        /// <param name="req"><see cref="DeleteGovernanceLaneGroupsRequest"/></param>
        /// <returns><see cref="DeleteGovernanceLaneGroupsResponse"/></returns>
        public DeleteGovernanceLaneGroupsResponse DeleteGovernanceLaneGroupsSync(DeleteGovernanceLaneGroupsRequest req)
        {
            return InternalRequestAsync<DeleteGovernanceLaneGroupsResponse>(req, "DeleteGovernanceLaneGroups")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除治理中心命名空间
        /// </summary>
        /// <param name="req"><see cref="DeleteGovernanceNamespacesRequest"/></param>
        /// <returns><see cref="DeleteGovernanceNamespacesResponse"/></returns>
        public Task<DeleteGovernanceNamespacesResponse> DeleteGovernanceNamespaces(DeleteGovernanceNamespacesRequest req)
        {
            return InternalRequestAsync<DeleteGovernanceNamespacesResponse>(req, "DeleteGovernanceNamespaces");
        }

        /// <summary>
        /// 删除治理中心命名空间
        /// </summary>
        /// <param name="req"><see cref="DeleteGovernanceNamespacesRequest"/></param>
        /// <returns><see cref="DeleteGovernanceNamespacesResponse"/></returns>
        public DeleteGovernanceNamespacesResponse DeleteGovernanceNamespacesSync(DeleteGovernanceNamespacesRequest req)
        {
            return InternalRequestAsync<DeleteGovernanceNamespacesResponse>(req, "DeleteGovernanceNamespaces")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除治理中心服务
        /// </summary>
        /// <param name="req"><see cref="DeleteGovernanceServicesRequest"/></param>
        /// <returns><see cref="DeleteGovernanceServicesResponse"/></returns>
        public Task<DeleteGovernanceServicesResponse> DeleteGovernanceServices(DeleteGovernanceServicesRequest req)
        {
            return InternalRequestAsync<DeleteGovernanceServicesResponse>(req, "DeleteGovernanceServices");
        }

        /// <summary>
        /// 删除治理中心服务
        /// </summary>
        /// <param name="req"><see cref="DeleteGovernanceServicesRequest"/></param>
        /// <returns><see cref="DeleteGovernanceServicesResponse"/></returns>
        public DeleteGovernanceServicesResponse DeleteGovernanceServicesSync(DeleteGovernanceServicesRequest req)
        {
            return InternalRequestAsync<DeleteGovernanceServicesResponse>(req, "DeleteGovernanceServices")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除网关实例分组
        /// </summary>
        /// <param name="req"><see cref="DeleteNativeGatewayServerGroupRequest"/></param>
        /// <returns><see cref="DeleteNativeGatewayServerGroupResponse"/></returns>
        public Task<DeleteNativeGatewayServerGroupResponse> DeleteNativeGatewayServerGroup(DeleteNativeGatewayServerGroupRequest req)
        {
            return InternalRequestAsync<DeleteNativeGatewayServerGroupResponse>(req, "DeleteNativeGatewayServerGroup");
        }

        /// <summary>
        /// 删除网关实例分组
        /// </summary>
        /// <param name="req"><see cref="DeleteNativeGatewayServerGroupRequest"/></param>
        /// <returns><see cref="DeleteNativeGatewayServerGroupResponse"/></returns>
        public DeleteNativeGatewayServerGroupResponse DeleteNativeGatewayServerGroupSync(DeleteNativeGatewayServerGroupRequest req)
        {
            return InternalRequestAsync<DeleteNativeGatewayServerGroupResponse>(req, "DeleteNativeGatewayServerGroup")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除网关服务来源实例
        /// </summary>
        /// <param name="req"><see cref="DeleteNativeGatewayServiceSourceRequest"/></param>
        /// <returns><see cref="DeleteNativeGatewayServiceSourceResponse"/></returns>
        public Task<DeleteNativeGatewayServiceSourceResponse> DeleteNativeGatewayServiceSource(DeleteNativeGatewayServiceSourceRequest req)
        {
            return InternalRequestAsync<DeleteNativeGatewayServiceSourceResponse>(req, "DeleteNativeGatewayServiceSource");
        }

        /// <summary>
        /// 删除网关服务来源实例
        /// </summary>
        /// <param name="req"><see cref="DeleteNativeGatewayServiceSourceRequest"/></param>
        /// <returns><see cref="DeleteNativeGatewayServiceSourceResponse"/></returns>
        public DeleteNativeGatewayServiceSourceResponse DeleteNativeGatewayServiceSourceSync(DeleteNativeGatewayServiceSourceRequest req)
        {
            return InternalRequestAsync<DeleteNativeGatewayServiceSourceResponse>(req, "DeleteNativeGatewayServiceSource")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除 WAF 防护域名
        /// </summary>
        /// <param name="req"><see cref="DeleteWafDomainsRequest"/></param>
        /// <returns><see cref="DeleteWafDomainsResponse"/></returns>
        public Task<DeleteWafDomainsResponse> DeleteWafDomains(DeleteWafDomainsRequest req)
        {
            return InternalRequestAsync<DeleteWafDomainsResponse>(req, "DeleteWafDomains");
        }

        /// <summary>
        /// 删除 WAF 防护域名
        /// </summary>
        /// <param name="req"><see cref="DeleteWafDomainsRequest"/></param>
        /// <returns><see cref="DeleteWafDomainsResponse"/></returns>
        public DeleteWafDomainsResponse DeleteWafDomainsSync(DeleteWafDomainsRequest req)
        {
            return InternalRequestAsync<DeleteWafDomainsResponse>(req, "DeleteWafDomains")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 按一种业务资源类型分页查询绑定候选及 Route 占用情况。编辑策略时传 PolicyId 排除自身占用，选择时同时检查 Supported 和 Occupied。当前屏蔽的 Dify/Custom Agent、Legacy SSE MCP 不进入可绑定列表。创建策略时使用 ResourceId，不使用 RouteIds。
        /// 
        /// 本产品为 tse，版本为 2020-12-07。公共参数及签名按云 API 规范配置；在 API Explorer 选择目标环境，示例正文仅为业务参数，中文诊断示例以公共参数 Language=zh-CN 为前提。响应业务字段统一位于 Response.Result，Response.RequestId 为云 API 请求 ID；HTTP 成功不代表 Result.Success=true。示例 ID、域名和鉴权值均为占位内容，须替换为实际值。
        /// </summary>
        /// <param name="req"><see cref="DescribeAIGWCustomGuardrailBindableResourcesRequest"/></param>
        /// <returns><see cref="DescribeAIGWCustomGuardrailBindableResourcesResponse"/></returns>
        public Task<DescribeAIGWCustomGuardrailBindableResourcesResponse> DescribeAIGWCustomGuardrailBindableResources(DescribeAIGWCustomGuardrailBindableResourcesRequest req)
        {
            return InternalRequestAsync<DescribeAIGWCustomGuardrailBindableResourcesResponse>(req, "DescribeAIGWCustomGuardrailBindableResources");
        }

        /// <summary>
        /// 按一种业务资源类型分页查询绑定候选及 Route 占用情况。编辑策略时传 PolicyId 排除自身占用，选择时同时检查 Supported 和 Occupied。当前屏蔽的 Dify/Custom Agent、Legacy SSE MCP 不进入可绑定列表。创建策略时使用 ResourceId，不使用 RouteIds。
        /// 
        /// 本产品为 tse，版本为 2020-12-07。公共参数及签名按云 API 规范配置；在 API Explorer 选择目标环境，示例正文仅为业务参数，中文诊断示例以公共参数 Language=zh-CN 为前提。响应业务字段统一位于 Response.Result，Response.RequestId 为云 API 请求 ID；HTTP 成功不代表 Result.Success=true。示例 ID、域名和鉴权值均为占位内容，须替换为实际值。
        /// </summary>
        /// <param name="req"><see cref="DescribeAIGWCustomGuardrailBindableResourcesRequest"/></param>
        /// <returns><see cref="DescribeAIGWCustomGuardrailBindableResourcesResponse"/></returns>
        public DescribeAIGWCustomGuardrailBindableResourcesResponse DescribeAIGWCustomGuardrailBindableResourcesSync(DescribeAIGWCustomGuardrailBindableResourcesRequest req)
        {
            return InternalRequestAsync<DescribeAIGWCustomGuardrailBindableResourcesResponse>(req, "DescribeAIGWCustomGuardrailBindableResources")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询当前控制面支持的协议分类、业务资源类型、审核方向及限制。会校验网关版本和插件可用性。Limits 是能力说明，不等于创建/修改策略可配置的字段，也不是逐个数据面实例的实时状态。
        /// 
        /// 本产品为 tse，版本为 2020-12-07。公共参数及签名按云 API 规范配置；在 API Explorer 选择目标环境，示例正文仅为业务参数，中文诊断示例以公共参数 Language=zh-CN 为前提。响应业务字段统一位于 Response.Result，Response.RequestId 为云 API 请求 ID；HTTP 成功不代表 Result.Success=true。示例 ID、域名和鉴权值均为占位内容，须替换为实际值。
        /// </summary>
        /// <param name="req"><see cref="DescribeAIGWCustomGuardrailCapabilitiesRequest"/></param>
        /// <returns><see cref="DescribeAIGWCustomGuardrailCapabilitiesResponse"/></returns>
        public Task<DescribeAIGWCustomGuardrailCapabilitiesResponse> DescribeAIGWCustomGuardrailCapabilities(DescribeAIGWCustomGuardrailCapabilitiesRequest req)
        {
            return InternalRequestAsync<DescribeAIGWCustomGuardrailCapabilitiesResponse>(req, "DescribeAIGWCustomGuardrailCapabilities");
        }

        /// <summary>
        /// 查询当前控制面支持的协议分类、业务资源类型、审核方向及限制。会校验网关版本和插件可用性。Limits 是能力说明，不等于创建/修改策略可配置的字段，也不是逐个数据面实例的实时状态。
        /// 
        /// 本产品为 tse，版本为 2020-12-07。公共参数及签名按云 API 规范配置；在 API Explorer 选择目标环境，示例正文仅为业务参数，中文诊断示例以公共参数 Language=zh-CN 为前提。响应业务字段统一位于 Response.Result，Response.RequestId 为云 API 请求 ID；HTTP 成功不代表 Result.Success=true。示例 ID、域名和鉴权值均为占位内容，须替换为实际值。
        /// </summary>
        /// <param name="req"><see cref="DescribeAIGWCustomGuardrailCapabilitiesRequest"/></param>
        /// <returns><see cref="DescribeAIGWCustomGuardrailCapabilitiesResponse"/></returns>
        public DescribeAIGWCustomGuardrailCapabilitiesResponse DescribeAIGWCustomGuardrailCapabilitiesSync(DescribeAIGWCustomGuardrailCapabilitiesRequest req)
        {
            return InternalRequestAsync<DescribeAIGWCustomGuardrailCapabilitiesResponse>(req, "DescribeAIGWCustomGuardrailCapabilities")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 从网关 RuntimeEventLog 对应 CLS 主题分页查询审核记录，调用前需开启日志投递。按时间倒序返回，查询时间入参为 Unix 秒，记录 Timestamp 为 Unix 毫秒；同一流式业务请求可有多次审核记录。当前查询无导出接口的 1000 条截断限制，使用 Offset/Limit 翻页。
        /// 
        /// 本产品为 tse，版本为 2020-12-07。公共参数及签名按云 API 规范配置；在 API Explorer 选择目标环境，示例正文仅为业务参数，中文诊断示例以公共参数 Language=zh-CN 为前提。响应业务字段统一位于 Response.Result，Response.RequestId 为云 API 请求 ID；HTTP 成功不代表 Result.Success=true。示例 ID、域名和鉴权值均为占位内容，须替换为实际值。
        /// </summary>
        /// <param name="req"><see cref="DescribeAIGWCustomGuardrailHitsRequest"/></param>
        /// <returns><see cref="DescribeAIGWCustomGuardrailHitsResponse"/></returns>
        public Task<DescribeAIGWCustomGuardrailHitsResponse> DescribeAIGWCustomGuardrailHits(DescribeAIGWCustomGuardrailHitsRequest req)
        {
            return InternalRequestAsync<DescribeAIGWCustomGuardrailHitsResponse>(req, "DescribeAIGWCustomGuardrailHits");
        }

        /// <summary>
        /// 从网关 RuntimeEventLog 对应 CLS 主题分页查询审核记录，调用前需开启日志投递。按时间倒序返回，查询时间入参为 Unix 秒，记录 Timestamp 为 Unix 毫秒；同一流式业务请求可有多次审核记录。当前查询无导出接口的 1000 条截断限制，使用 Offset/Limit 翻页。
        /// 
        /// 本产品为 tse，版本为 2020-12-07。公共参数及签名按云 API 规范配置；在 API Explorer 选择目标环境，示例正文仅为业务参数，中文诊断示例以公共参数 Language=zh-CN 为前提。响应业务字段统一位于 Response.Result，Response.RequestId 为云 API 请求 ID；HTTP 成功不代表 Result.Success=true。示例 ID、域名和鉴权值均为占位内容，须替换为实际值。
        /// </summary>
        /// <param name="req"><see cref="DescribeAIGWCustomGuardrailHitsRequest"/></param>
        /// <returns><see cref="DescribeAIGWCustomGuardrailHitsResponse"/></returns>
        public DescribeAIGWCustomGuardrailHitsResponse DescribeAIGWCustomGuardrailHitsSync(DescribeAIGWCustomGuardrailHitsRequest req)
        {
            return InternalRequestAsync<DescribeAIGWCustomGuardrailHitsResponse>(req, "DescribeAIGWCustomGuardrailHits")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询已有策略、脱敏鉴权配置、资源绑定与配置同步状态。Result 本身就是策略对象，不是 Result.Policy。密钥不返回明文，编辑时省略 ApiKey 即可保留。
        /// 
        /// 本产品为 tse，版本为 2020-12-07。公共参数及签名按云 API 规范配置；在 API Explorer 选择目标环境，示例正文仅为业务参数，中文诊断示例以公共参数 Language=zh-CN 为前提。响应业务字段统一位于 Response.Result，Response.RequestId 为云 API 请求 ID；HTTP 成功不代表 Result.Success=true。示例 ID、域名和鉴权值均为占位内容，须替换为实际值。
        /// </summary>
        /// <param name="req"><see cref="DescribeAIGWCustomGuardrailPolicyRequest"/></param>
        /// <returns><see cref="DescribeAIGWCustomGuardrailPolicyResponse"/></returns>
        public Task<DescribeAIGWCustomGuardrailPolicyResponse> DescribeAIGWCustomGuardrailPolicy(DescribeAIGWCustomGuardrailPolicyRequest req)
        {
            return InternalRequestAsync<DescribeAIGWCustomGuardrailPolicyResponse>(req, "DescribeAIGWCustomGuardrailPolicy");
        }

        /// <summary>
        /// 查询已有策略、脱敏鉴权配置、资源绑定与配置同步状态。Result 本身就是策略对象，不是 Result.Policy。密钥不返回明文，编辑时省略 ApiKey 即可保留。
        /// 
        /// 本产品为 tse，版本为 2020-12-07。公共参数及签名按云 API 规范配置；在 API Explorer 选择目标环境，示例正文仅为业务参数，中文诊断示例以公共参数 Language=zh-CN 为前提。响应业务字段统一位于 Response.Result，Response.RequestId 为云 API 请求 ID；HTTP 成功不代表 Result.Success=true。示例 ID、域名和鉴权值均为占位内容，须替换为实际值。
        /// </summary>
        /// <param name="req"><see cref="DescribeAIGWCustomGuardrailPolicyRequest"/></param>
        /// <returns><see cref="DescribeAIGWCustomGuardrailPolicyResponse"/></returns>
        public DescribeAIGWCustomGuardrailPolicyResponse DescribeAIGWCustomGuardrailPolicySync(DescribeAIGWCustomGuardrailPolicyRequest req)
        {
            return InternalRequestAsync<DescribeAIGWCustomGuardrailPolicyResponse>(req, "DescribeAIGWCustomGuardrailPolicy")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 按网关分页查询策略；Limit 必填，范围 1～100，Offset 默认 0。支持名称/描述搜索及配置过滤；同项多值 OR，不同过滤项 AND。Result.DataList 为策略数组。
        /// 
        /// 本产品为 tse，版本为 2020-12-07。公共参数及签名按云 API 规范配置；在 API Explorer 选择目标环境，示例正文仅为业务参数，中文诊断示例以公共参数 Language=zh-CN 为前提。响应业务字段统一位于 Response.Result，Response.RequestId 为云 API 请求 ID；HTTP 成功不代表 Result.Success=true。示例 ID、域名和鉴权值均为占位内容，须替换为实际值。
        /// </summary>
        /// <param name="req"><see cref="DescribeAIGWCustomGuardrailPolicyListRequest"/></param>
        /// <returns><see cref="DescribeAIGWCustomGuardrailPolicyListResponse"/></returns>
        public Task<DescribeAIGWCustomGuardrailPolicyListResponse> DescribeAIGWCustomGuardrailPolicyList(DescribeAIGWCustomGuardrailPolicyListRequest req)
        {
            return InternalRequestAsync<DescribeAIGWCustomGuardrailPolicyListResponse>(req, "DescribeAIGWCustomGuardrailPolicyList");
        }

        /// <summary>
        /// 按网关分页查询策略；Limit 必填，范围 1～100，Offset 默认 0。支持名称/描述搜索及配置过滤；同项多值 OR，不同过滤项 AND。Result.DataList 为策略数组。
        /// 
        /// 本产品为 tse，版本为 2020-12-07。公共参数及签名按云 API 规范配置；在 API Explorer 选择目标环境，示例正文仅为业务参数，中文诊断示例以公共参数 Language=zh-CN 为前提。响应业务字段统一位于 Response.Result，Response.RequestId 为云 API 请求 ID；HTTP 成功不代表 Result.Success=true。示例 ID、域名和鉴权值均为占位内容，须替换为实际值。
        /// </summary>
        /// <param name="req"><see cref="DescribeAIGWCustomGuardrailPolicyListRequest"/></param>
        /// <returns><see cref="DescribeAIGWCustomGuardrailPolicyListResponse"/></returns>
        public DescribeAIGWCustomGuardrailPolicyListResponse DescribeAIGWCustomGuardrailPolicyListSync(DescribeAIGWCustomGuardrailPolicyListRequest req)
        {
            return InternalRequestAsync<DescribeAIGWCustomGuardrailPolicyListResponse>(req, "DescribeAIGWCustomGuardrailPolicyList")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取全量配置文件模板列表
        /// </summary>
        /// <param name="req"><see cref="DescribeAllConfigFileTemplatesRequest"/></param>
        /// <returns><see cref="DescribeAllConfigFileTemplatesResponse"/></returns>
        public Task<DescribeAllConfigFileTemplatesResponse> DescribeAllConfigFileTemplates(DescribeAllConfigFileTemplatesRequest req)
        {
            return InternalRequestAsync<DescribeAllConfigFileTemplatesResponse>(req, "DescribeAllConfigFileTemplates");
        }

        /// <summary>
        /// 获取全量配置文件模板列表
        /// </summary>
        /// <param name="req"><see cref="DescribeAllConfigFileTemplatesRequest"/></param>
        /// <returns><see cref="DescribeAllConfigFileTemplatesResponse"/></returns>
        public DescribeAllConfigFileTemplatesResponse DescribeAllConfigFileTemplatesSync(DescribeAllConfigFileTemplatesRequest req)
        {
            return InternalRequestAsync<DescribeAllConfigFileTemplatesResponse>(req, "DescribeAllConfigFileTemplates")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查看弹性伸缩策略列表
        /// </summary>
        /// <param name="req"><see cref="DescribeAutoScalerResourceStrategiesRequest"/></param>
        /// <returns><see cref="DescribeAutoScalerResourceStrategiesResponse"/></returns>
        public Task<DescribeAutoScalerResourceStrategiesResponse> DescribeAutoScalerResourceStrategies(DescribeAutoScalerResourceStrategiesRequest req)
        {
            return InternalRequestAsync<DescribeAutoScalerResourceStrategiesResponse>(req, "DescribeAutoScalerResourceStrategies");
        }

        /// <summary>
        /// 查看弹性伸缩策略列表
        /// </summary>
        /// <param name="req"><see cref="DescribeAutoScalerResourceStrategiesRequest"/></param>
        /// <returns><see cref="DescribeAutoScalerResourceStrategiesResponse"/></returns>
        public DescribeAutoScalerResourceStrategiesResponse DescribeAutoScalerResourceStrategiesSync(DescribeAutoScalerResourceStrategiesRequest req)
        {
            return InternalRequestAsync<DescribeAutoScalerResourceStrategiesResponse>(req, "DescribeAutoScalerResourceStrategies")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查看弹性伸缩策略绑定的网关分组
        /// </summary>
        /// <param name="req"><see cref="DescribeAutoScalerResourceStrategyBindingGroupsRequest"/></param>
        /// <returns><see cref="DescribeAutoScalerResourceStrategyBindingGroupsResponse"/></returns>
        public Task<DescribeAutoScalerResourceStrategyBindingGroupsResponse> DescribeAutoScalerResourceStrategyBindingGroups(DescribeAutoScalerResourceStrategyBindingGroupsRequest req)
        {
            return InternalRequestAsync<DescribeAutoScalerResourceStrategyBindingGroupsResponse>(req, "DescribeAutoScalerResourceStrategyBindingGroups");
        }

        /// <summary>
        /// 查看弹性伸缩策略绑定的网关分组
        /// </summary>
        /// <param name="req"><see cref="DescribeAutoScalerResourceStrategyBindingGroupsRequest"/></param>
        /// <returns><see cref="DescribeAutoScalerResourceStrategyBindingGroupsResponse"/></returns>
        public DescribeAutoScalerResourceStrategyBindingGroupsResponse DescribeAutoScalerResourceStrategyBindingGroupsSync(DescribeAutoScalerResourceStrategyBindingGroupsRequest req)
        {
            return InternalRequestAsync<DescribeAutoScalerResourceStrategyBindingGroupsResponse>(req, "DescribeAutoScalerResourceStrategyBindingGroups")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询云原生网关服务和路由列表
        /// </summary>
        /// <param name="req"><see cref="DescribeCNGWServicesWithRoutesRequest"/></param>
        /// <returns><see cref="DescribeCNGWServicesWithRoutesResponse"/></returns>
        public Task<DescribeCNGWServicesWithRoutesResponse> DescribeCNGWServicesWithRoutes(DescribeCNGWServicesWithRoutesRequest req)
        {
            return InternalRequestAsync<DescribeCNGWServicesWithRoutesResponse>(req, "DescribeCNGWServicesWithRoutes");
        }

        /// <summary>
        /// 查询云原生网关服务和路由列表
        /// </summary>
        /// <param name="req"><see cref="DescribeCNGWServicesWithRoutesRequest"/></param>
        /// <returns><see cref="DescribeCNGWServicesWithRoutesResponse"/></returns>
        public DescribeCNGWServicesWithRoutesResponse DescribeCNGWServicesWithRoutesSync(DescribeCNGWServicesWithRoutesRequest req)
        {
            return InternalRequestAsync<DescribeCNGWServicesWithRoutesResponse>(req, "DescribeCNGWServicesWithRoutes")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取云原生API网关实例信息
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudNativeAPIGatewayRequest"/></param>
        /// <returns><see cref="DescribeCloudNativeAPIGatewayResponse"/></returns>
        public Task<DescribeCloudNativeAPIGatewayResponse> DescribeCloudNativeAPIGateway(DescribeCloudNativeAPIGatewayRequest req)
        {
            return InternalRequestAsync<DescribeCloudNativeAPIGatewayResponse>(req, "DescribeCloudNativeAPIGateway");
        }

        /// <summary>
        /// 获取云原生API网关实例信息
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudNativeAPIGatewayRequest"/></param>
        /// <returns><see cref="DescribeCloudNativeAPIGatewayResponse"/></returns>
        public DescribeCloudNativeAPIGatewayResponse DescribeCloudNativeAPIGatewaySync(DescribeCloudNativeAPIGatewayRequest req)
        {
            return InternalRequestAsync<DescribeCloudNativeAPIGatewayResponse>(req, "DescribeCloudNativeAPIGateway")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询云原生网关跨域配置
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudNativeAPIGatewayCORSRequest"/></param>
        /// <returns><see cref="DescribeCloudNativeAPIGatewayCORSResponse"/></returns>
        public Task<DescribeCloudNativeAPIGatewayCORSResponse> DescribeCloudNativeAPIGatewayCORS(DescribeCloudNativeAPIGatewayCORSRequest req)
        {
            return InternalRequestAsync<DescribeCloudNativeAPIGatewayCORSResponse>(req, "DescribeCloudNativeAPIGatewayCORS");
        }

        /// <summary>
        /// 查询云原生网关跨域配置
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudNativeAPIGatewayCORSRequest"/></param>
        /// <returns><see cref="DescribeCloudNativeAPIGatewayCORSResponse"/></returns>
        public DescribeCloudNativeAPIGatewayCORSResponse DescribeCloudNativeAPIGatewayCORSSync(DescribeCloudNativeAPIGatewayCORSRequest req)
        {
            return InternalRequestAsync<DescribeCloudNativeAPIGatewayCORSResponse>(req, "DescribeCloudNativeAPIGatewayCORS")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询云原生网关灰度规则列表
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudNativeAPIGatewayCanaryRulesRequest"/></param>
        /// <returns><see cref="DescribeCloudNativeAPIGatewayCanaryRulesResponse"/></returns>
        public Task<DescribeCloudNativeAPIGatewayCanaryRulesResponse> DescribeCloudNativeAPIGatewayCanaryRules(DescribeCloudNativeAPIGatewayCanaryRulesRequest req)
        {
            return InternalRequestAsync<DescribeCloudNativeAPIGatewayCanaryRulesResponse>(req, "DescribeCloudNativeAPIGatewayCanaryRules");
        }

        /// <summary>
        /// 查询云原生网关灰度规则列表
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudNativeAPIGatewayCanaryRulesRequest"/></param>
        /// <returns><see cref="DescribeCloudNativeAPIGatewayCanaryRulesResponse"/></returns>
        public DescribeCloudNativeAPIGatewayCanaryRulesResponse DescribeCloudNativeAPIGatewayCanaryRulesSync(DescribeCloudNativeAPIGatewayCanaryRulesRequest req)
        {
            return InternalRequestAsync<DescribeCloudNativeAPIGatewayCanaryRulesResponse>(req, "DescribeCloudNativeAPIGatewayCanaryRules")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询云原生网关单个证书详情
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudNativeAPIGatewayCertificateDetailsRequest"/></param>
        /// <returns><see cref="DescribeCloudNativeAPIGatewayCertificateDetailsResponse"/></returns>
        public Task<DescribeCloudNativeAPIGatewayCertificateDetailsResponse> DescribeCloudNativeAPIGatewayCertificateDetails(DescribeCloudNativeAPIGatewayCertificateDetailsRequest req)
        {
            return InternalRequestAsync<DescribeCloudNativeAPIGatewayCertificateDetailsResponse>(req, "DescribeCloudNativeAPIGatewayCertificateDetails");
        }

        /// <summary>
        /// 查询云原生网关单个证书详情
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudNativeAPIGatewayCertificateDetailsRequest"/></param>
        /// <returns><see cref="DescribeCloudNativeAPIGatewayCertificateDetailsResponse"/></returns>
        public DescribeCloudNativeAPIGatewayCertificateDetailsResponse DescribeCloudNativeAPIGatewayCertificateDetailsSync(DescribeCloudNativeAPIGatewayCertificateDetailsRequest req)
        {
            return InternalRequestAsync<DescribeCloudNativeAPIGatewayCertificateDetailsResponse>(req, "DescribeCloudNativeAPIGatewayCertificateDetails")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询云原生网关证书列表
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudNativeAPIGatewayCertificatesRequest"/></param>
        /// <returns><see cref="DescribeCloudNativeAPIGatewayCertificatesResponse"/></returns>
        public Task<DescribeCloudNativeAPIGatewayCertificatesResponse> DescribeCloudNativeAPIGatewayCertificates(DescribeCloudNativeAPIGatewayCertificatesRequest req)
        {
            return InternalRequestAsync<DescribeCloudNativeAPIGatewayCertificatesResponse>(req, "DescribeCloudNativeAPIGatewayCertificates");
        }

        /// <summary>
        /// 查询云原生网关证书列表
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudNativeAPIGatewayCertificatesRequest"/></param>
        /// <returns><see cref="DescribeCloudNativeAPIGatewayCertificatesResponse"/></returns>
        public DescribeCloudNativeAPIGatewayCertificatesResponse DescribeCloudNativeAPIGatewayCertificatesSync(DescribeCloudNativeAPIGatewayCertificatesRequest req)
        {
            return InternalRequestAsync<DescribeCloudNativeAPIGatewayCertificatesResponse>(req, "DescribeCloudNativeAPIGatewayCertificates")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取云原生API网关实例网络配置信息
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudNativeAPIGatewayConfigRequest"/></param>
        /// <returns><see cref="DescribeCloudNativeAPIGatewayConfigResponse"/></returns>
        public Task<DescribeCloudNativeAPIGatewayConfigResponse> DescribeCloudNativeAPIGatewayConfig(DescribeCloudNativeAPIGatewayConfigRequest req)
        {
            return InternalRequestAsync<DescribeCloudNativeAPIGatewayConfigResponse>(req, "DescribeCloudNativeAPIGatewayConfig");
        }

        /// <summary>
        /// 获取云原生API网关实例网络配置信息
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudNativeAPIGatewayConfigRequest"/></param>
        /// <returns><see cref="DescribeCloudNativeAPIGatewayConfigResponse"/></returns>
        public DescribeCloudNativeAPIGatewayConfigResponse DescribeCloudNativeAPIGatewayConfigSync(DescribeCloudNativeAPIGatewayConfigRequest req)
        {
            return InternalRequestAsync<DescribeCloudNativeAPIGatewayConfigResponse>(req, "DescribeCloudNativeAPIGatewayConfig")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询消费者详情。
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudNativeAPIGatewayConsumerRequest"/></param>
        /// <returns><see cref="DescribeCloudNativeAPIGatewayConsumerResponse"/></returns>
        public Task<DescribeCloudNativeAPIGatewayConsumerResponse> DescribeCloudNativeAPIGatewayConsumer(DescribeCloudNativeAPIGatewayConsumerRequest req)
        {
            return InternalRequestAsync<DescribeCloudNativeAPIGatewayConsumerResponse>(req, "DescribeCloudNativeAPIGatewayConsumer");
        }

        /// <summary>
        /// 查询消费者详情。
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudNativeAPIGatewayConsumerRequest"/></param>
        /// <returns><see cref="DescribeCloudNativeAPIGatewayConsumerResponse"/></returns>
        public DescribeCloudNativeAPIGatewayConsumerResponse DescribeCloudNativeAPIGatewayConsumerSync(DescribeCloudNativeAPIGatewayConsumerRequest req)
        {
            return InternalRequestAsync<DescribeCloudNativeAPIGatewayConsumerResponse>(req, "DescribeCloudNativeAPIGatewayConsumer")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询消费者组详情。
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudNativeAPIGatewayConsumerGroupRequest"/></param>
        /// <returns><see cref="DescribeCloudNativeAPIGatewayConsumerGroupResponse"/></returns>
        public Task<DescribeCloudNativeAPIGatewayConsumerGroupResponse> DescribeCloudNativeAPIGatewayConsumerGroup(DescribeCloudNativeAPIGatewayConsumerGroupRequest req)
        {
            return InternalRequestAsync<DescribeCloudNativeAPIGatewayConsumerGroupResponse>(req, "DescribeCloudNativeAPIGatewayConsumerGroup");
        }

        /// <summary>
        /// 查询消费者组详情。
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudNativeAPIGatewayConsumerGroupRequest"/></param>
        /// <returns><see cref="DescribeCloudNativeAPIGatewayConsumerGroupResponse"/></returns>
        public DescribeCloudNativeAPIGatewayConsumerGroupResponse DescribeCloudNativeAPIGatewayConsumerGroupSync(DescribeCloudNativeAPIGatewayConsumerGroupRequest req)
        {
            return InternalRequestAsync<DescribeCloudNativeAPIGatewayConsumerGroupResponse>(req, "DescribeCloudNativeAPIGatewayConsumerGroup")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询消费者组平铺列表。普通查询在 GatewayVersion≥3.9.8 的 AI 网关中合并存量组、自定义部门和已配置同步源的部门（含暂停源）；其他网关保留原查询。默认排除系统根、未归属、软删除及旧组的重复投影，Status=soft_deleted 可显式查询暂留部门。UseToBind=true 或指定 ResourceId 时仍只查询原授权消费者组。统一分页顺序：存量组原 id 倒序、自定义部门、按 SourceId 字典序的同步部门；各来源内按 Name、ExternalId、ID 升序。组织变化导致本次查询无法一致读取时返回 OperationDenied（OrganizationSnapshotChanged），应重试本次请求。不新增 Revision 或跨请求快照保证。新行为需配套发布管控及 Kong common 插件。
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudNativeAPIGatewayConsumerGroupListRequest"/></param>
        /// <returns><see cref="DescribeCloudNativeAPIGatewayConsumerGroupListResponse"/></returns>
        public Task<DescribeCloudNativeAPIGatewayConsumerGroupListResponse> DescribeCloudNativeAPIGatewayConsumerGroupList(DescribeCloudNativeAPIGatewayConsumerGroupListRequest req)
        {
            return InternalRequestAsync<DescribeCloudNativeAPIGatewayConsumerGroupListResponse>(req, "DescribeCloudNativeAPIGatewayConsumerGroupList");
        }

        /// <summary>
        /// 查询消费者组平铺列表。普通查询在 GatewayVersion≥3.9.8 的 AI 网关中合并存量组、自定义部门和已配置同步源的部门（含暂停源）；其他网关保留原查询。默认排除系统根、未归属、软删除及旧组的重复投影，Status=soft_deleted 可显式查询暂留部门。UseToBind=true 或指定 ResourceId 时仍只查询原授权消费者组。统一分页顺序：存量组原 id 倒序、自定义部门、按 SourceId 字典序的同步部门；各来源内按 Name、ExternalId、ID 升序。组织变化导致本次查询无法一致读取时返回 OperationDenied（OrganizationSnapshotChanged），应重试本次请求。不新增 Revision 或跨请求快照保证。新行为需配套发布管控及 Kong common 插件。
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudNativeAPIGatewayConsumerGroupListRequest"/></param>
        /// <returns><see cref="DescribeCloudNativeAPIGatewayConsumerGroupListResponse"/></returns>
        public DescribeCloudNativeAPIGatewayConsumerGroupListResponse DescribeCloudNativeAPIGatewayConsumerGroupListSync(DescribeCloudNativeAPIGatewayConsumerGroupListRequest req)
        {
            return InternalRequestAsync<DescribeCloudNativeAPIGatewayConsumerGroupListResponse>(req, "DescribeCloudNativeAPIGatewayConsumerGroupList")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询消费者列表。
        /// 
        /// 组织架构扩展：支持 SyncSourceId、WithoutSyncSource、Origin、Status；Origin 使用 manual/sync，Status 使用 active/disabled/soft_deleted。保留原筛选、分页、返回模型及字段。
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudNativeAPIGatewayConsumerListRequest"/></param>
        /// <returns><see cref="DescribeCloudNativeAPIGatewayConsumerListResponse"/></returns>
        public Task<DescribeCloudNativeAPIGatewayConsumerListResponse> DescribeCloudNativeAPIGatewayConsumerList(DescribeCloudNativeAPIGatewayConsumerListRequest req)
        {
            return InternalRequestAsync<DescribeCloudNativeAPIGatewayConsumerListResponse>(req, "DescribeCloudNativeAPIGatewayConsumerList");
        }

        /// <summary>
        /// 查询消费者列表。
        /// 
        /// 组织架构扩展：支持 SyncSourceId、WithoutSyncSource、Origin、Status；Origin 使用 manual/sync，Status 使用 active/disabled/soft_deleted。保留原筛选、分页、返回模型及字段。
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudNativeAPIGatewayConsumerListRequest"/></param>
        /// <returns><see cref="DescribeCloudNativeAPIGatewayConsumerListResponse"/></returns>
        public DescribeCloudNativeAPIGatewayConsumerListResponse DescribeCloudNativeAPIGatewayConsumerListSync(DescribeCloudNativeAPIGatewayConsumerListRequest req)
        {
            return InternalRequestAsync<DescribeCloudNativeAPIGatewayConsumerListResponse>(req, "DescribeCloudNativeAPIGatewayConsumerList")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询云原生网关访问控制
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudNativeAPIGatewayIPRestrictionRequest"/></param>
        /// <returns><see cref="DescribeCloudNativeAPIGatewayIPRestrictionResponse"/></returns>
        public Task<DescribeCloudNativeAPIGatewayIPRestrictionResponse> DescribeCloudNativeAPIGatewayIPRestriction(DescribeCloudNativeAPIGatewayIPRestrictionRequest req)
        {
            return InternalRequestAsync<DescribeCloudNativeAPIGatewayIPRestrictionResponse>(req, "DescribeCloudNativeAPIGatewayIPRestriction");
        }

        /// <summary>
        /// 查询云原生网关访问控制
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudNativeAPIGatewayIPRestrictionRequest"/></param>
        /// <returns><see cref="DescribeCloudNativeAPIGatewayIPRestrictionResponse"/></returns>
        public DescribeCloudNativeAPIGatewayIPRestrictionResponse DescribeCloudNativeAPIGatewayIPRestrictionSync(DescribeCloudNativeAPIGatewayIPRestrictionRequest req)
        {
            return InternalRequestAsync<DescribeCloudNativeAPIGatewayIPRestrictionResponse>(req, "DescribeCloudNativeAPIGatewayIPRestriction")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 根据公网IP查询云原生网关实例信息
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudNativeAPIGatewayInfoByIpRequest"/></param>
        /// <returns><see cref="DescribeCloudNativeAPIGatewayInfoByIpResponse"/></returns>
        public Task<DescribeCloudNativeAPIGatewayInfoByIpResponse> DescribeCloudNativeAPIGatewayInfoByIp(DescribeCloudNativeAPIGatewayInfoByIpRequest req)
        {
            return InternalRequestAsync<DescribeCloudNativeAPIGatewayInfoByIpResponse>(req, "DescribeCloudNativeAPIGatewayInfoByIp");
        }

        /// <summary>
        /// 根据公网IP查询云原生网关实例信息
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudNativeAPIGatewayInfoByIpRequest"/></param>
        /// <returns><see cref="DescribeCloudNativeAPIGatewayInfoByIpResponse"/></returns>
        public DescribeCloudNativeAPIGatewayInfoByIpResponse DescribeCloudNativeAPIGatewayInfoByIpSync(DescribeCloudNativeAPIGatewayInfoByIpRequest req)
        {
            return InternalRequestAsync<DescribeCloudNativeAPIGatewayInfoByIpResponse>(req, "DescribeCloudNativeAPIGatewayInfoByIp")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询单个 LLM 模型 API 详情。
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudNativeAPIGatewayLLMModelAPIRequest"/></param>
        /// <returns><see cref="DescribeCloudNativeAPIGatewayLLMModelAPIResponse"/></returns>
        public Task<DescribeCloudNativeAPIGatewayLLMModelAPIResponse> DescribeCloudNativeAPIGatewayLLMModelAPI(DescribeCloudNativeAPIGatewayLLMModelAPIRequest req)
        {
            return InternalRequestAsync<DescribeCloudNativeAPIGatewayLLMModelAPIResponse>(req, "DescribeCloudNativeAPIGatewayLLMModelAPI");
        }

        /// <summary>
        /// 查询单个 LLM 模型 API 详情。
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudNativeAPIGatewayLLMModelAPIRequest"/></param>
        /// <returns><see cref="DescribeCloudNativeAPIGatewayLLMModelAPIResponse"/></returns>
        public DescribeCloudNativeAPIGatewayLLMModelAPIResponse DescribeCloudNativeAPIGatewayLLMModelAPISync(DescribeCloudNativeAPIGatewayLLMModelAPIRequest req)
        {
            return InternalRequestAsync<DescribeCloudNativeAPIGatewayLLMModelAPIResponse>(req, "DescribeCloudNativeAPIGatewayLLMModelAPI")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询指定网关实例下的所有 LLM 模型 API 列表。支持按名称关键词模糊搜索、按过滤器筛选，以及分页查询。用于绑定场景时，可通过 ConsumerGroupId 和 UseToBind 参数筛选可绑定的模型 API。
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudNativeAPIGatewayLLMModelAPIsRequest"/></param>
        /// <returns><see cref="DescribeCloudNativeAPIGatewayLLMModelAPIsResponse"/></returns>
        public Task<DescribeCloudNativeAPIGatewayLLMModelAPIsResponse> DescribeCloudNativeAPIGatewayLLMModelAPIs(DescribeCloudNativeAPIGatewayLLMModelAPIsRequest req)
        {
            return InternalRequestAsync<DescribeCloudNativeAPIGatewayLLMModelAPIsResponse>(req, "DescribeCloudNativeAPIGatewayLLMModelAPIs");
        }

        /// <summary>
        /// 查询指定网关实例下的所有 LLM 模型 API 列表。支持按名称关键词模糊搜索、按过滤器筛选，以及分页查询。用于绑定场景时，可通过 ConsumerGroupId 和 UseToBind 参数筛选可绑定的模型 API。
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudNativeAPIGatewayLLMModelAPIsRequest"/></param>
        /// <returns><see cref="DescribeCloudNativeAPIGatewayLLMModelAPIsResponse"/></returns>
        public DescribeCloudNativeAPIGatewayLLMModelAPIsResponse DescribeCloudNativeAPIGatewayLLMModelAPIsSync(DescribeCloudNativeAPIGatewayLLMModelAPIsRequest req)
        {
            return InternalRequestAsync<DescribeCloudNativeAPIGatewayLLMModelAPIsResponse>(req, "DescribeCloudNativeAPIGatewayLLMModelAPIs")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询单个 LLM 模型服务详情
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudNativeAPIGatewayLLMModelServiceRequest"/></param>
        /// <returns><see cref="DescribeCloudNativeAPIGatewayLLMModelServiceResponse"/></returns>
        public Task<DescribeCloudNativeAPIGatewayLLMModelServiceResponse> DescribeCloudNativeAPIGatewayLLMModelService(DescribeCloudNativeAPIGatewayLLMModelServiceRequest req)
        {
            return InternalRequestAsync<DescribeCloudNativeAPIGatewayLLMModelServiceResponse>(req, "DescribeCloudNativeAPIGatewayLLMModelService");
        }

        /// <summary>
        /// 查询单个 LLM 模型服务详情
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudNativeAPIGatewayLLMModelServiceRequest"/></param>
        /// <returns><see cref="DescribeCloudNativeAPIGatewayLLMModelServiceResponse"/></returns>
        public DescribeCloudNativeAPIGatewayLLMModelServiceResponse DescribeCloudNativeAPIGatewayLLMModelServiceSync(DescribeCloudNativeAPIGatewayLLMModelServiceRequest req)
        {
            return InternalRequestAsync<DescribeCloudNativeAPIGatewayLLMModelServiceResponse>(req, "DescribeCloudNativeAPIGatewayLLMModelService")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询 LLM 模型服务列表。
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudNativeAPIGatewayLLMModelServicesRequest"/></param>
        /// <returns><see cref="DescribeCloudNativeAPIGatewayLLMModelServicesResponse"/></returns>
        public Task<DescribeCloudNativeAPIGatewayLLMModelServicesResponse> DescribeCloudNativeAPIGatewayLLMModelServices(DescribeCloudNativeAPIGatewayLLMModelServicesRequest req)
        {
            return InternalRequestAsync<DescribeCloudNativeAPIGatewayLLMModelServicesResponse>(req, "DescribeCloudNativeAPIGatewayLLMModelServices");
        }

        /// <summary>
        /// 查询 LLM 模型服务列表。
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudNativeAPIGatewayLLMModelServicesRequest"/></param>
        /// <returns><see cref="DescribeCloudNativeAPIGatewayLLMModelServicesResponse"/></returns>
        public DescribeCloudNativeAPIGatewayLLMModelServicesResponse DescribeCloudNativeAPIGatewayLLMModelServicesSync(DescribeCloudNativeAPIGatewayLLMModelServicesRequest req)
        {
            return InternalRequestAsync<DescribeCloudNativeAPIGatewayLLMModelServicesResponse>(req, "DescribeCloudNativeAPIGatewayLLMModelServices")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取云原生网关节点列表
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudNativeAPIGatewayNodesRequest"/></param>
        /// <returns><see cref="DescribeCloudNativeAPIGatewayNodesResponse"/></returns>
        public Task<DescribeCloudNativeAPIGatewayNodesResponse> DescribeCloudNativeAPIGatewayNodes(DescribeCloudNativeAPIGatewayNodesRequest req)
        {
            return InternalRequestAsync<DescribeCloudNativeAPIGatewayNodesResponse>(req, "DescribeCloudNativeAPIGatewayNodes");
        }

        /// <summary>
        /// 获取云原生网关节点列表
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudNativeAPIGatewayNodesRequest"/></param>
        /// <returns><see cref="DescribeCloudNativeAPIGatewayNodesResponse"/></returns>
        public DescribeCloudNativeAPIGatewayNodesResponse DescribeCloudNativeAPIGatewayNodesSync(DescribeCloudNativeAPIGatewayNodesRequest req)
        {
            return InternalRequestAsync<DescribeCloudNativeAPIGatewayNodesResponse>(req, "DescribeCloudNativeAPIGatewayNodes")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取云原生API网关实例端口信息
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudNativeAPIGatewayPortsRequest"/></param>
        /// <returns><see cref="DescribeCloudNativeAPIGatewayPortsResponse"/></returns>
        public Task<DescribeCloudNativeAPIGatewayPortsResponse> DescribeCloudNativeAPIGatewayPorts(DescribeCloudNativeAPIGatewayPortsRequest req)
        {
            return InternalRequestAsync<DescribeCloudNativeAPIGatewayPortsResponse>(req, "DescribeCloudNativeAPIGatewayPorts");
        }

        /// <summary>
        /// 获取云原生API网关实例端口信息
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudNativeAPIGatewayPortsRequest"/></param>
        /// <returns><see cref="DescribeCloudNativeAPIGatewayPortsResponse"/></returns>
        public DescribeCloudNativeAPIGatewayPortsResponse DescribeCloudNativeAPIGatewayPortsSync(DescribeCloudNativeAPIGatewayPortsRequest req)
        {
            return InternalRequestAsync<DescribeCloudNativeAPIGatewayPortsResponse>(req, "DescribeCloudNativeAPIGatewayPorts")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询云原生网关的限流插件(路由)
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudNativeAPIGatewayRouteRateLimitRequest"/></param>
        /// <returns><see cref="DescribeCloudNativeAPIGatewayRouteRateLimitResponse"/></returns>
        public Task<DescribeCloudNativeAPIGatewayRouteRateLimitResponse> DescribeCloudNativeAPIGatewayRouteRateLimit(DescribeCloudNativeAPIGatewayRouteRateLimitRequest req)
        {
            return InternalRequestAsync<DescribeCloudNativeAPIGatewayRouteRateLimitResponse>(req, "DescribeCloudNativeAPIGatewayRouteRateLimit");
        }

        /// <summary>
        /// 查询云原生网关的限流插件(路由)
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudNativeAPIGatewayRouteRateLimitRequest"/></param>
        /// <returns><see cref="DescribeCloudNativeAPIGatewayRouteRateLimitResponse"/></returns>
        public DescribeCloudNativeAPIGatewayRouteRateLimitResponse DescribeCloudNativeAPIGatewayRouteRateLimitSync(DescribeCloudNativeAPIGatewayRouteRateLimitRequest req)
        {
            return InternalRequestAsync<DescribeCloudNativeAPIGatewayRouteRateLimitResponse>(req, "DescribeCloudNativeAPIGatewayRouteRateLimit")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询云原生网关路由列表
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudNativeAPIGatewayRoutesRequest"/></param>
        /// <returns><see cref="DescribeCloudNativeAPIGatewayRoutesResponse"/></returns>
        public Task<DescribeCloudNativeAPIGatewayRoutesResponse> DescribeCloudNativeAPIGatewayRoutes(DescribeCloudNativeAPIGatewayRoutesRequest req)
        {
            return InternalRequestAsync<DescribeCloudNativeAPIGatewayRoutesResponse>(req, "DescribeCloudNativeAPIGatewayRoutes");
        }

        /// <summary>
        /// 查询云原生网关路由列表
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudNativeAPIGatewayRoutesRequest"/></param>
        /// <returns><see cref="DescribeCloudNativeAPIGatewayRoutesResponse"/></returns>
        public DescribeCloudNativeAPIGatewayRoutesResponse DescribeCloudNativeAPIGatewayRoutesSync(DescribeCloudNativeAPIGatewayRoutesRequest req)
        {
            return InternalRequestAsync<DescribeCloudNativeAPIGatewayRoutesResponse>(req, "DescribeCloudNativeAPIGatewayRoutes")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询密钥详情（SecretValue 字段会被掩码）。
        /// 普通版批量新建密钥的生成来源扩展：新页面按需 IncludeCreationInfo=true，省略/false 保持原响应字段。原 GenerateType 不新增 Batch；批量记录仍为 System。
        /// 【消费者批量自动分配 API Key｜修改：可选参数及可选出参】增加可选 IncludeCreationInfo（默认 false）。仅 true 且 ResourceType=Consumer 时在原 Result 增加 CredentialGenerateType、CreationSource、BatchId 三个非必返字段；省略/false 保持旧响应。原字段、SecretValue 脱敏和单条详情结构不变。
        /// 【消费者 API Key 有效期 v1.0.7】消费者私有 ApiKey 返回 ExpireTime、ExpireDate、ExpireTimeZone、ReminderDays、ExpireVersion、ExpirationStatus、ExpirationSyncStatus、DisableReason、RecoveryTime，以及 CanRevealSecretValue。ExpireTime 为 UTC RFC3339 最后有效秒；原 Status 仍为 Enable/Disable，过期由 ExpirationStatus 表示。非适用类型不启用有效期能力。CanRevealSecretValue 仅为提示，明文读取时原子复核。
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudNativeAPIGatewaySecretKeyRequest"/></param>
        /// <returns><see cref="DescribeCloudNativeAPIGatewaySecretKeyResponse"/></returns>
        public Task<DescribeCloudNativeAPIGatewaySecretKeyResponse> DescribeCloudNativeAPIGatewaySecretKey(DescribeCloudNativeAPIGatewaySecretKeyRequest req)
        {
            return InternalRequestAsync<DescribeCloudNativeAPIGatewaySecretKeyResponse>(req, "DescribeCloudNativeAPIGatewaySecretKey");
        }

        /// <summary>
        /// 查询密钥详情（SecretValue 字段会被掩码）。
        /// 普通版批量新建密钥的生成来源扩展：新页面按需 IncludeCreationInfo=true，省略/false 保持原响应字段。原 GenerateType 不新增 Batch；批量记录仍为 System。
        /// 【消费者批量自动分配 API Key｜修改：可选参数及可选出参】增加可选 IncludeCreationInfo（默认 false）。仅 true 且 ResourceType=Consumer 时在原 Result 增加 CredentialGenerateType、CreationSource、BatchId 三个非必返字段；省略/false 保持旧响应。原字段、SecretValue 脱敏和单条详情结构不变。
        /// 【消费者 API Key 有效期 v1.0.7】消费者私有 ApiKey 返回 ExpireTime、ExpireDate、ExpireTimeZone、ReminderDays、ExpireVersion、ExpirationStatus、ExpirationSyncStatus、DisableReason、RecoveryTime，以及 CanRevealSecretValue。ExpireTime 为 UTC RFC3339 最后有效秒；原 Status 仍为 Enable/Disable，过期由 ExpirationStatus 表示。非适用类型不启用有效期能力。CanRevealSecretValue 仅为提示，明文读取时原子复核。
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudNativeAPIGatewaySecretKeyRequest"/></param>
        /// <returns><see cref="DescribeCloudNativeAPIGatewaySecretKeyResponse"/></returns>
        public DescribeCloudNativeAPIGatewaySecretKeyResponse DescribeCloudNativeAPIGatewaySecretKeySync(DescribeCloudNativeAPIGatewaySecretKeyRequest req)
        {
            return InternalRequestAsync<DescribeCloudNativeAPIGatewaySecretKeyResponse>(req, "DescribeCloudNativeAPIGatewaySecretKey")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询密钥列表。
        /// 普通版批量新建密钥的生成来源扩展：新页面按需 IncludeCreationInfo=true，省略/false 保持原响应字段。原 GenerateType 不新增 Batch；批量记录仍为 System。
        /// 【消费者批量自动分配 API Key｜修改：可选参数、可选出参及筛选】增加可选 IncludeCreationInfo（默认 false）。仅 true 且 ResourceType=Consumer 时在原 Result.SecretKeys[] 增加 CredentialGenerateType、CreationSource、BatchId 三个非必返字段；Result.TotalCount/SecretKeys 结构不变。Filters 新增 CredentialGenerateType、CreationSource，先过滤后计数分页，与是否返回来源字段独立；保留原 GenerateType 枚举和原分页上限。
        /// 【消费者 API Key 有效期 v1.0.7】消费者私有 ApiKey 支持 ExpirationStatus=Permanent/Valid/ExpiringSoon/Expired 筛选；与其它筛选 AND，同字段多值 OR。Result.ExpiringSoonCount 统计可见、启用、未过期且 7 天内到期的 Key，应用其它筛选但忽略 ExpirationStatus 和分页；TotalCount 应用全部筛选。UseToBind=true 排除已过期 Key。新增详情同源的有效期及一次性展示提示字段。
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudNativeAPIGatewaySecretKeyListRequest"/></param>
        /// <returns><see cref="DescribeCloudNativeAPIGatewaySecretKeyListResponse"/></returns>
        public Task<DescribeCloudNativeAPIGatewaySecretKeyListResponse> DescribeCloudNativeAPIGatewaySecretKeyList(DescribeCloudNativeAPIGatewaySecretKeyListRequest req)
        {
            return InternalRequestAsync<DescribeCloudNativeAPIGatewaySecretKeyListResponse>(req, "DescribeCloudNativeAPIGatewaySecretKeyList");
        }

        /// <summary>
        /// 查询密钥列表。
        /// 普通版批量新建密钥的生成来源扩展：新页面按需 IncludeCreationInfo=true，省略/false 保持原响应字段。原 GenerateType 不新增 Batch；批量记录仍为 System。
        /// 【消费者批量自动分配 API Key｜修改：可选参数、可选出参及筛选】增加可选 IncludeCreationInfo（默认 false）。仅 true 且 ResourceType=Consumer 时在原 Result.SecretKeys[] 增加 CredentialGenerateType、CreationSource、BatchId 三个非必返字段；Result.TotalCount/SecretKeys 结构不变。Filters 新增 CredentialGenerateType、CreationSource，先过滤后计数分页，与是否返回来源字段独立；保留原 GenerateType 枚举和原分页上限。
        /// 【消费者 API Key 有效期 v1.0.7】消费者私有 ApiKey 支持 ExpirationStatus=Permanent/Valid/ExpiringSoon/Expired 筛选；与其它筛选 AND，同字段多值 OR。Result.ExpiringSoonCount 统计可见、启用、未过期且 7 天内到期的 Key，应用其它筛选但忽略 ExpirationStatus 和分页；TotalCount 应用全部筛选。UseToBind=true 排除已过期 Key。新增详情同源的有效期及一次性展示提示字段。
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudNativeAPIGatewaySecretKeyListRequest"/></param>
        /// <returns><see cref="DescribeCloudNativeAPIGatewaySecretKeyListResponse"/></returns>
        public DescribeCloudNativeAPIGatewaySecretKeyListResponse DescribeCloudNativeAPIGatewaySecretKeyListSync(DescribeCloudNativeAPIGatewaySecretKeyListRequest req)
        {
            return InternalRequestAsync<DescribeCloudNativeAPIGatewaySecretKeyListResponse>(req, "DescribeCloudNativeAPIGatewaySecretKeyList")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询密钥明文值（KMS 类型密钥不可获取）。
        /// 【消费者 API Key 有效期 v1.0.7】消费者 ApiKey 明文仅一次性读取：本期新建的私有 System/AutoWithConsumer（含批量 System）可由有权用户原子消费一次；Custom、KMS、升级前存量、Public/SourceDeleted 副本或已展示的 Key 拒绝。解密失败不消费，响应丢失不恢复机会。响应仍为 Result:string，禁止持久化、日志记录及自动重试。其它类型沿用原契约。
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudNativeAPIGatewaySecretKeyValueRequest"/></param>
        /// <returns><see cref="DescribeCloudNativeAPIGatewaySecretKeyValueResponse"/></returns>
        public Task<DescribeCloudNativeAPIGatewaySecretKeyValueResponse> DescribeCloudNativeAPIGatewaySecretKeyValue(DescribeCloudNativeAPIGatewaySecretKeyValueRequest req)
        {
            return InternalRequestAsync<DescribeCloudNativeAPIGatewaySecretKeyValueResponse>(req, "DescribeCloudNativeAPIGatewaySecretKeyValue");
        }

        /// <summary>
        /// 查询密钥明文值（KMS 类型密钥不可获取）。
        /// 【消费者 API Key 有效期 v1.0.7】消费者 ApiKey 明文仅一次性读取：本期新建的私有 System/AutoWithConsumer（含批量 System）可由有权用户原子消费一次；Custom、KMS、升级前存量、Public/SourceDeleted 副本或已展示的 Key 拒绝。解密失败不消费，响应丢失不恢复机会。响应仍为 Result:string，禁止持久化、日志记录及自动重试。其它类型沿用原契约。
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudNativeAPIGatewaySecretKeyValueRequest"/></param>
        /// <returns><see cref="DescribeCloudNativeAPIGatewaySecretKeyValueResponse"/></returns>
        public DescribeCloudNativeAPIGatewaySecretKeyValueResponse DescribeCloudNativeAPIGatewaySecretKeyValueSync(DescribeCloudNativeAPIGatewaySecretKeyValueRequest req)
        {
            return InternalRequestAsync<DescribeCloudNativeAPIGatewaySecretKeyValueResponse>(req, "DescribeCloudNativeAPIGatewaySecretKeyValue")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询云原生网关的限流插件(服务)
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudNativeAPIGatewayServiceRateLimitRequest"/></param>
        /// <returns><see cref="DescribeCloudNativeAPIGatewayServiceRateLimitResponse"/></returns>
        public Task<DescribeCloudNativeAPIGatewayServiceRateLimitResponse> DescribeCloudNativeAPIGatewayServiceRateLimit(DescribeCloudNativeAPIGatewayServiceRateLimitRequest req)
        {
            return InternalRequestAsync<DescribeCloudNativeAPIGatewayServiceRateLimitResponse>(req, "DescribeCloudNativeAPIGatewayServiceRateLimit");
        }

        /// <summary>
        /// 查询云原生网关的限流插件(服务)
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudNativeAPIGatewayServiceRateLimitRequest"/></param>
        /// <returns><see cref="DescribeCloudNativeAPIGatewayServiceRateLimitResponse"/></returns>
        public DescribeCloudNativeAPIGatewayServiceRateLimitResponse DescribeCloudNativeAPIGatewayServiceRateLimitSync(DescribeCloudNativeAPIGatewayServiceRateLimitRequest req)
        {
            return InternalRequestAsync<DescribeCloudNativeAPIGatewayServiceRateLimitResponse>(req, "DescribeCloudNativeAPIGatewayServiceRateLimit")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询云原生网关服务列表
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudNativeAPIGatewayServicesRequest"/></param>
        /// <returns><see cref="DescribeCloudNativeAPIGatewayServicesResponse"/></returns>
        public Task<DescribeCloudNativeAPIGatewayServicesResponse> DescribeCloudNativeAPIGatewayServices(DescribeCloudNativeAPIGatewayServicesRequest req)
        {
            return InternalRequestAsync<DescribeCloudNativeAPIGatewayServicesResponse>(req, "DescribeCloudNativeAPIGatewayServices");
        }

        /// <summary>
        /// 查询云原生网关服务列表
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudNativeAPIGatewayServicesRequest"/></param>
        /// <returns><see cref="DescribeCloudNativeAPIGatewayServicesResponse"/></returns>
        public DescribeCloudNativeAPIGatewayServicesResponse DescribeCloudNativeAPIGatewayServicesSync(DescribeCloudNativeAPIGatewayServicesRequest req)
        {
            return InternalRequestAsync<DescribeCloudNativeAPIGatewayServicesResponse>(req, "DescribeCloudNativeAPIGatewayServices")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 轻量查询云原生网关服务列表
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudNativeAPIGatewayServicesLightRequest"/></param>
        /// <returns><see cref="DescribeCloudNativeAPIGatewayServicesLightResponse"/></returns>
        public Task<DescribeCloudNativeAPIGatewayServicesLightResponse> DescribeCloudNativeAPIGatewayServicesLight(DescribeCloudNativeAPIGatewayServicesLightRequest req)
        {
            return InternalRequestAsync<DescribeCloudNativeAPIGatewayServicesLightResponse>(req, "DescribeCloudNativeAPIGatewayServicesLight");
        }

        /// <summary>
        /// 轻量查询云原生网关服务列表
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudNativeAPIGatewayServicesLightRequest"/></param>
        /// <returns><see cref="DescribeCloudNativeAPIGatewayServicesLightResponse"/></returns>
        public DescribeCloudNativeAPIGatewayServicesLightResponse DescribeCloudNativeAPIGatewayServicesLightSync(DescribeCloudNativeAPIGatewayServicesLightRequest req)
        {
            return InternalRequestAsync<DescribeCloudNativeAPIGatewayServicesLightResponse>(req, "DescribeCloudNativeAPIGatewayServicesLight")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取云原生网关服务详情下的Upstream列表
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudNativeAPIGatewayUpstreamRequest"/></param>
        /// <returns><see cref="DescribeCloudNativeAPIGatewayUpstreamResponse"/></returns>
        public Task<DescribeCloudNativeAPIGatewayUpstreamResponse> DescribeCloudNativeAPIGatewayUpstream(DescribeCloudNativeAPIGatewayUpstreamRequest req)
        {
            return InternalRequestAsync<DescribeCloudNativeAPIGatewayUpstreamResponse>(req, "DescribeCloudNativeAPIGatewayUpstream");
        }

        /// <summary>
        /// 获取云原生网关服务详情下的Upstream列表
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudNativeAPIGatewayUpstreamRequest"/></param>
        /// <returns><see cref="DescribeCloudNativeAPIGatewayUpstreamResponse"/></returns>
        public DescribeCloudNativeAPIGatewayUpstreamResponse DescribeCloudNativeAPIGatewayUpstreamSync(DescribeCloudNativeAPIGatewayUpstreamRequest req)
        {
            return InternalRequestAsync<DescribeCloudNativeAPIGatewayUpstreamResponse>(req, "DescribeCloudNativeAPIGatewayUpstream")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取云原生API网关实例列表
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudNativeAPIGatewaysRequest"/></param>
        /// <returns><see cref="DescribeCloudNativeAPIGatewaysResponse"/></returns>
        public Task<DescribeCloudNativeAPIGatewaysResponse> DescribeCloudNativeAPIGateways(DescribeCloudNativeAPIGatewaysRequest req)
        {
            return InternalRequestAsync<DescribeCloudNativeAPIGatewaysResponse>(req, "DescribeCloudNativeAPIGateways");
        }

        /// <summary>
        /// 获取云原生API网关实例列表
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudNativeAPIGatewaysRequest"/></param>
        /// <returns><see cref="DescribeCloudNativeAPIGatewaysResponse"/></returns>
        public DescribeCloudNativeAPIGatewaysResponse DescribeCloudNativeAPIGatewaysSync(DescribeCloudNativeAPIGatewaysRequest req)
        {
            return InternalRequestAsync<DescribeCloudNativeAPIGatewaysResponse>(req, "DescribeCloudNativeAPIGateways")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 根据命名空间、组、名字查找配置文件
        /// </summary>
        /// <param name="req"><see cref="DescribeConfigFileRequest"/></param>
        /// <returns><see cref="DescribeConfigFileResponse"/></returns>
        public Task<DescribeConfigFileResponse> DescribeConfigFile(DescribeConfigFileRequest req)
        {
            return InternalRequestAsync<DescribeConfigFileResponse>(req, "DescribeConfigFile");
        }

        /// <summary>
        /// 根据命名空间、组、名字查找配置文件
        /// </summary>
        /// <param name="req"><see cref="DescribeConfigFileRequest"/></param>
        /// <returns><see cref="DescribeConfigFileResponse"/></returns>
        public DescribeConfigFileResponse DescribeConfigFileSync(DescribeConfigFileRequest req)
        {
            return InternalRequestAsync<DescribeConfigFileResponse>(req, "DescribeConfigFile")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 根据条件分页查询配置文件组
        /// </summary>
        /// <param name="req"><see cref="DescribeConfigFileGroupsRequest"/></param>
        /// <returns><see cref="DescribeConfigFileGroupsResponse"/></returns>
        public Task<DescribeConfigFileGroupsResponse> DescribeConfigFileGroups(DescribeConfigFileGroupsRequest req)
        {
            return InternalRequestAsync<DescribeConfigFileGroupsResponse>(req, "DescribeConfigFileGroups");
        }

        /// <summary>
        /// 根据条件分页查询配置文件组
        /// </summary>
        /// <param name="req"><see cref="DescribeConfigFileGroupsRequest"/></param>
        /// <returns><see cref="DescribeConfigFileGroupsResponse"/></returns>
        public DescribeConfigFileGroupsResponse DescribeConfigFileGroupsSync(DescribeConfigFileGroupsRequest req)
        {
            return InternalRequestAsync<DescribeConfigFileGroupsResponse>(req, "DescribeConfigFileGroups")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取配置文件发布
        /// </summary>
        /// <param name="req"><see cref="DescribeConfigFileReleaseRequest"/></param>
        /// <returns><see cref="DescribeConfigFileReleaseResponse"/></returns>
        public Task<DescribeConfigFileReleaseResponse> DescribeConfigFileRelease(DescribeConfigFileReleaseRequest req)
        {
            return InternalRequestAsync<DescribeConfigFileReleaseResponse>(req, "DescribeConfigFileRelease");
        }

        /// <summary>
        /// 获取配置文件发布
        /// </summary>
        /// <param name="req"><see cref="DescribeConfigFileReleaseRequest"/></param>
        /// <returns><see cref="DescribeConfigFileReleaseResponse"/></returns>
        public DescribeConfigFileReleaseResponse DescribeConfigFileReleaseSync(DescribeConfigFileReleaseRequest req)
        {
            return InternalRequestAsync<DescribeConfigFileReleaseResponse>(req, "DescribeConfigFileRelease")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取配置文件发布历史列表
        /// </summary>
        /// <param name="req"><see cref="DescribeConfigFileReleaseHistoriesRequest"/></param>
        /// <returns><see cref="DescribeConfigFileReleaseHistoriesResponse"/></returns>
        public Task<DescribeConfigFileReleaseHistoriesResponse> DescribeConfigFileReleaseHistories(DescribeConfigFileReleaseHistoriesRequest req)
        {
            return InternalRequestAsync<DescribeConfigFileReleaseHistoriesResponse>(req, "DescribeConfigFileReleaseHistories");
        }

        /// <summary>
        /// 获取配置文件发布历史列表
        /// </summary>
        /// <param name="req"><see cref="DescribeConfigFileReleaseHistoriesRequest"/></param>
        /// <returns><see cref="DescribeConfigFileReleaseHistoriesResponse"/></returns>
        public DescribeConfigFileReleaseHistoriesResponse DescribeConfigFileReleaseHistoriesSync(DescribeConfigFileReleaseHistoriesRequest req)
        {
            return InternalRequestAsync<DescribeConfigFileReleaseHistoriesResponse>(req, "DescribeConfigFileReleaseHistories")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询某个配置所有版本信息
        /// </summary>
        /// <param name="req"><see cref="DescribeConfigFileReleaseVersionsRequest"/></param>
        /// <returns><see cref="DescribeConfigFileReleaseVersionsResponse"/></returns>
        public Task<DescribeConfigFileReleaseVersionsResponse> DescribeConfigFileReleaseVersions(DescribeConfigFileReleaseVersionsRequest req)
        {
            return InternalRequestAsync<DescribeConfigFileReleaseVersionsResponse>(req, "DescribeConfigFileReleaseVersions");
        }

        /// <summary>
        /// 查询某个配置所有版本信息
        /// </summary>
        /// <param name="req"><see cref="DescribeConfigFileReleaseVersionsRequest"/></param>
        /// <returns><see cref="DescribeConfigFileReleaseVersionsResponse"/></returns>
        public DescribeConfigFileReleaseVersionsResponse DescribeConfigFileReleaseVersionsSync(DescribeConfigFileReleaseVersionsRequest req)
        {
            return InternalRequestAsync<DescribeConfigFileReleaseVersionsResponse>(req, "DescribeConfigFileReleaseVersions")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询配置版本列表
        /// </summary>
        /// <param name="req"><see cref="DescribeConfigFileReleasesRequest"/></param>
        /// <returns><see cref="DescribeConfigFileReleasesResponse"/></returns>
        public Task<DescribeConfigFileReleasesResponse> DescribeConfigFileReleases(DescribeConfigFileReleasesRequest req)
        {
            return InternalRequestAsync<DescribeConfigFileReleasesResponse>(req, "DescribeConfigFileReleases");
        }

        /// <summary>
        /// 查询配置版本列表
        /// </summary>
        /// <param name="req"><see cref="DescribeConfigFileReleasesRequest"/></param>
        /// <returns><see cref="DescribeConfigFileReleasesResponse"/></returns>
        public DescribeConfigFileReleasesResponse DescribeConfigFileReleasesSync(DescribeConfigFileReleasesRequest req)
        {
            return InternalRequestAsync<DescribeConfigFileReleasesResponse>(req, "DescribeConfigFileReleases")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 根据命名空间、组名、名称、标签查询配置文件列表
        /// </summary>
        /// <param name="req"><see cref="DescribeConfigFilesRequest"/></param>
        /// <returns><see cref="DescribeConfigFilesResponse"/></returns>
        public Task<DescribeConfigFilesResponse> DescribeConfigFiles(DescribeConfigFilesRequest req)
        {
            return InternalRequestAsync<DescribeConfigFilesResponse>(req, "DescribeConfigFiles");
        }

        /// <summary>
        /// 根据命名空间、组名、名称、标签查询配置文件列表
        /// </summary>
        /// <param name="req"><see cref="DescribeConfigFilesRequest"/></param>
        /// <returns><see cref="DescribeConfigFilesResponse"/></returns>
        public DescribeConfigFilesResponse DescribeConfigFilesSync(DescribeConfigFilesRequest req)
        {
            return InternalRequestAsync<DescribeConfigFilesResponse>(req, "DescribeConfigFiles")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 根据group查询配置文件列表
        /// </summary>
        /// <param name="req"><see cref="DescribeConfigFilesByGroupRequest"/></param>
        /// <returns><see cref="DescribeConfigFilesByGroupResponse"/></returns>
        public Task<DescribeConfigFilesByGroupResponse> DescribeConfigFilesByGroup(DescribeConfigFilesByGroupRequest req)
        {
            return InternalRequestAsync<DescribeConfigFilesByGroupResponse>(req, "DescribeConfigFilesByGroup");
        }

        /// <summary>
        /// 根据group查询配置文件列表
        /// </summary>
        /// <param name="req"><see cref="DescribeConfigFilesByGroupRequest"/></param>
        /// <returns><see cref="DescribeConfigFilesByGroupResponse"/></returns>
        public DescribeConfigFilesByGroupResponse DescribeConfigFilesByGroupSync(DescribeConfigFilesByGroupRequest req)
        {
            return InternalRequestAsync<DescribeConfigFilesByGroupResponse>(req, "DescribeConfigFilesByGroup")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询治理中心服务别名列表
        /// </summary>
        /// <param name="req"><see cref="DescribeGovernanceAliasesRequest"/></param>
        /// <returns><see cref="DescribeGovernanceAliasesResponse"/></returns>
        public Task<DescribeGovernanceAliasesResponse> DescribeGovernanceAliases(DescribeGovernanceAliasesRequest req)
        {
            return InternalRequestAsync<DescribeGovernanceAliasesResponse>(req, "DescribeGovernanceAliases");
        }

        /// <summary>
        /// 查询治理中心服务别名列表
        /// </summary>
        /// <param name="req"><see cref="DescribeGovernanceAliasesRequest"/></param>
        /// <returns><see cref="DescribeGovernanceAliasesResponse"/></returns>
        public DescribeGovernanceAliasesResponse DescribeGovernanceAliasesSync(DescribeGovernanceAliasesRequest req)
        {
            return InternalRequestAsync<DescribeGovernanceAliasesResponse>(req, "DescribeGovernanceAliases")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询服务实例
        /// </summary>
        /// <param name="req"><see cref="DescribeGovernanceInstancesRequest"/></param>
        /// <returns><see cref="DescribeGovernanceInstancesResponse"/></returns>
        public Task<DescribeGovernanceInstancesResponse> DescribeGovernanceInstances(DescribeGovernanceInstancesRequest req)
        {
            return InternalRequestAsync<DescribeGovernanceInstancesResponse>(req, "DescribeGovernanceInstances");
        }

        /// <summary>
        /// 查询服务实例
        /// </summary>
        /// <param name="req"><see cref="DescribeGovernanceInstancesRequest"/></param>
        /// <returns><see cref="DescribeGovernanceInstancesResponse"/></returns>
        public DescribeGovernanceInstancesResponse DescribeGovernanceInstancesSync(DescribeGovernanceInstancesRequest req)
        {
            return InternalRequestAsync<DescribeGovernanceInstancesResponse>(req, "DescribeGovernanceInstances")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询泳道组列表
        /// </summary>
        /// <param name="req"><see cref="DescribeGovernanceLaneGroupsRequest"/></param>
        /// <returns><see cref="DescribeGovernanceLaneGroupsResponse"/></returns>
        public Task<DescribeGovernanceLaneGroupsResponse> DescribeGovernanceLaneGroups(DescribeGovernanceLaneGroupsRequest req)
        {
            return InternalRequestAsync<DescribeGovernanceLaneGroupsResponse>(req, "DescribeGovernanceLaneGroups");
        }

        /// <summary>
        /// 查询泳道组列表
        /// </summary>
        /// <param name="req"><see cref="DescribeGovernanceLaneGroupsRequest"/></param>
        /// <returns><see cref="DescribeGovernanceLaneGroupsResponse"/></returns>
        public DescribeGovernanceLaneGroupsResponse DescribeGovernanceLaneGroupsSync(DescribeGovernanceLaneGroupsRequest req)
        {
            return InternalRequestAsync<DescribeGovernanceLaneGroupsResponse>(req, "DescribeGovernanceLaneGroups")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询服务治理中心命名空间列表
        /// </summary>
        /// <param name="req"><see cref="DescribeGovernanceNamespacesRequest"/></param>
        /// <returns><see cref="DescribeGovernanceNamespacesResponse"/></returns>
        public Task<DescribeGovernanceNamespacesResponse> DescribeGovernanceNamespaces(DescribeGovernanceNamespacesRequest req)
        {
            return InternalRequestAsync<DescribeGovernanceNamespacesResponse>(req, "DescribeGovernanceNamespaces");
        }

        /// <summary>
        /// 查询服务治理中心命名空间列表
        /// </summary>
        /// <param name="req"><see cref="DescribeGovernanceNamespacesRequest"/></param>
        /// <returns><see cref="DescribeGovernanceNamespacesResponse"/></returns>
        public DescribeGovernanceNamespacesResponse DescribeGovernanceNamespacesSync(DescribeGovernanceNamespacesRequest req)
        {
            return InternalRequestAsync<DescribeGovernanceNamespacesResponse>(req, "DescribeGovernanceNamespaces")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询服务下契约版本列表
        /// </summary>
        /// <param name="req"><see cref="DescribeGovernanceServiceContractVersionsRequest"/></param>
        /// <returns><see cref="DescribeGovernanceServiceContractVersionsResponse"/></returns>
        public Task<DescribeGovernanceServiceContractVersionsResponse> DescribeGovernanceServiceContractVersions(DescribeGovernanceServiceContractVersionsRequest req)
        {
            return InternalRequestAsync<DescribeGovernanceServiceContractVersionsResponse>(req, "DescribeGovernanceServiceContractVersions");
        }

        /// <summary>
        /// 查询服务下契约版本列表
        /// </summary>
        /// <param name="req"><see cref="DescribeGovernanceServiceContractVersionsRequest"/></param>
        /// <returns><see cref="DescribeGovernanceServiceContractVersionsResponse"/></returns>
        public DescribeGovernanceServiceContractVersionsResponse DescribeGovernanceServiceContractVersionsSync(DescribeGovernanceServiceContractVersionsRequest req)
        {
            return InternalRequestAsync<DescribeGovernanceServiceContractVersionsResponse>(req, "DescribeGovernanceServiceContractVersions")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询服务契约定义列表
        /// </summary>
        /// <param name="req"><see cref="DescribeGovernanceServiceContractsRequest"/></param>
        /// <returns><see cref="DescribeGovernanceServiceContractsResponse"/></returns>
        public Task<DescribeGovernanceServiceContractsResponse> DescribeGovernanceServiceContracts(DescribeGovernanceServiceContractsRequest req)
        {
            return InternalRequestAsync<DescribeGovernanceServiceContractsResponse>(req, "DescribeGovernanceServiceContracts");
        }

        /// <summary>
        /// 查询服务契约定义列表
        /// </summary>
        /// <param name="req"><see cref="DescribeGovernanceServiceContractsRequest"/></param>
        /// <returns><see cref="DescribeGovernanceServiceContractsResponse"/></returns>
        public DescribeGovernanceServiceContractsResponse DescribeGovernanceServiceContractsSync(DescribeGovernanceServiceContractsRequest req)
        {
            return InternalRequestAsync<DescribeGovernanceServiceContractsResponse>(req, "DescribeGovernanceServiceContracts")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询治理中心服务列表
        /// </summary>
        /// <param name="req"><see cref="DescribeGovernanceServicesRequest"/></param>
        /// <returns><see cref="DescribeGovernanceServicesResponse"/></returns>
        public Task<DescribeGovernanceServicesResponse> DescribeGovernanceServices(DescribeGovernanceServicesRequest req)
        {
            return InternalRequestAsync<DescribeGovernanceServicesResponse>(req, "DescribeGovernanceServices");
        }

        /// <summary>
        /// 查询治理中心服务列表
        /// </summary>
        /// <param name="req"><see cref="DescribeGovernanceServicesRequest"/></param>
        /// <returns><see cref="DescribeGovernanceServicesResponse"/></returns>
        public DescribeGovernanceServicesResponse DescribeGovernanceServicesSync(DescribeGovernanceServicesRequest req)
        {
            return InternalRequestAsync<DescribeGovernanceServicesResponse>(req, "DescribeGovernanceServices")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查看实例的标签信息
        /// </summary>
        /// <param name="req"><see cref="DescribeInstanceTagInfosRequest"/></param>
        /// <returns><see cref="DescribeInstanceTagInfosResponse"/></returns>
        public Task<DescribeInstanceTagInfosResponse> DescribeInstanceTagInfos(DescribeInstanceTagInfosRequest req)
        {
            return InternalRequestAsync<DescribeInstanceTagInfosResponse>(req, "DescribeInstanceTagInfos");
        }

        /// <summary>
        /// 查看实例的标签信息
        /// </summary>
        /// <param name="req"><see cref="DescribeInstanceTagInfosRequest"/></param>
        /// <returns><see cref="DescribeInstanceTagInfosResponse"/></returns>
        public DescribeInstanceTagInfosResponse DescribeInstanceTagInfosSync(DescribeInstanceTagInfosRequest req)
        {
            return InternalRequestAsync<DescribeInstanceTagInfosResponse>(req, "DescribeInstanceTagInfos")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询Nacos类型引擎实例副本信息
        /// </summary>
        /// <param name="req"><see cref="DescribeNacosReplicasRequest"/></param>
        /// <returns><see cref="DescribeNacosReplicasResponse"/></returns>
        public Task<DescribeNacosReplicasResponse> DescribeNacosReplicas(DescribeNacosReplicasRequest req)
        {
            return InternalRequestAsync<DescribeNacosReplicasResponse>(req, "DescribeNacosReplicas");
        }

        /// <summary>
        /// 查询Nacos类型引擎实例副本信息
        /// </summary>
        /// <param name="req"><see cref="DescribeNacosReplicasRequest"/></param>
        /// <returns><see cref="DescribeNacosReplicasResponse"/></returns>
        public DescribeNacosReplicasResponse DescribeNacosReplicasSync(DescribeNacosReplicasRequest req)
        {
            return InternalRequestAsync<DescribeNacosReplicasResponse>(req, "DescribeNacosReplicas")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询nacos服务接口列表
        /// </summary>
        /// <param name="req"><see cref="DescribeNacosServerInterfacesRequest"/></param>
        /// <returns><see cref="DescribeNacosServerInterfacesResponse"/></returns>
        public Task<DescribeNacosServerInterfacesResponse> DescribeNacosServerInterfaces(DescribeNacosServerInterfacesRequest req)
        {
            return InternalRequestAsync<DescribeNacosServerInterfacesResponse>(req, "DescribeNacosServerInterfaces");
        }

        /// <summary>
        /// 查询nacos服务接口列表
        /// </summary>
        /// <param name="req"><see cref="DescribeNacosServerInterfacesRequest"/></param>
        /// <returns><see cref="DescribeNacosServerInterfacesResponse"/></returns>
        public DescribeNacosServerInterfacesResponse DescribeNacosServerInterfacesSync(DescribeNacosServerInterfacesRequest req)
        {
            return InternalRequestAsync<DescribeNacosServerInterfacesResponse>(req, "DescribeNacosServerInterfaces")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询云原生网关分组信息
        /// </summary>
        /// <param name="req"><see cref="DescribeNativeGatewayServerGroupsRequest"/></param>
        /// <returns><see cref="DescribeNativeGatewayServerGroupsResponse"/></returns>
        public Task<DescribeNativeGatewayServerGroupsResponse> DescribeNativeGatewayServerGroups(DescribeNativeGatewayServerGroupsRequest req)
        {
            return InternalRequestAsync<DescribeNativeGatewayServerGroupsResponse>(req, "DescribeNativeGatewayServerGroups");
        }

        /// <summary>
        /// 查询云原生网关分组信息
        /// </summary>
        /// <param name="req"><see cref="DescribeNativeGatewayServerGroupsRequest"/></param>
        /// <returns><see cref="DescribeNativeGatewayServerGroupsResponse"/></returns>
        public DescribeNativeGatewayServerGroupsResponse DescribeNativeGatewayServerGroupsSync(DescribeNativeGatewayServerGroupsRequest req)
        {
            return InternalRequestAsync<DescribeNativeGatewayServerGroupsResponse>(req, "DescribeNativeGatewayServerGroups")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询网关服务来源实例列表
        /// </summary>
        /// <param name="req"><see cref="DescribeNativeGatewayServiceSourcesRequest"/></param>
        /// <returns><see cref="DescribeNativeGatewayServiceSourcesResponse"/></returns>
        public Task<DescribeNativeGatewayServiceSourcesResponse> DescribeNativeGatewayServiceSources(DescribeNativeGatewayServiceSourcesRequest req)
        {
            return InternalRequestAsync<DescribeNativeGatewayServiceSourcesResponse>(req, "DescribeNativeGatewayServiceSources");
        }

        /// <summary>
        /// 查询网关服务来源实例列表
        /// </summary>
        /// <param name="req"><see cref="DescribeNativeGatewayServiceSourcesRequest"/></param>
        /// <returns><see cref="DescribeNativeGatewayServiceSourcesResponse"/></returns>
        public DescribeNativeGatewayServiceSourcesResponse DescribeNativeGatewayServiceSourcesSync(DescribeNativeGatewayServiceSourcesRequest req)
        {
            return InternalRequestAsync<DescribeNativeGatewayServiceSourcesResponse>(req, "DescribeNativeGatewayServiceSources")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取云原生网关服务详情
        /// </summary>
        /// <param name="req"><see cref="DescribeOneCloudNativeAPIGatewayServiceRequest"/></param>
        /// <returns><see cref="DescribeOneCloudNativeAPIGatewayServiceResponse"/></returns>
        public Task<DescribeOneCloudNativeAPIGatewayServiceResponse> DescribeOneCloudNativeAPIGatewayService(DescribeOneCloudNativeAPIGatewayServiceRequest req)
        {
            return InternalRequestAsync<DescribeOneCloudNativeAPIGatewayServiceResponse>(req, "DescribeOneCloudNativeAPIGatewayService");
        }

        /// <summary>
        /// 获取云原生网关服务详情
        /// </summary>
        /// <param name="req"><see cref="DescribeOneCloudNativeAPIGatewayServiceRequest"/></param>
        /// <returns><see cref="DescribeOneCloudNativeAPIGatewayServiceResponse"/></returns>
        public DescribeOneCloudNativeAPIGatewayServiceResponse DescribeOneCloudNativeAPIGatewayServiceSync(DescribeOneCloudNativeAPIGatewayServiceRequest req)
        {
            return InternalRequestAsync<DescribeOneCloudNativeAPIGatewayServiceResponse>(req, "DescribeOneCloudNativeAPIGatewayService")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询公网地址信息
        /// </summary>
        /// <param name="req"><see cref="DescribePublicAddressConfigRequest"/></param>
        /// <returns><see cref="DescribePublicAddressConfigResponse"/></returns>
        public Task<DescribePublicAddressConfigResponse> DescribePublicAddressConfig(DescribePublicAddressConfigRequest req)
        {
            return InternalRequestAsync<DescribePublicAddressConfigResponse>(req, "DescribePublicAddressConfig");
        }

        /// <summary>
        /// 查询公网地址信息
        /// </summary>
        /// <param name="req"><see cref="DescribePublicAddressConfigRequest"/></param>
        /// <returns><see cref="DescribePublicAddressConfigResponse"/></returns>
        public DescribePublicAddressConfigResponse DescribePublicAddressConfigSync(DescribePublicAddressConfigRequest req)
        {
            return InternalRequestAsync<DescribePublicAddressConfigResponse>(req, "DescribePublicAddressConfig")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询云原生API网关实例公网详情
        /// </summary>
        /// <param name="req"><see cref="DescribePublicNetworkRequest"/></param>
        /// <returns><see cref="DescribePublicNetworkResponse"/></returns>
        public Task<DescribePublicNetworkResponse> DescribePublicNetwork(DescribePublicNetworkRequest req)
        {
            return InternalRequestAsync<DescribePublicNetworkResponse>(req, "DescribePublicNetwork");
        }

        /// <summary>
        /// 查询云原生API网关实例公网详情
        /// </summary>
        /// <param name="req"><see cref="DescribePublicNetworkRequest"/></param>
        /// <returns><see cref="DescribePublicNetworkResponse"/></returns>
        public DescribePublicNetworkResponse DescribePublicNetworkSync(DescribePublicNetworkRequest req)
        {
            return InternalRequestAsync<DescribePublicNetworkResponse>(req, "DescribePublicNetwork")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询引擎实例访问地址
        /// </summary>
        /// <param name="req"><see cref="DescribeSREInstanceAccessAddressRequest"/></param>
        /// <returns><see cref="DescribeSREInstanceAccessAddressResponse"/></returns>
        public Task<DescribeSREInstanceAccessAddressResponse> DescribeSREInstanceAccessAddress(DescribeSREInstanceAccessAddressRequest req)
        {
            return InternalRequestAsync<DescribeSREInstanceAccessAddressResponse>(req, "DescribeSREInstanceAccessAddress");
        }

        /// <summary>
        /// 查询引擎实例访问地址
        /// </summary>
        /// <param name="req"><see cref="DescribeSREInstanceAccessAddressRequest"/></param>
        /// <returns><see cref="DescribeSREInstanceAccessAddressResponse"/></returns>
        public DescribeSREInstanceAccessAddressResponse DescribeSREInstanceAccessAddressSync(DescribeSREInstanceAccessAddressRequest req)
        {
            return InternalRequestAsync<DescribeSREInstanceAccessAddressResponse>(req, "DescribeSREInstanceAccessAddress")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 用于查询引擎实例列表
        /// </summary>
        /// <param name="req"><see cref="DescribeSREInstancesRequest"/></param>
        /// <returns><see cref="DescribeSREInstancesResponse"/></returns>
        public Task<DescribeSREInstancesResponse> DescribeSREInstances(DescribeSREInstancesRequest req)
        {
            return InternalRequestAsync<DescribeSREInstancesResponse>(req, "DescribeSREInstances");
        }

        /// <summary>
        /// 用于查询引擎实例列表
        /// </summary>
        /// <param name="req"><see cref="DescribeSREInstancesRequest"/></param>
        /// <returns><see cref="DescribeSREInstancesResponse"/></returns>
        public DescribeSREInstancesResponse DescribeSREInstancesSync(DescribeSREInstancesRequest req)
        {
            return InternalRequestAsync<DescribeSREInstancesResponse>(req, "DescribeSREInstances")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取云原生网关服务健康检查配置
        /// </summary>
        /// <param name="req"><see cref="DescribeUpstreamHealthCheckConfigRequest"/></param>
        /// <returns><see cref="DescribeUpstreamHealthCheckConfigResponse"/></returns>
        public Task<DescribeUpstreamHealthCheckConfigResponse> DescribeUpstreamHealthCheckConfig(DescribeUpstreamHealthCheckConfigRequest req)
        {
            return InternalRequestAsync<DescribeUpstreamHealthCheckConfigResponse>(req, "DescribeUpstreamHealthCheckConfig");
        }

        /// <summary>
        /// 获取云原生网关服务健康检查配置
        /// </summary>
        /// <param name="req"><see cref="DescribeUpstreamHealthCheckConfigRequest"/></param>
        /// <returns><see cref="DescribeUpstreamHealthCheckConfigResponse"/></returns>
        public DescribeUpstreamHealthCheckConfigResponse DescribeUpstreamHealthCheckConfigSync(DescribeUpstreamHealthCheckConfigRequest req)
        {
            return InternalRequestAsync<DescribeUpstreamHealthCheckConfigResponse>(req, "DescribeUpstreamHealthCheckConfig")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取 WAF 防护域名
        /// </summary>
        /// <param name="req"><see cref="DescribeWafDomainsRequest"/></param>
        /// <returns><see cref="DescribeWafDomainsResponse"/></returns>
        public Task<DescribeWafDomainsResponse> DescribeWafDomains(DescribeWafDomainsRequest req)
        {
            return InternalRequestAsync<DescribeWafDomainsResponse>(req, "DescribeWafDomains");
        }

        /// <summary>
        /// 获取 WAF 防护域名
        /// </summary>
        /// <param name="req"><see cref="DescribeWafDomainsRequest"/></param>
        /// <returns><see cref="DescribeWafDomainsResponse"/></returns>
        public DescribeWafDomainsResponse DescribeWafDomainsSync(DescribeWafDomainsRequest req)
        {
            return InternalRequestAsync<DescribeWafDomainsResponse>(req, "DescribeWafDomains")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取 WAF 防护状态
        /// </summary>
        /// <param name="req"><see cref="DescribeWafProtectionRequest"/></param>
        /// <returns><see cref="DescribeWafProtectionResponse"/></returns>
        public Task<DescribeWafProtectionResponse> DescribeWafProtection(DescribeWafProtectionRequest req)
        {
            return InternalRequestAsync<DescribeWafProtectionResponse>(req, "DescribeWafProtection");
        }

        /// <summary>
        /// 获取 WAF 防护状态
        /// </summary>
        /// <param name="req"><see cref="DescribeWafProtectionRequest"/></param>
        /// <returns><see cref="DescribeWafProtectionResponse"/></returns>
        public DescribeWafProtectionResponse DescribeWafProtectionSync(DescribeWafProtectionRequest req)
        {
            return InternalRequestAsync<DescribeWafProtectionResponse>(req, "DescribeWafProtection")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询Zookeeper类型注册引擎实例副本信息
        /// </summary>
        /// <param name="req"><see cref="DescribeZookeeperReplicasRequest"/></param>
        /// <returns><see cref="DescribeZookeeperReplicasResponse"/></returns>
        public Task<DescribeZookeeperReplicasResponse> DescribeZookeeperReplicas(DescribeZookeeperReplicasRequest req)
        {
            return InternalRequestAsync<DescribeZookeeperReplicasResponse>(req, "DescribeZookeeperReplicas");
        }

        /// <summary>
        /// 查询Zookeeper类型注册引擎实例副本信息
        /// </summary>
        /// <param name="req"><see cref="DescribeZookeeperReplicasRequest"/></param>
        /// <returns><see cref="DescribeZookeeperReplicasResponse"/></returns>
        public DescribeZookeeperReplicasResponse DescribeZookeeperReplicasSync(DescribeZookeeperReplicasRequest req)
        {
            return InternalRequestAsync<DescribeZookeeperReplicasResponse>(req, "DescribeZookeeperReplicas")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询zookeeper服务接口列表
        /// </summary>
        /// <param name="req"><see cref="DescribeZookeeperServerInterfacesRequest"/></param>
        /// <returns><see cref="DescribeZookeeperServerInterfacesResponse"/></returns>
        public Task<DescribeZookeeperServerInterfacesResponse> DescribeZookeeperServerInterfaces(DescribeZookeeperServerInterfacesRequest req)
        {
            return InternalRequestAsync<DescribeZookeeperServerInterfacesResponse>(req, "DescribeZookeeperServerInterfaces");
        }

        /// <summary>
        /// 查询zookeeper服务接口列表
        /// </summary>
        /// <param name="req"><see cref="DescribeZookeeperServerInterfacesRequest"/></param>
        /// <returns><see cref="DescribeZookeeperServerInterfacesResponse"/></returns>
        public DescribeZookeeperServerInterfacesResponse DescribeZookeeperServerInterfacesSync(DescribeZookeeperServerInterfacesRequest req)
        {
            return InternalRequestAsync<DescribeZookeeperServerInterfacesResponse>(req, "DescribeZookeeperServerInterfaces")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 从 RuntimeEventLog 对应 CLS 主题同步导出审核记录，需先开启投递。单次最多 1000 条，可选择 csv（默认）或 json；Result.Content 是 Base64 编码文件内容，不是下载链接。Truncated=true 时可能还有更多记录，请缩小时间范围分别导出。
        /// 
        /// 本产品为 tse，版本为 2020-12-07。公共参数及签名按云 API 规范配置；在 API Explorer 选择目标环境，示例正文仅为业务参数，中文诊断示例以公共参数 Language=zh-CN 为前提。响应业务字段统一位于 Response.Result，Response.RequestId 为云 API 请求 ID；HTTP 成功不代表 Result.Success=true。示例 ID、域名和鉴权值均为占位内容，须替换为实际值。
        /// </summary>
        /// <param name="req"><see cref="ExportAIGWCustomGuardrailHitsRequest"/></param>
        /// <returns><see cref="ExportAIGWCustomGuardrailHitsResponse"/></returns>
        public Task<ExportAIGWCustomGuardrailHitsResponse> ExportAIGWCustomGuardrailHits(ExportAIGWCustomGuardrailHitsRequest req)
        {
            return InternalRequestAsync<ExportAIGWCustomGuardrailHitsResponse>(req, "ExportAIGWCustomGuardrailHits");
        }

        /// <summary>
        /// 从 RuntimeEventLog 对应 CLS 主题同步导出审核记录，需先开启投递。单次最多 1000 条，可选择 csv（默认）或 json；Result.Content 是 Base64 编码文件内容，不是下载链接。Truncated=true 时可能还有更多记录，请缩小时间范围分别导出。
        /// 
        /// 本产品为 tse，版本为 2020-12-07。公共参数及签名按云 API 规范配置；在 API Explorer 选择目标环境，示例正文仅为业务参数，中文诊断示例以公共参数 Language=zh-CN 为前提。响应业务字段统一位于 Response.Result，Response.RequestId 为云 API 请求 ID；HTTP 成功不代表 Result.Success=true。示例 ID、域名和鉴权值均为占位内容，须替换为实际值。
        /// </summary>
        /// <param name="req"><see cref="ExportAIGWCustomGuardrailHitsRequest"/></param>
        /// <returns><see cref="ExportAIGWCustomGuardrailHitsResponse"/></returns>
        public ExportAIGWCustomGuardrailHitsResponse ExportAIGWCustomGuardrailHitsSync(ExportAIGWCustomGuardrailHitsRequest req)
        {
            return InternalRequestAsync<ExportAIGWCustomGuardrailHitsResponse>(req, "ExportAIGWCustomGuardrailHits")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改自定义安全服务策略。支持按方向审核、外部鉴权、送审窗口与优先级。3.9.9 起每个资源每项能力合计最多绑定 50 条策略，PII 按日志和转发分别计数。相同资源与策略重复绑定不重复占用。超过上限返回 LimitExceeded.LimitExceeded。
        /// </summary>
        /// <param name="req"><see cref="ModifyAIGWCustomGuardrailPolicyRequest"/></param>
        /// <returns><see cref="ModifyAIGWCustomGuardrailPolicyResponse"/></returns>
        public Task<ModifyAIGWCustomGuardrailPolicyResponse> ModifyAIGWCustomGuardrailPolicy(ModifyAIGWCustomGuardrailPolicyRequest req)
        {
            return InternalRequestAsync<ModifyAIGWCustomGuardrailPolicyResponse>(req, "ModifyAIGWCustomGuardrailPolicy");
        }

        /// <summary>
        /// 修改自定义安全服务策略。支持按方向审核、外部鉴权、送审窗口与优先级。3.9.9 起每个资源每项能力合计最多绑定 50 条策略，PII 按日志和转发分别计数。相同资源与策略重复绑定不重复占用。超过上限返回 LimitExceeded.LimitExceeded。
        /// </summary>
        /// <param name="req"><see cref="ModifyAIGWCustomGuardrailPolicyRequest"/></param>
        /// <returns><see cref="ModifyAIGWCustomGuardrailPolicyResponse"/></returns>
        public ModifyAIGWCustomGuardrailPolicyResponse ModifyAIGWCustomGuardrailPolicySync(ModifyAIGWCustomGuardrailPolicyRequest req)
        {
            return InternalRequestAsync<ModifyAIGWCustomGuardrailPolicyResponse>(req, "ModifyAIGWCustomGuardrailPolicy")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 更新弹性伸缩策略
        /// </summary>
        /// <param name="req"><see cref="ModifyAutoScalerResourceStrategyRequest"/></param>
        /// <returns><see cref="ModifyAutoScalerResourceStrategyResponse"/></returns>
        public Task<ModifyAutoScalerResourceStrategyResponse> ModifyAutoScalerResourceStrategy(ModifyAutoScalerResourceStrategyRequest req)
        {
            return InternalRequestAsync<ModifyAutoScalerResourceStrategyResponse>(req, "ModifyAutoScalerResourceStrategy");
        }

        /// <summary>
        /// 更新弹性伸缩策略
        /// </summary>
        /// <param name="req"><see cref="ModifyAutoScalerResourceStrategyRequest"/></param>
        /// <returns><see cref="ModifyAutoScalerResourceStrategyResponse"/></returns>
        public ModifyAutoScalerResourceStrategyResponse ModifyAutoScalerResourceStrategySync(ModifyAutoScalerResourceStrategyRequest req)
        {
            return InternalRequestAsync<ModifyAutoScalerResourceStrategyResponse>(req, "ModifyAutoScalerResourceStrategy")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改云原生API网关实例基础信息
        /// </summary>
        /// <param name="req"><see cref="ModifyCloudNativeAPIGatewayRequest"/></param>
        /// <returns><see cref="ModifyCloudNativeAPIGatewayResponse"/></returns>
        public Task<ModifyCloudNativeAPIGatewayResponse> ModifyCloudNativeAPIGateway(ModifyCloudNativeAPIGatewayRequest req)
        {
            return InternalRequestAsync<ModifyCloudNativeAPIGatewayResponse>(req, "ModifyCloudNativeAPIGateway");
        }

        /// <summary>
        /// 修改云原生API网关实例基础信息
        /// </summary>
        /// <param name="req"><see cref="ModifyCloudNativeAPIGatewayRequest"/></param>
        /// <returns><see cref="ModifyCloudNativeAPIGatewayResponse"/></returns>
        public ModifyCloudNativeAPIGatewayResponse ModifyCloudNativeAPIGatewaySync(ModifyCloudNativeAPIGatewayRequest req)
        {
            return InternalRequestAsync<ModifyCloudNativeAPIGatewayResponse>(req, "ModifyCloudNativeAPIGateway")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改云原生网关的灰度规则
        /// </summary>
        /// <param name="req"><see cref="ModifyCloudNativeAPIGatewayCanaryRuleRequest"/></param>
        /// <returns><see cref="ModifyCloudNativeAPIGatewayCanaryRuleResponse"/></returns>
        public Task<ModifyCloudNativeAPIGatewayCanaryRuleResponse> ModifyCloudNativeAPIGatewayCanaryRule(ModifyCloudNativeAPIGatewayCanaryRuleRequest req)
        {
            return InternalRequestAsync<ModifyCloudNativeAPIGatewayCanaryRuleResponse>(req, "ModifyCloudNativeAPIGatewayCanaryRule");
        }

        /// <summary>
        /// 修改云原生网关的灰度规则
        /// </summary>
        /// <param name="req"><see cref="ModifyCloudNativeAPIGatewayCanaryRuleRequest"/></param>
        /// <returns><see cref="ModifyCloudNativeAPIGatewayCanaryRuleResponse"/></returns>
        public ModifyCloudNativeAPIGatewayCanaryRuleResponse ModifyCloudNativeAPIGatewayCanaryRuleSync(ModifyCloudNativeAPIGatewayCanaryRuleRequest req)
        {
            return InternalRequestAsync<ModifyCloudNativeAPIGatewayCanaryRuleResponse>(req, "ModifyCloudNativeAPIGatewayCanaryRule")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 更新云原生网关证书
        /// </summary>
        /// <param name="req"><see cref="ModifyCloudNativeAPIGatewayCertificateRequest"/></param>
        /// <returns><see cref="ModifyCloudNativeAPIGatewayCertificateResponse"/></returns>
        public Task<ModifyCloudNativeAPIGatewayCertificateResponse> ModifyCloudNativeAPIGatewayCertificate(ModifyCloudNativeAPIGatewayCertificateRequest req)
        {
            return InternalRequestAsync<ModifyCloudNativeAPIGatewayCertificateResponse>(req, "ModifyCloudNativeAPIGatewayCertificate");
        }

        /// <summary>
        /// 更新云原生网关证书
        /// </summary>
        /// <param name="req"><see cref="ModifyCloudNativeAPIGatewayCertificateRequest"/></param>
        /// <returns><see cref="ModifyCloudNativeAPIGatewayCertificateResponse"/></returns>
        public ModifyCloudNativeAPIGatewayCertificateResponse ModifyCloudNativeAPIGatewayCertificateSync(ModifyCloudNativeAPIGatewayCertificateRequest req)
        {
            return InternalRequestAsync<ModifyCloudNativeAPIGatewayCertificateResponse>(req, "ModifyCloudNativeAPIGatewayCertificate")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改消费者。
        /// </summary>
        /// <param name="req"><see cref="ModifyCloudNativeAPIGatewayConsumerRequest"/></param>
        /// <returns><see cref="ModifyCloudNativeAPIGatewayConsumerResponse"/></returns>
        public Task<ModifyCloudNativeAPIGatewayConsumerResponse> ModifyCloudNativeAPIGatewayConsumer(ModifyCloudNativeAPIGatewayConsumerRequest req)
        {
            return InternalRequestAsync<ModifyCloudNativeAPIGatewayConsumerResponse>(req, "ModifyCloudNativeAPIGatewayConsumer");
        }

        /// <summary>
        /// 修改消费者。
        /// </summary>
        /// <param name="req"><see cref="ModifyCloudNativeAPIGatewayConsumerRequest"/></param>
        /// <returns><see cref="ModifyCloudNativeAPIGatewayConsumerResponse"/></returns>
        public ModifyCloudNativeAPIGatewayConsumerResponse ModifyCloudNativeAPIGatewayConsumerSync(ModifyCloudNativeAPIGatewayConsumerRequest req)
        {
            return InternalRequestAsync<ModifyCloudNativeAPIGatewayConsumerResponse>(req, "ModifyCloudNativeAPIGatewayConsumer")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改消费者组。
        /// </summary>
        /// <param name="req"><see cref="ModifyCloudNativeAPIGatewayConsumerGroupRequest"/></param>
        /// <returns><see cref="ModifyCloudNativeAPIGatewayConsumerGroupResponse"/></returns>
        public Task<ModifyCloudNativeAPIGatewayConsumerGroupResponse> ModifyCloudNativeAPIGatewayConsumerGroup(ModifyCloudNativeAPIGatewayConsumerGroupRequest req)
        {
            return InternalRequestAsync<ModifyCloudNativeAPIGatewayConsumerGroupResponse>(req, "ModifyCloudNativeAPIGatewayConsumerGroup");
        }

        /// <summary>
        /// 修改消费者组。
        /// </summary>
        /// <param name="req"><see cref="ModifyCloudNativeAPIGatewayConsumerGroupRequest"/></param>
        /// <returns><see cref="ModifyCloudNativeAPIGatewayConsumerGroupResponse"/></returns>
        public ModifyCloudNativeAPIGatewayConsumerGroupResponse ModifyCloudNativeAPIGatewayConsumerGroupSync(ModifyCloudNativeAPIGatewayConsumerGroupRequest req)
        {
            return InternalRequestAsync<ModifyCloudNativeAPIGatewayConsumerGroupResponse>(req, "ModifyCloudNativeAPIGatewayConsumerGroup")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改 LLM 模型 API。AUTO 智能路由可通过 ModelServiceRoute.AutoRouteConfig.CompressionEnabled 开启智能压缩，要求 Chat 场景、网关不低于 3.9.9 且具备上下文压缩能力。CompressionStatus、CompressionError 为只读查询字段，提交时忽略。敏感信息路由可通过 SensitiveWordRoute.PolicyIds 引用已启用且覆盖该模型 API 的内容安全策略。
        /// </summary>
        /// <param name="req"><see cref="ModifyCloudNativeAPIGatewayLLMModelAPIRequest"/></param>
        /// <returns><see cref="ModifyCloudNativeAPIGatewayLLMModelAPIResponse"/></returns>
        public Task<ModifyCloudNativeAPIGatewayLLMModelAPIResponse> ModifyCloudNativeAPIGatewayLLMModelAPI(ModifyCloudNativeAPIGatewayLLMModelAPIRequest req)
        {
            return InternalRequestAsync<ModifyCloudNativeAPIGatewayLLMModelAPIResponse>(req, "ModifyCloudNativeAPIGatewayLLMModelAPI");
        }

        /// <summary>
        /// 修改 LLM 模型 API。AUTO 智能路由可通过 ModelServiceRoute.AutoRouteConfig.CompressionEnabled 开启智能压缩，要求 Chat 场景、网关不低于 3.9.9 且具备上下文压缩能力。CompressionStatus、CompressionError 为只读查询字段，提交时忽略。敏感信息路由可通过 SensitiveWordRoute.PolicyIds 引用已启用且覆盖该模型 API 的内容安全策略。
        /// </summary>
        /// <param name="req"><see cref="ModifyCloudNativeAPIGatewayLLMModelAPIRequest"/></param>
        /// <returns><see cref="ModifyCloudNativeAPIGatewayLLMModelAPIResponse"/></returns>
        public ModifyCloudNativeAPIGatewayLLMModelAPIResponse ModifyCloudNativeAPIGatewayLLMModelAPISync(ModifyCloudNativeAPIGatewayLLMModelAPIRequest req)
        {
            return InternalRequestAsync<ModifyCloudNativeAPIGatewayLLMModelAPIResponse>(req, "ModifyCloudNativeAPIGatewayLLMModelAPI")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改 LLM 模型服务。
        /// </summary>
        /// <param name="req"><see cref="ModifyCloudNativeAPIGatewayLLMModelServiceRequest"/></param>
        /// <returns><see cref="ModifyCloudNativeAPIGatewayLLMModelServiceResponse"/></returns>
        public Task<ModifyCloudNativeAPIGatewayLLMModelServiceResponse> ModifyCloudNativeAPIGatewayLLMModelService(ModifyCloudNativeAPIGatewayLLMModelServiceRequest req)
        {
            return InternalRequestAsync<ModifyCloudNativeAPIGatewayLLMModelServiceResponse>(req, "ModifyCloudNativeAPIGatewayLLMModelService");
        }

        /// <summary>
        /// 修改 LLM 模型服务。
        /// </summary>
        /// <param name="req"><see cref="ModifyCloudNativeAPIGatewayLLMModelServiceRequest"/></param>
        /// <returns><see cref="ModifyCloudNativeAPIGatewayLLMModelServiceResponse"/></returns>
        public ModifyCloudNativeAPIGatewayLLMModelServiceResponse ModifyCloudNativeAPIGatewayLLMModelServiceSync(ModifyCloudNativeAPIGatewayLLMModelServiceRequest req)
        {
            return InternalRequestAsync<ModifyCloudNativeAPIGatewayLLMModelServiceResponse>(req, "ModifyCloudNativeAPIGatewayLLMModelService")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改云原生网关路由
        /// </summary>
        /// <param name="req"><see cref="ModifyCloudNativeAPIGatewayRouteRequest"/></param>
        /// <returns><see cref="ModifyCloudNativeAPIGatewayRouteResponse"/></returns>
        public Task<ModifyCloudNativeAPIGatewayRouteResponse> ModifyCloudNativeAPIGatewayRoute(ModifyCloudNativeAPIGatewayRouteRequest req)
        {
            return InternalRequestAsync<ModifyCloudNativeAPIGatewayRouteResponse>(req, "ModifyCloudNativeAPIGatewayRoute");
        }

        /// <summary>
        /// 修改云原生网关路由
        /// </summary>
        /// <param name="req"><see cref="ModifyCloudNativeAPIGatewayRouteRequest"/></param>
        /// <returns><see cref="ModifyCloudNativeAPIGatewayRouteResponse"/></returns>
        public ModifyCloudNativeAPIGatewayRouteResponse ModifyCloudNativeAPIGatewayRouteSync(ModifyCloudNativeAPIGatewayRouteRequest req)
        {
            return InternalRequestAsync<ModifyCloudNativeAPIGatewayRouteResponse>(req, "ModifyCloudNativeAPIGatewayRoute")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改云原生网关限流插件(路由)
        /// </summary>
        /// <param name="req"><see cref="ModifyCloudNativeAPIGatewayRouteRateLimitRequest"/></param>
        /// <returns><see cref="ModifyCloudNativeAPIGatewayRouteRateLimitResponse"/></returns>
        public Task<ModifyCloudNativeAPIGatewayRouteRateLimitResponse> ModifyCloudNativeAPIGatewayRouteRateLimit(ModifyCloudNativeAPIGatewayRouteRateLimitRequest req)
        {
            return InternalRequestAsync<ModifyCloudNativeAPIGatewayRouteRateLimitResponse>(req, "ModifyCloudNativeAPIGatewayRouteRateLimit");
        }

        /// <summary>
        /// 修改云原生网关限流插件(路由)
        /// </summary>
        /// <param name="req"><see cref="ModifyCloudNativeAPIGatewayRouteRateLimitRequest"/></param>
        /// <returns><see cref="ModifyCloudNativeAPIGatewayRouteRateLimitResponse"/></returns>
        public ModifyCloudNativeAPIGatewayRouteRateLimitResponse ModifyCloudNativeAPIGatewayRouteRateLimitSync(ModifyCloudNativeAPIGatewayRouteRateLimitRequest req)
        {
            return InternalRequestAsync<ModifyCloudNativeAPIGatewayRouteRateLimitResponse>(req, "ModifyCloudNativeAPIGatewayRouteRateLimit")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改密钥启用状态。
        /// 【消费者批量自动分配 API Key｜修改：新增未完成批次保护，字段不变】目标密钥属于批次且对应项处于 Pending/Running/Reconciling 时，启用/禁用返回 OperationDenied.BatchKeyPending。完成后继续原状态修改；原 GatewayId/SecretKeyId/Status 与 Enable/Disable 枚举不变，成功不新增业务 Result。 
        /// 【消费者 API Key 有效期 v1.0.7】私有消费者 ApiKey 启用时在事务内复核最新期限，已过期即使当前 Status=Enable 也拒绝。过期 Key 续期到未来或永久后仍须显式 Enable；恢复成功清除禁用原因、记录 RecoveryTime，状态变更持久化下发任务。人工 Disable 写入 Manual；状态未改变不重复产生事件。
        /// </summary>
        /// <param name="req"><see cref="ModifyCloudNativeAPIGatewaySecretKeyStatusRequest"/></param>
        /// <returns><see cref="ModifyCloudNativeAPIGatewaySecretKeyStatusResponse"/></returns>
        public Task<ModifyCloudNativeAPIGatewaySecretKeyStatusResponse> ModifyCloudNativeAPIGatewaySecretKeyStatus(ModifyCloudNativeAPIGatewaySecretKeyStatusRequest req)
        {
            return InternalRequestAsync<ModifyCloudNativeAPIGatewaySecretKeyStatusResponse>(req, "ModifyCloudNativeAPIGatewaySecretKeyStatus");
        }

        /// <summary>
        /// 修改密钥启用状态。
        /// 【消费者批量自动分配 API Key｜修改：新增未完成批次保护，字段不变】目标密钥属于批次且对应项处于 Pending/Running/Reconciling 时，启用/禁用返回 OperationDenied.BatchKeyPending。完成后继续原状态修改；原 GatewayId/SecretKeyId/Status 与 Enable/Disable 枚举不变，成功不新增业务 Result。 
        /// 【消费者 API Key 有效期 v1.0.7】私有消费者 ApiKey 启用时在事务内复核最新期限，已过期即使当前 Status=Enable 也拒绝。过期 Key 续期到未来或永久后仍须显式 Enable；恢复成功清除禁用原因、记录 RecoveryTime，状态变更持久化下发任务。人工 Disable 写入 Manual；状态未改变不重复产生事件。
        /// </summary>
        /// <param name="req"><see cref="ModifyCloudNativeAPIGatewaySecretKeyStatusRequest"/></param>
        /// <returns><see cref="ModifyCloudNativeAPIGatewaySecretKeyStatusResponse"/></returns>
        public ModifyCloudNativeAPIGatewaySecretKeyStatusResponse ModifyCloudNativeAPIGatewaySecretKeyStatusSync(ModifyCloudNativeAPIGatewaySecretKeyStatusRequest req)
        {
            return InternalRequestAsync<ModifyCloudNativeAPIGatewaySecretKeyStatusResponse>(req, "ModifyCloudNativeAPIGatewaySecretKeyStatus")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改云原生网关服务
        /// </summary>
        /// <param name="req"><see cref="ModifyCloudNativeAPIGatewayServiceRequest"/></param>
        /// <returns><see cref="ModifyCloudNativeAPIGatewayServiceResponse"/></returns>
        public Task<ModifyCloudNativeAPIGatewayServiceResponse> ModifyCloudNativeAPIGatewayService(ModifyCloudNativeAPIGatewayServiceRequest req)
        {
            return InternalRequestAsync<ModifyCloudNativeAPIGatewayServiceResponse>(req, "ModifyCloudNativeAPIGatewayService");
        }

        /// <summary>
        /// 修改云原生网关服务
        /// </summary>
        /// <param name="req"><see cref="ModifyCloudNativeAPIGatewayServiceRequest"/></param>
        /// <returns><see cref="ModifyCloudNativeAPIGatewayServiceResponse"/></returns>
        public ModifyCloudNativeAPIGatewayServiceResponse ModifyCloudNativeAPIGatewayServiceSync(ModifyCloudNativeAPIGatewayServiceRequest req)
        {
            return InternalRequestAsync<ModifyCloudNativeAPIGatewayServiceResponse>(req, "ModifyCloudNativeAPIGatewayService")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改云原生网关限流插件(服务)
        /// </summary>
        /// <param name="req"><see cref="ModifyCloudNativeAPIGatewayServiceRateLimitRequest"/></param>
        /// <returns><see cref="ModifyCloudNativeAPIGatewayServiceRateLimitResponse"/></returns>
        public Task<ModifyCloudNativeAPIGatewayServiceRateLimitResponse> ModifyCloudNativeAPIGatewayServiceRateLimit(ModifyCloudNativeAPIGatewayServiceRateLimitRequest req)
        {
            return InternalRequestAsync<ModifyCloudNativeAPIGatewayServiceRateLimitResponse>(req, "ModifyCloudNativeAPIGatewayServiceRateLimit");
        }

        /// <summary>
        /// 修改云原生网关限流插件(服务)
        /// </summary>
        /// <param name="req"><see cref="ModifyCloudNativeAPIGatewayServiceRateLimitRequest"/></param>
        /// <returns><see cref="ModifyCloudNativeAPIGatewayServiceRateLimitResponse"/></returns>
        public ModifyCloudNativeAPIGatewayServiceRateLimitResponse ModifyCloudNativeAPIGatewayServiceRateLimitSync(ModifyCloudNativeAPIGatewayServiceRateLimitRequest req)
        {
            return InternalRequestAsync<ModifyCloudNativeAPIGatewayServiceRateLimitResponse>(req, "ModifyCloudNativeAPIGatewayServiceRateLimit")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 批量修改配置文件组
        /// </summary>
        /// <param name="req"><see cref="ModifyConfigFileGroupRequest"/></param>
        /// <returns><see cref="ModifyConfigFileGroupResponse"/></returns>
        public Task<ModifyConfigFileGroupResponse> ModifyConfigFileGroup(ModifyConfigFileGroupRequest req)
        {
            return InternalRequestAsync<ModifyConfigFileGroupResponse>(req, "ModifyConfigFileGroup");
        }

        /// <summary>
        /// 批量修改配置文件组
        /// </summary>
        /// <param name="req"><see cref="ModifyConfigFileGroupRequest"/></param>
        /// <returns><see cref="ModifyConfigFileGroupResponse"/></returns>
        public ModifyConfigFileGroupResponse ModifyConfigFileGroupSync(ModifyConfigFileGroupRequest req)
        {
            return InternalRequestAsync<ModifyConfigFileGroupResponse>(req, "ModifyConfigFileGroup")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改配置文件
        /// </summary>
        /// <param name="req"><see cref="ModifyConfigFilesRequest"/></param>
        /// <returns><see cref="ModifyConfigFilesResponse"/></returns>
        public Task<ModifyConfigFilesResponse> ModifyConfigFiles(ModifyConfigFilesRequest req)
        {
            return InternalRequestAsync<ModifyConfigFilesResponse>(req, "ModifyConfigFiles");
        }

        /// <summary>
        /// 修改配置文件
        /// </summary>
        /// <param name="req"><see cref="ModifyConfigFilesRequest"/></param>
        /// <returns><see cref="ModifyConfigFilesResponse"/></returns>
        public ModifyConfigFilesResponse ModifyConfigFilesSync(ModifyConfigFilesRequest req)
        {
            return InternalRequestAsync<ModifyConfigFilesResponse>(req, "ModifyConfigFiles")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改网关实例Konga网络配置
        /// </summary>
        /// <param name="req"><see cref="ModifyConsoleNetworkRequest"/></param>
        /// <returns><see cref="ModifyConsoleNetworkResponse"/></returns>
        public Task<ModifyConsoleNetworkResponse> ModifyConsoleNetwork(ModifyConsoleNetworkRequest req)
        {
            return InternalRequestAsync<ModifyConsoleNetworkResponse>(req, "ModifyConsoleNetwork");
        }

        /// <summary>
        /// 修改网关实例Konga网络配置
        /// </summary>
        /// <param name="req"><see cref="ModifyConsoleNetworkRequest"/></param>
        /// <returns><see cref="ModifyConsoleNetworkResponse"/></returns>
        public ModifyConsoleNetworkResponse ModifyConsoleNetworkSync(ModifyConsoleNetworkRequest req)
        {
            return InternalRequestAsync<ModifyConsoleNetworkResponse>(req, "ModifyConsoleNetwork")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改治理中心服务别名
        /// </summary>
        /// <param name="req"><see cref="ModifyGovernanceAliasRequest"/></param>
        /// <returns><see cref="ModifyGovernanceAliasResponse"/></returns>
        public Task<ModifyGovernanceAliasResponse> ModifyGovernanceAlias(ModifyGovernanceAliasRequest req)
        {
            return InternalRequestAsync<ModifyGovernanceAliasResponse>(req, "ModifyGovernanceAlias");
        }

        /// <summary>
        /// 修改治理中心服务别名
        /// </summary>
        /// <param name="req"><see cref="ModifyGovernanceAliasRequest"/></param>
        /// <returns><see cref="ModifyGovernanceAliasResponse"/></returns>
        public ModifyGovernanceAliasResponse ModifyGovernanceAliasSync(ModifyGovernanceAliasRequest req)
        {
            return InternalRequestAsync<ModifyGovernanceAliasResponse>(req, "ModifyGovernanceAlias")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改治理中心服务实例
        /// </summary>
        /// <param name="req"><see cref="ModifyGovernanceInstancesRequest"/></param>
        /// <returns><see cref="ModifyGovernanceInstancesResponse"/></returns>
        public Task<ModifyGovernanceInstancesResponse> ModifyGovernanceInstances(ModifyGovernanceInstancesRequest req)
        {
            return InternalRequestAsync<ModifyGovernanceInstancesResponse>(req, "ModifyGovernanceInstances");
        }

        /// <summary>
        /// 修改治理中心服务实例
        /// </summary>
        /// <param name="req"><see cref="ModifyGovernanceInstancesRequest"/></param>
        /// <returns><see cref="ModifyGovernanceInstancesResponse"/></returns>
        public ModifyGovernanceInstancesResponse ModifyGovernanceInstancesSync(ModifyGovernanceInstancesRequest req)
        {
            return InternalRequestAsync<ModifyGovernanceInstancesResponse>(req, "ModifyGovernanceInstances")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建泳道组
        /// </summary>
        /// <param name="req"><see cref="ModifyGovernanceLaneGroupsRequest"/></param>
        /// <returns><see cref="ModifyGovernanceLaneGroupsResponse"/></returns>
        public Task<ModifyGovernanceLaneGroupsResponse> ModifyGovernanceLaneGroups(ModifyGovernanceLaneGroupsRequest req)
        {
            return InternalRequestAsync<ModifyGovernanceLaneGroupsResponse>(req, "ModifyGovernanceLaneGroups");
        }

        /// <summary>
        /// 创建泳道组
        /// </summary>
        /// <param name="req"><see cref="ModifyGovernanceLaneGroupsRequest"/></param>
        /// <returns><see cref="ModifyGovernanceLaneGroupsResponse"/></returns>
        public ModifyGovernanceLaneGroupsResponse ModifyGovernanceLaneGroupsSync(ModifyGovernanceLaneGroupsRequest req)
        {
            return InternalRequestAsync<ModifyGovernanceLaneGroupsResponse>(req, "ModifyGovernanceLaneGroups")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改治理中心命名空间
        /// </summary>
        /// <param name="req"><see cref="ModifyGovernanceNamespacesRequest"/></param>
        /// <returns><see cref="ModifyGovernanceNamespacesResponse"/></returns>
        public Task<ModifyGovernanceNamespacesResponse> ModifyGovernanceNamespaces(ModifyGovernanceNamespacesRequest req)
        {
            return InternalRequestAsync<ModifyGovernanceNamespacesResponse>(req, "ModifyGovernanceNamespaces");
        }

        /// <summary>
        /// 修改治理中心命名空间
        /// </summary>
        /// <param name="req"><see cref="ModifyGovernanceNamespacesRequest"/></param>
        /// <returns><see cref="ModifyGovernanceNamespacesResponse"/></returns>
        public ModifyGovernanceNamespacesResponse ModifyGovernanceNamespacesSync(ModifyGovernanceNamespacesRequest req)
        {
            return InternalRequestAsync<ModifyGovernanceNamespacesResponse>(req, "ModifyGovernanceNamespaces")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改治理中心服务
        /// </summary>
        /// <param name="req"><see cref="ModifyGovernanceServicesRequest"/></param>
        /// <returns><see cref="ModifyGovernanceServicesResponse"/></returns>
        public Task<ModifyGovernanceServicesResponse> ModifyGovernanceServices(ModifyGovernanceServicesRequest req)
        {
            return InternalRequestAsync<ModifyGovernanceServicesResponse>(req, "ModifyGovernanceServices");
        }

        /// <summary>
        /// 修改治理中心服务
        /// </summary>
        /// <param name="req"><see cref="ModifyGovernanceServicesRequest"/></param>
        /// <returns><see cref="ModifyGovernanceServicesResponse"/></returns>
        public ModifyGovernanceServicesResponse ModifyGovernanceServicesSync(ModifyGovernanceServicesRequest req)
        {
            return InternalRequestAsync<ModifyGovernanceServicesResponse>(req, "ModifyGovernanceServices")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改云原生API网关实例分组基础信息
        /// </summary>
        /// <param name="req"><see cref="ModifyNativeGatewayServerGroupRequest"/></param>
        /// <returns><see cref="ModifyNativeGatewayServerGroupResponse"/></returns>
        public Task<ModifyNativeGatewayServerGroupResponse> ModifyNativeGatewayServerGroup(ModifyNativeGatewayServerGroupRequest req)
        {
            return InternalRequestAsync<ModifyNativeGatewayServerGroupResponse>(req, "ModifyNativeGatewayServerGroup");
        }

        /// <summary>
        /// 修改云原生API网关实例分组基础信息
        /// </summary>
        /// <param name="req"><see cref="ModifyNativeGatewayServerGroupRequest"/></param>
        /// <returns><see cref="ModifyNativeGatewayServerGroupResponse"/></returns>
        public ModifyNativeGatewayServerGroupResponse ModifyNativeGatewayServerGroupSync(ModifyNativeGatewayServerGroupRequest req)
        {
            return InternalRequestAsync<ModifyNativeGatewayServerGroupResponse>(req, "ModifyNativeGatewayServerGroup")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改网关服务来源
        /// </summary>
        /// <param name="req"><see cref="ModifyNativeGatewayServiceSourceRequest"/></param>
        /// <returns><see cref="ModifyNativeGatewayServiceSourceResponse"/></returns>
        public Task<ModifyNativeGatewayServiceSourceResponse> ModifyNativeGatewayServiceSource(ModifyNativeGatewayServiceSourceRequest req)
        {
            return InternalRequestAsync<ModifyNativeGatewayServiceSourceResponse>(req, "ModifyNativeGatewayServiceSource");
        }

        /// <summary>
        /// 修改网关服务来源
        /// </summary>
        /// <param name="req"><see cref="ModifyNativeGatewayServiceSourceRequest"/></param>
        /// <returns><see cref="ModifyNativeGatewayServiceSourceResponse"/></returns>
        public ModifyNativeGatewayServiceSourceResponse ModifyNativeGatewayServiceSourceSync(ModifyNativeGatewayServiceSourceRequest req)
        {
            return InternalRequestAsync<ModifyNativeGatewayServiceSourceResponse>(req, "ModifyNativeGatewayServiceSource")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改云原生API网关实例Kong访问策略，支持白名单或者黑名单。 支持 AccessControlSource=reference 引用实例基础配置，与自定义 CIDR 互斥。
        /// </summary>
        /// <param name="req"><see cref="ModifyNetworkAccessStrategyRequest"/></param>
        /// <returns><see cref="ModifyNetworkAccessStrategyResponse"/></returns>
        public Task<ModifyNetworkAccessStrategyResponse> ModifyNetworkAccessStrategy(ModifyNetworkAccessStrategyRequest req)
        {
            return InternalRequestAsync<ModifyNetworkAccessStrategyResponse>(req, "ModifyNetworkAccessStrategy");
        }

        /// <summary>
        /// 修改云原生API网关实例Kong访问策略，支持白名单或者黑名单。 支持 AccessControlSource=reference 引用实例基础配置，与自定义 CIDR 互斥。
        /// </summary>
        /// <param name="req"><see cref="ModifyNetworkAccessStrategyRequest"/></param>
        /// <returns><see cref="ModifyNetworkAccessStrategyResponse"/></returns>
        public ModifyNetworkAccessStrategyResponse ModifyNetworkAccessStrategySync(ModifyNetworkAccessStrategyRequest req)
        {
            return InternalRequestAsync<ModifyNetworkAccessStrategyResponse>(req, "ModifyNetworkAccessStrategy")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改云原生API网关实例网络基本信息，例如带宽以及描述、规格升级，只支持修改客户端公网/内网的信息。
        /// </summary>
        /// <param name="req"><see cref="ModifyNetworkBasicInfoRequest"/></param>
        /// <returns><see cref="ModifyNetworkBasicInfoResponse"/></returns>
        public Task<ModifyNetworkBasicInfoResponse> ModifyNetworkBasicInfo(ModifyNetworkBasicInfoRequest req)
        {
            return InternalRequestAsync<ModifyNetworkBasicInfoResponse>(req, "ModifyNetworkBasicInfo");
        }

        /// <summary>
        /// 修改云原生API网关实例网络基本信息，例如带宽以及描述、规格升级，只支持修改客户端公网/内网的信息。
        /// </summary>
        /// <param name="req"><see cref="ModifyNetworkBasicInfoRequest"/></param>
        /// <returns><see cref="ModifyNetworkBasicInfoResponse"/></returns>
        public ModifyNetworkBasicInfoResponse ModifyNetworkBasicInfoSync(ModifyNetworkBasicInfoRequest req)
        {
            return InternalRequestAsync<ModifyNetworkBasicInfoResponse>(req, "ModifyNetworkBasicInfo")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改云原生网关上游实例节点健康状态
        /// </summary>
        /// <param name="req"><see cref="ModifyUpstreamNodeStatusRequest"/></param>
        /// <returns><see cref="ModifyUpstreamNodeStatusResponse"/></returns>
        public Task<ModifyUpstreamNodeStatusResponse> ModifyUpstreamNodeStatus(ModifyUpstreamNodeStatusRequest req)
        {
            return InternalRequestAsync<ModifyUpstreamNodeStatusResponse>(req, "ModifyUpstreamNodeStatus");
        }

        /// <summary>
        /// 修改云原生网关上游实例节点健康状态
        /// </summary>
        /// <param name="req"><see cref="ModifyUpstreamNodeStatusRequest"/></param>
        /// <returns><see cref="ModifyUpstreamNodeStatusResponse"/></returns>
        public ModifyUpstreamNodeStatusResponse ModifyUpstreamNodeStatusSync(ModifyUpstreamNodeStatusRequest req)
        {
            return InternalRequestAsync<ModifyUpstreamNodeStatusResponse>(req, "ModifyUpstreamNodeStatus")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 开启 WAF 防护
        /// </summary>
        /// <param name="req"><see cref="OpenWafProtectionRequest"/></param>
        /// <returns><see cref="OpenWafProtectionResponse"/></returns>
        public Task<OpenWafProtectionResponse> OpenWafProtection(OpenWafProtectionRequest req)
        {
            return InternalRequestAsync<OpenWafProtectionResponse>(req, "OpenWafProtection");
        }

        /// <summary>
        /// 开启 WAF 防护
        /// </summary>
        /// <param name="req"><see cref="OpenWafProtectionRequest"/></param>
        /// <returns><see cref="OpenWafProtectionResponse"/></returns>
        public OpenWafProtectionResponse OpenWafProtectionSync(OpenWafProtectionRequest req)
        {
            return InternalRequestAsync<OpenWafProtectionResponse>(req, "OpenWafProtection")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 发布配置文件
        /// </summary>
        /// <param name="req"><see cref="PublishConfigFilesRequest"/></param>
        /// <returns><see cref="PublishConfigFilesResponse"/></returns>
        public Task<PublishConfigFilesResponse> PublishConfigFiles(PublishConfigFilesRequest req)
        {
            return InternalRequestAsync<PublishConfigFilesResponse>(req, "PublishConfigFiles");
        }

        /// <summary>
        /// 发布配置文件
        /// </summary>
        /// <param name="req"><see cref="PublishConfigFilesRequest"/></param>
        /// <returns><see cref="PublishConfigFilesResponse"/></returns>
        public PublishConfigFilesResponse PublishConfigFilesSync(PublishConfigFilesRequest req)
        {
            return InternalRequestAsync<PublishConfigFilesResponse>(req, "PublishConfigFiles")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 从资源（模型 API / MCP Server）移除消费者组授权。
        /// </summary>
        /// <param name="req"><see cref="RemoveCloudNativeAPIGatewayConsumerGroupAuthRequest"/></param>
        /// <returns><see cref="RemoveCloudNativeAPIGatewayConsumerGroupAuthResponse"/></returns>
        public Task<RemoveCloudNativeAPIGatewayConsumerGroupAuthResponse> RemoveCloudNativeAPIGatewayConsumerGroupAuth(RemoveCloudNativeAPIGatewayConsumerGroupAuthRequest req)
        {
            return InternalRequestAsync<RemoveCloudNativeAPIGatewayConsumerGroupAuthResponse>(req, "RemoveCloudNativeAPIGatewayConsumerGroupAuth");
        }

        /// <summary>
        /// 从资源（模型 API / MCP Server）移除消费者组授权。
        /// </summary>
        /// <param name="req"><see cref="RemoveCloudNativeAPIGatewayConsumerGroupAuthRequest"/></param>
        /// <returns><see cref="RemoveCloudNativeAPIGatewayConsumerGroupAuthResponse"/></returns>
        public RemoveCloudNativeAPIGatewayConsumerGroupAuthResponse RemoveCloudNativeAPIGatewayConsumerGroupAuthSync(RemoveCloudNativeAPIGatewayConsumerGroupAuthRequest req)
        {
            return InternalRequestAsync<RemoveCloudNativeAPIGatewayConsumerGroupAuthResponse>(req, "RemoveCloudNativeAPIGatewayConsumerGroupAuth")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 将消费者从消费者组移除。
        /// </summary>
        /// <param name="req"><see cref="RemoveCloudNativeAPIGatewayConsumerInGroupRequest"/></param>
        /// <returns><see cref="RemoveCloudNativeAPIGatewayConsumerInGroupResponse"/></returns>
        public Task<RemoveCloudNativeAPIGatewayConsumerInGroupResponse> RemoveCloudNativeAPIGatewayConsumerInGroup(RemoveCloudNativeAPIGatewayConsumerInGroupRequest req)
        {
            return InternalRequestAsync<RemoveCloudNativeAPIGatewayConsumerInGroupResponse>(req, "RemoveCloudNativeAPIGatewayConsumerInGroup");
        }

        /// <summary>
        /// 将消费者从消费者组移除。
        /// </summary>
        /// <param name="req"><see cref="RemoveCloudNativeAPIGatewayConsumerInGroupRequest"/></param>
        /// <returns><see cref="RemoveCloudNativeAPIGatewayConsumerInGroupResponse"/></returns>
        public RemoveCloudNativeAPIGatewayConsumerInGroupResponse RemoveCloudNativeAPIGatewayConsumerInGroupSync(RemoveCloudNativeAPIGatewayConsumerInGroupRequest req)
        {
            return InternalRequestAsync<RemoveCloudNativeAPIGatewayConsumerInGroupResponse>(req, "RemoveCloudNativeAPIGatewayConsumerInGroup")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 重启微服务引擎实例
        /// </summary>
        /// <param name="req"><see cref="RestartSREInstanceRequest"/></param>
        /// <returns><see cref="RestartSREInstanceResponse"/></returns>
        public Task<RestartSREInstanceResponse> RestartSREInstance(RestartSREInstanceRequest req)
        {
            return InternalRequestAsync<RestartSREInstanceResponse>(req, "RestartSREInstance");
        }

        /// <summary>
        /// 重启微服务引擎实例
        /// </summary>
        /// <param name="req"><see cref="RestartSREInstanceRequest"/></param>
        /// <returns><see cref="RestartSREInstanceResponse"/></returns>
        public RestartSREInstanceResponse RestartSREInstanceSync(RestartSREInstanceRequest req)
        {
            return InternalRequestAsync<RestartSREInstanceResponse>(req, "RestartSREInstance")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 回滚配置发布
        /// </summary>
        /// <param name="req"><see cref="RollbackConfigFileReleasesRequest"/></param>
        /// <returns><see cref="RollbackConfigFileReleasesResponse"/></returns>
        public Task<RollbackConfigFileReleasesResponse> RollbackConfigFileReleases(RollbackConfigFileReleasesRequest req)
        {
            return InternalRequestAsync<RollbackConfigFileReleasesResponse>(req, "RollbackConfigFileReleases");
        }

        /// <summary>
        /// 回滚配置发布
        /// </summary>
        /// <param name="req"><see cref="RollbackConfigFileReleasesRequest"/></param>
        /// <returns><see cref="RollbackConfigFileReleasesResponse"/></returns>
        public RollbackConfigFileReleasesResponse RollbackConfigFileReleasesSync(RollbackConfigFileReleasesRequest req)
        {
            return InternalRequestAsync<RollbackConfigFileReleasesResponse>(req, "RollbackConfigFileReleases")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 弹性伸缩策略批量解绑网关分组
        /// </summary>
        /// <param name="req"><see cref="UnbindAutoScalerResourceStrategyFromGroupsRequest"/></param>
        /// <returns><see cref="UnbindAutoScalerResourceStrategyFromGroupsResponse"/></returns>
        public Task<UnbindAutoScalerResourceStrategyFromGroupsResponse> UnbindAutoScalerResourceStrategyFromGroups(UnbindAutoScalerResourceStrategyFromGroupsRequest req)
        {
            return InternalRequestAsync<UnbindAutoScalerResourceStrategyFromGroupsResponse>(req, "UnbindAutoScalerResourceStrategyFromGroups");
        }

        /// <summary>
        /// 弹性伸缩策略批量解绑网关分组
        /// </summary>
        /// <param name="req"><see cref="UnbindAutoScalerResourceStrategyFromGroupsRequest"/></param>
        /// <returns><see cref="UnbindAutoScalerResourceStrategyFromGroupsResponse"/></returns>
        public UnbindAutoScalerResourceStrategyFromGroupsResponse UnbindAutoScalerResourceStrategyFromGroupsSync(UnbindAutoScalerResourceStrategyFromGroupsRequest req)
        {
            return InternalRequestAsync<UnbindAutoScalerResourceStrategyFromGroupsResponse>(req, "UnbindAutoScalerResourceStrategyFromGroups")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改云原生网关证书信息
        /// </summary>
        /// <param name="req"><see cref="UpdateCloudNativeAPIGatewayCertificateInfoRequest"/></param>
        /// <returns><see cref="UpdateCloudNativeAPIGatewayCertificateInfoResponse"/></returns>
        public Task<UpdateCloudNativeAPIGatewayCertificateInfoResponse> UpdateCloudNativeAPIGatewayCertificateInfo(UpdateCloudNativeAPIGatewayCertificateInfoRequest req)
        {
            return InternalRequestAsync<UpdateCloudNativeAPIGatewayCertificateInfoResponse>(req, "UpdateCloudNativeAPIGatewayCertificateInfo");
        }

        /// <summary>
        /// 修改云原生网关证书信息
        /// </summary>
        /// <param name="req"><see cref="UpdateCloudNativeAPIGatewayCertificateInfoRequest"/></param>
        /// <returns><see cref="UpdateCloudNativeAPIGatewayCertificateInfoResponse"/></returns>
        public UpdateCloudNativeAPIGatewayCertificateInfoResponse UpdateCloudNativeAPIGatewayCertificateInfoSync(UpdateCloudNativeAPIGatewayCertificateInfoRequest req)
        {
            return InternalRequestAsync<UpdateCloudNativeAPIGatewayCertificateInfoResponse>(req, "UpdateCloudNativeAPIGatewayCertificateInfo")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改云原生API网关实例的节点规格信息，例如节点扩缩容或者升降配
        /// </summary>
        /// <param name="req"><see cref="UpdateCloudNativeAPIGatewaySpecRequest"/></param>
        /// <returns><see cref="UpdateCloudNativeAPIGatewaySpecResponse"/></returns>
        public Task<UpdateCloudNativeAPIGatewaySpecResponse> UpdateCloudNativeAPIGatewaySpec(UpdateCloudNativeAPIGatewaySpecRequest req)
        {
            return InternalRequestAsync<UpdateCloudNativeAPIGatewaySpecResponse>(req, "UpdateCloudNativeAPIGatewaySpec");
        }

        /// <summary>
        /// 修改云原生API网关实例的节点规格信息，例如节点扩缩容或者升降配
        /// </summary>
        /// <param name="req"><see cref="UpdateCloudNativeAPIGatewaySpecRequest"/></param>
        /// <returns><see cref="UpdateCloudNativeAPIGatewaySpecResponse"/></returns>
        public UpdateCloudNativeAPIGatewaySpecResponse UpdateCloudNativeAPIGatewaySpecSync(UpdateCloudNativeAPIGatewaySpecRequest req)
        {
            return InternalRequestAsync<UpdateCloudNativeAPIGatewaySpecResponse>(req, "UpdateCloudNativeAPIGatewaySpec")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改引擎公网访问配置
        /// </summary>
        /// <param name="req"><see cref="UpdateEngineInternetAccessRequest"/></param>
        /// <returns><see cref="UpdateEngineInternetAccessResponse"/></returns>
        public Task<UpdateEngineInternetAccessResponse> UpdateEngineInternetAccess(UpdateEngineInternetAccessRequest req)
        {
            return InternalRequestAsync<UpdateEngineInternetAccessResponse>(req, "UpdateEngineInternetAccess");
        }

        /// <summary>
        /// 修改引擎公网访问配置
        /// </summary>
        /// <param name="req"><see cref="UpdateEngineInternetAccessRequest"/></param>
        /// <returns><see cref="UpdateEngineInternetAccessResponse"/></returns>
        public UpdateEngineInternetAccessResponse UpdateEngineInternetAccessSync(UpdateEngineInternetAccessRequest req)
        {
            return InternalRequestAsync<UpdateEngineInternetAccessResponse>(req, "UpdateEngineInternetAccess")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 更新云原生网关健康检查配置
        /// </summary>
        /// <param name="req"><see cref="UpdateUpstreamHealthCheckConfigRequest"/></param>
        /// <returns><see cref="UpdateUpstreamHealthCheckConfigResponse"/></returns>
        public Task<UpdateUpstreamHealthCheckConfigResponse> UpdateUpstreamHealthCheckConfig(UpdateUpstreamHealthCheckConfigRequest req)
        {
            return InternalRequestAsync<UpdateUpstreamHealthCheckConfigResponse>(req, "UpdateUpstreamHealthCheckConfig");
        }

        /// <summary>
        /// 更新云原生网关健康检查配置
        /// </summary>
        /// <param name="req"><see cref="UpdateUpstreamHealthCheckConfigRequest"/></param>
        /// <returns><see cref="UpdateUpstreamHealthCheckConfigResponse"/></returns>
        public UpdateUpstreamHealthCheckConfigResponse UpdateUpstreamHealthCheckConfigSync(UpdateUpstreamHealthCheckConfigRequest req)
        {
            return InternalRequestAsync<UpdateUpstreamHealthCheckConfigResponse>(req, "UpdateUpstreamHealthCheckConfig")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 更新网关上游实例列表，仅支持IPList服务类型
        /// </summary>
        /// <param name="req"><see cref="UpdateUpstreamTargetsRequest"/></param>
        /// <returns><see cref="UpdateUpstreamTargetsResponse"/></returns>
        public Task<UpdateUpstreamTargetsResponse> UpdateUpstreamTargets(UpdateUpstreamTargetsRequest req)
        {
            return InternalRequestAsync<UpdateUpstreamTargetsResponse>(req, "UpdateUpstreamTargets");
        }

        /// <summary>
        /// 更新网关上游实例列表，仅支持IPList服务类型
        /// </summary>
        /// <param name="req"><see cref="UpdateUpstreamTargetsRequest"/></param>
        /// <returns><see cref="UpdateUpstreamTargetsResponse"/></returns>
        public UpdateUpstreamTargetsResponse UpdateUpstreamTargetsSync(UpdateUpstreamTargetsRequest req)
        {
            return InternalRequestAsync<UpdateUpstreamTargetsResponse>(req, "UpdateUpstreamTargets")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

    }
}
