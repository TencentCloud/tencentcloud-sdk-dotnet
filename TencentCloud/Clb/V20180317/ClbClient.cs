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

namespace TencentCloud.Clb.V20180317
{

   using System.Threading.Tasks;
   using TencentCloud.Clb.V20180317.Models;

   public class ClbClient : TencentCloud.Common.AbstractClient{

       private const string endpoint = "clb.tencentcloudapi.com";
       private const string version = "2018-03-17";
       private const string sdkVersion = "SDK_NET_3.0.1551";

        /// <summary>
        /// Client constructor.
        /// </summary>
        /// <param name="credential">Credentials.</param>
        /// <param name="region">Region name, such as "ap-guangzhou".</param>
        public ClbClient(TencentCloud.Common.Credential credential, string region)
            : this(credential, region, new TencentCloud.Common.Profile.ClientProfile { Language = TencentCloud.Common.Profile.Language.ZH_CN })
        {

        }

        /// <summary>
        /// Client Constructor.
        /// </summary>
        /// <param name="credential">Credentials.</param>
        /// <param name="region">Region name, such as "ap-guangzhou".</param>
        /// <param name="profile">Client profiles.</param>
        public ClbClient(TencentCloud.Common.Credential credential, string region, TencentCloud.Common.Profile.ClientProfile profile)
            : base(endpoint, version, credential, region, profile)
        {
            SdkVersion = sdkVersion;
        }

        /// <summary>
        /// 给 BYOK 模型添加 Key
        /// </summary>
        /// <param name="req"><see cref="AddModelKeyRequest"/></param>
        /// <returns><see cref="AddModelKeyResponse"/></returns>
        public Task<AddModelKeyResponse> AddModelKey(AddModelKeyRequest req)
        {
            return InternalRequestAsync<AddModelKeyResponse>(req, "AddModelKey");
        }

        /// <summary>
        /// 给 BYOK 模型添加 Key
        /// </summary>
        /// <param name="req"><see cref="AddModelKeyRequest"/></param>
        /// <returns><see cref="AddModelKeyResponse"/></returns>
        public AddModelKeyResponse AddModelKeySync(AddModelKeyRequest req)
        {
            return InternalRequestAsync<AddModelKeyResponse>(req, "AddModelKey")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 为模型路由实例新增或覆盖一条模型重写规则（Model Rewrite）。当 SourceModel 已存在重写规则时，本次请求会用新的 TargetModel 覆盖原值（覆盖语义）。该接口为异步接口。
        /// </summary>
        /// <param name="req"><see cref="AddModelRewriteRequest"/></param>
        /// <returns><see cref="AddModelRewriteResponse"/></returns>
        public Task<AddModelRewriteResponse> AddModelRewrite(AddModelRewriteRequest req)
        {
            return InternalRequestAsync<AddModelRewriteResponse>(req, "AddModelRewrite");
        }

        /// <summary>
        /// 为模型路由实例新增或覆盖一条模型重写规则（Model Rewrite）。当 SourceModel 已存在重写规则时，本次请求会用新的 TargetModel 覆盖原值（覆盖语义）。该接口为异步接口。
        /// </summary>
        /// <param name="req"><see cref="AddModelRewriteRequest"/></param>
        /// <returns><see cref="AddModelRewriteResponse"/></returns>
        public AddModelRewriteResponse AddModelRewriteSync(AddModelRewriteRequest req)
        {
            return InternalRequestAsync<AddModelRewriteResponse>(req, "AddModelRewrite")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 将Budget关联到企业型模型路由实例或企业型实例下的Key。资源已关联其他Budget时，本次请求会替换为新的Budget。
        /// </summary>
        /// <param name="req"><see cref="AssociateBudgetRequest"/></param>
        /// <returns><see cref="AssociateBudgetResponse"/></returns>
        public Task<AssociateBudgetResponse> AssociateBudget(AssociateBudgetRequest req)
        {
            return InternalRequestAsync<AssociateBudgetResponse>(req, "AssociateBudget");
        }

        /// <summary>
        /// 将Budget关联到企业型模型路由实例或企业型实例下的Key。资源已关联其他Budget时，本次请求会替换为新的Budget。
        /// </summary>
        /// <param name="req"><see cref="AssociateBudgetRequest"/></param>
        /// <returns><see cref="AssociateBudgetResponse"/></returns>
        public AssociateBudgetResponse AssociateBudgetSync(AssociateBudgetRequest req)
        {
            return InternalRequestAsync<AssociateBudgetResponse>(req, "AssociateBudget")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 关联配置到server或location，根据配置类型关联到server或location。准备下线，请使用SetCustomizedConfigForLoadBalancer。
        /// </summary>
        /// <param name="req"><see cref="AssociateCustomizedConfigRequest"/></param>
        /// <returns><see cref="AssociateCustomizedConfigResponse"/></returns>
        public Task<AssociateCustomizedConfigResponse> AssociateCustomizedConfig(AssociateCustomizedConfigRequest req)
        {
            return InternalRequestAsync<AssociateCustomizedConfigResponse>(req, "AssociateCustomizedConfig");
        }

        /// <summary>
        /// 关联配置到server或location，根据配置类型关联到server或location。准备下线，请使用SetCustomizedConfigForLoadBalancer。
        /// </summary>
        /// <param name="req"><see cref="AssociateCustomizedConfigRequest"/></param>
        /// <returns><see cref="AssociateCustomizedConfigResponse"/></returns>
        public AssociateCustomizedConfigResponse AssociateCustomizedConfigSync(AssociateCustomizedConfigRequest req)
        {
            return InternalRequestAsync<AssociateCustomizedConfigResponse>(req, "AssociateCustomizedConfig")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 为指定模型路由实例关联 Guardrails 防护。当前支持关联腾讯云 WAF LLM SDK 接入配置，关联成功后，模型路由转发的请求会按照绑定的 WAF 防护配置进行安全检测。
        /// 
        /// 本接口为异步接口。接口返回成功表示请求已受理，可使用返回的 RequestId 调用 DescribeAsyncJobs 查询任务执行结果；防护配置生效后，可调用 DescribeModelRouterGuardrails 查询当前关联。
        /// 
        /// 当前每个模型路由实例最多关联 1 个 Guardrail。如需替换已关联的防护配置，请调用 ModifyModelRouterGuardrails。
        /// </summary>
        /// <param name="req"><see cref="AssociateModelRouterGuardrailsRequest"/></param>
        /// <returns><see cref="AssociateModelRouterGuardrailsResponse"/></returns>
        public Task<AssociateModelRouterGuardrailsResponse> AssociateModelRouterGuardrails(AssociateModelRouterGuardrailsRequest req)
        {
            return InternalRequestAsync<AssociateModelRouterGuardrailsResponse>(req, "AssociateModelRouterGuardrails");
        }

        /// <summary>
        /// 为指定模型路由实例关联 Guardrails 防护。当前支持关联腾讯云 WAF LLM SDK 接入配置，关联成功后，模型路由转发的请求会按照绑定的 WAF 防护配置进行安全检测。
        /// 
        /// 本接口为异步接口。接口返回成功表示请求已受理，可使用返回的 RequestId 调用 DescribeAsyncJobs 查询任务执行结果；防护配置生效后，可调用 DescribeModelRouterGuardrails 查询当前关联。
        /// 
        /// 当前每个模型路由实例最多关联 1 个 Guardrail。如需替换已关联的防护配置，请调用 ModifyModelRouterGuardrails。
        /// </summary>
        /// <param name="req"><see cref="AssociateModelRouterGuardrailsRequest"/></param>
        /// <returns><see cref="AssociateModelRouterGuardrailsResponse"/></returns>
        public AssociateModelRouterGuardrailsResponse AssociateModelRouterGuardrailsSync(AssociateModelRouterGuardrailsRequest req)
        {
            return InternalRequestAsync<AssociateModelRouterGuardrailsResponse>(req, "AssociateModelRouterGuardrails")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 将模型关联到模型路由实例
        /// </summary>
        /// <param name="req"><see cref="AssociateModelsToModelRouterRequest"/></param>
        /// <returns><see cref="AssociateModelsToModelRouterResponse"/></returns>
        public Task<AssociateModelsToModelRouterResponse> AssociateModelsToModelRouter(AssociateModelsToModelRouterRequest req)
        {
            return InternalRequestAsync<AssociateModelsToModelRouterResponse>(req, "AssociateModelsToModelRouter");
        }

        /// <summary>
        /// 将模型关联到模型路由实例
        /// </summary>
        /// <param name="req"><see cref="AssociateModelsToModelRouterRequest"/></param>
        /// <returns><see cref="AssociateModelsToModelRouterResponse"/></returns>
        public AssociateModelsToModelRouterResponse AssociateModelsToModelRouterSync(AssociateModelsToModelRouterRequest req)
        {
            return InternalRequestAsync<AssociateModelsToModelRouterResponse>(req, "AssociateModelsToModelRouter")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口(AssociateTargetGroups)用来将目标组绑定到负载均衡的监听器（四层协议）或转发规则（七层协议）上。
        /// 本接口为异步接口，本接口返回成功后需以返回的 RequestID 为入参，调用  [DescribeTaskStatus](https://cloud.tencent.com/document/product/214/30683)  接口查询本次任务是否成功。
        /// 限制说明：
        /// - 四层监听器绑定旧版目标组需要监听器开启后端目标组。
        /// - 七层绑定目标组，数据结构 TargetGroupAssociation 中 LocationId 为必填项。
        /// - 负载均衡的 VPC 需要和目标组的 VPC 一致。
        /// </summary>
        /// <param name="req"><see cref="AssociateTargetGroupsRequest"/></param>
        /// <returns><see cref="AssociateTargetGroupsResponse"/></returns>
        public Task<AssociateTargetGroupsResponse> AssociateTargetGroups(AssociateTargetGroupsRequest req)
        {
            return InternalRequestAsync<AssociateTargetGroupsResponse>(req, "AssociateTargetGroups");
        }

        /// <summary>
        /// 本接口(AssociateTargetGroups)用来将目标组绑定到负载均衡的监听器（四层协议）或转发规则（七层协议）上。
        /// 本接口为异步接口，本接口返回成功后需以返回的 RequestID 为入参，调用  [DescribeTaskStatus](https://cloud.tencent.com/document/product/214/30683)  接口查询本次任务是否成功。
        /// 限制说明：
        /// - 四层监听器绑定旧版目标组需要监听器开启后端目标组。
        /// - 七层绑定目标组，数据结构 TargetGroupAssociation 中 LocationId 为必填项。
        /// - 负载均衡的 VPC 需要和目标组的 VPC 一致。
        /// </summary>
        /// <param name="req"><see cref="AssociateTargetGroupsRequest"/></param>
        /// <returns><see cref="AssociateTargetGroupsResponse"/></returns>
        public AssociateTargetGroupsResponse AssociateTargetGroupsSync(AssociateTargetGroupsRequest req)
        {
            return InternalRequestAsync<AssociateTargetGroupsResponse>(req, "AssociateTargetGroups")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 用户需要先创建出一个HTTPS:443监听器，并在其下创建转发规则。通过调用本接口，系统会自动创建出一个HTTP:80监听器（如果之前不存在），并在其下创建转发规则，与HTTPS:443监听器下的Domains（在入参中指定）对应。创建成功后可以通过HTTP:80地址自动跳转为HTTPS:443地址进行访问。
        /// 本接口为异步接口，本接口返回成功后需以返回的RequestID为入参，调用DescribeTaskStatus接口查询本次任务是否成功。
        /// </summary>
        /// <param name="req"><see cref="AutoRewriteRequest"/></param>
        /// <returns><see cref="AutoRewriteResponse"/></returns>
        public Task<AutoRewriteResponse> AutoRewrite(AutoRewriteRequest req)
        {
            return InternalRequestAsync<AutoRewriteResponse>(req, "AutoRewrite");
        }

        /// <summary>
        /// 用户需要先创建出一个HTTPS:443监听器，并在其下创建转发规则。通过调用本接口，系统会自动创建出一个HTTP:80监听器（如果之前不存在），并在其下创建转发规则，与HTTPS:443监听器下的Domains（在入参中指定）对应。创建成功后可以通过HTTP:80地址自动跳转为HTTPS:443地址进行访问。
        /// 本接口为异步接口，本接口返回成功后需以返回的RequestID为入参，调用DescribeTaskStatus接口查询本次任务是否成功。
        /// </summary>
        /// <param name="req"><see cref="AutoRewriteRequest"/></param>
        /// <returns><see cref="AutoRewriteResponse"/></returns>
        public AutoRewriteResponse AutoRewriteSync(AutoRewriteRequest req)
        {
            return InternalRequestAsync<AutoRewriteResponse>(req, "AutoRewrite")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 批量解绑四七层后端服务。批量解绑的资源数量上限为500。只支持VPC网络负载均衡。
        /// </summary>
        /// <param name="req"><see cref="BatchDeregisterTargetsRequest"/></param>
        /// <returns><see cref="BatchDeregisterTargetsResponse"/></returns>
        public Task<BatchDeregisterTargetsResponse> BatchDeregisterTargets(BatchDeregisterTargetsRequest req)
        {
            return InternalRequestAsync<BatchDeregisterTargetsResponse>(req, "BatchDeregisterTargets");
        }

        /// <summary>
        /// 批量解绑四七层后端服务。批量解绑的资源数量上限为500。只支持VPC网络负载均衡。
        /// </summary>
        /// <param name="req"><see cref="BatchDeregisterTargetsRequest"/></param>
        /// <returns><see cref="BatchDeregisterTargetsResponse"/></returns>
        public BatchDeregisterTargetsResponse BatchDeregisterTargetsSync(BatchDeregisterTargetsRequest req)
        {
            return InternalRequestAsync<BatchDeregisterTargetsResponse>(req, "BatchDeregisterTargets")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// BatchModifyTargetTag 接口用于批量修改负载均衡监听器绑定的后端机器的标签。批量修改的资源数量上限为500。本接口为同步接口。<br/>负载均衡的4层和7层监听器支持此接口，传统型负载均衡不支持。
        /// </summary>
        /// <param name="req"><see cref="BatchModifyTargetTagRequest"/></param>
        /// <returns><see cref="BatchModifyTargetTagResponse"/></returns>
        public Task<BatchModifyTargetTagResponse> BatchModifyTargetTag(BatchModifyTargetTagRequest req)
        {
            return InternalRequestAsync<BatchModifyTargetTagResponse>(req, "BatchModifyTargetTag");
        }

        /// <summary>
        /// BatchModifyTargetTag 接口用于批量修改负载均衡监听器绑定的后端机器的标签。批量修改的资源数量上限为500。本接口为同步接口。<br/>负载均衡的4层和7层监听器支持此接口，传统型负载均衡不支持。
        /// </summary>
        /// <param name="req"><see cref="BatchModifyTargetTagRequest"/></param>
        /// <returns><see cref="BatchModifyTargetTagResponse"/></returns>
        public BatchModifyTargetTagResponse BatchModifyTargetTagSync(BatchModifyTargetTagRequest req)
        {
            return InternalRequestAsync<BatchModifyTargetTagResponse>(req, "BatchModifyTargetTag")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// BatchModifyTargetWeight 接口用于批量修改负载均衡监听器绑定的后端机器的转发权重。批量修改的资源数量上限为500。本接口为异步接口，本接口返回成功后需以返回的 RequestID 为入参，调用 DescribeTaskStatus 接口查询本次任务是否成功。<br/>负载均衡的4层和7层监听器支持此接口，传统型负载均衡不支持。
        /// </summary>
        /// <param name="req"><see cref="BatchModifyTargetWeightRequest"/></param>
        /// <returns><see cref="BatchModifyTargetWeightResponse"/></returns>
        public Task<BatchModifyTargetWeightResponse> BatchModifyTargetWeight(BatchModifyTargetWeightRequest req)
        {
            return InternalRequestAsync<BatchModifyTargetWeightResponse>(req, "BatchModifyTargetWeight");
        }

        /// <summary>
        /// BatchModifyTargetWeight 接口用于批量修改负载均衡监听器绑定的后端机器的转发权重。批量修改的资源数量上限为500。本接口为异步接口，本接口返回成功后需以返回的 RequestID 为入参，调用 DescribeTaskStatus 接口查询本次任务是否成功。<br/>负载均衡的4层和7层监听器支持此接口，传统型负载均衡不支持。
        /// </summary>
        /// <param name="req"><see cref="BatchModifyTargetWeightRequest"/></param>
        /// <returns><see cref="BatchModifyTargetWeightResponse"/></returns>
        public BatchModifyTargetWeightResponse BatchModifyTargetWeightSync(BatchModifyTargetWeightRequest req)
        {
            return InternalRequestAsync<BatchModifyTargetWeightResponse>(req, "BatchModifyTargetWeight")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 批量绑定虚拟主机或弹性网卡，支持跨域绑定，支持四层、七层（TCP、UDP、HTTP、HTTPS）协议绑定。批量绑定的资源数量上限为500。只支持VPC网络负载均衡。
        /// </summary>
        /// <param name="req"><see cref="BatchRegisterTargetsRequest"/></param>
        /// <returns><see cref="BatchRegisterTargetsResponse"/></returns>
        public Task<BatchRegisterTargetsResponse> BatchRegisterTargets(BatchRegisterTargetsRequest req)
        {
            return InternalRequestAsync<BatchRegisterTargetsResponse>(req, "BatchRegisterTargets");
        }

        /// <summary>
        /// 批量绑定虚拟主机或弹性网卡，支持跨域绑定，支持四层、七层（TCP、UDP、HTTP、HTTPS）协议绑定。批量绑定的资源数量上限为500。只支持VPC网络负载均衡。
        /// </summary>
        /// <param name="req"><see cref="BatchRegisterTargetsRequest"/></param>
        /// <returns><see cref="BatchRegisterTargetsResponse"/></returns>
        public BatchRegisterTargetsResponse BatchRegisterTargetsSync(BatchRegisterTargetsRequest req)
        {
            return InternalRequestAsync<BatchRegisterTargetsResponse>(req, "BatchRegisterTargets")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 聊天测试，发送聊天请求验证模型连通性。用户传入 ApiKey 和 Model，支持自定义消息和额外参数、支持多模态附件。stream 强制关闭，max_tokens 上限 100。
        /// </summary>
        /// <param name="req"><see cref="ChatCompletionsRequest"/></param>
        /// <returns><see cref="ChatCompletionsResponse"/></returns>
        public Task<ChatCompletionsResponse> ChatCompletions(ChatCompletionsRequest req)
        {
            return InternalRequestAsync<ChatCompletionsResponse>(req, "ChatCompletions");
        }

        /// <summary>
        /// 聊天测试，发送聊天请求验证模型连通性。用户传入 ApiKey 和 Model，支持自定义消息和额外参数、支持多模态附件。stream 强制关闭，max_tokens 上限 100。
        /// </summary>
        /// <param name="req"><see cref="ChatCompletionsRequest"/></param>
        /// <returns><see cref="ChatCompletionsResponse"/></returns>
        public ChatCompletionsResponse ChatCompletionsSync(ChatCompletionsRequest req)
        {
            return InternalRequestAsync<ChatCompletionsResponse>(req, "ChatCompletions")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 克隆负载均衡实例，根据指定的负载均衡实例，复制出相同规则和绑定关系的负载均衡实例。克隆接口为异步操作，克隆的数据以调用CloneLoadBalancer时为准，如果调用CloneLoadBalancer后克隆CLB发生变化，变化规则不会克隆。
        /// 
        /// 注：查询实例创建状态可以根据返回值中的requestId访问[DescribeTaskStatus](https://cloud.tencent.com/document/product/214/30683)接口
        /// 
        /// 限制说明
        /// 实例属性维度限制：
        /// - 支持克隆实例计费模式为按量计费与包年包月的实例，包年包月实例克隆后的新实例网络计费模式会转换为按小时带宽计费，其带宽、规格与原实例设置保持一致。
        /// - 不支持克隆未关联实例计费项的 CLB（历史免费活动创建）。
        /// - 不支持克隆传统型负载均衡实例和高防 CLB。
        /// - 不支持克隆基础网络类型的实例。
        /// - 不支持克隆 Anycast 类型的实例。
        /// - 不支持克隆 IPv6 NAT64 版本的实例。
        /// - 不支持克隆被封禁或冻结的实例。
        /// - 执行克隆操作前，请确保实例上没有使用已过期证书，否则会导致克隆失败。
        /// 配额维度限制：
        /// - 当实例的监听器个数超过 50 个时，不支持克隆。
        /// - 当共享型实例的公网带宽上限超过 2G 时，不支持克隆。
        /// 
        /// 通过接口调用：
        /// BGP带宽包必须传带宽包id
        /// 独占集群克隆必须传对应的参数，否则按共享型创建
        /// </summary>
        /// <param name="req"><see cref="CloneLoadBalancerRequest"/></param>
        /// <returns><see cref="CloneLoadBalancerResponse"/></returns>
        public Task<CloneLoadBalancerResponse> CloneLoadBalancer(CloneLoadBalancerRequest req)
        {
            return InternalRequestAsync<CloneLoadBalancerResponse>(req, "CloneLoadBalancer");
        }

        /// <summary>
        /// 克隆负载均衡实例，根据指定的负载均衡实例，复制出相同规则和绑定关系的负载均衡实例。克隆接口为异步操作，克隆的数据以调用CloneLoadBalancer时为准，如果调用CloneLoadBalancer后克隆CLB发生变化，变化规则不会克隆。
        /// 
        /// 注：查询实例创建状态可以根据返回值中的requestId访问[DescribeTaskStatus](https://cloud.tencent.com/document/product/214/30683)接口
        /// 
        /// 限制说明
        /// 实例属性维度限制：
        /// - 支持克隆实例计费模式为按量计费与包年包月的实例，包年包月实例克隆后的新实例网络计费模式会转换为按小时带宽计费，其带宽、规格与原实例设置保持一致。
        /// - 不支持克隆未关联实例计费项的 CLB（历史免费活动创建）。
        /// - 不支持克隆传统型负载均衡实例和高防 CLB。
        /// - 不支持克隆基础网络类型的实例。
        /// - 不支持克隆 Anycast 类型的实例。
        /// - 不支持克隆 IPv6 NAT64 版本的实例。
        /// - 不支持克隆被封禁或冻结的实例。
        /// - 执行克隆操作前，请确保实例上没有使用已过期证书，否则会导致克隆失败。
        /// 配额维度限制：
        /// - 当实例的监听器个数超过 50 个时，不支持克隆。
        /// - 当共享型实例的公网带宽上限超过 2G 时，不支持克隆。
        /// 
        /// 通过接口调用：
        /// BGP带宽包必须传带宽包id
        /// 独占集群克隆必须传对应的参数，否则按共享型创建
        /// </summary>
        /// <param name="req"><see cref="CloneLoadBalancerRequest"/></param>
        /// <returns><see cref="CloneLoadBalancerResponse"/></returns>
        public CloneLoadBalancerResponse CloneLoadBalancerSync(CloneLoadBalancerRequest req)
        {
            return InternalRequestAsync<CloneLoadBalancerResponse>(req, "CloneLoadBalancer")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 初始化 BYOK VPC 网络资源。PrivateCustom 场景的 Phase 1：创建 BYOK 模型主表记录并提交 VPC 网络初始化异步任务（申请 IP、创建 LBNAT、绑定 SNAT 等）。完成后需调用 CreateModel 传入返回的 ServiceProviderId 完成业务资源创建。
        /// </summary>
        /// <param name="req"><see cref="CreateBYOKNetworkRequest"/></param>
        /// <returns><see cref="CreateBYOKNetworkResponse"/></returns>
        public Task<CreateBYOKNetworkResponse> CreateBYOKNetwork(CreateBYOKNetworkRequest req)
        {
            return InternalRequestAsync<CreateBYOKNetworkResponse>(req, "CreateBYOKNetwork");
        }

        /// <summary>
        /// 初始化 BYOK VPC 网络资源。PrivateCustom 场景的 Phase 1：创建 BYOK 模型主表记录并提交 VPC 网络初始化异步任务（申请 IP、创建 LBNAT、绑定 SNAT 等）。完成后需调用 CreateModel 传入返回的 ServiceProviderId 完成业务资源创建。
        /// </summary>
        /// <param name="req"><see cref="CreateBYOKNetworkRequest"/></param>
        /// <returns><see cref="CreateBYOKNetworkResponse"/></returns>
        public CreateBYOKNetworkResponse CreateBYOKNetworkSync(CreateBYOKNetworkRequest req)
        {
            return InternalRequestAsync<CreateBYOKNetworkResponse>(req, "CreateBYOKNetwork")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建Budget对象。BudgetConfigs最多支持1d、7d、30d三个刷新周期各一个；BudgetResetAt不支持作为入参设置，由系统自动维护。可在创建时通过Resources同时关联已存在的企业型模型路由实例或企业型实例下的Key。创建请求提交后，可通过DescribeBudgets查询状态。
        /// </summary>
        /// <param name="req"><see cref="CreateBudgetRequest"/></param>
        /// <returns><see cref="CreateBudgetResponse"/></returns>
        public Task<CreateBudgetResponse> CreateBudget(CreateBudgetRequest req)
        {
            return InternalRequestAsync<CreateBudgetResponse>(req, "CreateBudget");
        }

        /// <summary>
        /// 创建Budget对象。BudgetConfigs最多支持1d、7d、30d三个刷新周期各一个；BudgetResetAt不支持作为入参设置，由系统自动维护。可在创建时通过Resources同时关联已存在的企业型模型路由实例或企业型实例下的Key。创建请求提交后，可通过DescribeBudgets查询状态。
        /// </summary>
        /// <param name="req"><see cref="CreateBudgetRequest"/></param>
        /// <returns><see cref="CreateBudgetResponse"/></returns>
        public CreateBudgetResponse CreateBudgetSync(CreateBudgetRequest req)
        {
            return InternalRequestAsync<CreateBudgetResponse>(req, "CreateBudget")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建CLB专有日志集，此日志集用于存储CLB的日志。
        /// </summary>
        /// <param name="req"><see cref="CreateClsLogSetRequest"/></param>
        /// <returns><see cref="CreateClsLogSetResponse"/></returns>
        public Task<CreateClsLogSetResponse> CreateClsLogSet(CreateClsLogSetRequest req)
        {
            return InternalRequestAsync<CreateClsLogSetResponse>(req, "CreateClsLogSet");
        }

        /// <summary>
        /// 创建CLB专有日志集，此日志集用于存储CLB的日志。
        /// </summary>
        /// <param name="req"><see cref="CreateClsLogSetRequest"/></param>
        /// <returns><see cref="CreateClsLogSetResponse"/></returns>
        public CreateClsLogSetResponse CreateClsLogSetSync(CreateClsLogSetRequest req)
        {
            return InternalRequestAsync<CreateClsLogSetResponse>(req, "CreateClsLogSet")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 为模型路由实例创建一个意图路由（Intent Router）。意图路由是独立资源，请求匹配model=<RouteName>时将通过配置的分层进行路由。
        /// </summary>
        /// <param name="req"><see cref="CreateIntentRouterRequest"/></param>
        /// <returns><see cref="CreateIntentRouterResponse"/></returns>
        public Task<CreateIntentRouterResponse> CreateIntentRouter(CreateIntentRouterRequest req)
        {
            return InternalRequestAsync<CreateIntentRouterResponse>(req, "CreateIntentRouter");
        }

        /// <summary>
        /// 为模型路由实例创建一个意图路由（Intent Router）。意图路由是独立资源，请求匹配model=<RouteName>时将通过配置的分层进行路由。
        /// </summary>
        /// <param name="req"><see cref="CreateIntentRouterRequest"/></param>
        /// <returns><see cref="CreateIntentRouterResponse"/></returns>
        public CreateIntentRouterResponse CreateIntentRouterSync(CreateIntentRouterRequest req)
        {
            return InternalRequestAsync<CreateIntentRouterResponse>(req, "CreateIntentRouter")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建 API Key
        /// </summary>
        /// <param name="req"><see cref="CreateKeyRequest"/></param>
        /// <returns><see cref="CreateKeyResponse"/></returns>
        public Task<CreateKeyResponse> CreateKey(CreateKeyRequest req)
        {
            return InternalRequestAsync<CreateKeyResponse>(req, "CreateKey");
        }

        /// <summary>
        /// 创建 API Key
        /// </summary>
        /// <param name="req"><see cref="CreateKeyRequest"/></param>
        /// <returns><see cref="CreateKeyResponse"/></returns>
        public CreateKeyResponse CreateKeySync(CreateKeyRequest req)
        {
            return InternalRequestAsync<CreateKeyResponse>(req, "CreateKey")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 批量创建Key
        /// </summary>
        /// <param name="req"><see cref="CreateKeysRequest"/></param>
        /// <returns><see cref="CreateKeysResponse"/></returns>
        public Task<CreateKeysResponse> CreateKeys(CreateKeysRequest req)
        {
            return InternalRequestAsync<CreateKeysResponse>(req, "CreateKeys");
        }

        /// <summary>
        /// 批量创建Key
        /// </summary>
        /// <param name="req"><see cref="CreateKeysRequest"/></param>
        /// <returns><see cref="CreateKeysResponse"/></returns>
        public CreateKeysResponse CreateKeysSync(CreateKeysRequest req)
        {
            return InternalRequestAsync<CreateKeysResponse>(req, "CreateKeys")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 在一个负载均衡实例下创建监听器。
        /// 本接口为异步接口，接口返回成功后，需以返回的 RequestId 为入参，调用 [DescribeTaskStatus](https://cloud.tencent.com/document/product/214/30683) 接口查询本次任务是否成功。
        /// </summary>
        /// <param name="req"><see cref="CreateListenerRequest"/></param>
        /// <returns><see cref="CreateListenerResponse"/></returns>
        public Task<CreateListenerResponse> CreateListener(CreateListenerRequest req)
        {
            return InternalRequestAsync<CreateListenerResponse>(req, "CreateListener");
        }

        /// <summary>
        /// 在一个负载均衡实例下创建监听器。
        /// 本接口为异步接口，接口返回成功后，需以返回的 RequestId 为入参，调用 [DescribeTaskStatus](https://cloud.tencent.com/document/product/214/30683) 接口查询本次任务是否成功。
        /// </summary>
        /// <param name="req"><see cref="CreateListenerRequest"/></param>
        /// <returns><see cref="CreateListenerResponse"/></returns>
        public CreateListenerResponse CreateListenerSync(CreateListenerRequest req)
        {
            return InternalRequestAsync<CreateListenerResponse>(req, "CreateListener")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口(CreateLoadBalancer)用来创建负载均衡实例。为了使用负载均衡服务，您必须购买一个或多个负载均衡实例。成功调用该接口后，会返回负载均衡实例的唯一 ID。负载均衡实例的类型分为：公网、内网。详情可参考产品说明中的产品类型。
        /// 注意：(1)可通过 [DescribeResources](https://cloud.tencent.com/document/api/214/70213) 接口查询一个地域是否支持创建IPv6实例；(2)一个账号在每个地域的默认购买配额为：公网100个，内网100个。
        /// 本接口为异步接口，接口成功返回后，可使用 [DescribeLoadBalancers](https://cloud.tencent.com/document/product/1108/48459) 接口查询负载均衡实例的状态（如创建中、正常），以确定是否创建成功。
        /// </summary>
        /// <param name="req"><see cref="CreateLoadBalancerRequest"/></param>
        /// <returns><see cref="CreateLoadBalancerResponse"/></returns>
        public Task<CreateLoadBalancerResponse> CreateLoadBalancer(CreateLoadBalancerRequest req)
        {
            return InternalRequestAsync<CreateLoadBalancerResponse>(req, "CreateLoadBalancer");
        }

        /// <summary>
        /// 本接口(CreateLoadBalancer)用来创建负载均衡实例。为了使用负载均衡服务，您必须购买一个或多个负载均衡实例。成功调用该接口后，会返回负载均衡实例的唯一 ID。负载均衡实例的类型分为：公网、内网。详情可参考产品说明中的产品类型。
        /// 注意：(1)可通过 [DescribeResources](https://cloud.tencent.com/document/api/214/70213) 接口查询一个地域是否支持创建IPv6实例；(2)一个账号在每个地域的默认购买配额为：公网100个，内网100个。
        /// 本接口为异步接口，接口成功返回后，可使用 [DescribeLoadBalancers](https://cloud.tencent.com/document/product/1108/48459) 接口查询负载均衡实例的状态（如创建中、正常），以确定是否创建成功。
        /// </summary>
        /// <param name="req"><see cref="CreateLoadBalancerRequest"/></param>
        /// <returns><see cref="CreateLoadBalancerResponse"/></returns>
        public CreateLoadBalancerResponse CreateLoadBalancerSync(CreateLoadBalancerRequest req)
        {
            return InternalRequestAsync<CreateLoadBalancerResponse>(req, "CreateLoadBalancer")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 针对SnatPro负载均衡，这个接口用于添加SnatIp，如果负载均衡没有开启SnatPro，添加SnatIp后会自动开启。
        /// 本接口为异步接口，接口返回成功后，需以得到的 RequestID 为入参，调用  [DescribeTaskStatus](https://cloud.tencent.com/document/product/214/30683)  接口查询本次任务是否成功。
        /// </summary>
        /// <param name="req"><see cref="CreateLoadBalancerSnatIpsRequest"/></param>
        /// <returns><see cref="CreateLoadBalancerSnatIpsResponse"/></returns>
        public Task<CreateLoadBalancerSnatIpsResponse> CreateLoadBalancerSnatIps(CreateLoadBalancerSnatIpsRequest req)
        {
            return InternalRequestAsync<CreateLoadBalancerSnatIpsResponse>(req, "CreateLoadBalancerSnatIps");
        }

        /// <summary>
        /// 针对SnatPro负载均衡，这个接口用于添加SnatIp，如果负载均衡没有开启SnatPro，添加SnatIp后会自动开启。
        /// 本接口为异步接口，接口返回成功后，需以得到的 RequestID 为入参，调用  [DescribeTaskStatus](https://cloud.tencent.com/document/product/214/30683)  接口查询本次任务是否成功。
        /// </summary>
        /// <param name="req"><see cref="CreateLoadBalancerSnatIpsRequest"/></param>
        /// <returns><see cref="CreateLoadBalancerSnatIpsResponse"/></returns>
        public CreateLoadBalancerSnatIpsResponse CreateLoadBalancerSnatIpsSync(CreateLoadBalancerSnatIpsRequest req)
        {
            return InternalRequestAsync<CreateLoadBalancerSnatIpsResponse>(req, "CreateLoadBalancerSnatIps")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建 BYOK 模型
        /// </summary>
        /// <param name="req"><see cref="CreateModelRequest"/></param>
        /// <returns><see cref="CreateModelResponse"/></returns>
        public Task<CreateModelResponse> CreateModel(CreateModelRequest req)
        {
            return InternalRequestAsync<CreateModelResponse>(req, "CreateModel");
        }

        /// <summary>
        /// 创建 BYOK 模型
        /// </summary>
        /// <param name="req"><see cref="CreateModelRequest"/></param>
        /// <returns><see cref="CreateModelResponse"/></returns>
        public CreateModelResponse CreateModelSync(CreateModelRequest req)
        {
            return InternalRequestAsync<CreateModelResponse>(req, "CreateModel")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建模型路由实例
        /// </summary>
        /// <param name="req"><see cref="CreateModelRouterRequest"/></param>
        /// <returns><see cref="CreateModelRouterResponse"/></returns>
        public Task<CreateModelRouterResponse> CreateModelRouter(CreateModelRouterRequest req)
        {
            return InternalRequestAsync<CreateModelRouterResponse>(req, "CreateModelRouter");
        }

        /// <summary>
        /// 创建模型路由实例
        /// </summary>
        /// <param name="req"><see cref="CreateModelRouterRequest"/></param>
        /// <returns><see cref="CreateModelRouterResponse"/></returns>
        public CreateModelRouterResponse CreateModelRouterSync(CreateModelRouterRequest req)
        {
            return InternalRequestAsync<CreateModelRouterResponse>(req, "CreateModelRouter")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建模型路由资源包
        /// </summary>
        /// <param name="req"><see cref="CreateModelRouterResourcePackageRequest"/></param>
        /// <returns><see cref="CreateModelRouterResourcePackageResponse"/></returns>
        public Task<CreateModelRouterResourcePackageResponse> CreateModelRouterResourcePackage(CreateModelRouterResourcePackageRequest req)
        {
            return InternalRequestAsync<CreateModelRouterResourcePackageResponse>(req, "CreateModelRouterResourcePackage");
        }

        /// <summary>
        /// 创建模型路由资源包
        /// </summary>
        /// <param name="req"><see cref="CreateModelRouterResourcePackageRequest"/></param>
        /// <returns><see cref="CreateModelRouterResourcePackageResponse"/></returns>
        public CreateModelRouterResourcePackageResponse CreateModelRouterResourcePackageSync(CreateModelRouterResourcePackageRequest req)
        {
            return InternalRequestAsync<CreateModelRouterResourcePackageResponse>(req, "CreateModelRouterResourcePackage")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// CreateRule 接口用于在一个已存在的负载均衡七层监听器下创建转发规则，七层监听器中，后端服务必须绑定到规则上而非监听器上。
        /// 本接口为异步接口，本接口返回成功后需以返回的RequestID为入参，调用 [DescribeTaskStatus](https://cloud.tencent.com/document/product/214/30683) 接口查询本次任务是否成功。
        /// </summary>
        /// <param name="req"><see cref="CreateRuleRequest"/></param>
        /// <returns><see cref="CreateRuleResponse"/></returns>
        public Task<CreateRuleResponse> CreateRule(CreateRuleRequest req)
        {
            return InternalRequestAsync<CreateRuleResponse>(req, "CreateRule");
        }

        /// <summary>
        /// CreateRule 接口用于在一个已存在的负载均衡七层监听器下创建转发规则，七层监听器中，后端服务必须绑定到规则上而非监听器上。
        /// 本接口为异步接口，本接口返回成功后需以返回的RequestID为入参，调用 [DescribeTaskStatus](https://cloud.tencent.com/document/product/214/30683) 接口查询本次任务是否成功。
        /// </summary>
        /// <param name="req"><see cref="CreateRuleRequest"/></param>
        /// <returns><see cref="CreateRuleResponse"/></returns>
        public CreateRuleResponse CreateRuleSync(CreateRuleRequest req)
        {
            return InternalRequestAsync<CreateRuleResponse>(req, "CreateRule")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建目标组。该功能正在内测中，如需使用，请通过[工单申请](https://console.cloud.tencent.com/workorder/category?level1_id=6&level2_id=163&source=0&data_title=%E8%B4%9F%E8%BD%BD%E5%9D%87%E8%A1%A1%20LB&step=1)。
        /// </summary>
        /// <param name="req"><see cref="CreateTargetGroupRequest"/></param>
        /// <returns><see cref="CreateTargetGroupResponse"/></returns>
        public Task<CreateTargetGroupResponse> CreateTargetGroup(CreateTargetGroupRequest req)
        {
            return InternalRequestAsync<CreateTargetGroupResponse>(req, "CreateTargetGroup");
        }

        /// <summary>
        /// 创建目标组。该功能正在内测中，如需使用，请通过[工单申请](https://console.cloud.tencent.com/workorder/category?level1_id=6&level2_id=163&source=0&data_title=%E8%B4%9F%E8%BD%BD%E5%9D%87%E8%A1%A1%20LB&step=1)。
        /// </summary>
        /// <param name="req"><see cref="CreateTargetGroupRequest"/></param>
        /// <returns><see cref="CreateTargetGroupResponse"/></returns>
        public CreateTargetGroupResponse CreateTargetGroupSync(CreateTargetGroupRequest req)
        {
            return InternalRequestAsync<CreateTargetGroupResponse>(req, "CreateTargetGroup")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建主题，默认开启全文索引和键值索引。如果不存在CLB专有日志集，则创建失败。
        /// </summary>
        /// <param name="req"><see cref="CreateTopicRequest"/></param>
        /// <returns><see cref="CreateTopicResponse"/></returns>
        public Task<CreateTopicResponse> CreateTopic(CreateTopicRequest req)
        {
            return InternalRequestAsync<CreateTopicResponse>(req, "CreateTopic");
        }

        /// <summary>
        /// 创建主题，默认开启全文索引和键值索引。如果不存在CLB专有日志集，则创建失败。
        /// </summary>
        /// <param name="req"><see cref="CreateTopicRequest"/></param>
        /// <returns><see cref="CreateTopicResponse"/></returns>
        public CreateTopicResponse CreateTopicSync(CreateTopicRequest req)
        {
            return InternalRequestAsync<CreateTopicResponse>(req, "CreateTopic")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 在指定模型路由实例下创建一个用户组。用户组是介于模型路由实例与 Key 之间的一层可选分组，可为组内 Key 统一配置模型白名单，并通过关联 Budget 统一管理额度。创建为异步操作，接口会同步返回用户组ID，可凭返回的 RequestId 调用 DescribeAsyncJobs 查询创建进度。支持建组时绑定 Prompt：传入 PromptId 与 PromptVersion 后，组内 Key 的请求将按该版本 Prompt 的 Content 与 RewriteStrategy 注入或改写 system 内容，并受该版本 MaxTokens 约束；不传则默认不绑定 Prompt，建组后可通过 ModifyUserGroupPrompt 绑定、更换版本或解绑。仅传入 PromptId 或 PromptVersion 其一时返回 InvalidParameter；PromptId 不存在时返回 ResourceNotFound.Prompt；PromptVersion 不存在于该 Prompt 的历史版本中时返回 ResourceNotFound.PromptVersion。
        /// </summary>
        /// <param name="req"><see cref="CreateUserGroupRequest"/></param>
        /// <returns><see cref="CreateUserGroupResponse"/></returns>
        public Task<CreateUserGroupResponse> CreateUserGroup(CreateUserGroupRequest req)
        {
            return InternalRequestAsync<CreateUserGroupResponse>(req, "CreateUserGroup");
        }

        /// <summary>
        /// 在指定模型路由实例下创建一个用户组。用户组是介于模型路由实例与 Key 之间的一层可选分组，可为组内 Key 统一配置模型白名单，并通过关联 Budget 统一管理额度。创建为异步操作，接口会同步返回用户组ID，可凭返回的 RequestId 调用 DescribeAsyncJobs 查询创建进度。支持建组时绑定 Prompt：传入 PromptId 与 PromptVersion 后，组内 Key 的请求将按该版本 Prompt 的 Content 与 RewriteStrategy 注入或改写 system 内容，并受该版本 MaxTokens 约束；不传则默认不绑定 Prompt，建组后可通过 ModifyUserGroupPrompt 绑定、更换版本或解绑。仅传入 PromptId 或 PromptVersion 其一时返回 InvalidParameter；PromptId 不存在时返回 ResourceNotFound.Prompt；PromptVersion 不存在于该 Prompt 的历史版本中时返回 ResourceNotFound.PromptVersion。
        /// </summary>
        /// <param name="req"><see cref="CreateUserGroupRequest"/></param>
        /// <returns><see cref="CreateUserGroupResponse"/></returns>
        public CreateUserGroupResponse CreateUserGroupSync(CreateUserGroupRequest req)
        {
            return InternalRequestAsync<CreateUserGroupResponse>(req, "CreateUserGroup")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除Budget对象。Budget存在任何关联资源时不允许删除，需要先调用DisassociateBudget解除关联。
        /// </summary>
        /// <param name="req"><see cref="DeleteBudgetsRequest"/></param>
        /// <returns><see cref="DeleteBudgetsResponse"/></returns>
        public Task<DeleteBudgetsResponse> DeleteBudgets(DeleteBudgetsRequest req)
        {
            return InternalRequestAsync<DeleteBudgetsResponse>(req, "DeleteBudgets");
        }

        /// <summary>
        /// 删除Budget对象。Budget存在任何关联资源时不允许删除，需要先调用DisassociateBudget解除关联。
        /// </summary>
        /// <param name="req"><see cref="DeleteBudgetsRequest"/></param>
        /// <returns><see cref="DeleteBudgetsResponse"/></returns>
        public DeleteBudgetsResponse DeleteBudgetsSync(DeleteBudgetsRequest req)
        {
            return InternalRequestAsync<DeleteBudgetsResponse>(req, "DeleteBudgets")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除模型路由实例下的一个意图路由（Intent Router）。
        /// </summary>
        /// <param name="req"><see cref="DeleteIntentRouterRequest"/></param>
        /// <returns><see cref="DeleteIntentRouterResponse"/></returns>
        public Task<DeleteIntentRouterResponse> DeleteIntentRouter(DeleteIntentRouterRequest req)
        {
            return InternalRequestAsync<DeleteIntentRouterResponse>(req, "DeleteIntentRouter");
        }

        /// <summary>
        /// 删除模型路由实例下的一个意图路由（Intent Router）。
        /// </summary>
        /// <param name="req"><see cref="DeleteIntentRouterRequest"/></param>
        /// <returns><see cref="DeleteIntentRouterResponse"/></returns>
        public DeleteIntentRouterResponse DeleteIntentRouterSync(DeleteIntentRouterRequest req)
        {
            return InternalRequestAsync<DeleteIntentRouterResponse>(req, "DeleteIntentRouter")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 批量删除 API Key。
        /// </summary>
        /// <param name="req"><see cref="DeleteKeysRequest"/></param>
        /// <returns><see cref="DeleteKeysResponse"/></returns>
        public Task<DeleteKeysResponse> DeleteKeys(DeleteKeysRequest req)
        {
            return InternalRequestAsync<DeleteKeysResponse>(req, "DeleteKeys");
        }

        /// <summary>
        /// 批量删除 API Key。
        /// </summary>
        /// <param name="req"><see cref="DeleteKeysRequest"/></param>
        /// <returns><see cref="DeleteKeysResponse"/></returns>
        public DeleteKeysResponse DeleteKeysSync(DeleteKeysRequest req)
        {
            return InternalRequestAsync<DeleteKeysResponse>(req, "DeleteKeys")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口用来删除负载均衡实例下的监听器（四层和七层）。
        /// 本接口为异步接口，接口返回成功后，需以得到的 RequestID 为入参，调用  [DescribeTaskStatus](https://cloud.tencent.com/document/product/214/30683)  接口查询本次任务是否成功。
        /// </summary>
        /// <param name="req"><see cref="DeleteListenerRequest"/></param>
        /// <returns><see cref="DeleteListenerResponse"/></returns>
        public Task<DeleteListenerResponse> DeleteListener(DeleteListenerRequest req)
        {
            return InternalRequestAsync<DeleteListenerResponse>(req, "DeleteListener");
        }

        /// <summary>
        /// 本接口用来删除负载均衡实例下的监听器（四层和七层）。
        /// 本接口为异步接口，接口返回成功后，需以得到的 RequestID 为入参，调用  [DescribeTaskStatus](https://cloud.tencent.com/document/product/214/30683)  接口查询本次任务是否成功。
        /// </summary>
        /// <param name="req"><see cref="DeleteListenerRequest"/></param>
        /// <returns><see cref="DeleteListenerResponse"/></returns>
        public DeleteListenerResponse DeleteListenerSync(DeleteListenerRequest req)
        {
            return InternalRequestAsync<DeleteListenerResponse>(req, "DeleteListener")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// DeleteLoadBalancer 接口用以删除指定的一个或多个负载均衡实例。成功删除后，会把负载均衡实例下的监听器、转发规则一起删除，并把后端服务解绑。
        /// 本接口为异步接口，接口返回成功后，需以返回的 RequestId 为入参，调用 [DescribeTaskStatus](https://cloud.tencent.com/document/product/214/30683) 接口查询本次任务是否成功。
        /// </summary>
        /// <param name="req"><see cref="DeleteLoadBalancerRequest"/></param>
        /// <returns><see cref="DeleteLoadBalancerResponse"/></returns>
        public Task<DeleteLoadBalancerResponse> DeleteLoadBalancer(DeleteLoadBalancerRequest req)
        {
            return InternalRequestAsync<DeleteLoadBalancerResponse>(req, "DeleteLoadBalancer");
        }

        /// <summary>
        /// DeleteLoadBalancer 接口用以删除指定的一个或多个负载均衡实例。成功删除后，会把负载均衡实例下的监听器、转发规则一起删除，并把后端服务解绑。
        /// 本接口为异步接口，接口返回成功后，需以返回的 RequestId 为入参，调用 [DescribeTaskStatus](https://cloud.tencent.com/document/product/214/30683) 接口查询本次任务是否成功。
        /// </summary>
        /// <param name="req"><see cref="DeleteLoadBalancerRequest"/></param>
        /// <returns><see cref="DeleteLoadBalancerResponse"/></returns>
        public DeleteLoadBalancerResponse DeleteLoadBalancerSync(DeleteLoadBalancerRequest req)
        {
            return InternalRequestAsync<DeleteLoadBalancerResponse>(req, "DeleteLoadBalancer")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 该接口支持删除负载均衡的多个监听器。
        /// 本接口为异步接口，本接口返回成功后需以返回的 RequestID 为入参，调用  [DescribeTaskStatus](https://cloud.tencent.com/document/product/214/30683)  接口查询本次任务是否成功。
        /// </summary>
        /// <param name="req"><see cref="DeleteLoadBalancerListenersRequest"/></param>
        /// <returns><see cref="DeleteLoadBalancerListenersResponse"/></returns>
        public Task<DeleteLoadBalancerListenersResponse> DeleteLoadBalancerListeners(DeleteLoadBalancerListenersRequest req)
        {
            return InternalRequestAsync<DeleteLoadBalancerListenersResponse>(req, "DeleteLoadBalancerListeners");
        }

        /// <summary>
        /// 该接口支持删除负载均衡的多个监听器。
        /// 本接口为异步接口，本接口返回成功后需以返回的 RequestID 为入参，调用  [DescribeTaskStatus](https://cloud.tencent.com/document/product/214/30683)  接口查询本次任务是否成功。
        /// </summary>
        /// <param name="req"><see cref="DeleteLoadBalancerListenersRequest"/></param>
        /// <returns><see cref="DeleteLoadBalancerListenersResponse"/></returns>
        public DeleteLoadBalancerListenersResponse DeleteLoadBalancerListenersSync(DeleteLoadBalancerListenersRequest req)
        {
            return InternalRequestAsync<DeleteLoadBalancerListenersResponse>(req, "DeleteLoadBalancerListeners")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 这个接口用于删除SnatPro的负载均衡的SnatIp。
        /// 本接口为异步接口，接口返回成功后，需以得到的 RequestID 为入参，调用  [DescribeTaskStatus](https://cloud.tencent.com/document/product/214/30683)  接口查询本次任务是否成功。
        /// </summary>
        /// <param name="req"><see cref="DeleteLoadBalancerSnatIpsRequest"/></param>
        /// <returns><see cref="DeleteLoadBalancerSnatIpsResponse"/></returns>
        public Task<DeleteLoadBalancerSnatIpsResponse> DeleteLoadBalancerSnatIps(DeleteLoadBalancerSnatIpsRequest req)
        {
            return InternalRequestAsync<DeleteLoadBalancerSnatIpsResponse>(req, "DeleteLoadBalancerSnatIps");
        }

        /// <summary>
        /// 这个接口用于删除SnatPro的负载均衡的SnatIp。
        /// 本接口为异步接口，接口返回成功后，需以得到的 RequestID 为入参，调用  [DescribeTaskStatus](https://cloud.tencent.com/document/product/214/30683)  接口查询本次任务是否成功。
        /// </summary>
        /// <param name="req"><see cref="DeleteLoadBalancerSnatIpsRequest"/></param>
        /// <returns><see cref="DeleteLoadBalancerSnatIpsResponse"/></returns>
        public DeleteLoadBalancerSnatIpsResponse DeleteLoadBalancerSnatIpsSync(DeleteLoadBalancerSnatIpsRequest req)
        {
            return InternalRequestAsync<DeleteLoadBalancerSnatIpsResponse>(req, "DeleteLoadBalancerSnatIps")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除 BYOK 模型
        /// </summary>
        /// <param name="req"><see cref="DeleteModelRequest"/></param>
        /// <returns><see cref="DeleteModelResponse"/></returns>
        public Task<DeleteModelResponse> DeleteModel(DeleteModelRequest req)
        {
            return InternalRequestAsync<DeleteModelResponse>(req, "DeleteModel");
        }

        /// <summary>
        /// 删除 BYOK 模型
        /// </summary>
        /// <param name="req"><see cref="DeleteModelRequest"/></param>
        /// <returns><see cref="DeleteModelResponse"/></returns>
        public DeleteModelResponse DeleteModelSync(DeleteModelRequest req)
        {
            return InternalRequestAsync<DeleteModelResponse>(req, "DeleteModel")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除模型路由实例
        /// </summary>
        /// <param name="req"><see cref="DeleteModelRoutersRequest"/></param>
        /// <returns><see cref="DeleteModelRoutersResponse"/></returns>
        public Task<DeleteModelRoutersResponse> DeleteModelRouters(DeleteModelRoutersRequest req)
        {
            return InternalRequestAsync<DeleteModelRoutersResponse>(req, "DeleteModelRouters");
        }

        /// <summary>
        /// 删除模型路由实例
        /// </summary>
        /// <param name="req"><see cref="DeleteModelRoutersRequest"/></param>
        /// <returns><see cref="DeleteModelRoutersResponse"/></returns>
        public DeleteModelRoutersResponse DeleteModelRoutersSync(DeleteModelRoutersRequest req)
        {
            return InternalRequestAsync<DeleteModelRoutersResponse>(req, "DeleteModelRouters")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// DeleteRewrite 接口支持删除指定转发规则之间的重定向关系。
        /// 本接口为异步接口，本接口返回成功后需以返回的RequestID为入参，调用DescribeTaskStatus接口查询本次任务是否成功。
        /// </summary>
        /// <param name="req"><see cref="DeleteRewriteRequest"/></param>
        /// <returns><see cref="DeleteRewriteResponse"/></returns>
        public Task<DeleteRewriteResponse> DeleteRewrite(DeleteRewriteRequest req)
        {
            return InternalRequestAsync<DeleteRewriteResponse>(req, "DeleteRewrite");
        }

        /// <summary>
        /// DeleteRewrite 接口支持删除指定转发规则之间的重定向关系。
        /// 本接口为异步接口，本接口返回成功后需以返回的RequestID为入参，调用DescribeTaskStatus接口查询本次任务是否成功。
        /// </summary>
        /// <param name="req"><see cref="DeleteRewriteRequest"/></param>
        /// <returns><see cref="DeleteRewriteResponse"/></returns>
        public DeleteRewriteResponse DeleteRewriteSync(DeleteRewriteRequest req)
        {
            return InternalRequestAsync<DeleteRewriteResponse>(req, "DeleteRewrite")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// DeleteRule 接口用来删除负载均衡实例七层监听器下的转发规则。
        /// 本接口为异步接口，本接口返回成功后需以返回的RequestID为入参，调用  [DescribeTaskStatus](https://cloud.tencent.com/document/product/214/30683)  接口查询本次任务是否成功。
        /// </summary>
        /// <param name="req"><see cref="DeleteRuleRequest"/></param>
        /// <returns><see cref="DeleteRuleResponse"/></returns>
        public Task<DeleteRuleResponse> DeleteRule(DeleteRuleRequest req)
        {
            return InternalRequestAsync<DeleteRuleResponse>(req, "DeleteRule");
        }

        /// <summary>
        /// DeleteRule 接口用来删除负载均衡实例七层监听器下的转发规则。
        /// 本接口为异步接口，本接口返回成功后需以返回的RequestID为入参，调用  [DescribeTaskStatus](https://cloud.tencent.com/document/product/214/30683)  接口查询本次任务是否成功。
        /// </summary>
        /// <param name="req"><see cref="DeleteRuleRequest"/></param>
        /// <returns><see cref="DeleteRuleResponse"/></returns>
        public DeleteRuleResponse DeleteRuleSync(DeleteRuleRequest req)
        {
            return InternalRequestAsync<DeleteRuleResponse>(req, "DeleteRule")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除目标组，支持批量删除目标组，单次最多批量删除 20 个目标组。
        /// </summary>
        /// <param name="req"><see cref="DeleteTargetGroupsRequest"/></param>
        /// <returns><see cref="DeleteTargetGroupsResponse"/></returns>
        public Task<DeleteTargetGroupsResponse> DeleteTargetGroups(DeleteTargetGroupsRequest req)
        {
            return InternalRequestAsync<DeleteTargetGroupsResponse>(req, "DeleteTargetGroups");
        }

        /// <summary>
        /// 删除目标组，支持批量删除目标组，单次最多批量删除 20 个目标组。
        /// </summary>
        /// <param name="req"><see cref="DeleteTargetGroupsRequest"/></param>
        /// <returns><see cref="DeleteTargetGroupsResponse"/></returns>
        public DeleteTargetGroupsResponse DeleteTargetGroupsSync(DeleteTargetGroupsRequest req)
        {
            return InternalRequestAsync<DeleteTargetGroupsResponse>(req, "DeleteTargetGroups")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 批量删除用户组。组内若仍存在 Key，将拒绝删除（错误码 ResourceInUse），需先将 Key 移出或迁移到其他组。删除为异步操作，可凭返回的 RequestId 调用 DescribeAsyncJobs 查询进度。
        /// </summary>
        /// <param name="req"><see cref="DeleteUserGroupsRequest"/></param>
        /// <returns><see cref="DeleteUserGroupsResponse"/></returns>
        public Task<DeleteUserGroupsResponse> DeleteUserGroups(DeleteUserGroupsRequest req)
        {
            return InternalRequestAsync<DeleteUserGroupsResponse>(req, "DeleteUserGroups");
        }

        /// <summary>
        /// 批量删除用户组。组内若仍存在 Key，将拒绝删除（错误码 ResourceInUse），需先将 Key 移出或迁移到其他组。删除为异步操作，可凭返回的 RequestId 调用 DescribeAsyncJobs 查询进度。
        /// </summary>
        /// <param name="req"><see cref="DeleteUserGroupsRequest"/></param>
        /// <returns><see cref="DeleteUserGroupsResponse"/></returns>
        public DeleteUserGroupsResponse DeleteUserGroupsSync(DeleteUserGroupsRequest req)
        {
            return InternalRequestAsync<DeleteUserGroupsResponse>(req, "DeleteUserGroups")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// DeregisterFunctionTargets 接口用来将一个云函数从负载均衡的转发规则上解绑，对于七层监听器，还需通过 LocationId 或 Domain+Url 指定转发规则。
        /// 本接口为异步接口，本接口返回成功后需以返回的 RequestID 为入参，调用 [DescribeTaskStatus](https://cloud.tencent.com/document/product/214/30683) 接口查询本次任务是否成功。
        /// <br/>限制说明：
        /// 
        /// - 仅广州、深圳金融、上海、上海金融、北京、成都、中国香港、新加坡、东京、硅谷地域支持绑定 SCF。
        /// - 仅标准账户类型支持绑定 SCF，传统账户类型不支持。建议升级为标准账户类型，详情可参见 [账户类型升级说明](https://cloud.tencent.com/document/product/1199/49090)。
        /// - 传统型负载均衡不支持绑定 SCF。
        /// - 基础网络类型不支持绑定 SCF。
        /// - CLB 默认支持绑定同地域下的所有 SCF，可支持跨 VPC 绑定 SCF，不支持跨地域绑定。
        /// - 目前仅 IPv4、IPv6 NAT64 版本的负载均衡支持绑定 SCF，IPv6 版本的暂不支持。
        /// - 仅七层（HTTP、HTTPS）监听器支持绑定 SCF，四层（TCP、UDP、TCP SSL）监听器和七层 QUIC 监听器不支持。
        /// - CLB 绑定 SCF 仅支持绑定“Event 函数”类型的云函数。
        /// </summary>
        /// <param name="req"><see cref="DeregisterFunctionTargetsRequest"/></param>
        /// <returns><see cref="DeregisterFunctionTargetsResponse"/></returns>
        public Task<DeregisterFunctionTargetsResponse> DeregisterFunctionTargets(DeregisterFunctionTargetsRequest req)
        {
            return InternalRequestAsync<DeregisterFunctionTargetsResponse>(req, "DeregisterFunctionTargets");
        }

        /// <summary>
        /// DeregisterFunctionTargets 接口用来将一个云函数从负载均衡的转发规则上解绑，对于七层监听器，还需通过 LocationId 或 Domain+Url 指定转发规则。
        /// 本接口为异步接口，本接口返回成功后需以返回的 RequestID 为入参，调用 [DescribeTaskStatus](https://cloud.tencent.com/document/product/214/30683) 接口查询本次任务是否成功。
        /// <br/>限制说明：
        /// 
        /// - 仅广州、深圳金融、上海、上海金融、北京、成都、中国香港、新加坡、东京、硅谷地域支持绑定 SCF。
        /// - 仅标准账户类型支持绑定 SCF，传统账户类型不支持。建议升级为标准账户类型，详情可参见 [账户类型升级说明](https://cloud.tencent.com/document/product/1199/49090)。
        /// - 传统型负载均衡不支持绑定 SCF。
        /// - 基础网络类型不支持绑定 SCF。
        /// - CLB 默认支持绑定同地域下的所有 SCF，可支持跨 VPC 绑定 SCF，不支持跨地域绑定。
        /// - 目前仅 IPv4、IPv6 NAT64 版本的负载均衡支持绑定 SCF，IPv6 版本的暂不支持。
        /// - 仅七层（HTTP、HTTPS）监听器支持绑定 SCF，四层（TCP、UDP、TCP SSL）监听器和七层 QUIC 监听器不支持。
        /// - CLB 绑定 SCF 仅支持绑定“Event 函数”类型的云函数。
        /// </summary>
        /// <param name="req"><see cref="DeregisterFunctionTargetsRequest"/></param>
        /// <returns><see cref="DeregisterFunctionTargetsResponse"/></returns>
        public DeregisterFunctionTargetsResponse DeregisterFunctionTargetsSync(DeregisterFunctionTargetsRequest req)
        {
            return InternalRequestAsync<DeregisterFunctionTargetsResponse>(req, "DeregisterFunctionTargets")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 将模型关联到模型路由实例
        /// </summary>
        /// <param name="req"><see cref="DeregisterModelsFromServiceProviderRequest"/></param>
        /// <returns><see cref="DeregisterModelsFromServiceProviderResponse"/></returns>
        public Task<DeregisterModelsFromServiceProviderResponse> DeregisterModelsFromServiceProvider(DeregisterModelsFromServiceProviderRequest req)
        {
            return InternalRequestAsync<DeregisterModelsFromServiceProviderResponse>(req, "DeregisterModelsFromServiceProvider");
        }

        /// <summary>
        /// 将模型关联到模型路由实例
        /// </summary>
        /// <param name="req"><see cref="DeregisterModelsFromServiceProviderRequest"/></param>
        /// <returns><see cref="DeregisterModelsFromServiceProviderResponse"/></returns>
        public DeregisterModelsFromServiceProviderResponse DeregisterModelsFromServiceProviderSync(DeregisterModelsFromServiceProviderRequest req)
        {
            return InternalRequestAsync<DeregisterModelsFromServiceProviderResponse>(req, "DeregisterModelsFromServiceProvider")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 从目标组中解绑服务器。
        /// 本接口为异步接口，本接口返回成功后需以返回的 RequestID 为入参，调用  [DescribeTaskStatus](https://cloud.tencent.com/document/product/214/30683)  接口查询本次任务是否成功。
        /// </summary>
        /// <param name="req"><see cref="DeregisterTargetGroupInstancesRequest"/></param>
        /// <returns><see cref="DeregisterTargetGroupInstancesResponse"/></returns>
        public Task<DeregisterTargetGroupInstancesResponse> DeregisterTargetGroupInstances(DeregisterTargetGroupInstancesRequest req)
        {
            return InternalRequestAsync<DeregisterTargetGroupInstancesResponse>(req, "DeregisterTargetGroupInstances");
        }

        /// <summary>
        /// 从目标组中解绑服务器。
        /// 本接口为异步接口，本接口返回成功后需以返回的 RequestID 为入参，调用  [DescribeTaskStatus](https://cloud.tencent.com/document/product/214/30683)  接口查询本次任务是否成功。
        /// </summary>
        /// <param name="req"><see cref="DeregisterTargetGroupInstancesRequest"/></param>
        /// <returns><see cref="DeregisterTargetGroupInstancesResponse"/></returns>
        public DeregisterTargetGroupInstancesResponse DeregisterTargetGroupInstancesSync(DeregisterTargetGroupInstancesRequest req)
        {
            return InternalRequestAsync<DeregisterTargetGroupInstancesResponse>(req, "DeregisterTargetGroupInstances")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// DeregisterTargets 接口用来将一台或多台后端服务从负载均衡的监听器或转发规则上解绑，对于四层监听器，只需指定监听器ID即可，对于七层监听器，还需通过LocationId或Domain+Url指定转发规则。
        /// 本接口为异步接口，本接口返回成功后需以返回的RequestID为入参，调用DescribeTaskStatus接口查询本次任务是否成功。
        /// </summary>
        /// <param name="req"><see cref="DeregisterTargetsRequest"/></param>
        /// <returns><see cref="DeregisterTargetsResponse"/></returns>
        public Task<DeregisterTargetsResponse> DeregisterTargets(DeregisterTargetsRequest req)
        {
            return InternalRequestAsync<DeregisterTargetsResponse>(req, "DeregisterTargets");
        }

        /// <summary>
        /// DeregisterTargets 接口用来将一台或多台后端服务从负载均衡的监听器或转发规则上解绑，对于四层监听器，只需指定监听器ID即可，对于七层监听器，还需通过LocationId或Domain+Url指定转发规则。
        /// 本接口为异步接口，本接口返回成功后需以返回的RequestID为入参，调用DescribeTaskStatus接口查询本次任务是否成功。
        /// </summary>
        /// <param name="req"><see cref="DeregisterTargetsRequest"/></param>
        /// <returns><see cref="DeregisterTargetsResponse"/></returns>
        public DeregisterTargetsResponse DeregisterTargetsSync(DeregisterTargetsRequest req)
        {
            return InternalRequestAsync<DeregisterTargetsResponse>(req, "DeregisterTargets")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// DeregisterTargetsFromClassicalLB 接口用于解绑负载均衡后端服务。本接口为异步接口，接口返回成功后，需以返回的 RequestId 为入参，调用 DescribeTaskStatus 接口查询本次任务是否成功。
        /// </summary>
        /// <param name="req"><see cref="DeregisterTargetsFromClassicalLBRequest"/></param>
        /// <returns><see cref="DeregisterTargetsFromClassicalLBResponse"/></returns>
        public Task<DeregisterTargetsFromClassicalLBResponse> DeregisterTargetsFromClassicalLB(DeregisterTargetsFromClassicalLBRequest req)
        {
            return InternalRequestAsync<DeregisterTargetsFromClassicalLBResponse>(req, "DeregisterTargetsFromClassicalLB");
        }

        /// <summary>
        /// DeregisterTargetsFromClassicalLB 接口用于解绑负载均衡后端服务。本接口为异步接口，接口返回成功后，需以返回的 RequestId 为入参，调用 DescribeTaskStatus 接口查询本次任务是否成功。
        /// </summary>
        /// <param name="req"><see cref="DeregisterTargetsFromClassicalLBRequest"/></param>
        /// <returns><see cref="DeregisterTargetsFromClassicalLBResponse"/></returns>
        public DeregisterTargetsFromClassicalLBResponse DeregisterTargetsFromClassicalLBSync(DeregisterTargetsFromClassicalLBRequest req)
        {
            return InternalRequestAsync<DeregisterTargetsFromClassicalLBResponse>(req, "DeregisterTargetsFromClassicalLB")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询实例下关联模型的可用性
        /// </summary>
        /// <param name="req"><see cref="DescribeAssociatedModelAvailabilityRequest"/></param>
        /// <returns><see cref="DescribeAssociatedModelAvailabilityResponse"/></returns>
        public Task<DescribeAssociatedModelAvailabilityResponse> DescribeAssociatedModelAvailability(DescribeAssociatedModelAvailabilityRequest req)
        {
            return InternalRequestAsync<DescribeAssociatedModelAvailabilityResponse>(req, "DescribeAssociatedModelAvailability");
        }

        /// <summary>
        /// 查询实例下关联模型的可用性
        /// </summary>
        /// <param name="req"><see cref="DescribeAssociatedModelAvailabilityRequest"/></param>
        /// <returns><see cref="DescribeAssociatedModelAvailabilityResponse"/></returns>
        public DescribeAssociatedModelAvailabilityResponse DescribeAssociatedModelAvailabilitySync(DescribeAssociatedModelAvailabilityRequest req)
        {
            return InternalRequestAsync<DescribeAssociatedModelAvailabilityResponse>(req, "DescribeAssociatedModelAvailability")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询异步任务信息
        /// </summary>
        /// <param name="req"><see cref="DescribeAsyncJobsRequest"/></param>
        /// <returns><see cref="DescribeAsyncJobsResponse"/></returns>
        public Task<DescribeAsyncJobsResponse> DescribeAsyncJobs(DescribeAsyncJobsRequest req)
        {
            return InternalRequestAsync<DescribeAsyncJobsResponse>(req, "DescribeAsyncJobs");
        }

        /// <summary>
        /// 查询异步任务信息
        /// </summary>
        /// <param name="req"><see cref="DescribeAsyncJobsRequest"/></param>
        /// <returns><see cref="DescribeAsyncJobsResponse"/></returns>
        public DescribeAsyncJobsResponse DescribeAsyncJobsSync(DescribeAsyncJobsRequest req)
        {
            return InternalRequestAsync<DescribeAsyncJobsResponse>(req, "DescribeAsyncJobs")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询一个负载均衡所封禁的IP列表（黑名单）。（接口灰度中，如需使用请提工单）
        /// </summary>
        /// <param name="req"><see cref="DescribeBlockIPListRequest"/></param>
        /// <returns><see cref="DescribeBlockIPListResponse"/></returns>
        public Task<DescribeBlockIPListResponse> DescribeBlockIPList(DescribeBlockIPListRequest req)
        {
            return InternalRequestAsync<DescribeBlockIPListResponse>(req, "DescribeBlockIPList");
        }

        /// <summary>
        /// 查询一个负载均衡所封禁的IP列表（黑名单）。（接口灰度中，如需使用请提工单）
        /// </summary>
        /// <param name="req"><see cref="DescribeBlockIPListRequest"/></param>
        /// <returns><see cref="DescribeBlockIPListResponse"/></returns>
        public DescribeBlockIPListResponse DescribeBlockIPListSync(DescribeBlockIPListRequest req)
        {
            return InternalRequestAsync<DescribeBlockIPListResponse>(req, "DescribeBlockIPList")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 根据 ModifyBlockIPList 接口返回的异步任务的ID，查询封禁IP（黑名单）异步任务的执行状态。（接口灰度中，如需使用请提工单）
        /// </summary>
        /// <param name="req"><see cref="DescribeBlockIPTaskRequest"/></param>
        /// <returns><see cref="DescribeBlockIPTaskResponse"/></returns>
        public Task<DescribeBlockIPTaskResponse> DescribeBlockIPTask(DescribeBlockIPTaskRequest req)
        {
            return InternalRequestAsync<DescribeBlockIPTaskResponse>(req, "DescribeBlockIPTask");
        }

        /// <summary>
        /// 根据 ModifyBlockIPList 接口返回的异步任务的ID，查询封禁IP（黑名单）异步任务的执行状态。（接口灰度中，如需使用请提工单）
        /// </summary>
        /// <param name="req"><see cref="DescribeBlockIPTaskRequest"/></param>
        /// <returns><see cref="DescribeBlockIPTaskResponse"/></returns>
        public DescribeBlockIPTaskResponse DescribeBlockIPTaskSync(DescribeBlockIPTaskRequest req)
        {
            return InternalRequestAsync<DescribeBlockIPTaskResponse>(req, "DescribeBlockIPTask")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询指定Budget关联的资源列表。支持按资源类型过滤。
        /// </summary>
        /// <param name="req"><see cref="DescribeBudgetAssociationsRequest"/></param>
        /// <returns><see cref="DescribeBudgetAssociationsResponse"/></returns>
        public Task<DescribeBudgetAssociationsResponse> DescribeBudgetAssociations(DescribeBudgetAssociationsRequest req)
        {
            return InternalRequestAsync<DescribeBudgetAssociationsResponse>(req, "DescribeBudgetAssociations");
        }

        /// <summary>
        /// 查询指定Budget关联的资源列表。支持按资源类型过滤。
        /// </summary>
        /// <param name="req"><see cref="DescribeBudgetAssociationsRequest"/></param>
        /// <returns><see cref="DescribeBudgetAssociationsResponse"/></returns>
        public DescribeBudgetAssociationsResponse DescribeBudgetAssociationsSync(DescribeBudgetAssociationsRequest req)
        {
            return InternalRequestAsync<DescribeBudgetAssociationsResponse>(req, "DescribeBudgetAssociations")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询Budget列表。
        /// </summary>
        /// <param name="req"><see cref="DescribeBudgetsRequest"/></param>
        /// <returns><see cref="DescribeBudgetsResponse"/></returns>
        public Task<DescribeBudgetsResponse> DescribeBudgets(DescribeBudgetsRequest req)
        {
            return InternalRequestAsync<DescribeBudgetsResponse>(req, "DescribeBudgets");
        }

        /// <summary>
        /// 查询Budget列表。
        /// </summary>
        /// <param name="req"><see cref="DescribeBudgetsRequest"/></param>
        /// <returns><see cref="DescribeBudgetsResponse"/></returns>
        public DescribeBudgetsResponse DescribeBudgetsSync(DescribeBudgetsRequest req)
        {
            return InternalRequestAsync<DescribeBudgetsResponse>(req, "DescribeBudgets")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// DescribeClassicalLBByInstanceId用于通过后端实例ID获取传统型负载均衡ID列表。
        /// </summary>
        /// <param name="req"><see cref="DescribeClassicalLBByInstanceIdRequest"/></param>
        /// <returns><see cref="DescribeClassicalLBByInstanceIdResponse"/></returns>
        public Task<DescribeClassicalLBByInstanceIdResponse> DescribeClassicalLBByInstanceId(DescribeClassicalLBByInstanceIdRequest req)
        {
            return InternalRequestAsync<DescribeClassicalLBByInstanceIdResponse>(req, "DescribeClassicalLBByInstanceId");
        }

        /// <summary>
        /// DescribeClassicalLBByInstanceId用于通过后端实例ID获取传统型负载均衡ID列表。
        /// </summary>
        /// <param name="req"><see cref="DescribeClassicalLBByInstanceIdRequest"/></param>
        /// <returns><see cref="DescribeClassicalLBByInstanceIdResponse"/></returns>
        public DescribeClassicalLBByInstanceIdResponse DescribeClassicalLBByInstanceIdSync(DescribeClassicalLBByInstanceIdRequest req)
        {
            return InternalRequestAsync<DescribeClassicalLBByInstanceIdResponse>(req, "DescribeClassicalLBByInstanceId")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// DescribeClassicalLBHealthStatus用于获取传统型负载均衡后端的健康状态
        /// </summary>
        /// <param name="req"><see cref="DescribeClassicalLBHealthStatusRequest"/></param>
        /// <returns><see cref="DescribeClassicalLBHealthStatusResponse"/></returns>
        public Task<DescribeClassicalLBHealthStatusResponse> DescribeClassicalLBHealthStatus(DescribeClassicalLBHealthStatusRequest req)
        {
            return InternalRequestAsync<DescribeClassicalLBHealthStatusResponse>(req, "DescribeClassicalLBHealthStatus");
        }

        /// <summary>
        /// DescribeClassicalLBHealthStatus用于获取传统型负载均衡后端的健康状态
        /// </summary>
        /// <param name="req"><see cref="DescribeClassicalLBHealthStatusRequest"/></param>
        /// <returns><see cref="DescribeClassicalLBHealthStatusResponse"/></returns>
        public DescribeClassicalLBHealthStatusResponse DescribeClassicalLBHealthStatusSync(DescribeClassicalLBHealthStatusRequest req)
        {
            return InternalRequestAsync<DescribeClassicalLBHealthStatusResponse>(req, "DescribeClassicalLBHealthStatus")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// DescribeClassicalLBListeners 接口用于获取传统型负载均衡的监听器信息。
        /// </summary>
        /// <param name="req"><see cref="DescribeClassicalLBListenersRequest"/></param>
        /// <returns><see cref="DescribeClassicalLBListenersResponse"/></returns>
        public Task<DescribeClassicalLBListenersResponse> DescribeClassicalLBListeners(DescribeClassicalLBListenersRequest req)
        {
            return InternalRequestAsync<DescribeClassicalLBListenersResponse>(req, "DescribeClassicalLBListeners");
        }

        /// <summary>
        /// DescribeClassicalLBListeners 接口用于获取传统型负载均衡的监听器信息。
        /// </summary>
        /// <param name="req"><see cref="DescribeClassicalLBListenersRequest"/></param>
        /// <returns><see cref="DescribeClassicalLBListenersResponse"/></returns>
        public DescribeClassicalLBListenersResponse DescribeClassicalLBListenersSync(DescribeClassicalLBListenersRequest req)
        {
            return InternalRequestAsync<DescribeClassicalLBListenersResponse>(req, "DescribeClassicalLBListeners")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// DescribeClassicalLBTargets用于获取传统型负载均衡绑定的后端服务。
        /// </summary>
        /// <param name="req"><see cref="DescribeClassicalLBTargetsRequest"/></param>
        /// <returns><see cref="DescribeClassicalLBTargetsResponse"/></returns>
        public Task<DescribeClassicalLBTargetsResponse> DescribeClassicalLBTargets(DescribeClassicalLBTargetsRequest req)
        {
            return InternalRequestAsync<DescribeClassicalLBTargetsResponse>(req, "DescribeClassicalLBTargets");
        }

        /// <summary>
        /// DescribeClassicalLBTargets用于获取传统型负载均衡绑定的后端服务。
        /// </summary>
        /// <param name="req"><see cref="DescribeClassicalLBTargetsRequest"/></param>
        /// <returns><see cref="DescribeClassicalLBTargetsResponse"/></returns>
        public DescribeClassicalLBTargetsResponse DescribeClassicalLBTargetsSync(DescribeClassicalLBTargetsRequest req)
        {
            return InternalRequestAsync<DescribeClassicalLBTargetsResponse>(req, "DescribeClassicalLBTargets")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取用户的CLB专有日志集。
        /// </summary>
        /// <param name="req"><see cref="DescribeClsLogSetRequest"/></param>
        /// <returns><see cref="DescribeClsLogSetResponse"/></returns>
        public Task<DescribeClsLogSetResponse> DescribeClsLogSet(DescribeClsLogSetRequest req)
        {
            return InternalRequestAsync<DescribeClsLogSetResponse>(req, "DescribeClsLogSet");
        }

        /// <summary>
        /// 获取用户的CLB专有日志集。
        /// </summary>
        /// <param name="req"><see cref="DescribeClsLogSetRequest"/></param>
        /// <returns><see cref="DescribeClsLogSetResponse"/></returns>
        public DescribeClsLogSetResponse DescribeClsLogSetSync(DescribeClsLogSetRequest req)
        {
            return InternalRequestAsync<DescribeClsLogSetResponse>(req, "DescribeClsLogSet")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询独占集群中的资源列表，支持按集群ID、VIP、负载均衡ID、是否闲置为过滤条件检索。
        /// </summary>
        /// <param name="req"><see cref="DescribeClusterResourcesRequest"/></param>
        /// <returns><see cref="DescribeClusterResourcesResponse"/></returns>
        public Task<DescribeClusterResourcesResponse> DescribeClusterResources(DescribeClusterResourcesRequest req)
        {
            return InternalRequestAsync<DescribeClusterResourcesResponse>(req, "DescribeClusterResources");
        }

        /// <summary>
        /// 查询独占集群中的资源列表，支持按集群ID、VIP、负载均衡ID、是否闲置为过滤条件检索。
        /// </summary>
        /// <param name="req"><see cref="DescribeClusterResourcesRequest"/></param>
        /// <returns><see cref="DescribeClusterResourcesResponse"/></returns>
        public DescribeClusterResourcesResponse DescribeClusterResourcesSync(DescribeClusterResourcesRequest req)
        {
            return InternalRequestAsync<DescribeClusterResourcesResponse>(req, "DescribeClusterResources")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询跨域2.0版本云联网后端子机和网卡信息。
        /// </summary>
        /// <param name="req"><see cref="DescribeCrossTargetsRequest"/></param>
        /// <returns><see cref="DescribeCrossTargetsResponse"/></returns>
        public Task<DescribeCrossTargetsResponse> DescribeCrossTargets(DescribeCrossTargetsRequest req)
        {
            return InternalRequestAsync<DescribeCrossTargetsResponse>(req, "DescribeCrossTargets");
        }

        /// <summary>
        /// 查询跨域2.0版本云联网后端子机和网卡信息。
        /// </summary>
        /// <param name="req"><see cref="DescribeCrossTargetsRequest"/></param>
        /// <returns><see cref="DescribeCrossTargetsResponse"/></returns>
        public DescribeCrossTargetsResponse DescribeCrossTargetsSync(DescribeCrossTargetsRequest req)
        {
            return InternalRequestAsync<DescribeCrossTargetsResponse>(req, "DescribeCrossTargets")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 拉取配置绑定的 server 或 location，如果 domain 存在，结果将根据 domain 过滤。或拉取配置绑定的 loadbalancer。
        /// </summary>
        /// <param name="req"><see cref="DescribeCustomizedConfigAssociateListRequest"/></param>
        /// <returns><see cref="DescribeCustomizedConfigAssociateListResponse"/></returns>
        public Task<DescribeCustomizedConfigAssociateListResponse> DescribeCustomizedConfigAssociateList(DescribeCustomizedConfigAssociateListRequest req)
        {
            return InternalRequestAsync<DescribeCustomizedConfigAssociateListResponse>(req, "DescribeCustomizedConfigAssociateList");
        }

        /// <summary>
        /// 拉取配置绑定的 server 或 location，如果 domain 存在，结果将根据 domain 过滤。或拉取配置绑定的 loadbalancer。
        /// </summary>
        /// <param name="req"><see cref="DescribeCustomizedConfigAssociateListRequest"/></param>
        /// <returns><see cref="DescribeCustomizedConfigAssociateListResponse"/></returns>
        public DescribeCustomizedConfigAssociateListResponse DescribeCustomizedConfigAssociateListSync(DescribeCustomizedConfigAssociateListRequest req)
        {
            return InternalRequestAsync<DescribeCustomizedConfigAssociateListResponse>(req, "DescribeCustomizedConfigAssociateList")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 拉取个性化配置列表，返回用户 AppId 下指定类型的配置。
        /// </summary>
        /// <param name="req"><see cref="DescribeCustomizedConfigListRequest"/></param>
        /// <returns><see cref="DescribeCustomizedConfigListResponse"/></returns>
        public Task<DescribeCustomizedConfigListResponse> DescribeCustomizedConfigList(DescribeCustomizedConfigListRequest req)
        {
            return InternalRequestAsync<DescribeCustomizedConfigListResponse>(req, "DescribeCustomizedConfigList");
        }

        /// <summary>
        /// 拉取个性化配置列表，返回用户 AppId 下指定类型的配置。
        /// </summary>
        /// <param name="req"><see cref="DescribeCustomizedConfigListRequest"/></param>
        /// <returns><see cref="DescribeCustomizedConfigListResponse"/></returns>
        public DescribeCustomizedConfigListResponse DescribeCustomizedConfigListSync(DescribeCustomizedConfigListRequest req)
        {
            return InternalRequestAsync<DescribeCustomizedConfigListResponse>(req, "DescribeCustomizedConfigList")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询集群信息列表，支持以集群类型、集群唯一ID、集群名字、集群标签、集群内vip、集群内负载均衡唯一id、集群网络类型、可用区等条件进行检索
        /// </summary>
        /// <param name="req"><see cref="DescribeExclusiveClustersRequest"/></param>
        /// <returns><see cref="DescribeExclusiveClustersResponse"/></returns>
        public Task<DescribeExclusiveClustersResponse> DescribeExclusiveClusters(DescribeExclusiveClustersRequest req)
        {
            return InternalRequestAsync<DescribeExclusiveClustersResponse>(req, "DescribeExclusiveClusters");
        }

        /// <summary>
        /// 查询集群信息列表，支持以集群类型、集群唯一ID、集群名字、集群标签、集群内vip、集群内负载均衡唯一id、集群网络类型、可用区等条件进行检索
        /// </summary>
        /// <param name="req"><see cref="DescribeExclusiveClustersRequest"/></param>
        /// <returns><see cref="DescribeExclusiveClustersResponse"/></returns>
        public DescribeExclusiveClustersResponse DescribeExclusiveClustersSync(DescribeExclusiveClustersRequest req)
        {
            return InternalRequestAsync<DescribeExclusiveClustersResponse>(req, "DescribeExclusiveClusters")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 闲置实例是指创建超过7天后付费实例，且没有创建规则或创建规则没有绑定子机的负载均衡实例。
        /// </summary>
        /// <param name="req"><see cref="DescribeIdleLoadBalancersRequest"/></param>
        /// <returns><see cref="DescribeIdleLoadBalancersResponse"/></returns>
        public Task<DescribeIdleLoadBalancersResponse> DescribeIdleLoadBalancers(DescribeIdleLoadBalancersRequest req)
        {
            return InternalRequestAsync<DescribeIdleLoadBalancersResponse>(req, "DescribeIdleLoadBalancers");
        }

        /// <summary>
        /// 闲置实例是指创建超过7天后付费实例，且没有创建规则或创建规则没有绑定子机的负载均衡实例。
        /// </summary>
        /// <param name="req"><see cref="DescribeIdleLoadBalancersRequest"/></param>
        /// <returns><see cref="DescribeIdleLoadBalancersResponse"/></returns>
        public DescribeIdleLoadBalancersResponse DescribeIdleLoadBalancersSync(DescribeIdleLoadBalancersRequest req)
        {
            return InternalRequestAsync<DescribeIdleLoadBalancersResponse>(req, "DescribeIdleLoadBalancers")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询平台维护的 IntentRouter Tier 字典。
        /// </summary>
        /// <param name="req"><see cref="DescribeIntentRouterTiersRequest"/></param>
        /// <returns><see cref="DescribeIntentRouterTiersResponse"/></returns>
        public Task<DescribeIntentRouterTiersResponse> DescribeIntentRouterTiers(DescribeIntentRouterTiersRequest req)
        {
            return InternalRequestAsync<DescribeIntentRouterTiersResponse>(req, "DescribeIntentRouterTiers");
        }

        /// <summary>
        /// 查询平台维护的 IntentRouter Tier 字典。
        /// </summary>
        /// <param name="req"><see cref="DescribeIntentRouterTiersRequest"/></param>
        /// <returns><see cref="DescribeIntentRouterTiersResponse"/></returns>
        public DescribeIntentRouterTiersResponse DescribeIntentRouterTiersSync(DescribeIntentRouterTiersRequest req)
        {
            return InternalRequestAsync<DescribeIntentRouterTiersResponse>(req, "DescribeIntentRouterTiers")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询模型路由实例下的意图路由（Intent Router）列表。
        /// </summary>
        /// <param name="req"><see cref="DescribeIntentRoutersRequest"/></param>
        /// <returns><see cref="DescribeIntentRoutersResponse"/></returns>
        public Task<DescribeIntentRoutersResponse> DescribeIntentRouters(DescribeIntentRoutersRequest req)
        {
            return InternalRequestAsync<DescribeIntentRoutersResponse>(req, "DescribeIntentRouters");
        }

        /// <summary>
        /// 查询模型路由实例下的意图路由（Intent Router）列表。
        /// </summary>
        /// <param name="req"><see cref="DescribeIntentRoutersRequest"/></param>
        /// <returns><see cref="DescribeIntentRoutersResponse"/></returns>
        public DescribeIntentRoutersResponse DescribeIntentRoutersSync(DescribeIntentRoutersRequest req)
        {
            return InternalRequestAsync<DescribeIntentRoutersResponse>(req, "DescribeIntentRouters")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询指定实例的 API Key 列表。
        /// </summary>
        /// <param name="req"><see cref="DescribeKeysRequest"/></param>
        /// <returns><see cref="DescribeKeysResponse"/></returns>
        public Task<DescribeKeysResponse> DescribeKeys(DescribeKeysRequest req)
        {
            return InternalRequestAsync<DescribeKeysResponse>(req, "DescribeKeys");
        }

        /// <summary>
        /// 查询指定实例的 API Key 列表。
        /// </summary>
        /// <param name="req"><see cref="DescribeKeysRequest"/></param>
        /// <returns><see cref="DescribeKeysResponse"/></returns>
        public DescribeKeysResponse DescribeKeysSync(DescribeKeysRequest req)
        {
            return InternalRequestAsync<DescribeKeysResponse>(req, "DescribeKeys")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询后端云主机或弹性网卡绑定的负载均衡，支持弹性网卡和cvm查询。
        /// </summary>
        /// <param name="req"><see cref="DescribeLBListenersRequest"/></param>
        /// <returns><see cref="DescribeLBListenersResponse"/></returns>
        public Task<DescribeLBListenersResponse> DescribeLBListeners(DescribeLBListenersRequest req)
        {
            return InternalRequestAsync<DescribeLBListenersResponse>(req, "DescribeLBListeners");
        }

        /// <summary>
        /// 查询后端云主机或弹性网卡绑定的负载均衡，支持弹性网卡和cvm查询。
        /// </summary>
        /// <param name="req"><see cref="DescribeLBListenersRequest"/></param>
        /// <returns><see cref="DescribeLBListenersResponse"/></returns>
        public DescribeLBListenersResponse DescribeLBListenersSync(DescribeLBListenersRequest req)
        {
            return InternalRequestAsync<DescribeLBListenersResponse>(req, "DescribeLBListeners")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询负载均衡的操作保护信息。
        /// </summary>
        /// <param name="req"><see cref="DescribeLBOperateProtectRequest"/></param>
        /// <returns><see cref="DescribeLBOperateProtectResponse"/></returns>
        public Task<DescribeLBOperateProtectResponse> DescribeLBOperateProtect(DescribeLBOperateProtectRequest req)
        {
            return InternalRequestAsync<DescribeLBOperateProtectResponse>(req, "DescribeLBOperateProtect");
        }

        /// <summary>
        /// 查询负载均衡的操作保护信息。
        /// </summary>
        /// <param name="req"><see cref="DescribeLBOperateProtectRequest"/></param>
        /// <returns><see cref="DescribeLBOperateProtectResponse"/></returns>
        public DescribeLBOperateProtectResponse DescribeLBOperateProtectSync(DescribeLBOperateProtectRequest req)
        {
            return InternalRequestAsync<DescribeLBOperateProtectResponse>(req, "DescribeLBOperateProtect")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// DescribeListeners 接口可根据负载均衡器 ID、监听器的协议或端口作为过滤条件获取监听器列表。如果不指定任何过滤条件，则返回该负载均衡实例下的所有监听器。
        /// </summary>
        /// <param name="req"><see cref="DescribeListenersRequest"/></param>
        /// <returns><see cref="DescribeListenersResponse"/></returns>
        public Task<DescribeListenersResponse> DescribeListeners(DescribeListenersRequest req)
        {
            return InternalRequestAsync<DescribeListenersResponse>(req, "DescribeListeners");
        }

        /// <summary>
        /// DescribeListeners 接口可根据负载均衡器 ID、监听器的协议或端口作为过滤条件获取监听器列表。如果不指定任何过滤条件，则返回该负载均衡实例下的所有监听器。
        /// </summary>
        /// <param name="req"><see cref="DescribeListenersRequest"/></param>
        /// <returns><see cref="DescribeListenersResponse"/></returns>
        public DescribeListenersResponse DescribeListenersSync(DescribeListenersRequest req)
        {
            return InternalRequestAsync<DescribeListenersResponse>(req, "DescribeListeners")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 根据证书ID查询其在一个地域中所关联到负载均衡实例列表
        /// </summary>
        /// <param name="req"><see cref="DescribeLoadBalancerListByCertIdRequest"/></param>
        /// <returns><see cref="DescribeLoadBalancerListByCertIdResponse"/></returns>
        public Task<DescribeLoadBalancerListByCertIdResponse> DescribeLoadBalancerListByCertId(DescribeLoadBalancerListByCertIdRequest req)
        {
            return InternalRequestAsync<DescribeLoadBalancerListByCertIdResponse>(req, "DescribeLoadBalancerListByCertId");
        }

        /// <summary>
        /// 根据证书ID查询其在一个地域中所关联到负载均衡实例列表
        /// </summary>
        /// <param name="req"><see cref="DescribeLoadBalancerListByCertIdRequest"/></param>
        /// <returns><see cref="DescribeLoadBalancerListByCertIdResponse"/></returns>
        public DescribeLoadBalancerListByCertIdResponse DescribeLoadBalancerListByCertIdSync(DescribeLoadBalancerListByCertIdRequest req)
        {
            return InternalRequestAsync<DescribeLoadBalancerListByCertIdResponse>(req, "DescribeLoadBalancerListByCertId")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询运行中、隔离中、即将到期和负载均衡总数。
        /// </summary>
        /// <param name="req"><see cref="DescribeLoadBalancerOverviewRequest"/></param>
        /// <returns><see cref="DescribeLoadBalancerOverviewResponse"/></returns>
        public Task<DescribeLoadBalancerOverviewResponse> DescribeLoadBalancerOverview(DescribeLoadBalancerOverviewRequest req)
        {
            return InternalRequestAsync<DescribeLoadBalancerOverviewResponse>(req, "DescribeLoadBalancerOverview");
        }

        /// <summary>
        /// 查询运行中、隔离中、即将到期和负载均衡总数。
        /// </summary>
        /// <param name="req"><see cref="DescribeLoadBalancerOverviewRequest"/></param>
        /// <returns><see cref="DescribeLoadBalancerOverviewResponse"/></returns>
        public DescribeLoadBalancerOverviewResponse DescribeLoadBalancerOverviewSync(DescribeLoadBalancerOverviewRequest req)
        {
            return InternalRequestAsync<DescribeLoadBalancerOverviewResponse>(req, "DescribeLoadBalancerOverview")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询账号下的高流量负载均衡，返回前10个负载均衡。如果是子账号登录，只返回子账号有权限的负载均衡。
        /// </summary>
        /// <param name="req"><see cref="DescribeLoadBalancerTrafficRequest"/></param>
        /// <returns><see cref="DescribeLoadBalancerTrafficResponse"/></returns>
        public Task<DescribeLoadBalancerTrafficResponse> DescribeLoadBalancerTraffic(DescribeLoadBalancerTrafficRequest req)
        {
            return InternalRequestAsync<DescribeLoadBalancerTrafficResponse>(req, "DescribeLoadBalancerTraffic");
        }

        /// <summary>
        /// 查询账号下的高流量负载均衡，返回前10个负载均衡。如果是子账号登录，只返回子账号有权限的负载均衡。
        /// </summary>
        /// <param name="req"><see cref="DescribeLoadBalancerTrafficRequest"/></param>
        /// <returns><see cref="DescribeLoadBalancerTrafficResponse"/></returns>
        public DescribeLoadBalancerTrafficResponse DescribeLoadBalancerTrafficSync(DescribeLoadBalancerTrafficRequest req)
        {
            return InternalRequestAsync<DescribeLoadBalancerTrafficResponse>(req, "DescribeLoadBalancerTraffic")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询一个地域的负载均衡实例列表。
        /// </summary>
        /// <param name="req"><see cref="DescribeLoadBalancersRequest"/></param>
        /// <returns><see cref="DescribeLoadBalancersResponse"/></returns>
        public Task<DescribeLoadBalancersResponse> DescribeLoadBalancers(DescribeLoadBalancersRequest req)
        {
            return InternalRequestAsync<DescribeLoadBalancersResponse>(req, "DescribeLoadBalancers");
        }

        /// <summary>
        /// 查询一个地域的负载均衡实例列表。
        /// </summary>
        /// <param name="req"><see cref="DescribeLoadBalancersRequest"/></param>
        /// <returns><see cref="DescribeLoadBalancersResponse"/></returns>
        public DescribeLoadBalancersResponse DescribeLoadBalancersSync(DescribeLoadBalancersRequest req)
        {
            return InternalRequestAsync<DescribeLoadBalancersResponse>(req, "DescribeLoadBalancers")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询负载均衡的详细信息，包括监听器，规则及后端目标。
        /// </summary>
        /// <param name="req"><see cref="DescribeLoadBalancersDetailRequest"/></param>
        /// <returns><see cref="DescribeLoadBalancersDetailResponse"/></returns>
        public Task<DescribeLoadBalancersDetailResponse> DescribeLoadBalancersDetail(DescribeLoadBalancersDetailRequest req)
        {
            return InternalRequestAsync<DescribeLoadBalancersDetailResponse>(req, "DescribeLoadBalancersDetail");
        }

        /// <summary>
        /// 查询负载均衡的详细信息，包括监听器，规则及后端目标。
        /// </summary>
        /// <param name="req"><see cref="DescribeLoadBalancersDetailRequest"/></param>
        /// <returns><see cref="DescribeLoadBalancersDetailResponse"/></returns>
        public DescribeLoadBalancersDetailResponse DescribeLoadBalancersDetailSync(DescribeLoadBalancersDetailRequest req)
        {
            return InternalRequestAsync<DescribeLoadBalancersDetailResponse>(req, "DescribeLoadBalancersDetail")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询当前用户 BYOK 中已经配置过的模型别名列表，按 Provider 和 ModelAliasName 去重。
        /// </summary>
        /// <param name="req"><see cref="DescribeModelAliasesRequest"/></param>
        /// <returns><see cref="DescribeModelAliasesResponse"/></returns>
        public Task<DescribeModelAliasesResponse> DescribeModelAliases(DescribeModelAliasesRequest req)
        {
            return InternalRequestAsync<DescribeModelAliasesResponse>(req, "DescribeModelAliases");
        }

        /// <summary>
        /// 查询当前用户 BYOK 中已经配置过的模型别名列表，按 Provider 和 ModelAliasName 去重。
        /// </summary>
        /// <param name="req"><see cref="DescribeModelAliasesRequest"/></param>
        /// <returns><see cref="DescribeModelAliasesResponse"/></returns>
        public DescribeModelAliasesResponse DescribeModelAliasesSync(DescribeModelAliasesRequest req)
        {
            return InternalRequestAsync<DescribeModelAliasesResponse>(req, "DescribeModelAliases")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询实例关联的模型列表
        /// </summary>
        /// <param name="req"><see cref="DescribeModelAssociationsRequest"/></param>
        /// <returns><see cref="DescribeModelAssociationsResponse"/></returns>
        public Task<DescribeModelAssociationsResponse> DescribeModelAssociations(DescribeModelAssociationsRequest req)
        {
            return InternalRequestAsync<DescribeModelAssociationsResponse>(req, "DescribeModelAssociations");
        }

        /// <summary>
        /// 查询实例关联的模型列表
        /// </summary>
        /// <param name="req"><see cref="DescribeModelAssociationsRequest"/></param>
        /// <returns><see cref="DescribeModelAssociationsResponse"/></returns>
        public DescribeModelAssociationsResponse DescribeModelAssociationsSync(DescribeModelAssociationsRequest req)
        {
            return InternalRequestAsync<DescribeModelAssociationsResponse>(req, "DescribeModelAssociations")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询 BYOK 模型列表及 Key 信息
        /// </summary>
        /// <param name="req"><see cref="DescribeModelKeysRequest"/></param>
        /// <returns><see cref="DescribeModelKeysResponse"/></returns>
        public Task<DescribeModelKeysResponse> DescribeModelKeys(DescribeModelKeysRequest req)
        {
            return InternalRequestAsync<DescribeModelKeysResponse>(req, "DescribeModelKeys");
        }

        /// <summary>
        /// 查询 BYOK 模型列表及 Key 信息
        /// </summary>
        /// <param name="req"><see cref="DescribeModelKeysRequest"/></param>
        /// <returns><see cref="DescribeModelKeysResponse"/></returns>
        public DescribeModelKeysResponse DescribeModelKeysSync(DescribeModelKeysRequest req)
        {
            return InternalRequestAsync<DescribeModelKeysResponse>(req, "DescribeModelKeys")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询模型标识聚合列表
        /// </summary>
        /// <param name="req"><see cref="DescribeModelNamesRequest"/></param>
        /// <returns><see cref="DescribeModelNamesResponse"/></returns>
        public Task<DescribeModelNamesResponse> DescribeModelNames(DescribeModelNamesRequest req)
        {
            return InternalRequestAsync<DescribeModelNamesResponse>(req, "DescribeModelNames");
        }

        /// <summary>
        /// 查询模型标识聚合列表
        /// </summary>
        /// <param name="req"><see cref="DescribeModelNamesRequest"/></param>
        /// <returns><see cref="DescribeModelNamesResponse"/></returns>
        public DescribeModelNamesResponse DescribeModelNamesSync(DescribeModelNamesRequest req)
        {
            return InternalRequestAsync<DescribeModelNamesResponse>(req, "DescribeModelNames")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询模型路由实例上的全部模型重写规则（Model Rewrite），或按 SourceModel 精确过滤后的单条规则。该接口为同步只读接口。
        /// </summary>
        /// <param name="req"><see cref="DescribeModelRewriteRequest"/></param>
        /// <returns><see cref="DescribeModelRewriteResponse"/></returns>
        public Task<DescribeModelRewriteResponse> DescribeModelRewrite(DescribeModelRewriteRequest req)
        {
            return InternalRequestAsync<DescribeModelRewriteResponse>(req, "DescribeModelRewrite");
        }

        /// <summary>
        /// 查询模型路由实例上的全部模型重写规则（Model Rewrite），或按 SourceModel 精确过滤后的单条规则。该接口为同步只读接口。
        /// </summary>
        /// <param name="req"><see cref="DescribeModelRewriteRequest"/></param>
        /// <returns><see cref="DescribeModelRewriteResponse"/></returns>
        public DescribeModelRewriteResponse DescribeModelRewriteSync(DescribeModelRewriteRequest req)
        {
            return InternalRequestAsync<DescribeModelRewriteResponse>(req, "DescribeModelRewrite")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询模型路由详细信息
        /// </summary>
        /// <param name="req"><see cref="DescribeModelRouterDetailRequest"/></param>
        /// <returns><see cref="DescribeModelRouterDetailResponse"/></returns>
        public Task<DescribeModelRouterDetailResponse> DescribeModelRouterDetail(DescribeModelRouterDetailRequest req)
        {
            return InternalRequestAsync<DescribeModelRouterDetailResponse>(req, "DescribeModelRouterDetail");
        }

        /// <summary>
        /// 查询模型路由详细信息
        /// </summary>
        /// <param name="req"><see cref="DescribeModelRouterDetailRequest"/></param>
        /// <returns><see cref="DescribeModelRouterDetailResponse"/></returns>
        public DescribeModelRouterDetailResponse DescribeModelRouterDetailSync(DescribeModelRouterDetailRequest req)
        {
            return InternalRequestAsync<DescribeModelRouterDetailResponse>(req, "DescribeModelRouterDetail")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询模型路由实例当前已关联的 Guardrails 防护配置。
        /// 
        /// 本接口为同步只读接口，不触发状态变更。AssociateModelRouterGuardrails、DisassociateModelRouterGuardrails 和 ModifyModelRouterGuardrails 为异步受理接口；如需确认变更任务是否执行成功，请优先使用写接口返回的 RequestId 调用 DescribeAsyncJobs 查询任务状态。
        /// </summary>
        /// <param name="req"><see cref="DescribeModelRouterGuardrailsRequest"/></param>
        /// <returns><see cref="DescribeModelRouterGuardrailsResponse"/></returns>
        public Task<DescribeModelRouterGuardrailsResponse> DescribeModelRouterGuardrails(DescribeModelRouterGuardrailsRequest req)
        {
            return InternalRequestAsync<DescribeModelRouterGuardrailsResponse>(req, "DescribeModelRouterGuardrails");
        }

        /// <summary>
        /// 查询模型路由实例当前已关联的 Guardrails 防护配置。
        /// 
        /// 本接口为同步只读接口，不触发状态变更。AssociateModelRouterGuardrails、DisassociateModelRouterGuardrails 和 ModifyModelRouterGuardrails 为异步受理接口；如需确认变更任务是否执行成功，请优先使用写接口返回的 RequestId 调用 DescribeAsyncJobs 查询任务状态。
        /// </summary>
        /// <param name="req"><see cref="DescribeModelRouterGuardrailsRequest"/></param>
        /// <returns><see cref="DescribeModelRouterGuardrailsResponse"/></returns>
        public DescribeModelRouterGuardrailsResponse DescribeModelRouterGuardrailsSync(DescribeModelRouterGuardrailsRequest req)
        {
            return InternalRequestAsync<DescribeModelRouterGuardrailsResponse>(req, "DescribeModelRouterGuardrails")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询实例的使用日志
        /// </summary>
        /// <param name="req"><see cref="DescribeModelRouterLogsRequest"/></param>
        /// <returns><see cref="DescribeModelRouterLogsResponse"/></returns>
        public Task<DescribeModelRouterLogsResponse> DescribeModelRouterLogs(DescribeModelRouterLogsRequest req)
        {
            return InternalRequestAsync<DescribeModelRouterLogsResponse>(req, "DescribeModelRouterLogs");
        }

        /// <summary>
        /// 查询实例的使用日志
        /// </summary>
        /// <param name="req"><see cref="DescribeModelRouterLogsRequest"/></param>
        /// <returns><see cref="DescribeModelRouterLogsResponse"/></returns>
        public DescribeModelRouterLogsResponse DescribeModelRouterLogsSync(DescribeModelRouterLogsRequest req)
        {
            return InternalRequestAsync<DescribeModelRouterLogsResponse>(req, "DescribeModelRouterLogs")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询用户配额信息
        /// </summary>
        /// <param name="req"><see cref="DescribeModelRouterQuotaRequest"/></param>
        /// <returns><see cref="DescribeModelRouterQuotaResponse"/></returns>
        public Task<DescribeModelRouterQuotaResponse> DescribeModelRouterQuota(DescribeModelRouterQuotaRequest req)
        {
            return InternalRequestAsync<DescribeModelRouterQuotaResponse>(req, "DescribeModelRouterQuota");
        }

        /// <summary>
        /// 查询用户配额信息
        /// </summary>
        /// <param name="req"><see cref="DescribeModelRouterQuotaRequest"/></param>
        /// <returns><see cref="DescribeModelRouterQuotaResponse"/></returns>
        public DescribeModelRouterQuotaResponse DescribeModelRouterQuotaSync(DescribeModelRouterQuotaRequest req)
        {
            return InternalRequestAsync<DescribeModelRouterQuotaResponse>(req, "DescribeModelRouterQuota")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询模型路由资源包抵扣明细
        /// </summary>
        /// <param name="req"><see cref="DescribeModelRouterResourcePackageDeductionRequest"/></param>
        /// <returns><see cref="DescribeModelRouterResourcePackageDeductionResponse"/></returns>
        public Task<DescribeModelRouterResourcePackageDeductionResponse> DescribeModelRouterResourcePackageDeduction(DescribeModelRouterResourcePackageDeductionRequest req)
        {
            return InternalRequestAsync<DescribeModelRouterResourcePackageDeductionResponse>(req, "DescribeModelRouterResourcePackageDeduction");
        }

        /// <summary>
        /// 查询模型路由资源包抵扣明细
        /// </summary>
        /// <param name="req"><see cref="DescribeModelRouterResourcePackageDeductionRequest"/></param>
        /// <returns><see cref="DescribeModelRouterResourcePackageDeductionResponse"/></returns>
        public DescribeModelRouterResourcePackageDeductionResponse DescribeModelRouterResourcePackageDeductionSync(DescribeModelRouterResourcePackageDeductionRequest req)
        {
            return InternalRequestAsync<DescribeModelRouterResourcePackageDeductionResponse>(req, "DescribeModelRouterResourcePackageDeduction")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询模型路由资源包
        /// </summary>
        /// <param name="req"><see cref="DescribeModelRouterResourcePackagesRequest"/></param>
        /// <returns><see cref="DescribeModelRouterResourcePackagesResponse"/></returns>
        public Task<DescribeModelRouterResourcePackagesResponse> DescribeModelRouterResourcePackages(DescribeModelRouterResourcePackagesRequest req)
        {
            return InternalRequestAsync<DescribeModelRouterResourcePackagesResponse>(req, "DescribeModelRouterResourcePackages");
        }

        /// <summary>
        /// 查询模型路由资源包
        /// </summary>
        /// <param name="req"><see cref="DescribeModelRouterResourcePackagesRequest"/></param>
        /// <returns><see cref="DescribeModelRouterResourcePackagesResponse"/></returns>
        public DescribeModelRouterResourcePackagesResponse DescribeModelRouterResourcePackagesSync(DescribeModelRouterResourcePackagesRequest req)
        {
            return InternalRequestAsync<DescribeModelRouterResourcePackagesResponse>(req, "DescribeModelRouterResourcePackages")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询模型路由列表页
        /// </summary>
        /// <param name="req"><see cref="DescribeModelRoutersRequest"/></param>
        /// <returns><see cref="DescribeModelRoutersResponse"/></returns>
        public Task<DescribeModelRoutersResponse> DescribeModelRouters(DescribeModelRoutersRequest req)
        {
            return InternalRequestAsync<DescribeModelRoutersResponse>(req, "DescribeModelRouters");
        }

        /// <summary>
        /// 查询模型路由列表页
        /// </summary>
        /// <param name="req"><see cref="DescribeModelRoutersRequest"/></param>
        /// <returns><see cref="DescribeModelRoutersResponse"/></returns>
        public DescribeModelRoutersResponse DescribeModelRoutersSync(DescribeModelRoutersRequest req)
        {
            return InternalRequestAsync<DescribeModelRoutersResponse>(req, "DescribeModelRouters")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询用户当前地域下的各项配额
        /// </summary>
        /// <param name="req"><see cref="DescribeQuotaRequest"/></param>
        /// <returns><see cref="DescribeQuotaResponse"/></returns>
        public Task<DescribeQuotaResponse> DescribeQuota(DescribeQuotaRequest req)
        {
            return InternalRequestAsync<DescribeQuotaResponse>(req, "DescribeQuota");
        }

        /// <summary>
        /// 查询用户当前地域下的各项配额
        /// </summary>
        /// <param name="req"><see cref="DescribeQuotaRequest"/></param>
        /// <returns><see cref="DescribeQuotaResponse"/></returns>
        public DescribeQuotaResponse DescribeQuotaSync(DescribeQuotaRequest req)
        {
            return InternalRequestAsync<DescribeQuotaResponse>(req, "DescribeQuota")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询用户在当前地域支持可用区列表和资源列表。
        /// </summary>
        /// <param name="req"><see cref="DescribeResourcesRequest"/></param>
        /// <returns><see cref="DescribeResourcesResponse"/></returns>
        public Task<DescribeResourcesResponse> DescribeResources(DescribeResourcesRequest req)
        {
            return InternalRequestAsync<DescribeResourcesResponse>(req, "DescribeResources");
        }

        /// <summary>
        /// 查询用户在当前地域支持可用区列表和资源列表。
        /// </summary>
        /// <param name="req"><see cref="DescribeResourcesRequest"/></param>
        /// <returns><see cref="DescribeResourcesResponse"/></returns>
        public DescribeResourcesResponse DescribeResourcesSync(DescribeResourcesRequest req)
        {
            return InternalRequestAsync<DescribeResourcesResponse>(req, "DescribeResources")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// DescribeRewrite 接口可根据负载均衡实例ID，查询一个负载均衡实例下转发规则的重定向关系。如果不指定监听器ID或转发规则ID，则返回该负载均衡实例下的所有重定向关系。
        /// </summary>
        /// <param name="req"><see cref="DescribeRewriteRequest"/></param>
        /// <returns><see cref="DescribeRewriteResponse"/></returns>
        public Task<DescribeRewriteResponse> DescribeRewrite(DescribeRewriteRequest req)
        {
            return InternalRequestAsync<DescribeRewriteResponse>(req, "DescribeRewrite");
        }

        /// <summary>
        /// DescribeRewrite 接口可根据负载均衡实例ID，查询一个负载均衡实例下转发规则的重定向关系。如果不指定监听器ID或转发规则ID，则返回该负载均衡实例下的所有重定向关系。
        /// </summary>
        /// <param name="req"><see cref="DescribeRewriteRequest"/></param>
        /// <returns><see cref="DescribeRewriteResponse"/></returns>
        public DescribeRewriteResponse DescribeRewriteSync(DescribeRewriteRequest req)
        {
            return InternalRequestAsync<DescribeRewriteResponse>(req, "DescribeRewrite")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询BYOK健康检查信息
        /// </summary>
        /// <param name="req"><see cref="DescribeServiceProviderHealthStatusRequest"/></param>
        /// <returns><see cref="DescribeServiceProviderHealthStatusResponse"/></returns>
        public Task<DescribeServiceProviderHealthStatusResponse> DescribeServiceProviderHealthStatus(DescribeServiceProviderHealthStatusRequest req)
        {
            return InternalRequestAsync<DescribeServiceProviderHealthStatusResponse>(req, "DescribeServiceProviderHealthStatus");
        }

        /// <summary>
        /// 查询BYOK健康检查信息
        /// </summary>
        /// <param name="req"><see cref="DescribeServiceProviderHealthStatusRequest"/></param>
        /// <returns><see cref="DescribeServiceProviderHealthStatusResponse"/></returns>
        public DescribeServiceProviderHealthStatusResponse DescribeServiceProviderHealthStatusSync(DescribeServiceProviderHealthStatusRequest req)
        {
            return InternalRequestAsync<DescribeServiceProviderHealthStatusResponse>(req, "DescribeServiceProviderHealthStatus")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询平台支持的 Provider 列表
        /// </summary>
        /// <param name="req"><see cref="DescribeSupportedProvidersRequest"/></param>
        /// <returns><see cref="DescribeSupportedProvidersResponse"/></returns>
        public Task<DescribeSupportedProvidersResponse> DescribeSupportedProviders(DescribeSupportedProvidersRequest req)
        {
            return InternalRequestAsync<DescribeSupportedProvidersResponse>(req, "DescribeSupportedProviders");
        }

        /// <summary>
        /// 查询平台支持的 Provider 列表
        /// </summary>
        /// <param name="req"><see cref="DescribeSupportedProvidersRequest"/></param>
        /// <returns><see cref="DescribeSupportedProvidersResponse"/></returns>
        public DescribeSupportedProvidersResponse DescribeSupportedProvidersSync(DescribeSupportedProvidersRequest req)
        {
            return InternalRequestAsync<DescribeSupportedProvidersResponse>(req, "DescribeSupportedProviders")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询目标组后端服务状态。目前仅支持网关负载均衡类型的目标组支持查询后端服务状态。
        /// </summary>
        /// <param name="req"><see cref="DescribeTargetGroupInstanceStatusRequest"/></param>
        /// <returns><see cref="DescribeTargetGroupInstanceStatusResponse"/></returns>
        public Task<DescribeTargetGroupInstanceStatusResponse> DescribeTargetGroupInstanceStatus(DescribeTargetGroupInstanceStatusRequest req)
        {
            return InternalRequestAsync<DescribeTargetGroupInstanceStatusResponse>(req, "DescribeTargetGroupInstanceStatus");
        }

        /// <summary>
        /// 查询目标组后端服务状态。目前仅支持网关负载均衡类型的目标组支持查询后端服务状态。
        /// </summary>
        /// <param name="req"><see cref="DescribeTargetGroupInstanceStatusRequest"/></param>
        /// <returns><see cref="DescribeTargetGroupInstanceStatusResponse"/></returns>
        public DescribeTargetGroupInstanceStatusResponse DescribeTargetGroupInstanceStatusSync(DescribeTargetGroupInstanceStatusRequest req)
        {
            return InternalRequestAsync<DescribeTargetGroupInstanceStatusResponse>(req, "DescribeTargetGroupInstanceStatus")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取目标组绑定的服务器信息
        /// </summary>
        /// <param name="req"><see cref="DescribeTargetGroupInstancesRequest"/></param>
        /// <returns><see cref="DescribeTargetGroupInstancesResponse"/></returns>
        public Task<DescribeTargetGroupInstancesResponse> DescribeTargetGroupInstances(DescribeTargetGroupInstancesRequest req)
        {
            return InternalRequestAsync<DescribeTargetGroupInstancesResponse>(req, "DescribeTargetGroupInstances");
        }

        /// <summary>
        /// 获取目标组绑定的服务器信息
        /// </summary>
        /// <param name="req"><see cref="DescribeTargetGroupInstancesRequest"/></param>
        /// <returns><see cref="DescribeTargetGroupInstancesResponse"/></returns>
        public DescribeTargetGroupInstancesResponse DescribeTargetGroupInstancesSync(DescribeTargetGroupInstancesRequest req)
        {
            return InternalRequestAsync<DescribeTargetGroupInstancesResponse>(req, "DescribeTargetGroupInstances")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取目标组列表
        /// </summary>
        /// <param name="req"><see cref="DescribeTargetGroupListRequest"/></param>
        /// <returns><see cref="DescribeTargetGroupListResponse"/></returns>
        public Task<DescribeTargetGroupListResponse> DescribeTargetGroupList(DescribeTargetGroupListRequest req)
        {
            return InternalRequestAsync<DescribeTargetGroupListResponse>(req, "DescribeTargetGroupList");
        }

        /// <summary>
        /// 获取目标组列表
        /// </summary>
        /// <param name="req"><see cref="DescribeTargetGroupListRequest"/></param>
        /// <returns><see cref="DescribeTargetGroupListResponse"/></returns>
        public DescribeTargetGroupListResponse DescribeTargetGroupListSync(DescribeTargetGroupListRequest req)
        {
            return InternalRequestAsync<DescribeTargetGroupListResponse>(req, "DescribeTargetGroupList")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询目标组信息
        /// </summary>
        /// <param name="req"><see cref="DescribeTargetGroupsRequest"/></param>
        /// <returns><see cref="DescribeTargetGroupsResponse"/></returns>
        public Task<DescribeTargetGroupsResponse> DescribeTargetGroups(DescribeTargetGroupsRequest req)
        {
            return InternalRequestAsync<DescribeTargetGroupsResponse>(req, "DescribeTargetGroups");
        }

        /// <summary>
        /// 查询目标组信息
        /// </summary>
        /// <param name="req"><see cref="DescribeTargetGroupsRequest"/></param>
        /// <returns><see cref="DescribeTargetGroupsResponse"/></returns>
        public DescribeTargetGroupsResponse DescribeTargetGroupsSync(DescribeTargetGroupsRequest req)
        {
            return InternalRequestAsync<DescribeTargetGroupsResponse>(req, "DescribeTargetGroups")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// DescribeTargetHealth 接口用来获取负载均衡后端服务的健康检查结果，不支持传统型负载均衡。
        /// </summary>
        /// <param name="req"><see cref="DescribeTargetHealthRequest"/></param>
        /// <returns><see cref="DescribeTargetHealthResponse"/></returns>
        public Task<DescribeTargetHealthResponse> DescribeTargetHealth(DescribeTargetHealthRequest req)
        {
            return InternalRequestAsync<DescribeTargetHealthResponse>(req, "DescribeTargetHealth");
        }

        /// <summary>
        /// DescribeTargetHealth 接口用来获取负载均衡后端服务的健康检查结果，不支持传统型负载均衡。
        /// </summary>
        /// <param name="req"><see cref="DescribeTargetHealthRequest"/></param>
        /// <returns><see cref="DescribeTargetHealthResponse"/></returns>
        public DescribeTargetHealthResponse DescribeTargetHealthSync(DescribeTargetHealthRequest req)
        {
            return InternalRequestAsync<DescribeTargetHealthResponse>(req, "DescribeTargetHealth")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// DescribeTargets 接口用来查询负载均衡实例的某些监听器绑定的后端服务列表。
        /// </summary>
        /// <param name="req"><see cref="DescribeTargetsRequest"/></param>
        /// <returns><see cref="DescribeTargetsResponse"/></returns>
        public Task<DescribeTargetsResponse> DescribeTargets(DescribeTargetsRequest req)
        {
            return InternalRequestAsync<DescribeTargetsResponse>(req, "DescribeTargets");
        }

        /// <summary>
        /// DescribeTargets 接口用来查询负载均衡实例的某些监听器绑定的后端服务列表。
        /// </summary>
        /// <param name="req"><see cref="DescribeTargetsRequest"/></param>
        /// <returns><see cref="DescribeTargetsResponse"/></returns>
        public DescribeTargetsResponse DescribeTargetsSync(DescribeTargetsRequest req)
        {
            return InternalRequestAsync<DescribeTargetsResponse>(req, "DescribeTargets")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口用于查询异步任务的执行状态，对于非查询类的接口（创建/删除负载均衡实例、监听器、规则以及绑定或解绑后端服务等），在接口调用成功后，都需要使用本接口查询任务最终是否执行成功。
        /// </summary>
        /// <param name="req"><see cref="DescribeTaskStatusRequest"/></param>
        /// <returns><see cref="DescribeTaskStatusResponse"/></returns>
        public Task<DescribeTaskStatusResponse> DescribeTaskStatus(DescribeTaskStatusRequest req)
        {
            return InternalRequestAsync<DescribeTaskStatusResponse>(req, "DescribeTaskStatus");
        }

        /// <summary>
        /// 本接口用于查询异步任务的执行状态，对于非查询类的接口（创建/删除负载均衡实例、监听器、规则以及绑定或解绑后端服务等），在接口调用成功后，都需要使用本接口查询任务最终是否执行成功。
        /// </summary>
        /// <param name="req"><see cref="DescribeTaskStatusRequest"/></param>
        /// <returns><see cref="DescribeTaskStatusResponse"/></returns>
        public DescribeTaskStatusResponse DescribeTaskStatusSync(DescribeTaskStatusRequest req)
        {
            return InternalRequestAsync<DescribeTaskStatusResponse>(req, "DescribeTaskStatus")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询上游 Provider 支持的模型列表。通过代理转发用户提供的 ApiBase 和 ApiKey 到上游 Provider 的模型列表端点，返回可用的模型名称列表。
        /// </summary>
        /// <param name="req"><see cref="DescribeUpperModelsRequest"/></param>
        /// <returns><see cref="DescribeUpperModelsResponse"/></returns>
        public Task<DescribeUpperModelsResponse> DescribeUpperModels(DescribeUpperModelsRequest req)
        {
            return InternalRequestAsync<DescribeUpperModelsResponse>(req, "DescribeUpperModels");
        }

        /// <summary>
        /// 查询上游 Provider 支持的模型列表。通过代理转发用户提供的 ApiBase 和 ApiKey 到上游 Provider 的模型列表端点，返回可用的模型名称列表。
        /// </summary>
        /// <param name="req"><see cref="DescribeUpperModelsRequest"/></param>
        /// <returns><see cref="DescribeUpperModelsResponse"/></returns>
        public DescribeUpperModelsResponse DescribeUpperModelsSync(DescribeUpperModelsRequest req)
        {
            return InternalRequestAsync<DescribeUpperModelsResponse>(req, "DescribeUpperModels")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询指定模型路由实例下的用户组列表或详情，支持按ID、名称、状态、标签过滤及分页。真实用户组按名称字典序升序返回；返回列表末尾恒追加一个「未分组」虚拟分组（UserGroupId 固定为 ugrp-ungrouped、UserGroupName 固定为 ungrouped），它并非用户真实创建的用户组，而是代表该实例下所有未归属任何用户组的 Key（其 KeyCount 为无组 Key 数，不计入 TotalCount，不可修改或删除）。
        /// </summary>
        /// <param name="req"><see cref="DescribeUserGroupsRequest"/></param>
        /// <returns><see cref="DescribeUserGroupsResponse"/></returns>
        public Task<DescribeUserGroupsResponse> DescribeUserGroups(DescribeUserGroupsRequest req)
        {
            return InternalRequestAsync<DescribeUserGroupsResponse>(req, "DescribeUserGroups");
        }

        /// <summary>
        /// 查询指定模型路由实例下的用户组列表或详情，支持按ID、名称、状态、标签过滤及分页。真实用户组按名称字典序升序返回；返回列表末尾恒追加一个「未分组」虚拟分组（UserGroupId 固定为 ugrp-ungrouped、UserGroupName 固定为 ungrouped），它并非用户真实创建的用户组，而是代表该实例下所有未归属任何用户组的 Key（其 KeyCount 为无组 Key 数，不计入 TotalCount，不可修改或删除）。
        /// </summary>
        /// <param name="req"><see cref="DescribeUserGroupsRequest"/></param>
        /// <returns><see cref="DescribeUserGroupsResponse"/></returns>
        public DescribeUserGroupsResponse DescribeUserGroupsSync(DescribeUserGroupsRequest req)
        {
            return InternalRequestAsync<DescribeUserGroupsResponse>(req, "DescribeUserGroups")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 解除Budget与模型路由实例或Key的关联。
        /// </summary>
        /// <param name="req"><see cref="DisassociateBudgetRequest"/></param>
        /// <returns><see cref="DisassociateBudgetResponse"/></returns>
        public Task<DisassociateBudgetResponse> DisassociateBudget(DisassociateBudgetRequest req)
        {
            return InternalRequestAsync<DisassociateBudgetResponse>(req, "DisassociateBudget");
        }

        /// <summary>
        /// 解除Budget与模型路由实例或Key的关联。
        /// </summary>
        /// <param name="req"><see cref="DisassociateBudgetRequest"/></param>
        /// <returns><see cref="DisassociateBudgetResponse"/></returns>
        public DisassociateBudgetResponse DisassociateBudgetSync(DisassociateBudgetRequest req)
        {
            return InternalRequestAsync<DisassociateBudgetResponse>(req, "DisassociateBudget")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 去关联个性化配置，准备下线，请使用SetCustomizedConfigForLoadBalancer。
        /// </summary>
        /// <param name="req"><see cref="DisassociateCustomizedConfigRequest"/></param>
        /// <returns><see cref="DisassociateCustomizedConfigResponse"/></returns>
        public Task<DisassociateCustomizedConfigResponse> DisassociateCustomizedConfig(DisassociateCustomizedConfigRequest req)
        {
            return InternalRequestAsync<DisassociateCustomizedConfigResponse>(req, "DisassociateCustomizedConfig");
        }

        /// <summary>
        /// 去关联个性化配置，准备下线，请使用SetCustomizedConfigForLoadBalancer。
        /// </summary>
        /// <param name="req"><see cref="DisassociateCustomizedConfigRequest"/></param>
        /// <returns><see cref="DisassociateCustomizedConfigResponse"/></returns>
        public DisassociateCustomizedConfigResponse DisassociateCustomizedConfigSync(DisassociateCustomizedConfigRequest req)
        {
            return InternalRequestAsync<DisassociateCustomizedConfigResponse>(req, "DisassociateCustomizedConfig")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 解除模型路由实例与 Guardrails 防护配置的关联。解除后，模型路由不再使用指定的 Guardrail 防护配置。
        /// 
        /// 本接口为异步接口。接口返回成功表示请求已受理，可使用返回的 RequestId 调用 DescribeAsyncJobs 查询任务执行结果；解除完成后，可调用 DescribeModelRouterGuardrails 查询当前关联。
        /// 
        /// 本接口通过 GuardrailId 定位要解除的防护配置。GuardrailId 可通过 DescribeModelRouterGuardrails 获取。若传入的 GuardrailId 当前未关联到该模型路由实例，接口按幂等成功处理。
        /// </summary>
        /// <param name="req"><see cref="DisassociateModelRouterGuardrailsRequest"/></param>
        /// <returns><see cref="DisassociateModelRouterGuardrailsResponse"/></returns>
        public Task<DisassociateModelRouterGuardrailsResponse> DisassociateModelRouterGuardrails(DisassociateModelRouterGuardrailsRequest req)
        {
            return InternalRequestAsync<DisassociateModelRouterGuardrailsResponse>(req, "DisassociateModelRouterGuardrails");
        }

        /// <summary>
        /// 解除模型路由实例与 Guardrails 防护配置的关联。解除后，模型路由不再使用指定的 Guardrail 防护配置。
        /// 
        /// 本接口为异步接口。接口返回成功表示请求已受理，可使用返回的 RequestId 调用 DescribeAsyncJobs 查询任务执行结果；解除完成后，可调用 DescribeModelRouterGuardrails 查询当前关联。
        /// 
        /// 本接口通过 GuardrailId 定位要解除的防护配置。GuardrailId 可通过 DescribeModelRouterGuardrails 获取。若传入的 GuardrailId 当前未关联到该模型路由实例，接口按幂等成功处理。
        /// </summary>
        /// <param name="req"><see cref="DisassociateModelRouterGuardrailsRequest"/></param>
        /// <returns><see cref="DisassociateModelRouterGuardrailsResponse"/></returns>
        public DisassociateModelRouterGuardrailsResponse DisassociateModelRouterGuardrailsSync(DisassociateModelRouterGuardrailsRequest req)
        {
            return InternalRequestAsync<DisassociateModelRouterGuardrailsResponse>(req, "DisassociateModelRouterGuardrails")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 将模型从模型路由实例解除关联
        /// </summary>
        /// <param name="req"><see cref="DisassociateModelsFromModelRouterRequest"/></param>
        /// <returns><see cref="DisassociateModelsFromModelRouterResponse"/></returns>
        public Task<DisassociateModelsFromModelRouterResponse> DisassociateModelsFromModelRouter(DisassociateModelsFromModelRouterRequest req)
        {
            return InternalRequestAsync<DisassociateModelsFromModelRouterResponse>(req, "DisassociateModelsFromModelRouter");
        }

        /// <summary>
        /// 将模型从模型路由实例解除关联
        /// </summary>
        /// <param name="req"><see cref="DisassociateModelsFromModelRouterRequest"/></param>
        /// <returns><see cref="DisassociateModelsFromModelRouterResponse"/></returns>
        public DisassociateModelsFromModelRouterResponse DisassociateModelsFromModelRouterSync(DisassociateModelsFromModelRouterRequest req)
        {
            return InternalRequestAsync<DisassociateModelsFromModelRouterResponse>(req, "DisassociateModelsFromModelRouter")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 解除规则的目标组关联关系。
        /// 本接口为异步接口，本接口返回成功后需以返回的 RequestID 为入参，调用 DescribeTaskStatus 接口查询本次任务是否成功。
        /// 当解绑七层转发规则时，LocationId 为必填项。
        /// </summary>
        /// <param name="req"><see cref="DisassociateTargetGroupsRequest"/></param>
        /// <returns><see cref="DisassociateTargetGroupsResponse"/></returns>
        public Task<DisassociateTargetGroupsResponse> DisassociateTargetGroups(DisassociateTargetGroupsRequest req)
        {
            return InternalRequestAsync<DisassociateTargetGroupsResponse>(req, "DisassociateTargetGroups");
        }

        /// <summary>
        /// 解除规则的目标组关联关系。
        /// 本接口为异步接口，本接口返回成功后需以返回的 RequestID 为入参，调用 DescribeTaskStatus 接口查询本次任务是否成功。
        /// 当解绑七层转发规则时，LocationId 为必填项。
        /// </summary>
        /// <param name="req"><see cref="DisassociateTargetGroupsRequest"/></param>
        /// <returns><see cref="DisassociateTargetGroupsResponse"/></returns>
        public DisassociateTargetGroupsResponse DisassociateTargetGroupsSync(DisassociateTargetGroupsRequest req)
        {
            return InternalRequestAsync<DisassociateTargetGroupsResponse>(req, "DisassociateTargetGroups")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询创建模型路由资源包的价格。
        /// </summary>
        /// <param name="req"><see cref="InquirePriceCreateModelRouterResourcePackageRequest"/></param>
        /// <returns><see cref="InquirePriceCreateModelRouterResourcePackageResponse"/></returns>
        public Task<InquirePriceCreateModelRouterResourcePackageResponse> InquirePriceCreateModelRouterResourcePackage(InquirePriceCreateModelRouterResourcePackageRequest req)
        {
            return InternalRequestAsync<InquirePriceCreateModelRouterResourcePackageResponse>(req, "InquirePriceCreateModelRouterResourcePackage");
        }

        /// <summary>
        /// 查询创建模型路由资源包的价格。
        /// </summary>
        /// <param name="req"><see cref="InquirePriceCreateModelRouterResourcePackageRequest"/></param>
        /// <returns><see cref="InquirePriceCreateModelRouterResourcePackageResponse"/></returns>
        public InquirePriceCreateModelRouterResourcePackageResponse InquirePriceCreateModelRouterResourcePackageSync(InquirePriceCreateModelRouterResourcePackageRequest req)
        {
            return InternalRequestAsync<InquirePriceCreateModelRouterResourcePackageResponse>(req, "InquirePriceCreateModelRouterResourcePackage")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询退还模型路由资源包的价格。非有效状态或者设置了自动续订且自动续订已生效的资源包不允许退款。
        /// </summary>
        /// <param name="req"><see cref="InquirePriceRefundModelRouterResourcePackageRequest"/></param>
        /// <returns><see cref="InquirePriceRefundModelRouterResourcePackageResponse"/></returns>
        public Task<InquirePriceRefundModelRouterResourcePackageResponse> InquirePriceRefundModelRouterResourcePackage(InquirePriceRefundModelRouterResourcePackageRequest req)
        {
            return InternalRequestAsync<InquirePriceRefundModelRouterResourcePackageResponse>(req, "InquirePriceRefundModelRouterResourcePackage");
        }

        /// <summary>
        /// 查询退还模型路由资源包的价格。非有效状态或者设置了自动续订且自动续订已生效的资源包不允许退款。
        /// </summary>
        /// <param name="req"><see cref="InquirePriceRefundModelRouterResourcePackageRequest"/></param>
        /// <returns><see cref="InquirePriceRefundModelRouterResourcePackageResponse"/></returns>
        public InquirePriceRefundModelRouterResourcePackageResponse InquirePriceRefundModelRouterResourcePackageSync(InquirePriceRefundModelRouterResourcePackageRequest req)
        {
            return InternalRequestAsync<InquirePriceRefundModelRouterResourcePackageResponse>(req, "InquirePriceRefundModelRouterResourcePackage")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// InquiryPriceCreateLoadBalancer接口查询创建负载均衡的价格。
        /// </summary>
        /// <param name="req"><see cref="InquiryPriceCreateLoadBalancerRequest"/></param>
        /// <returns><see cref="InquiryPriceCreateLoadBalancerResponse"/></returns>
        public Task<InquiryPriceCreateLoadBalancerResponse> InquiryPriceCreateLoadBalancer(InquiryPriceCreateLoadBalancerRequest req)
        {
            return InternalRequestAsync<InquiryPriceCreateLoadBalancerResponse>(req, "InquiryPriceCreateLoadBalancer");
        }

        /// <summary>
        /// InquiryPriceCreateLoadBalancer接口查询创建负载均衡的价格。
        /// </summary>
        /// <param name="req"><see cref="InquiryPriceCreateLoadBalancerRequest"/></param>
        /// <returns><see cref="InquiryPriceCreateLoadBalancerResponse"/></returns>
        public InquiryPriceCreateLoadBalancerResponse InquiryPriceCreateLoadBalancerSync(InquiryPriceCreateLoadBalancerRequest req)
        {
            return InternalRequestAsync<InquiryPriceCreateLoadBalancerResponse>(req, "InquiryPriceCreateLoadBalancer")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// InquiryPriceModifyLoadBalancer接口修改负载均衡配置询价。
        /// </summary>
        /// <param name="req"><see cref="InquiryPriceModifyLoadBalancerRequest"/></param>
        /// <returns><see cref="InquiryPriceModifyLoadBalancerResponse"/></returns>
        public Task<InquiryPriceModifyLoadBalancerResponse> InquiryPriceModifyLoadBalancer(InquiryPriceModifyLoadBalancerRequest req)
        {
            return InternalRequestAsync<InquiryPriceModifyLoadBalancerResponse>(req, "InquiryPriceModifyLoadBalancer");
        }

        /// <summary>
        /// InquiryPriceModifyLoadBalancer接口修改负载均衡配置询价。
        /// </summary>
        /// <param name="req"><see cref="InquiryPriceModifyLoadBalancerRequest"/></param>
        /// <returns><see cref="InquiryPriceModifyLoadBalancerResponse"/></returns>
        public InquiryPriceModifyLoadBalancerResponse InquiryPriceModifyLoadBalancerSync(InquiryPriceModifyLoadBalancerRequest req)
        {
            return InternalRequestAsync<InquiryPriceModifyLoadBalancerResponse>(req, "InquiryPriceModifyLoadBalancer")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// InquiryPriceRefundLoadBalancer接口查询负载均衡退费价格，只支持预付费类型的负载均衡实例。
        /// </summary>
        /// <param name="req"><see cref="InquiryPriceRefundLoadBalancerRequest"/></param>
        /// <returns><see cref="InquiryPriceRefundLoadBalancerResponse"/></returns>
        public Task<InquiryPriceRefundLoadBalancerResponse> InquiryPriceRefundLoadBalancer(InquiryPriceRefundLoadBalancerRequest req)
        {
            return InternalRequestAsync<InquiryPriceRefundLoadBalancerResponse>(req, "InquiryPriceRefundLoadBalancer");
        }

        /// <summary>
        /// InquiryPriceRefundLoadBalancer接口查询负载均衡退费价格，只支持预付费类型的负载均衡实例。
        /// </summary>
        /// <param name="req"><see cref="InquiryPriceRefundLoadBalancerRequest"/></param>
        /// <returns><see cref="InquiryPriceRefundLoadBalancerResponse"/></returns>
        public InquiryPriceRefundLoadBalancerResponse InquiryPriceRefundLoadBalancerSync(InquiryPriceRefundLoadBalancerRequest req)
        {
            return InternalRequestAsync<InquiryPriceRefundLoadBalancerResponse>(req, "InquiryPriceRefundLoadBalancer")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// InquiryPriceRenewLoadBalancer接口查询对负载均衡续费的价格，只支持预付费负载均衡续费。
        /// </summary>
        /// <param name="req"><see cref="InquiryPriceRenewLoadBalancerRequest"/></param>
        /// <returns><see cref="InquiryPriceRenewLoadBalancerResponse"/></returns>
        public Task<InquiryPriceRenewLoadBalancerResponse> InquiryPriceRenewLoadBalancer(InquiryPriceRenewLoadBalancerRequest req)
        {
            return InternalRequestAsync<InquiryPriceRenewLoadBalancerResponse>(req, "InquiryPriceRenewLoadBalancer");
        }

        /// <summary>
        /// InquiryPriceRenewLoadBalancer接口查询对负载均衡续费的价格，只支持预付费负载均衡续费。
        /// </summary>
        /// <param name="req"><see cref="InquiryPriceRenewLoadBalancerRequest"/></param>
        /// <returns><see cref="InquiryPriceRenewLoadBalancerResponse"/></returns>
        public InquiryPriceRenewLoadBalancerResponse InquiryPriceRenewLoadBalancerSync(InquiryPriceRenewLoadBalancerRequest req)
        {
            return InternalRequestAsync<InquiryPriceRenewLoadBalancerResponse>(req, "InquiryPriceRenewLoadBalancer")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 用户手动配置原访问地址和重定向地址，系统自动将原访问地址的请求重定向至对应路径的目的地址。同一域名下可以配置多条路径作为重定向策略，实现http/https之间请求的自动跳转。设置重定向时，需满足如下约束条件：若A已经重定向至B，则A不能再重定向至C（除非先删除老的重定向关系，再建立新的重定向关系），B不能重定向至任何其它地址。
        /// 本接口为异步接口，本接口返回成功后需以返回的RequestID为入参，调用DescribeTaskStatus接口查询本次任务是否成功。
        /// </summary>
        /// <param name="req"><see cref="ManualRewriteRequest"/></param>
        /// <returns><see cref="ManualRewriteResponse"/></returns>
        public Task<ManualRewriteResponse> ManualRewrite(ManualRewriteRequest req)
        {
            return InternalRequestAsync<ManualRewriteResponse>(req, "ManualRewrite");
        }

        /// <summary>
        /// 用户手动配置原访问地址和重定向地址，系统自动将原访问地址的请求重定向至对应路径的目的地址。同一域名下可以配置多条路径作为重定向策略，实现http/https之间请求的自动跳转。设置重定向时，需满足如下约束条件：若A已经重定向至B，则A不能再重定向至C（除非先删除老的重定向关系，再建立新的重定向关系），B不能重定向至任何其它地址。
        /// 本接口为异步接口，本接口返回成功后需以返回的RequestID为入参，调用DescribeTaskStatus接口查询本次任务是否成功。
        /// </summary>
        /// <param name="req"><see cref="ManualRewriteRequest"/></param>
        /// <returns><see cref="ManualRewriteResponse"/></returns>
        public ManualRewriteResponse ManualRewriteSync(ManualRewriteRequest req)
        {
            return InternalRequestAsync<ManualRewriteResponse>(req, "ManualRewrite")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口将传统型负载均衡迁移成(原应用型)负载均衡
        /// 本接口为异步接口，接口成功返回后，可使用 DescribeLoadBalancers 接口查询负载均衡实例的状态（如创建中、正常），以确定是否创建成功。
        /// </summary>
        /// <param name="req"><see cref="MigrateClassicalLoadBalancersRequest"/></param>
        /// <returns><see cref="MigrateClassicalLoadBalancersResponse"/></returns>
        public Task<MigrateClassicalLoadBalancersResponse> MigrateClassicalLoadBalancers(MigrateClassicalLoadBalancersRequest req)
        {
            return InternalRequestAsync<MigrateClassicalLoadBalancersResponse>(req, "MigrateClassicalLoadBalancers");
        }

        /// <summary>
        /// 本接口将传统型负载均衡迁移成(原应用型)负载均衡
        /// 本接口为异步接口，接口成功返回后，可使用 DescribeLoadBalancers 接口查询负载均衡实例的状态（如创建中、正常），以确定是否创建成功。
        /// </summary>
        /// <param name="req"><see cref="MigrateClassicalLoadBalancersRequest"/></param>
        /// <returns><see cref="MigrateClassicalLoadBalancersResponse"/></returns>
        public MigrateClassicalLoadBalancersResponse MigrateClassicalLoadBalancersSync(MigrateClassicalLoadBalancersRequest req)
        {
            return InternalRequestAsync<MigrateClassicalLoadBalancersResponse>(req, "MigrateClassicalLoadBalancers")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改负载均衡的IP（client IP）封禁黑名单列表，一个转发规则最多支持封禁 2000000 个IP，及黑名单容量为 2000000。
        /// （接口灰度中，如需使用请提工单）
        /// </summary>
        /// <param name="req"><see cref="ModifyBlockIPListRequest"/></param>
        /// <returns><see cref="ModifyBlockIPListResponse"/></returns>
        public Task<ModifyBlockIPListResponse> ModifyBlockIPList(ModifyBlockIPListRequest req)
        {
            return InternalRequestAsync<ModifyBlockIPListResponse>(req, "ModifyBlockIPList");
        }

        /// <summary>
        /// 修改负载均衡的IP（client IP）封禁黑名单列表，一个转发规则最多支持封禁 2000000 个IP，及黑名单容量为 2000000。
        /// （接口灰度中，如需使用请提工单）
        /// </summary>
        /// <param name="req"><see cref="ModifyBlockIPListRequest"/></param>
        /// <returns><see cref="ModifyBlockIPListResponse"/></returns>
        public ModifyBlockIPListResponse ModifyBlockIPListSync(ModifyBlockIPListRequest req)
        {
            return InternalRequestAsync<ModifyBlockIPListResponse>(req, "ModifyBlockIPList")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改Budget属性。BudgetConfigs最多支持1d、7d、30d三个刷新周期各一个；BudgetResetAt不支持作为入参设置，由系统自动维护。修改请求提交后，可通过DescribeBudgets查询状态。
        /// </summary>
        /// <param name="req"><see cref="ModifyBudgetAttributesRequest"/></param>
        /// <returns><see cref="ModifyBudgetAttributesResponse"/></returns>
        public Task<ModifyBudgetAttributesResponse> ModifyBudgetAttributes(ModifyBudgetAttributesRequest req)
        {
            return InternalRequestAsync<ModifyBudgetAttributesResponse>(req, "ModifyBudgetAttributes");
        }

        /// <summary>
        /// 修改Budget属性。BudgetConfigs最多支持1d、7d、30d三个刷新周期各一个；BudgetResetAt不支持作为入参设置，由系统自动维护。修改请求提交后，可通过DescribeBudgets查询状态。
        /// </summary>
        /// <param name="req"><see cref="ModifyBudgetAttributesRequest"/></param>
        /// <returns><see cref="ModifyBudgetAttributesResponse"/></returns>
        public ModifyBudgetAttributesResponse ModifyBudgetAttributesSync(ModifyBudgetAttributesRequest req)
        {
            return InternalRequestAsync<ModifyBudgetAttributesResponse>(req, "ModifyBudgetAttributes")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// ModifyDomain接口用来修改负载均衡七层监听器下的域名。
        /// 本接口为异步接口，本接口返回成功后需以返回的RequestID为入参，调用 [DescribeTaskStatus](https://cloud.tencent.com/document/product/214/30683) 接口查询本次任务是否成功。
        /// </summary>
        /// <param name="req"><see cref="ModifyDomainRequest"/></param>
        /// <returns><see cref="ModifyDomainResponse"/></returns>
        public Task<ModifyDomainResponse> ModifyDomain(ModifyDomainRequest req)
        {
            return InternalRequestAsync<ModifyDomainResponse>(req, "ModifyDomain");
        }

        /// <summary>
        /// ModifyDomain接口用来修改负载均衡七层监听器下的域名。
        /// 本接口为异步接口，本接口返回成功后需以返回的RequestID为入参，调用 [DescribeTaskStatus](https://cloud.tencent.com/document/product/214/30683) 接口查询本次任务是否成功。
        /// </summary>
        /// <param name="req"><see cref="ModifyDomainRequest"/></param>
        /// <returns><see cref="ModifyDomainResponse"/></returns>
        public ModifyDomainResponse ModifyDomainSync(ModifyDomainRequest req)
        {
            return InternalRequestAsync<ModifyDomainResponse>(req, "ModifyDomain")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// ModifyDomainAttributes接口用于修改负载均衡7层监听器转发规则的域名级别属性，如修改域名、修改DefaultServer、开启/关闭Http2、修改证书
        /// 本接口为异步接口，本接口返回成功后，需以返回的RequestId为入参，调用 [DescribeTaskStatus](https://cloud.tencent.com/document/product/214/30683) 接口查询本次任务是否成功。
        /// </summary>
        /// <param name="req"><see cref="ModifyDomainAttributesRequest"/></param>
        /// <returns><see cref="ModifyDomainAttributesResponse"/></returns>
        public Task<ModifyDomainAttributesResponse> ModifyDomainAttributes(ModifyDomainAttributesRequest req)
        {
            return InternalRequestAsync<ModifyDomainAttributesResponse>(req, "ModifyDomainAttributes");
        }

        /// <summary>
        /// ModifyDomainAttributes接口用于修改负载均衡7层监听器转发规则的域名级别属性，如修改域名、修改DefaultServer、开启/关闭Http2、修改证书
        /// 本接口为异步接口，本接口返回成功后，需以返回的RequestId为入参，调用 [DescribeTaskStatus](https://cloud.tencent.com/document/product/214/30683) 接口查询本次任务是否成功。
        /// </summary>
        /// <param name="req"><see cref="ModifyDomainAttributesRequest"/></param>
        /// <returns><see cref="ModifyDomainAttributesResponse"/></returns>
        public ModifyDomainAttributesResponse ModifyDomainAttributesSync(ModifyDomainAttributesRequest req)
        {
            return InternalRequestAsync<ModifyDomainAttributesResponse>(req, "ModifyDomainAttributes")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改负载均衡转发规则上所绑定的云函数。
        /// 限制说明：
        /// - 仅支持绑定“Event 函数”类型的云函数。
        /// </summary>
        /// <param name="req"><see cref="ModifyFunctionTargetsRequest"/></param>
        /// <returns><see cref="ModifyFunctionTargetsResponse"/></returns>
        public Task<ModifyFunctionTargetsResponse> ModifyFunctionTargets(ModifyFunctionTargetsRequest req)
        {
            return InternalRequestAsync<ModifyFunctionTargetsResponse>(req, "ModifyFunctionTargets");
        }

        /// <summary>
        /// 修改负载均衡转发规则上所绑定的云函数。
        /// 限制说明：
        /// - 仅支持绑定“Event 函数”类型的云函数。
        /// </summary>
        /// <param name="req"><see cref="ModifyFunctionTargetsRequest"/></param>
        /// <returns><see cref="ModifyFunctionTargetsResponse"/></returns>
        public ModifyFunctionTargetsResponse ModifyFunctionTargetsSync(ModifyFunctionTargetsRequest req)
        {
            return InternalRequestAsync<ModifyFunctionTargetsResponse>(req, "ModifyFunctionTargets")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改意图路由（Intent Router）的属性，支持修改路由名称（RouteName）和分层配置（Tiers）。
        /// RouteName和Tiers均为选填，至少传入一个。Tiers为全量替换（非增量）。
        /// </summary>
        /// <param name="req"><see cref="ModifyIntentRouterAttributeRequest"/></param>
        /// <returns><see cref="ModifyIntentRouterAttributeResponse"/></returns>
        public Task<ModifyIntentRouterAttributeResponse> ModifyIntentRouterAttribute(ModifyIntentRouterAttributeRequest req)
        {
            return InternalRequestAsync<ModifyIntentRouterAttributeResponse>(req, "ModifyIntentRouterAttribute");
        }

        /// <summary>
        /// 修改意图路由（Intent Router）的属性，支持修改路由名称（RouteName）和分层配置（Tiers）。
        /// RouteName和Tiers均为选填，至少传入一个。Tiers为全量替换（非增量）。
        /// </summary>
        /// <param name="req"><see cref="ModifyIntentRouterAttributeRequest"/></param>
        /// <returns><see cref="ModifyIntentRouterAttributeResponse"/></returns>
        public ModifyIntentRouterAttributeResponse ModifyIntentRouterAttributeSync(ModifyIntentRouterAttributeRequest req)
        {
            return InternalRequestAsync<ModifyIntentRouterAttributeResponse>(req, "ModifyIntentRouterAttribute")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改 API Key 的属性
        /// </summary>
        /// <param name="req"><see cref="ModifyKeyAttributesRequest"/></param>
        /// <returns><see cref="ModifyKeyAttributesResponse"/></returns>
        public Task<ModifyKeyAttributesResponse> ModifyKeyAttributes(ModifyKeyAttributesRequest req)
        {
            return InternalRequestAsync<ModifyKeyAttributesResponse>(req, "ModifyKeyAttributes");
        }

        /// <summary>
        /// 修改 API Key 的属性
        /// </summary>
        /// <param name="req"><see cref="ModifyKeyAttributesRequest"/></param>
        /// <returns><see cref="ModifyKeyAttributesResponse"/></returns>
        public ModifyKeyAttributesResponse ModifyKeyAttributesSync(ModifyKeyAttributesRequest req)
        {
            return InternalRequestAsync<ModifyKeyAttributesResponse>(req, "ModifyKeyAttributes")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 禁用/启用Key
        /// </summary>
        /// <param name="req"><see cref="ModifyKeysBlockStatusRequest"/></param>
        /// <returns><see cref="ModifyKeysBlockStatusResponse"/></returns>
        public Task<ModifyKeysBlockStatusResponse> ModifyKeysBlockStatus(ModifyKeysBlockStatusRequest req)
        {
            return InternalRequestAsync<ModifyKeysBlockStatusResponse>(req, "ModifyKeysBlockStatus");
        }

        /// <summary>
        /// 禁用/启用Key
        /// </summary>
        /// <param name="req"><see cref="ModifyKeysBlockStatusRequest"/></param>
        /// <returns><see cref="ModifyKeysBlockStatusResponse"/></returns>
        public ModifyKeysBlockStatusResponse ModifyKeysBlockStatusSync(ModifyKeysBlockStatusRequest req)
        {
            return InternalRequestAsync<ModifyKeysBlockStatusResponse>(req, "ModifyKeysBlockStatus")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 批量变更 Key 的用户组归属：UserGroupId 传真实用户组ID表示批量入组/跨组移动，传 ugrp-ungrouped 表示批量移出到未分组。变更为异步操作，可凭返回的 RequestId 调用 DescribeAsyncJobs 查询进度。
        /// </summary>
        /// <param name="req"><see cref="ModifyKeysUserGroupRequest"/></param>
        /// <returns><see cref="ModifyKeysUserGroupResponse"/></returns>
        public Task<ModifyKeysUserGroupResponse> ModifyKeysUserGroup(ModifyKeysUserGroupRequest req)
        {
            return InternalRequestAsync<ModifyKeysUserGroupResponse>(req, "ModifyKeysUserGroup");
        }

        /// <summary>
        /// 批量变更 Key 的用户组归属：UserGroupId 传真实用户组ID表示批量入组/跨组移动，传 ugrp-ungrouped 表示批量移出到未分组。变更为异步操作，可凭返回的 RequestId 调用 DescribeAsyncJobs 查询进度。
        /// </summary>
        /// <param name="req"><see cref="ModifyKeysUserGroupRequest"/></param>
        /// <returns><see cref="ModifyKeysUserGroupResponse"/></returns>
        public ModifyKeysUserGroupResponse ModifyKeysUserGroupSync(ModifyKeysUserGroupRequest req)
        {
            return InternalRequestAsync<ModifyKeysUserGroupResponse>(req, "ModifyKeysUserGroup")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// ModifyListener接口用来修改负载均衡监听器的属性，包括监听器名称、健康检查参数、证书信息、转发策略等。本接口不支持传统型负载均衡。
        /// 本接口为异步接口，本接口返回成功后需以返回的RequestID为入参，调用 [DescribeTaskStatus](https://cloud.tencent.com/document/product/214/30683) 接口查询本次任务是否成功。
        /// </summary>
        /// <param name="req"><see cref="ModifyListenerRequest"/></param>
        /// <returns><see cref="ModifyListenerResponse"/></returns>
        public Task<ModifyListenerResponse> ModifyListener(ModifyListenerRequest req)
        {
            return InternalRequestAsync<ModifyListenerResponse>(req, "ModifyListener");
        }

        /// <summary>
        /// ModifyListener接口用来修改负载均衡监听器的属性，包括监听器名称、健康检查参数、证书信息、转发策略等。本接口不支持传统型负载均衡。
        /// 本接口为异步接口，本接口返回成功后需以返回的RequestID为入参，调用 [DescribeTaskStatus](https://cloud.tencent.com/document/product/214/30683) 接口查询本次任务是否成功。
        /// </summary>
        /// <param name="req"><see cref="ModifyListenerRequest"/></param>
        /// <returns><see cref="ModifyListenerResponse"/></returns>
        public ModifyListenerResponse ModifyListenerSync(ModifyListenerRequest req)
        {
            return InternalRequestAsync<ModifyListenerResponse>(req, "ModifyListener")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改负载均衡实例的属性。支持修改负载均衡实例的名称、设置负载均衡的跨域属性。
        /// 注意：非带宽上移用户的 CLB 实例必须加入带宽包才可以设置跨域属性。修改网络计费模式请到控制台操作。
        /// 本接口为异步接口，接口返回成功后，需以得到的 RequestID 为入参，调用 [DescribeTaskStatus](https://cloud.tencent.com/document/product/214/30683) 接口查询本次任务是否成功。
        /// </summary>
        /// <param name="req"><see cref="ModifyLoadBalancerAttributesRequest"/></param>
        /// <returns><see cref="ModifyLoadBalancerAttributesResponse"/></returns>
        public Task<ModifyLoadBalancerAttributesResponse> ModifyLoadBalancerAttributes(ModifyLoadBalancerAttributesRequest req)
        {
            return InternalRequestAsync<ModifyLoadBalancerAttributesResponse>(req, "ModifyLoadBalancerAttributes");
        }

        /// <summary>
        /// 修改负载均衡实例的属性。支持修改负载均衡实例的名称、设置负载均衡的跨域属性。
        /// 注意：非带宽上移用户的 CLB 实例必须加入带宽包才可以设置跨域属性。修改网络计费模式请到控制台操作。
        /// 本接口为异步接口，接口返回成功后，需以得到的 RequestID 为入参，调用 [DescribeTaskStatus](https://cloud.tencent.com/document/product/214/30683) 接口查询本次任务是否成功。
        /// </summary>
        /// <param name="req"><see cref="ModifyLoadBalancerAttributesRequest"/></param>
        /// <returns><see cref="ModifyLoadBalancerAttributesResponse"/></returns>
        public ModifyLoadBalancerAttributesResponse ModifyLoadBalancerAttributesSync(ModifyLoadBalancerAttributesRequest req)
        {
            return InternalRequestAsync<ModifyLoadBalancerAttributesResponse>(req, "ModifyLoadBalancerAttributes")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改IPv6FullChain负载均衡7层监听器支持混绑IPv4/IPv6目标特性。
        /// </summary>
        /// <param name="req"><see cref="ModifyLoadBalancerMixIpTargetRequest"/></param>
        /// <returns><see cref="ModifyLoadBalancerMixIpTargetResponse"/></returns>
        public Task<ModifyLoadBalancerMixIpTargetResponse> ModifyLoadBalancerMixIpTarget(ModifyLoadBalancerMixIpTargetRequest req)
        {
            return InternalRequestAsync<ModifyLoadBalancerMixIpTargetResponse>(req, "ModifyLoadBalancerMixIpTarget");
        }

        /// <summary>
        /// 修改IPv6FullChain负载均衡7层监听器支持混绑IPv4/IPv6目标特性。
        /// </summary>
        /// <param name="req"><see cref="ModifyLoadBalancerMixIpTargetRequest"/></param>
        /// <returns><see cref="ModifyLoadBalancerMixIpTargetResponse"/></returns>
        public ModifyLoadBalancerMixIpTargetResponse ModifyLoadBalancerMixIpTargetSync(ModifyLoadBalancerMixIpTargetRequest req)
        {
            return InternalRequestAsync<ModifyLoadBalancerMixIpTargetResponse>(req, "ModifyLoadBalancerMixIpTarget")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（ModifyLoadBalancerSla）用于调整按量计费模式实例的性能容量型规格，如共享型升级性能容量型，性能容量型实例规格调整。<br/>
        /// 限制条件：
        /// - 共享型升级为性能容量型实例后，不支持再回退到共享型实例。
        /// - 传统型负载均衡实例不支持升级为性能容量型实例。
        /// 
        /// 本接口为异步接口，本接口返回成功后需以返回的RequestID为入参，调用 [DescribeTaskStatus](https://cloud.tencent.com/document/product/214/30683) 接口查询本次任务是否成功。
        /// </summary>
        /// <param name="req"><see cref="ModifyLoadBalancerSlaRequest"/></param>
        /// <returns><see cref="ModifyLoadBalancerSlaResponse"/></returns>
        public Task<ModifyLoadBalancerSlaResponse> ModifyLoadBalancerSla(ModifyLoadBalancerSlaRequest req)
        {
            return InternalRequestAsync<ModifyLoadBalancerSlaResponse>(req, "ModifyLoadBalancerSla");
        }

        /// <summary>
        /// 本接口（ModifyLoadBalancerSla）用于调整按量计费模式实例的性能容量型规格，如共享型升级性能容量型，性能容量型实例规格调整。<br/>
        /// 限制条件：
        /// - 共享型升级为性能容量型实例后，不支持再回退到共享型实例。
        /// - 传统型负载均衡实例不支持升级为性能容量型实例。
        /// 
        /// 本接口为异步接口，本接口返回成功后需以返回的RequestID为入参，调用 [DescribeTaskStatus](https://cloud.tencent.com/document/product/214/30683) 接口查询本次任务是否成功。
        /// </summary>
        /// <param name="req"><see cref="ModifyLoadBalancerSlaRequest"/></param>
        /// <returns><see cref="ModifyLoadBalancerSlaResponse"/></returns>
        public ModifyLoadBalancerSlaResponse ModifyLoadBalancerSlaSync(ModifyLoadBalancerSlaRequest req)
        {
            return InternalRequestAsync<ModifyLoadBalancerSlaResponse>(req, "ModifyLoadBalancerSla")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改一个或多个负载均衡实例所属项目。
        /// </summary>
        /// <param name="req"><see cref="ModifyLoadBalancersProjectRequest"/></param>
        /// <returns><see cref="ModifyLoadBalancersProjectResponse"/></returns>
        public Task<ModifyLoadBalancersProjectResponse> ModifyLoadBalancersProject(ModifyLoadBalancersProjectRequest req)
        {
            return InternalRequestAsync<ModifyLoadBalancersProjectResponse>(req, "ModifyLoadBalancersProject");
        }

        /// <summary>
        /// 修改一个或多个负载均衡实例所属项目。
        /// </summary>
        /// <param name="req"><see cref="ModifyLoadBalancersProjectRequest"/></param>
        /// <returns><see cref="ModifyLoadBalancersProjectResponse"/></returns>
        public ModifyLoadBalancersProjectResponse ModifyLoadBalancersProjectSync(ModifyLoadBalancersProjectRequest req)
        {
            return InternalRequestAsync<ModifyLoadBalancersProjectResponse>(req, "ModifyLoadBalancersProject")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 批量修改模型别名属性。本期支持批量修改模型别名的 Coefficient 配置。接口为异步接口，提交成功后返回 RequestId。
        /// </summary>
        /// <param name="req"><see cref="ModifyModelAliasAttributesRequest"/></param>
        /// <returns><see cref="ModifyModelAliasAttributesResponse"/></returns>
        public Task<ModifyModelAliasAttributesResponse> ModifyModelAliasAttributes(ModifyModelAliasAttributesRequest req)
        {
            return InternalRequestAsync<ModifyModelAliasAttributesResponse>(req, "ModifyModelAliasAttributes");
        }

        /// <summary>
        /// 批量修改模型别名属性。本期支持批量修改模型别名的 Coefficient 配置。接口为异步接口，提交成功后返回 RequestId。
        /// </summary>
        /// <param name="req"><see cref="ModifyModelAliasAttributesRequest"/></param>
        /// <returns><see cref="ModifyModelAliasAttributesResponse"/></returns>
        public ModifyModelAliasAttributesResponse ModifyModelAliasAttributesSync(ModifyModelAliasAttributesRequest req)
        {
            return InternalRequestAsync<ModifyModelAliasAttributesResponse>(req, "ModifyModelAliasAttributes")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改BYOK的属性，包含：自定义名字
        /// </summary>
        /// <param name="req"><see cref="ModifyModelAttributesRequest"/></param>
        /// <returns><see cref="ModifyModelAttributesResponse"/></returns>
        public Task<ModifyModelAttributesResponse> ModifyModelAttributes(ModifyModelAttributesRequest req)
        {
            return InternalRequestAsync<ModifyModelAttributesResponse>(req, "ModifyModelAttributes");
        }

        /// <summary>
        /// 修改BYOK的属性，包含：自定义名字
        /// </summary>
        /// <param name="req"><see cref="ModifyModelAttributesRequest"/></param>
        /// <returns><see cref="ModifyModelAttributesResponse"/></returns>
        public ModifyModelAttributesResponse ModifyModelAttributesSync(ModifyModelAttributesRequest req)
        {
            return InternalRequestAsync<ModifyModelAttributesResponse>(req, "ModifyModelAttributes")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改模型路由属性。支持修改实例名称、限速配置、路由配置，以及替换企业型实例 HTTPS 服务端点绑定的证书（CertId）。每次调用至少传入一个待修改的属性字段，未传入的字段保持原值不变。其中证书替换在请求内同步完成，成功返回即已生效；其余属性修改异步生效，可通过 DescribeModelRouterDetail 接口查询修改结果。
        /// </summary>
        /// <param name="req"><see cref="ModifyModelRouterAttributesRequest"/></param>
        /// <returns><see cref="ModifyModelRouterAttributesResponse"/></returns>
        public Task<ModifyModelRouterAttributesResponse> ModifyModelRouterAttributes(ModifyModelRouterAttributesRequest req)
        {
            return InternalRequestAsync<ModifyModelRouterAttributesResponse>(req, "ModifyModelRouterAttributes");
        }

        /// <summary>
        /// 修改模型路由属性。支持修改实例名称、限速配置、路由配置，以及替换企业型实例 HTTPS 服务端点绑定的证书（CertId）。每次调用至少传入一个待修改的属性字段，未传入的字段保持原值不变。其中证书替换在请求内同步完成，成功返回即已生效；其余属性修改异步生效，可通过 DescribeModelRouterDetail 接口查询修改结果。
        /// </summary>
        /// <param name="req"><see cref="ModifyModelRouterAttributesRequest"/></param>
        /// <returns><see cref="ModifyModelRouterAttributesResponse"/></returns>
        public ModifyModelRouterAttributesResponse ModifyModelRouterAttributesSync(ModifyModelRouterAttributesRequest req)
        {
            return InternalRequestAsync<ModifyModelRouterAttributesResponse>(req, "ModifyModelRouterAttributes")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改模型路由实例已关联的 Guardrail 防护配置。调用时需要指定已有的 GuardrailId，并在 Type 为 WAF 时传入 InstanceId 和 ServiceId；InputCheckDepth 为选填字段，未传时沿用当前已关联 Guardrail 的取值。修改成功后，GuardrailId 保持不变。
        /// 
        /// 本接口为异步接口。接口返回成功表示请求已受理，可使用返回的 RequestId 调用 DescribeAsyncJobs 查询任务执行结果；修改完成后，可调用 DescribeModelRouterGuardrails 查询最新防护配置。
        /// 
        /// 当前每个模型路由实例最多关联 1 个 Guardrail。
        /// </summary>
        /// <param name="req"><see cref="ModifyModelRouterGuardrailsRequest"/></param>
        /// <returns><see cref="ModifyModelRouterGuardrailsResponse"/></returns>
        public Task<ModifyModelRouterGuardrailsResponse> ModifyModelRouterGuardrails(ModifyModelRouterGuardrailsRequest req)
        {
            return InternalRequestAsync<ModifyModelRouterGuardrailsResponse>(req, "ModifyModelRouterGuardrails");
        }

        /// <summary>
        /// 修改模型路由实例已关联的 Guardrail 防护配置。调用时需要指定已有的 GuardrailId，并在 Type 为 WAF 时传入 InstanceId 和 ServiceId；InputCheckDepth 为选填字段，未传时沿用当前已关联 Guardrail 的取值。修改成功后，GuardrailId 保持不变。
        /// 
        /// 本接口为异步接口。接口返回成功表示请求已受理，可使用返回的 RequestId 调用 DescribeAsyncJobs 查询任务执行结果；修改完成后，可调用 DescribeModelRouterGuardrails 查询最新防护配置。
        /// 
        /// 当前每个模型路由实例最多关联 1 个 Guardrail。
        /// </summary>
        /// <param name="req"><see cref="ModifyModelRouterGuardrailsRequest"/></param>
        /// <returns><see cref="ModifyModelRouterGuardrailsResponse"/></returns>
        public ModifyModelRouterGuardrailsResponse ModifyModelRouterGuardrailsSync(ModifyModelRouterGuardrailsRequest req)
        {
            return InternalRequestAsync<ModifyModelRouterGuardrailsResponse>(req, "ModifyModelRouterGuardrails")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改模型路由实例关联的安全组
        /// </summary>
        /// <param name="req"><see cref="ModifyModelRouterSecurityGroupsRequest"/></param>
        /// <returns><see cref="ModifyModelRouterSecurityGroupsResponse"/></returns>
        public Task<ModifyModelRouterSecurityGroupsResponse> ModifyModelRouterSecurityGroups(ModifyModelRouterSecurityGroupsRequest req)
        {
            return InternalRequestAsync<ModifyModelRouterSecurityGroupsResponse>(req, "ModifyModelRouterSecurityGroups");
        }

        /// <summary>
        /// 修改模型路由实例关联的安全组
        /// </summary>
        /// <param name="req"><see cref="ModifyModelRouterSecurityGroupsRequest"/></param>
        /// <returns><see cref="ModifyModelRouterSecurityGroupsResponse"/></returns>
        public ModifyModelRouterSecurityGroupsResponse ModifyModelRouterSecurityGroupsSync(ModifyModelRouterSecurityGroupsRequest req)
        {
            return InternalRequestAsync<ModifyModelRouterSecurityGroupsResponse>(req, "ModifyModelRouterSecurityGroups")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// ModifyRule 接口用来修改负载均衡七层监听器下的转发规则的各项属性，包括转发路径、健康检查属性、转发策略等。
        /// 本接口为异步接口，本接口返回成功后需以返回的RequestID为入参，调用 [DescribeTaskStatus](https://cloud.tencent.com/document/product/214/30683) 接口查询本次任务是否成功。
        /// </summary>
        /// <param name="req"><see cref="ModifyRuleRequest"/></param>
        /// <returns><see cref="ModifyRuleResponse"/></returns>
        public Task<ModifyRuleResponse> ModifyRule(ModifyRuleRequest req)
        {
            return InternalRequestAsync<ModifyRuleResponse>(req, "ModifyRule");
        }

        /// <summary>
        /// ModifyRule 接口用来修改负载均衡七层监听器下的转发规则的各项属性，包括转发路径、健康检查属性、转发策略等。
        /// 本接口为异步接口，本接口返回成功后需以返回的RequestID为入参，调用 [DescribeTaskStatus](https://cloud.tencent.com/document/product/214/30683) 接口查询本次任务是否成功。
        /// </summary>
        /// <param name="req"><see cref="ModifyRuleRequest"/></param>
        /// <returns><see cref="ModifyRuleResponse"/></returns>
        public ModifyRuleResponse ModifyRuleSync(ModifyRuleRequest req)
        {
            return InternalRequestAsync<ModifyRuleResponse>(req, "ModifyRule")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改byok实例下指定模型的属性。该接口为异步接口，可使用DescribeAsyncJobs根据requestId查询异步任务的进度。
        /// </summary>
        /// <param name="req"><see cref="ModifyServiceProviderModelAttributesRequest"/></param>
        /// <returns><see cref="ModifyServiceProviderModelAttributesResponse"/></returns>
        public Task<ModifyServiceProviderModelAttributesResponse> ModifyServiceProviderModelAttributes(ModifyServiceProviderModelAttributesRequest req)
        {
            return InternalRequestAsync<ModifyServiceProviderModelAttributesResponse>(req, "ModifyServiceProviderModelAttributes");
        }

        /// <summary>
        /// 修改byok实例下指定模型的属性。该接口为异步接口，可使用DescribeAsyncJobs根据requestId查询异步任务的进度。
        /// </summary>
        /// <param name="req"><see cref="ModifyServiceProviderModelAttributesRequest"/></param>
        /// <returns><see cref="ModifyServiceProviderModelAttributesResponse"/></returns>
        public ModifyServiceProviderModelAttributesResponse ModifyServiceProviderModelAttributesSync(ModifyServiceProviderModelAttributesRequest req)
        {
            return InternalRequestAsync<ModifyServiceProviderModelAttributesResponse>(req, "ModifyServiceProviderModelAttributes")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改目标组的名称或者默认端口属性
        /// </summary>
        /// <param name="req"><see cref="ModifyTargetGroupAttributeRequest"/></param>
        /// <returns><see cref="ModifyTargetGroupAttributeResponse"/></returns>
        public Task<ModifyTargetGroupAttributeResponse> ModifyTargetGroupAttribute(ModifyTargetGroupAttributeRequest req)
        {
            return InternalRequestAsync<ModifyTargetGroupAttributeResponse>(req, "ModifyTargetGroupAttribute");
        }

        /// <summary>
        /// 修改目标组的名称或者默认端口属性
        /// </summary>
        /// <param name="req"><see cref="ModifyTargetGroupAttributeRequest"/></param>
        /// <returns><see cref="ModifyTargetGroupAttributeResponse"/></returns>
        public ModifyTargetGroupAttributeResponse ModifyTargetGroupAttributeSync(ModifyTargetGroupAttributeRequest req)
        {
            return InternalRequestAsync<ModifyTargetGroupAttributeResponse>(req, "ModifyTargetGroupAttribute")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 批量修改目标组服务器端口。
        /// 本接口为异步接口，本接口返回成功后需以返回的 RequestID 为入参，调用 DescribeTaskStatus 接口查询本次任务是否成功。
        /// </summary>
        /// <param name="req"><see cref="ModifyTargetGroupInstancesPortRequest"/></param>
        /// <returns><see cref="ModifyTargetGroupInstancesPortResponse"/></returns>
        public Task<ModifyTargetGroupInstancesPortResponse> ModifyTargetGroupInstancesPort(ModifyTargetGroupInstancesPortRequest req)
        {
            return InternalRequestAsync<ModifyTargetGroupInstancesPortResponse>(req, "ModifyTargetGroupInstancesPort");
        }

        /// <summary>
        /// 批量修改目标组服务器端口。
        /// 本接口为异步接口，本接口返回成功后需以返回的 RequestID 为入参，调用 DescribeTaskStatus 接口查询本次任务是否成功。
        /// </summary>
        /// <param name="req"><see cref="ModifyTargetGroupInstancesPortRequest"/></param>
        /// <returns><see cref="ModifyTargetGroupInstancesPortResponse"/></returns>
        public ModifyTargetGroupInstancesPortResponse ModifyTargetGroupInstancesPortSync(ModifyTargetGroupInstancesPortRequest req)
        {
            return InternalRequestAsync<ModifyTargetGroupInstancesPortResponse>(req, "ModifyTargetGroupInstancesPort")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 批量修改目标组的服务器权重。
        /// 本接口为异步接口，本接口返回成功后需以返回的 RequestID 为入参，调用 DescribeTaskStatus 接口查询本次任务是否成功。
        /// </summary>
        /// <param name="req"><see cref="ModifyTargetGroupInstancesWeightRequest"/></param>
        /// <returns><see cref="ModifyTargetGroupInstancesWeightResponse"/></returns>
        public Task<ModifyTargetGroupInstancesWeightResponse> ModifyTargetGroupInstancesWeight(ModifyTargetGroupInstancesWeightRequest req)
        {
            return InternalRequestAsync<ModifyTargetGroupInstancesWeightResponse>(req, "ModifyTargetGroupInstancesWeight");
        }

        /// <summary>
        /// 批量修改目标组的服务器权重。
        /// 本接口为异步接口，本接口返回成功后需以返回的 RequestID 为入参，调用 DescribeTaskStatus 接口查询本次任务是否成功。
        /// </summary>
        /// <param name="req"><see cref="ModifyTargetGroupInstancesWeightRequest"/></param>
        /// <returns><see cref="ModifyTargetGroupInstancesWeightResponse"/></returns>
        public ModifyTargetGroupInstancesWeightResponse ModifyTargetGroupInstancesWeightSync(ModifyTargetGroupInstancesWeightRequest req)
        {
            return InternalRequestAsync<ModifyTargetGroupInstancesWeightResponse>(req, "ModifyTargetGroupInstancesWeight")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// ModifyTargetPort接口用于修改监听器绑定的后端服务的端口。
        /// 本接口为异步接口，本接口返回成功后需以返回的RequestID为入参，调用DescribeTaskStatus接口查询本次任务是否成功。
        /// </summary>
        /// <param name="req"><see cref="ModifyTargetPortRequest"/></param>
        /// <returns><see cref="ModifyTargetPortResponse"/></returns>
        public Task<ModifyTargetPortResponse> ModifyTargetPort(ModifyTargetPortRequest req)
        {
            return InternalRequestAsync<ModifyTargetPortResponse>(req, "ModifyTargetPort");
        }

        /// <summary>
        /// ModifyTargetPort接口用于修改监听器绑定的后端服务的端口。
        /// 本接口为异步接口，本接口返回成功后需以返回的RequestID为入参，调用DescribeTaskStatus接口查询本次任务是否成功。
        /// </summary>
        /// <param name="req"><see cref="ModifyTargetPortRequest"/></param>
        /// <returns><see cref="ModifyTargetPortResponse"/></returns>
        public ModifyTargetPortResponse ModifyTargetPortSync(ModifyTargetPortRequest req)
        {
            return InternalRequestAsync<ModifyTargetPortResponse>(req, "ModifyTargetPort")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// ModifyTargetWeight 接口用于修改负载均衡绑定的后端服务的转发权重。
        /// 本接口为异步接口，本接口返回成功后需以返回的RequestID为入参，调用 [DescribeTaskStatus](https://cloud.tencent.com/document/product/214/30683) 接口查询本次任务是否成功。
        /// </summary>
        /// <param name="req"><see cref="ModifyTargetWeightRequest"/></param>
        /// <returns><see cref="ModifyTargetWeightResponse"/></returns>
        public Task<ModifyTargetWeightResponse> ModifyTargetWeight(ModifyTargetWeightRequest req)
        {
            return InternalRequestAsync<ModifyTargetWeightResponse>(req, "ModifyTargetWeight");
        }

        /// <summary>
        /// ModifyTargetWeight 接口用于修改负载均衡绑定的后端服务的转发权重。
        /// 本接口为异步接口，本接口返回成功后需以返回的RequestID为入参，调用 [DescribeTaskStatus](https://cloud.tencent.com/document/product/214/30683) 接口查询本次任务是否成功。
        /// </summary>
        /// <param name="req"><see cref="ModifyTargetWeightRequest"/></param>
        /// <returns><see cref="ModifyTargetWeightResponse"/></returns>
        public ModifyTargetWeightResponse ModifyTargetWeightSync(ModifyTargetWeightRequest req)
        {
            return InternalRequestAsync<ModifyTargetWeightResponse>(req, "ModifyTargetWeight")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改用户组的名称、模型白名单或关联预算。仅修改传入的字段；其中数组类字段（Models）传入即整体覆盖。BudgetId 传入即关联/替换该组预算（不支持解绑，解绑用 DisassociateBudget）。修改为异步操作，可凭返回的 RequestId 调用 DescribeAsyncJobs 查询进度。
        /// </summary>
        /// <param name="req"><see cref="ModifyUserGroupAttributesRequest"/></param>
        /// <returns><see cref="ModifyUserGroupAttributesResponse"/></returns>
        public Task<ModifyUserGroupAttributesResponse> ModifyUserGroupAttributes(ModifyUserGroupAttributesRequest req)
        {
            return InternalRequestAsync<ModifyUserGroupAttributesResponse>(req, "ModifyUserGroupAttributes");
        }

        /// <summary>
        /// 修改用户组的名称、模型白名单或关联预算。仅修改传入的字段；其中数组类字段（Models）传入即整体覆盖。BudgetId 传入即关联/替换该组预算（不支持解绑，解绑用 DisassociateBudget）。修改为异步操作，可凭返回的 RequestId 调用 DescribeAsyncJobs 查询进度。
        /// </summary>
        /// <param name="req"><see cref="ModifyUserGroupAttributesRequest"/></param>
        /// <returns><see cref="ModifyUserGroupAttributesResponse"/></returns>
        public ModifyUserGroupAttributesResponse ModifyUserGroupAttributesSync(ModifyUserGroupAttributesRequest req)
        {
            return InternalRequestAsync<ModifyUserGroupAttributesResponse>(req, "ModifyUserGroupAttributes")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 退还模型路由资源包，非有效状态或者设置了自动续订且自动续订已生效的资源包不允许退款。
        /// </summary>
        /// <param name="req"><see cref="RefundModelRouterResourcePackageRequest"/></param>
        /// <returns><see cref="RefundModelRouterResourcePackageResponse"/></returns>
        public Task<RefundModelRouterResourcePackageResponse> RefundModelRouterResourcePackage(RefundModelRouterResourcePackageRequest req)
        {
            return InternalRequestAsync<RefundModelRouterResourcePackageResponse>(req, "RefundModelRouterResourcePackage");
        }

        /// <summary>
        /// 退还模型路由资源包，非有效状态或者设置了自动续订且自动续订已生效的资源包不允许退款。
        /// </summary>
        /// <param name="req"><see cref="RefundModelRouterResourcePackageRequest"/></param>
        /// <returns><see cref="RefundModelRouterResourcePackageResponse"/></returns>
        public RefundModelRouterResourcePackageResponse RefundModelRouterResourcePackageSync(RefundModelRouterResourcePackageRequest req)
        {
            return InternalRequestAsync<RefundModelRouterResourcePackageResponse>(req, "RefundModelRouterResourcePackage")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 批量重新生成Key
        /// </summary>
        /// <param name="req"><see cref="RegenerateKeysRequest"/></param>
        /// <returns><see cref="RegenerateKeysResponse"/></returns>
        public Task<RegenerateKeysResponse> RegenerateKeys(RegenerateKeysRequest req)
        {
            return InternalRequestAsync<RegenerateKeysResponse>(req, "RegenerateKeys");
        }

        /// <summary>
        /// 批量重新生成Key
        /// </summary>
        /// <param name="req"><see cref="RegenerateKeysRequest"/></param>
        /// <returns><see cref="RegenerateKeysResponse"/></returns>
        public RegenerateKeysResponse RegenerateKeysSync(RegenerateKeysRequest req)
        {
            return InternalRequestAsync<RegenerateKeysResponse>(req, "RegenerateKeys")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// RegisterFunctionTargets 接口用来将一个云函数绑定到负载均衡的7层转发规则，在此之前您需要先行创建相关的7层监听器（HTTP、HTTPS）和转发规则。
        /// 本接口为异步接口，本接口返回成功后需以返回的RequestID为入参，调用DescribeTaskStatus接口查询本次任务是否成功。<br/>
        /// 限制说明：
        /// - 仅广州、深圳金融、上海、上海金融、北京、成都、中国香港、新加坡、东京、硅谷地域支持绑定 SCF。
        /// - 仅标准账户类型支持绑定 SCF，传统账户类型不支持。建议升级为标准账户类型，详情可参见 [账户类型升级说明](https://cloud.tencent.com/document/product/1199/49090)。 
        /// - 传统型负载均衡不支持绑定 SCF。
        /// - 基础网络类型不支持绑定 SCF。
        /// - CLB 默认支持绑定同地域下的所有 SCF，可支持跨 VPC 绑定 SCF，不支持跨地域绑定。
        /// - 目前仅 IPv4、IPv6 NAT64 版本的负载均衡支持绑定 SCF，IPv6 版本的暂不支持。
        /// - 仅七层（HTTP、HTTPS）监听器支持绑定 SCF，四层（TCP、UDP、TCP SSL）监听器和七层 QUIC 监听器不支持。
        /// - CLB 绑定 SCF 仅支持绑定“Event 函数”类型的云函数。
        /// - 一个转发规则只支持绑定一个云函数。
        /// </summary>
        /// <param name="req"><see cref="RegisterFunctionTargetsRequest"/></param>
        /// <returns><see cref="RegisterFunctionTargetsResponse"/></returns>
        public Task<RegisterFunctionTargetsResponse> RegisterFunctionTargets(RegisterFunctionTargetsRequest req)
        {
            return InternalRequestAsync<RegisterFunctionTargetsResponse>(req, "RegisterFunctionTargets");
        }

        /// <summary>
        /// RegisterFunctionTargets 接口用来将一个云函数绑定到负载均衡的7层转发规则，在此之前您需要先行创建相关的7层监听器（HTTP、HTTPS）和转发规则。
        /// 本接口为异步接口，本接口返回成功后需以返回的RequestID为入参，调用DescribeTaskStatus接口查询本次任务是否成功。<br/>
        /// 限制说明：
        /// - 仅广州、深圳金融、上海、上海金融、北京、成都、中国香港、新加坡、东京、硅谷地域支持绑定 SCF。
        /// - 仅标准账户类型支持绑定 SCF，传统账户类型不支持。建议升级为标准账户类型，详情可参见 [账户类型升级说明](https://cloud.tencent.com/document/product/1199/49090)。 
        /// - 传统型负载均衡不支持绑定 SCF。
        /// - 基础网络类型不支持绑定 SCF。
        /// - CLB 默认支持绑定同地域下的所有 SCF，可支持跨 VPC 绑定 SCF，不支持跨地域绑定。
        /// - 目前仅 IPv4、IPv6 NAT64 版本的负载均衡支持绑定 SCF，IPv6 版本的暂不支持。
        /// - 仅七层（HTTP、HTTPS）监听器支持绑定 SCF，四层（TCP、UDP、TCP SSL）监听器和七层 QUIC 监听器不支持。
        /// - CLB 绑定 SCF 仅支持绑定“Event 函数”类型的云函数。
        /// - 一个转发规则只支持绑定一个云函数。
        /// </summary>
        /// <param name="req"><see cref="RegisterFunctionTargetsRequest"/></param>
        /// <returns><see cref="RegisterFunctionTargetsResponse"/></returns>
        public RegisterFunctionTargetsResponse RegisterFunctionTargetsSync(RegisterFunctionTargetsRequest req)
        {
            return InternalRequestAsync<RegisterFunctionTargetsResponse>(req, "RegisterFunctionTargets")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 将模型关联到模型路由实例
        /// </summary>
        /// <param name="req"><see cref="RegisterModelsToServiceProviderRequest"/></param>
        /// <returns><see cref="RegisterModelsToServiceProviderResponse"/></returns>
        public Task<RegisterModelsToServiceProviderResponse> RegisterModelsToServiceProvider(RegisterModelsToServiceProviderRequest req)
        {
            return InternalRequestAsync<RegisterModelsToServiceProviderResponse>(req, "RegisterModelsToServiceProvider");
        }

        /// <summary>
        /// 将模型关联到模型路由实例
        /// </summary>
        /// <param name="req"><see cref="RegisterModelsToServiceProviderRequest"/></param>
        /// <returns><see cref="RegisterModelsToServiceProviderResponse"/></returns>
        public RegisterModelsToServiceProviderResponse RegisterModelsToServiceProviderSync(RegisterModelsToServiceProviderRequest req)
        {
            return InternalRequestAsync<RegisterModelsToServiceProviderResponse>(req, "RegisterModelsToServiceProvider")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 注册服务器到目标组。
        /// 本接口为异步接口，本接口返回成功后需以返回的 RequestID 为入参，调用 DescribeTaskStatus 接口查询本次任务是否成功。
        /// </summary>
        /// <param name="req"><see cref="RegisterTargetGroupInstancesRequest"/></param>
        /// <returns><see cref="RegisterTargetGroupInstancesResponse"/></returns>
        public Task<RegisterTargetGroupInstancesResponse> RegisterTargetGroupInstances(RegisterTargetGroupInstancesRequest req)
        {
            return InternalRequestAsync<RegisterTargetGroupInstancesResponse>(req, "RegisterTargetGroupInstances");
        }

        /// <summary>
        /// 注册服务器到目标组。
        /// 本接口为异步接口，本接口返回成功后需以返回的 RequestID 为入参，调用 DescribeTaskStatus 接口查询本次任务是否成功。
        /// </summary>
        /// <param name="req"><see cref="RegisterTargetGroupInstancesRequest"/></param>
        /// <returns><see cref="RegisterTargetGroupInstancesResponse"/></returns>
        public RegisterTargetGroupInstancesResponse RegisterTargetGroupInstancesSync(RegisterTargetGroupInstancesRequest req)
        {
            return InternalRequestAsync<RegisterTargetGroupInstancesResponse>(req, "RegisterTargetGroupInstances")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// RegisterTargets 接口用来将一台或多台后端服务绑定到负载均衡的监听器（或7层转发规则），在此之前您需要先行创建相关的4层监听器或7层转发规则。对于四层监听器（TCP、UDP），只需指定监听器ID即可，对于七层监听器（HTTP、HTTPS），还需通过LocationId或者Domain+Url指定转发规则。
        /// 本接口为异步接口，本接口返回成功后需以返回的RequestID为入参，调用  [DescribeTaskStatus](https://cloud.tencent.com/document/product/214/30683)  接口查询本次任务是否成功。
        /// </summary>
        /// <param name="req"><see cref="RegisterTargetsRequest"/></param>
        /// <returns><see cref="RegisterTargetsResponse"/></returns>
        public Task<RegisterTargetsResponse> RegisterTargets(RegisterTargetsRequest req)
        {
            return InternalRequestAsync<RegisterTargetsResponse>(req, "RegisterTargets");
        }

        /// <summary>
        /// RegisterTargets 接口用来将一台或多台后端服务绑定到负载均衡的监听器（或7层转发规则），在此之前您需要先行创建相关的4层监听器或7层转发规则。对于四层监听器（TCP、UDP），只需指定监听器ID即可，对于七层监听器（HTTP、HTTPS），还需通过LocationId或者Domain+Url指定转发规则。
        /// 本接口为异步接口，本接口返回成功后需以返回的RequestID为入参，调用  [DescribeTaskStatus](https://cloud.tencent.com/document/product/214/30683)  接口查询本次任务是否成功。
        /// </summary>
        /// <param name="req"><see cref="RegisterTargetsRequest"/></param>
        /// <returns><see cref="RegisterTargetsResponse"/></returns>
        public RegisterTargetsResponse RegisterTargetsSync(RegisterTargetsRequest req)
        {
            return InternalRequestAsync<RegisterTargetsResponse>(req, "RegisterTargets")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// RegisterTargetsWithClassicalLB 接口用于绑定后端服务到传统型负载均衡。本接口为异步接口，接口返回成功后，需以返回的 RequestId 为入参，调用 DescribeTaskStatus 接口查询本次任务是否成功。
        /// </summary>
        /// <param name="req"><see cref="RegisterTargetsWithClassicalLBRequest"/></param>
        /// <returns><see cref="RegisterTargetsWithClassicalLBResponse"/></returns>
        public Task<RegisterTargetsWithClassicalLBResponse> RegisterTargetsWithClassicalLB(RegisterTargetsWithClassicalLBRequest req)
        {
            return InternalRequestAsync<RegisterTargetsWithClassicalLBResponse>(req, "RegisterTargetsWithClassicalLB");
        }

        /// <summary>
        /// RegisterTargetsWithClassicalLB 接口用于绑定后端服务到传统型负载均衡。本接口为异步接口，接口返回成功后，需以返回的 RequestId 为入参，调用 DescribeTaskStatus 接口查询本次任务是否成功。
        /// </summary>
        /// <param name="req"><see cref="RegisterTargetsWithClassicalLBRequest"/></param>
        /// <returns><see cref="RegisterTargetsWithClassicalLBResponse"/></returns>
        public RegisterTargetsWithClassicalLBResponse RegisterTargetsWithClassicalLBSync(RegisterTargetsWithClassicalLBRequest req)
        {
            return InternalRequestAsync<RegisterTargetsWithClassicalLBResponse>(req, "RegisterTargetsWithClassicalLB")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除 BYOK 模型下的指定 Key
        /// </summary>
        /// <param name="req"><see cref="RemoveModelKeyRequest"/></param>
        /// <returns><see cref="RemoveModelKeyResponse"/></returns>
        public Task<RemoveModelKeyResponse> RemoveModelKey(RemoveModelKeyRequest req)
        {
            return InternalRequestAsync<RemoveModelKeyResponse>(req, "RemoveModelKey");
        }

        /// <summary>
        /// 删除 BYOK 模型下的指定 Key
        /// </summary>
        /// <param name="req"><see cref="RemoveModelKeyRequest"/></param>
        /// <returns><see cref="RemoveModelKeyResponse"/></returns>
        public RemoveModelKeyResponse RemoveModelKeySync(RemoveModelKeyRequest req)
        {
            return InternalRequestAsync<RemoveModelKeyResponse>(req, "RemoveModelKey")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除模型路由实例上的一条模型重写规则（按 SourceModel 定位）。该接口为幂等接口：当指定的 SourceModel 不存在重写规则时，请求默认成功。
        /// </summary>
        /// <param name="req"><see cref="RemoveModelRewriteRequest"/></param>
        /// <returns><see cref="RemoveModelRewriteResponse"/></returns>
        public Task<RemoveModelRewriteResponse> RemoveModelRewrite(RemoveModelRewriteRequest req)
        {
            return InternalRequestAsync<RemoveModelRewriteResponse>(req, "RemoveModelRewrite");
        }

        /// <summary>
        /// 删除模型路由实例上的一条模型重写规则（按 SourceModel 定位）。该接口为幂等接口：当指定的 SourceModel 不存在重写规则时，请求默认成功。
        /// </summary>
        /// <param name="req"><see cref="RemoveModelRewriteRequest"/></param>
        /// <returns><see cref="RemoveModelRewriteResponse"/></returns>
        public RemoveModelRewriteResponse RemoveModelRewriteSync(RemoveModelRewriteRequest req)
        {
            return InternalRequestAsync<RemoveModelRewriteResponse>(req, "RemoveModelRewrite")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口 (RenewLoadBalancers) 用于续费包年包月实例。
        /// </summary>
        /// <param name="req"><see cref="RenewLoadBalancersRequest"/></param>
        /// <returns><see cref="RenewLoadBalancersResponse"/></returns>
        public Task<RenewLoadBalancersResponse> RenewLoadBalancers(RenewLoadBalancersRequest req)
        {
            return InternalRequestAsync<RenewLoadBalancersResponse>(req, "RenewLoadBalancers");
        }

        /// <summary>
        /// 本接口 (RenewLoadBalancers) 用于续费包年包月实例。
        /// </summary>
        /// <param name="req"><see cref="RenewLoadBalancersRequest"/></param>
        /// <returns><see cref="RenewLoadBalancersResponse"/></returns>
        public RenewLoadBalancersResponse RenewLoadBalancersSync(RenewLoadBalancersRequest req)
        {
            return InternalRequestAsync<RenewLoadBalancersResponse>(req, "RenewLoadBalancers")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// ReplaceCertForLoadBalancers 接口用以替换负载均衡实例所关联的证书，对于各个地域的负载均衡，如果指定的老的证书ID与其有关联关系，则会先解除关联，再建立新证书与该负载均衡的关联关系。
        /// 此接口支持替换服务端证书或客户端证书。
        /// 需要使用的新证书，可以通过传入证书ID来指定，如果不指定证书ID，则必须传入证书内容等相关信息，用以新建证书并绑定至负载均衡。
        /// 注：本接口仅可从广州地域调用。
        /// </summary>
        /// <param name="req"><see cref="ReplaceCertForLoadBalancersRequest"/></param>
        /// <returns><see cref="ReplaceCertForLoadBalancersResponse"/></returns>
        public Task<ReplaceCertForLoadBalancersResponse> ReplaceCertForLoadBalancers(ReplaceCertForLoadBalancersRequest req)
        {
            return InternalRequestAsync<ReplaceCertForLoadBalancersResponse>(req, "ReplaceCertForLoadBalancers");
        }

        /// <summary>
        /// ReplaceCertForLoadBalancers 接口用以替换负载均衡实例所关联的证书，对于各个地域的负载均衡，如果指定的老的证书ID与其有关联关系，则会先解除关联，再建立新证书与该负载均衡的关联关系。
        /// 此接口支持替换服务端证书或客户端证书。
        /// 需要使用的新证书，可以通过传入证书ID来指定，如果不指定证书ID，则必须传入证书内容等相关信息，用以新建证书并绑定至负载均衡。
        /// 注：本接口仅可从广州地域调用。
        /// </summary>
        /// <param name="req"><see cref="ReplaceCertForLoadBalancersRequest"/></param>
        /// <returns><see cref="ReplaceCertForLoadBalancersResponse"/></returns>
        public ReplaceCertForLoadBalancersResponse ReplaceCertForLoadBalancersSync(ReplaceCertForLoadBalancersRequest req)
        {
            return InternalRequestAsync<ReplaceCertForLoadBalancersResponse>(req, "ReplaceCertForLoadBalancers")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 负载均衡维度的个性化配置相关操作：创建、删除、修改、绑定、解绑
        /// </summary>
        /// <param name="req"><see cref="SetCustomizedConfigForLoadBalancerRequest"/></param>
        /// <returns><see cref="SetCustomizedConfigForLoadBalancerResponse"/></returns>
        public Task<SetCustomizedConfigForLoadBalancerResponse> SetCustomizedConfigForLoadBalancer(SetCustomizedConfigForLoadBalancerRequest req)
        {
            return InternalRequestAsync<SetCustomizedConfigForLoadBalancerResponse>(req, "SetCustomizedConfigForLoadBalancer");
        }

        /// <summary>
        /// 负载均衡维度的个性化配置相关操作：创建、删除、修改、绑定、解绑
        /// </summary>
        /// <param name="req"><see cref="SetCustomizedConfigForLoadBalancerRequest"/></param>
        /// <returns><see cref="SetCustomizedConfigForLoadBalancerResponse"/></returns>
        public SetCustomizedConfigForLoadBalancerResponse SetCustomizedConfigForLoadBalancerSync(SetCustomizedConfigForLoadBalancerRequest req)
        {
            return InternalRequestAsync<SetCustomizedConfigForLoadBalancerResponse>(req, "SetCustomizedConfigForLoadBalancer")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 增加、删除、更新负载均衡的日志服务(CLS)主题。
        /// </summary>
        /// <param name="req"><see cref="SetLoadBalancerClsLogRequest"/></param>
        /// <returns><see cref="SetLoadBalancerClsLogResponse"/></returns>
        public Task<SetLoadBalancerClsLogResponse> SetLoadBalancerClsLog(SetLoadBalancerClsLogRequest req)
        {
            return InternalRequestAsync<SetLoadBalancerClsLogResponse>(req, "SetLoadBalancerClsLog");
        }

        /// <summary>
        /// 增加、删除、更新负载均衡的日志服务(CLS)主题。
        /// </summary>
        /// <param name="req"><see cref="SetLoadBalancerClsLogRequest"/></param>
        /// <returns><see cref="SetLoadBalancerClsLogResponse"/></returns>
        public SetLoadBalancerClsLogResponse SetLoadBalancerClsLogSync(SetLoadBalancerClsLogRequest req)
        {
            return InternalRequestAsync<SetLoadBalancerClsLogResponse>(req, "SetLoadBalancerClsLog")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// SetLoadBalancerSecurityGroups 接口支持对一个公网负载均衡实例执行设置（绑定、解绑）安全组操作。查询一个负载均衡实例目前已绑定的安全组，可使用 [DescribeLoadBalancers](https://cloud.tencent.com/document/product/1108/48459) 接口。本接口是set语义，
        /// 绑定操作时，入参需要传入负载均衡实例要绑定的所有安全组（已绑定的+新增绑定的）。
        /// 解绑操作时，入参需要传入负载均衡实例执行解绑后所绑定的所有安全组；如果要解绑所有安全组，可不传此参数，或传入空数组。注意：内网 CLB 绑定 EIP 后，CLB 上的安全组对来自 EIP 的流量不生效，对来自内网 CLB 的流量生效。
        /// </summary>
        /// <param name="req"><see cref="SetLoadBalancerSecurityGroupsRequest"/></param>
        /// <returns><see cref="SetLoadBalancerSecurityGroupsResponse"/></returns>
        public Task<SetLoadBalancerSecurityGroupsResponse> SetLoadBalancerSecurityGroups(SetLoadBalancerSecurityGroupsRequest req)
        {
            return InternalRequestAsync<SetLoadBalancerSecurityGroupsResponse>(req, "SetLoadBalancerSecurityGroups");
        }

        /// <summary>
        /// SetLoadBalancerSecurityGroups 接口支持对一个公网负载均衡实例执行设置（绑定、解绑）安全组操作。查询一个负载均衡实例目前已绑定的安全组，可使用 [DescribeLoadBalancers](https://cloud.tencent.com/document/product/1108/48459) 接口。本接口是set语义，
        /// 绑定操作时，入参需要传入负载均衡实例要绑定的所有安全组（已绑定的+新增绑定的）。
        /// 解绑操作时，入参需要传入负载均衡实例执行解绑后所绑定的所有安全组；如果要解绑所有安全组，可不传此参数，或传入空数组。注意：内网 CLB 绑定 EIP 后，CLB 上的安全组对来自 EIP 的流量不生效，对来自内网 CLB 的流量生效。
        /// </summary>
        /// <param name="req"><see cref="SetLoadBalancerSecurityGroupsRequest"/></param>
        /// <returns><see cref="SetLoadBalancerSecurityGroupsResponse"/></returns>
        public SetLoadBalancerSecurityGroupsResponse SetLoadBalancerSecurityGroupsSync(SetLoadBalancerSecurityGroupsRequest req)
        {
            return InternalRequestAsync<SetLoadBalancerSecurityGroupsResponse>(req, "SetLoadBalancerSecurityGroups")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 启停负载均衡实例或者监听器。
        /// 本接口为异步接口，接口返回成功后，需以得到的 RequestID 为入参，调用  [DescribeTaskStatus](https://cloud.tencent.com/document/product/214/30683)  接口查询本次任务是否成功。
        /// </summary>
        /// <param name="req"><see cref="SetLoadBalancerStartStatusRequest"/></param>
        /// <returns><see cref="SetLoadBalancerStartStatusResponse"/></returns>
        public Task<SetLoadBalancerStartStatusResponse> SetLoadBalancerStartStatus(SetLoadBalancerStartStatusRequest req)
        {
            return InternalRequestAsync<SetLoadBalancerStartStatusResponse>(req, "SetLoadBalancerStartStatus");
        }

        /// <summary>
        /// 启停负载均衡实例或者监听器。
        /// 本接口为异步接口，接口返回成功后，需以得到的 RequestID 为入参，调用  [DescribeTaskStatus](https://cloud.tencent.com/document/product/214/30683)  接口查询本次任务是否成功。
        /// </summary>
        /// <param name="req"><see cref="SetLoadBalancerStartStatusRequest"/></param>
        /// <returns><see cref="SetLoadBalancerStartStatusResponse"/></returns>
        public SetLoadBalancerStartStatusResponse SetLoadBalancerStartStatusSync(SetLoadBalancerStartStatusRequest req)
        {
            return InternalRequestAsync<SetLoadBalancerStartStatusResponse>(req, "SetLoadBalancerStartStatus")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 绑定或解绑一个安全组到多个公网负载均衡实例。
        /// </summary>
        /// <param name="req"><see cref="SetSecurityGroupForLoadbalancersRequest"/></param>
        /// <returns><see cref="SetSecurityGroupForLoadbalancersResponse"/></returns>
        public Task<SetSecurityGroupForLoadbalancersResponse> SetSecurityGroupForLoadbalancers(SetSecurityGroupForLoadbalancersRequest req)
        {
            return InternalRequestAsync<SetSecurityGroupForLoadbalancersResponse>(req, "SetSecurityGroupForLoadbalancers");
        }

        /// <summary>
        /// 绑定或解绑一个安全组到多个公网负载均衡实例。
        /// </summary>
        /// <param name="req"><see cref="SetSecurityGroupForLoadbalancersRequest"/></param>
        /// <returns><see cref="SetSecurityGroupForLoadbalancersResponse"/></returns>
        public SetSecurityGroupForLoadbalancersResponse SetSecurityGroupForLoadbalancersSync(SetSecurityGroupForLoadbalancersRequest req)
        {
            return InternalRequestAsync<SetSecurityGroupForLoadbalancersResponse>(req, "SetSecurityGroupForLoadbalancers")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 探测模型支持的输入多模态能力。可在创建byok实例勾选模型支持的多模态能力列表、编辑byok实例下模型支持的多模态能力列表时探测。探测完成可根据探测结果一键录入多模态能力列表。
        /// </summary>
        /// <param name="req"><see cref="TestModelInputModalitiesRequest"/></param>
        /// <returns><see cref="TestModelInputModalitiesResponse"/></returns>
        public Task<TestModelInputModalitiesResponse> TestModelInputModalities(TestModelInputModalitiesRequest req)
        {
            return InternalRequestAsync<TestModelInputModalitiesResponse>(req, "TestModelInputModalities");
        }

        /// <summary>
        /// 探测模型支持的输入多模态能力。可在创建byok实例勾选模型支持的多模态能力列表、编辑byok实例下模型支持的多模态能力列表时探测。探测完成可根据探测结果一键录入多模态能力列表。
        /// </summary>
        /// <param name="req"><see cref="TestModelInputModalitiesRequest"/></param>
        /// <returns><see cref="TestModelInputModalitiesResponse"/></returns>
        public TestModelInputModalitiesResponse TestModelInputModalitiesSync(TestModelInputModalitiesRequest req)
        {
            return InternalRequestAsync<TestModelInputModalitiesResponse>(req, "TestModelInputModalities")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// BYOK健康检查
        /// </summary>
        /// <param name="req"><see cref="TestServiceProviderConnectionRequest"/></param>
        /// <returns><see cref="TestServiceProviderConnectionResponse"/></returns>
        public Task<TestServiceProviderConnectionResponse> TestServiceProviderConnection(TestServiceProviderConnectionRequest req)
        {
            return InternalRequestAsync<TestServiceProviderConnectionResponse>(req, "TestServiceProviderConnection");
        }

        /// <summary>
        /// BYOK健康检查
        /// </summary>
        /// <param name="req"><see cref="TestServiceProviderConnectionRequest"/></param>
        /// <returns><see cref="TestServiceProviderConnectionResponse"/></returns>
        public TestServiceProviderConnectionResponse TestServiceProviderConnectionSync(TestServiceProviderConnectionRequest req)
        {
            return InternalRequestAsync<TestServiceProviderConnectionResponse>(req, "TestServiceProviderConnection")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

    }
}
