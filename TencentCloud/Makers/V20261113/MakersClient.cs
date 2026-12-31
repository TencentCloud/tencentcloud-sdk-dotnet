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

namespace TencentCloud.Makers.V20261113
{

   using System.Threading.Tasks;
   using TencentCloud.Makers.V20261113.Models;

   public class MakersClient : TencentCloud.Common.AbstractClient{

       private const string endpoint = "makers.tencentcloudapi.com";
       private const string version = "2026-11-13";
       private const string sdkVersion = "SDK_NET_3.0.1563";

        /// <summary>
        /// Client constructor.
        /// </summary>
        /// <param name="credential">Credentials.</param>
        /// <param name="region">Region name, such as "ap-guangzhou".</param>
        public MakersClient(TencentCloud.Common.Credential credential, string region)
            : this(credential, region, new TencentCloud.Common.Profile.ClientProfile { Language = TencentCloud.Common.Profile.Language.ZH_CN })
        {

        }

        /// <summary>
        /// Client Constructor.
        /// </summary>
        /// <param name="credential">Credentials.</param>
        /// <param name="region">Region name, such as "ap-guangzhou".</param>
        /// <param name="profile">Client profiles.</param>
        public MakersClient(TencentCloud.Common.Credential credential, string region, TencentCloud.Common.Profile.ClientProfile profile)
            : base(endpoint, version, credential, region, profile)
        {
            SdkVersion = sdkVersion;
        }

        /// <summary>
        /// 把 READY 的库绑到同站点项目。下次部署按别名注入 {Alias}_URL、{Alias}_PUBLISHABLE_KEY、{Alias}_SECRET_KEY。别名缺省 MY_PG。
        /// </summary>
        /// <param name="req"><see cref="BindDatabaseRequest"/></param>
        /// <returns><see cref="BindDatabaseResponse"/></returns>
        public Task<BindDatabaseResponse> BindDatabase(BindDatabaseRequest req)
        {
            return InternalRequestAsync<BindDatabaseResponse>(req, "BindDatabase");
        }

        /// <summary>
        /// 把 READY 的库绑到同站点项目。下次部署按别名注入 {Alias}_URL、{Alias}_PUBLISHABLE_KEY、{Alias}_SECRET_KEY。别名缺省 MY_PG。
        /// </summary>
        /// <param name="req"><see cref="BindDatabaseRequest"/></param>
        /// <returns><see cref="BindDatabaseResponse"/></returns>
        public BindDatabaseResponse BindDatabaseSync(BindDatabaseRequest req)
        {
            return InternalRequestAsync<BindDatabaseResponse>(req, "BindDatabase")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 将当前账号和站点下的新 KV 命名空间按变量名绑定到同站点的存活项目；不接受旧 KV 命名空间。成功时无业务返回字段。
        /// </summary>
        /// <param name="req"><see cref="BindKVNamespaceToProjectRequest"/></param>
        /// <returns><see cref="BindKVNamespaceToProjectResponse"/></returns>
        public Task<BindKVNamespaceToProjectResponse> BindKVNamespaceToProject(BindKVNamespaceToProjectRequest req)
        {
            return InternalRequestAsync<BindKVNamespaceToProjectResponse>(req, "BindKVNamespaceToProject");
        }

        /// <summary>
        /// 将当前账号和站点下的新 KV 命名空间按变量名绑定到同站点的存活项目；不接受旧 KV 命名空间。成功时无业务返回字段。
        /// </summary>
        /// <param name="req"><see cref="BindKVNamespaceToProjectRequest"/></param>
        /// <returns><see cref="BindKVNamespaceToProjectResponse"/></returns>
        public BindKVNamespaceToProjectResponse BindKVNamespaceToProjectSync(BindKVNamespaceToProjectRequest req)
        {
            return InternalRequestAsync<BindKVNamespaceToProjectResponse>(req, "BindKVNamespaceToProject")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 封禁或解封当前账号指定站点下的项目及域名。Status 支持 Ban或Normal。
        /// </summary>
        /// <param name="req"><see cref="BlockProjectRequest"/></param>
        /// <returns><see cref="BlockProjectResponse"/></returns>
        public Task<BlockProjectResponse> BlockProject(BlockProjectRequest req)
        {
            return InternalRequestAsync<BlockProjectResponse>(req, "BlockProject");
        }

        /// <summary>
        /// 封禁或解封当前账号指定站点下的项目及域名。Status 支持 Ban或Normal。
        /// </summary>
        /// <param name="req"><see cref="BlockProjectRequest"/></param>
        /// <returns><see cref="BlockProjectResponse"/></returns>
        public BlockProjectResponse BlockProjectSync(BlockProjectRequest req)
        {
            return InternalRequestAsync<BlockProjectResponse>(req, "BlockProject")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 取消 Pending 或 Process 状态的部署。
        /// </summary>
        /// <param name="req"><see cref="CancelDeploymentRequest"/></param>
        /// <returns><see cref="CancelDeploymentResponse"/></returns>
        public Task<CancelDeploymentResponse> CancelDeployment(CancelDeploymentRequest req)
        {
            return InternalRequestAsync<CancelDeploymentResponse>(req, "CancelDeployment");
        }

        /// <summary>
        /// 取消 Pending 或 Process 状态的部署。
        /// </summary>
        /// <param name="req"><see cref="CancelDeploymentRequest"/></param>
        /// <returns><see cref="CancelDeploymentResponse"/></returns>
        public CancelDeploymentResponse CancelDeploymentSync(CancelDeploymentRequest req)
        {
            return InternalRequestAsync<CancelDeploymentResponse>(req, "CancelDeployment")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建平台托管 PostgreSQL。同步完成，成功时 Status 为 READY。库地域用 DatabaseRegion，不能用公共参数 Region。可选在就绪后绑定到项目。
        /// </summary>
        /// <param name="req"><see cref="CreateDatabaseRequest"/></param>
        /// <returns><see cref="CreateDatabaseResponse"/></returns>
        public Task<CreateDatabaseResponse> CreateDatabase(CreateDatabaseRequest req)
        {
            return InternalRequestAsync<CreateDatabaseResponse>(req, "CreateDatabase");
        }

        /// <summary>
        /// 创建平台托管 PostgreSQL。同步完成，成功时 Status 为 READY。库地域用 DatabaseRegion，不能用公共参数 Region。可选在就绪后绑定到项目。
        /// </summary>
        /// <param name="req"><see cref="CreateDatabaseRequest"/></param>
        /// <returns><see cref="CreateDatabaseResponse"/></returns>
        public CreateDatabaseResponse CreateDatabaseSync(CreateDatabaseRequest req)
        {
            return InternalRequestAsync<CreateDatabaseResponse>(req, "CreateDatabase")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建部署。上传制品时 ViaMeta 和 Provider 传 Upload，TempBucketPath 传已上传对象的路径。
        /// </summary>
        /// <param name="req"><see cref="CreateDeploymentRequest"/></param>
        /// <returns><see cref="CreateDeploymentResponse"/></returns>
        public Task<CreateDeploymentResponse> CreateDeployment(CreateDeploymentRequest req)
        {
            return InternalRequestAsync<CreateDeploymentResponse>(req, "CreateDeployment");
        }

        /// <summary>
        /// 创建部署。上传制品时 ViaMeta 和 Provider 传 Upload，TempBucketPath 传已上传对象的路径。
        /// </summary>
        /// <param name="req"><see cref="CreateDeploymentRequest"/></param>
        /// <returns><see cref="CreateDeploymentResponse"/></returns>
        public CreateDeploymentResponse CreateDeploymentSync(CreateDeploymentRequest req)
        {
            return InternalRequestAsync<CreateDeploymentResponse>(req, "CreateDeployment")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 为项目创建自定义环境（Custom 类型）。可指定环境标识 Slug、关联 Git 分支、自动部署开关及环境专属环境变量。自定义环境数量受站点套餐限制，免费版不支持；分支规则不能与项目内其他环境重叠。
        /// </summary>
        /// <param name="req"><see cref="CreateEnvironmentRequest"/></param>
        /// <returns><see cref="CreateEnvironmentResponse"/></returns>
        public Task<CreateEnvironmentResponse> CreateEnvironment(CreateEnvironmentRequest req)
        {
            return InternalRequestAsync<CreateEnvironmentResponse>(req, "CreateEnvironment");
        }

        /// <summary>
        /// 为项目创建自定义环境（Custom 类型）。可指定环境标识 Slug、关联 Git 分支、自动部署开关及环境专属环境变量。自定义环境数量受站点套餐限制，免费版不支持；分支规则不能与项目内其他环境重叠。
        /// </summary>
        /// <param name="req"><see cref="CreateEnvironmentRequest"/></param>
        /// <returns><see cref="CreateEnvironmentResponse"/></returns>
        public CreateEnvironmentResponse CreateEnvironmentSync(CreateEnvironmentRequest req)
        {
            return InternalRequestAsync<CreateEnvironmentResponse>(req, "CreateEnvironment")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 在站点下创建事件订阅，项目部署、项目变更、域名变更等事件发生时按通知方式推送。每个站点每种通知方式只能创建一个订阅。Webhook 方式需提供推送地址，推送时通过 WebhookToken 供接收方校验来源，未指定时自动生成。
        /// </summary>
        /// <param name="req"><see cref="CreateEventSubscriptionsRequest"/></param>
        /// <returns><see cref="CreateEventSubscriptionsResponse"/></returns>
        public Task<CreateEventSubscriptionsResponse> CreateEventSubscriptions(CreateEventSubscriptionsRequest req)
        {
            return InternalRequestAsync<CreateEventSubscriptionsResponse>(req, "CreateEventSubscriptions");
        }

        /// <summary>
        /// 在站点下创建事件订阅，项目部署、项目变更、域名变更等事件发生时按通知方式推送。每个站点每种通知方式只能创建一个订阅。Webhook 方式需提供推送地址，推送时通过 WebhookToken 供接收方校验来源，未指定时自动生成。
        /// </summary>
        /// <param name="req"><see cref="CreateEventSubscriptionsRequest"/></param>
        /// <returns><see cref="CreateEventSubscriptionsResponse"/></returns>
        public CreateEventSubscriptionsResponse CreateEventSubscriptionsSync(CreateEventSubscriptionsRequest req)
        {
            return InternalRequestAsync<CreateEventSubscriptionsResponse>(req, "CreateEventSubscriptions")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 在显式指定的站点创建新 KV 命名空间，返回其 NamespaceId；创建时不可传入 NamespaceId。
        /// </summary>
        /// <param name="req"><see cref="CreateKVNamespaceRequest"/></param>
        /// <returns><see cref="CreateKVNamespaceResponse"/></returns>
        public Task<CreateKVNamespaceResponse> CreateKVNamespace(CreateKVNamespaceRequest req)
        {
            return InternalRequestAsync<CreateKVNamespaceResponse>(req, "CreateKVNamespace");
        }

        /// <summary>
        /// 在显式指定的站点创建新 KV 命名空间，返回其 NamespaceId；创建时不可传入 NamespaceId。
        /// </summary>
        /// <param name="req"><see cref="CreateKVNamespaceRequest"/></param>
        /// <returns><see cref="CreateKVNamespaceResponse"/></returns>
        public CreateKVNamespaceResponse CreateKVNamespaceSync(CreateKVNamespaceRequest req)
        {
            return InternalRequestAsync<CreateKVNamespaceResponse>(req, "CreateKVNamespace")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建项目。上传制品时 Provider 传 Upload，Channel 传 Custom。
        /// </summary>
        /// <param name="req"><see cref="CreateProjectRequest"/></param>
        /// <returns><see cref="CreateProjectResponse"/></returns>
        public Task<CreateProjectResponse> CreateProject(CreateProjectRequest req)
        {
            return InternalRequestAsync<CreateProjectResponse>(req, "CreateProject");
        }

        /// <summary>
        /// 创建项目。上传制品时 Provider 传 Upload，Channel 传 Custom。
        /// </summary>
        /// <param name="req"><see cref="CreateProjectRequest"/></param>
        /// <returns><see cref="CreateProjectResponse"/></returns>
        public CreateProjectResponse CreateProjectSync(CreateProjectRequest req)
        {
            return InternalRequestAsync<CreateProjectResponse>(req, "CreateProject")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 为租户签发子 API Token（Type 为 tenant）。子 Token 只能访问 TenantId 相同的项目。同一租户只有一个子 Token，再次签发会按新的 Expired 续期并返回同一个 Token。可用 DeleteTokens 接口按 TenantId 删除。
        /// </summary>
        /// <param name="req"><see cref="CreateTenantTokenRequest"/></param>
        /// <returns><see cref="CreateTenantTokenResponse"/></returns>
        public Task<CreateTenantTokenResponse> CreateTenantToken(CreateTenantTokenRequest req)
        {
            return InternalRequestAsync<CreateTenantTokenResponse>(req, "CreateTenantToken");
        }

        /// <summary>
        /// 为租户签发子 API Token（Type 为 tenant）。子 Token 只能访问 TenantId 相同的项目。同一租户只有一个子 Token，再次签发会按新的 Expired 续期并返回同一个 Token。可用 DeleteTokens 接口按 TenantId 删除。
        /// </summary>
        /// <param name="req"><see cref="CreateTenantTokenRequest"/></param>
        /// <returns><see cref="CreateTenantTokenResponse"/></returns>
        public CreateTenantTokenResponse CreateTenantTokenSync(CreateTenantTokenRequest req)
        {
            return InternalRequestAsync<CreateTenantTokenResponse>(req, "CreateTenantToken")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 把一个自定义域名绑到项目的指定环境。
        /// </summary>
        /// <param name="req"><see cref="CreateZoneCustomDomainRequest"/></param>
        /// <returns><see cref="CreateZoneCustomDomainResponse"/></returns>
        public Task<CreateZoneCustomDomainResponse> CreateZoneCustomDomain(CreateZoneCustomDomainRequest req)
        {
            return InternalRequestAsync<CreateZoneCustomDomainResponse>(req, "CreateZoneCustomDomain");
        }

        /// <summary>
        /// 把一个自定义域名绑到项目的指定环境。
        /// </summary>
        /// <param name="req"><see cref="CreateZoneCustomDomainRequest"/></param>
        /// <returns><see cref="CreateZoneCustomDomainResponse"/></returns>
        public CreateZoneCustomDomainResponse CreateZoneCustomDomainSync(CreateZoneCustomDomainRequest req)
        {
            return InternalRequestAsync<CreateZoneCustomDomainResponse>(req, "CreateZoneCustomDomain")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除平台托管 PostgreSQL。已经是 DELETED 时直接成功。MIGRATING 时拒绝。
        /// </summary>
        /// <param name="req"><see cref="DeleteDatabaseRequest"/></param>
        /// <returns><see cref="DeleteDatabaseResponse"/></returns>
        public Task<DeleteDatabaseResponse> DeleteDatabase(DeleteDatabaseRequest req)
        {
            return InternalRequestAsync<DeleteDatabaseResponse>(req, "DeleteDatabase");
        }

        /// <summary>
        /// 删除平台托管 PostgreSQL。已经是 DELETED 时直接成功。MIGRATING 时拒绝。
        /// </summary>
        /// <param name="req"><see cref="DeleteDatabaseRequest"/></param>
        /// <returns><see cref="DeleteDatabaseResponse"/></returns>
        public DeleteDatabaseResponse DeleteDatabaseSync(DeleteDatabaseRequest req)
        {
            return InternalRequestAsync<DeleteDatabaseResponse>(req, "DeleteDatabase")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除项目的自定义环境，内置环境（Production、Preview）不可删除。删除后该环境下的部署记录归入 Preview 环境；仅作用于该环境的环境变量被删除，多环境共享的变量仅移除该环境作用域。
        /// </summary>
        /// <param name="req"><see cref="DeleteEnvironmentRequest"/></param>
        /// <returns><see cref="DeleteEnvironmentResponse"/></returns>
        public Task<DeleteEnvironmentResponse> DeleteEnvironment(DeleteEnvironmentRequest req)
        {
            return InternalRequestAsync<DeleteEnvironmentResponse>(req, "DeleteEnvironment");
        }

        /// <summary>
        /// 删除项目的自定义环境，内置环境（Production、Preview）不可删除。删除后该环境下的部署记录归入 Preview 环境；仅作用于该环境的环境变量被删除，多环境共享的变量仅移除该环境作用域。
        /// </summary>
        /// <param name="req"><see cref="DeleteEnvironmentRequest"/></param>
        /// <returns><see cref="DeleteEnvironmentResponse"/></returns>
        public DeleteEnvironmentResponse DeleteEnvironmentSync(DeleteEnvironmentRequest req)
        {
            return InternalRequestAsync<DeleteEnvironmentResponse>(req, "DeleteEnvironment")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 批量删除站点下的事件订阅，单次最多 100 个，重复 ID 自动去重。任一订阅不存在或不属于该站点时整批不删除并返回错误。
        /// </summary>
        /// <param name="req"><see cref="DeleteEventSubscriptionsRequest"/></param>
        /// <returns><see cref="DeleteEventSubscriptionsResponse"/></returns>
        public Task<DeleteEventSubscriptionsResponse> DeleteEventSubscriptions(DeleteEventSubscriptionsRequest req)
        {
            return InternalRequestAsync<DeleteEventSubscriptionsResponse>(req, "DeleteEventSubscriptions");
        }

        /// <summary>
        /// 批量删除站点下的事件订阅，单次最多 100 个，重复 ID 自动去重。任一订阅不存在或不属于该站点时整批不删除并返回错误。
        /// </summary>
        /// <param name="req"><see cref="DeleteEventSubscriptionsRequest"/></param>
        /// <returns><see cref="DeleteEventSubscriptionsResponse"/></returns>
        public DeleteEventSubscriptionsResponse DeleteEventSubscriptionsSync(DeleteEventSubscriptionsRequest req)
        {
            return InternalRequestAsync<DeleteEventSubscriptionsResponse>(req, "DeleteEventSubscriptions")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除指定站点内已无项目绑定的新 KV 命名空间。仍被任何项目绑定时返回 ResourceInUse.KVNamespaceBound，须先解除全部绑定；不支持 Force 参数，不级联解绑。命名空间不存在时返回错误，不按删除成功处理。成功时无业务返回字段。
        /// </summary>
        /// <param name="req"><see cref="DeleteKVNamespaceRequest"/></param>
        /// <returns><see cref="DeleteKVNamespaceResponse"/></returns>
        public Task<DeleteKVNamespaceResponse> DeleteKVNamespace(DeleteKVNamespaceRequest req)
        {
            return InternalRequestAsync<DeleteKVNamespaceResponse>(req, "DeleteKVNamespace");
        }

        /// <summary>
        /// 删除指定站点内已无项目绑定的新 KV 命名空间。仍被任何项目绑定时返回 ResourceInUse.KVNamespaceBound，须先解除全部绑定；不支持 Force 参数，不级联解绑。命名空间不存在时返回错误，不按删除成功处理。成功时无业务返回字段。
        /// </summary>
        /// <param name="req"><see cref="DeleteKVNamespaceRequest"/></param>
        /// <returns><see cref="DeleteKVNamespaceResponse"/></returns>
        public DeleteKVNamespaceResponse DeleteKVNamespaceSync(DeleteKVNamespaceRequest req)
        {
            return InternalRequestAsync<DeleteKVNamespaceResponse>(req, "DeleteKVNamespace")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 按完整键名删除单条记录，成功时无业务返回字段。已确认键不存在也视为成功；命名空间不存在、无权限或服务出错不视为成功。
        /// </summary>
        /// <param name="req"><see cref="DeleteKVRecordRequest"/></param>
        /// <returns><see cref="DeleteKVRecordResponse"/></returns>
        public Task<DeleteKVRecordResponse> DeleteKVRecord(DeleteKVRecordRequest req)
        {
            return InternalRequestAsync<DeleteKVRecordResponse>(req, "DeleteKVRecord");
        }

        /// <summary>
        /// 按完整键名删除单条记录，成功时无业务返回字段。已确认键不存在也视为成功；命名空间不存在、无权限或服务出错不视为成功。
        /// </summary>
        /// <param name="req"><see cref="DeleteKVRecordRequest"/></param>
        /// <returns><see cref="DeleteKVRecordResponse"/></returns>
        public DeleteKVRecordResponse DeleteKVRecordSync(DeleteKVRecordRequest req)
        {
            return InternalRequestAsync<DeleteKVRecordResponse>(req, "DeleteKVRecord")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除平台请求中间件
        /// </summary>
        /// <param name="req"><see cref="DeletePlatformMiddlewareRequest"/></param>
        /// <returns><see cref="DeletePlatformMiddlewareResponse"/></returns>
        public Task<DeletePlatformMiddlewareResponse> DeletePlatformMiddleware(DeletePlatformMiddlewareRequest req)
        {
            return InternalRequestAsync<DeletePlatformMiddlewareResponse>(req, "DeletePlatformMiddleware");
        }

        /// <summary>
        /// 删除平台请求中间件
        /// </summary>
        /// <param name="req"><see cref="DeletePlatformMiddlewareRequest"/></param>
        /// <returns><see cref="DeletePlatformMiddlewareResponse"/></returns>
        public DeletePlatformMiddlewareResponse DeletePlatformMiddlewareSync(DeletePlatformMiddlewareRequest req)
        {
            return InternalRequestAsync<DeletePlatformMiddlewareResponse>(req, "DeletePlatformMiddleware")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除项目。进行中的构建会阻止删除。
        /// </summary>
        /// <param name="req"><see cref="DeleteProjectRequest"/></param>
        /// <returns><see cref="DeleteProjectResponse"/></returns>
        public Task<DeleteProjectResponse> DeleteProject(DeleteProjectRequest req)
        {
            return InternalRequestAsync<DeleteProjectResponse>(req, "DeleteProject");
        }

        /// <summary>
        /// 删除项目。进行中的构建会阻止删除。
        /// </summary>
        /// <param name="req"><see cref="DeleteProjectRequest"/></param>
        /// <returns><see cref="DeleteProjectResponse"/></returns>
        public DeleteProjectResponse DeleteProjectSync(DeleteProjectRequest req)
        {
            return InternalRequestAsync<DeleteProjectResponse>(req, "DeleteProject")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 按域名解绑项目的自定义域名。
        /// </summary>
        /// <param name="req"><see cref="DeleteProjectCustomDomainsRequest"/></param>
        /// <returns><see cref="DeleteProjectCustomDomainsResponse"/></returns>
        public Task<DeleteProjectCustomDomainsResponse> DeleteProjectCustomDomains(DeleteProjectCustomDomainsRequest req)
        {
            return InternalRequestAsync<DeleteProjectCustomDomainsResponse>(req, "DeleteProjectCustomDomains");
        }

        /// <summary>
        /// 按域名解绑项目的自定义域名。
        /// </summary>
        /// <param name="req"><see cref="DeleteProjectCustomDomainsRequest"/></param>
        /// <returns><see cref="DeleteProjectCustomDomainsResponse"/></returns>
        public DeleteProjectCustomDomainsResponse DeleteProjectCustomDomainsSync(DeleteProjectCustomDomainsRequest req)
        {
            return InternalRequestAsync<DeleteProjectCustomDomainsResponse>(req, "DeleteProjectCustomDomains")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 按 EnvVars 删除环境变量。按 Id 或 Key 匹配。Value 必填但不参与匹配，可传任意值。
        /// </summary>
        /// <param name="req"><see cref="DeleteProjectEnvsRequest"/></param>
        /// <returns><see cref="DeleteProjectEnvsResponse"/></returns>
        public Task<DeleteProjectEnvsResponse> DeleteProjectEnvs(DeleteProjectEnvsRequest req)
        {
            return InternalRequestAsync<DeleteProjectEnvsResponse>(req, "DeleteProjectEnvs");
        }

        /// <summary>
        /// 按 EnvVars 删除环境变量。按 Id 或 Key 匹配。Value 必填但不参与匹配，可传任意值。
        /// </summary>
        /// <param name="req"><see cref="DeleteProjectEnvsRequest"/></param>
        /// <returns><see cref="DeleteProjectEnvsResponse"/></returns>
        public DeleteProjectEnvsResponse DeleteProjectEnvsSync(DeleteProjectEnvsRequest req)
        {
            return InternalRequestAsync<DeleteProjectEnvsResponse>(req, "DeleteProjectEnvs")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 按 TokenId 删除 API Token，或按 TenantId 作废该租户下的全部子 Token。TokenIds、TenantId 至少传一个。没有匹配的 Token 时返回 FailedOperation。
        /// </summary>
        /// <param name="req"><see cref="DeleteTokensRequest"/></param>
        /// <returns><see cref="DeleteTokensResponse"/></returns>
        public Task<DeleteTokensResponse> DeleteTokens(DeleteTokensRequest req)
        {
            return InternalRequestAsync<DeleteTokensResponse>(req, "DeleteTokens");
        }

        /// <summary>
        /// 按 TokenId 删除 API Token，或按 TenantId 作废该租户下的全部子 Token。TokenIds、TenantId 至少传一个。没有匹配的 Token 时返回 FailedOperation。
        /// </summary>
        /// <param name="req"><see cref="DeleteTokensRequest"/></param>
        /// <returns><see cref="DeleteTokensResponse"/></returns>
        public DeleteTokensResponse DeleteTokensSync(DeleteTokensRequest req)
        {
            return InternalRequestAsync<DeleteTokensResponse>(req, "DeleteTokens")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询站点维度 Agent 调用、模型调用、错误率、平均耗时、Token 消耗 KPI 概览、时序图表及按项目分页明细。
        /// </summary>
        /// <param name="req"><see cref="DescribeAgentMetricsByZoneRequest"/></param>
        /// <returns><see cref="DescribeAgentMetricsByZoneResponse"/></returns>
        public Task<DescribeAgentMetricsByZoneResponse> DescribeAgentMetricsByZone(DescribeAgentMetricsByZoneRequest req)
        {
            return InternalRequestAsync<DescribeAgentMetricsByZoneResponse>(req, "DescribeAgentMetricsByZone");
        }

        /// <summary>
        /// 查询站点维度 Agent 调用、模型调用、错误率、平均耗时、Token 消耗 KPI 概览、时序图表及按项目分页明细。
        /// </summary>
        /// <param name="req"><see cref="DescribeAgentMetricsByZoneRequest"/></param>
        /// <returns><see cref="DescribeAgentMetricsByZoneResponse"/></returns>
        public DescribeAgentMetricsByZoneResponse DescribeAgentMetricsByZoneSync(DescribeAgentMetricsByZoneRequest req)
        {
            return InternalRequestAsync<DescribeAgentMetricsByZoneResponse>(req, "DescribeAgentMetricsByZone")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询站点或指定项目下 Blob 的读写请求次数、上下行流量时序以及存储容量快照曲线。
        /// </summary>
        /// <param name="req"><see cref="DescribeBlobStatsRequest"/></param>
        /// <returns><see cref="DescribeBlobStatsResponse"/></returns>
        public Task<DescribeBlobStatsResponse> DescribeBlobStats(DescribeBlobStatsRequest req)
        {
            return InternalRequestAsync<DescribeBlobStatsResponse>(req, "DescribeBlobStats");
        }

        /// <summary>
        /// 查询站点或指定项目下 Blob 的读写请求次数、上下行流量时序以及存储容量快照曲线。
        /// </summary>
        /// <param name="req"><see cref="DescribeBlobStatsRequest"/></param>
        /// <returns><see cref="DescribeBlobStatsResponse"/></returns>
        public DescribeBlobStatsResponse DescribeBlobStatsSync(DescribeBlobStatsRequest req)
        {
            return InternalRequestAsync<DescribeBlobStatsResponse>(req, "DescribeBlobStats")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询云函数或 Agent 的调用次数、执行时长、内存占用、资源使用量、状态码分布、错误率与路径 Top 时序数据。
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudFunctionMetricsRequest"/></param>
        /// <returns><see cref="DescribeCloudFunctionMetricsResponse"/></returns>
        public Task<DescribeCloudFunctionMetricsResponse> DescribeCloudFunctionMetrics(DescribeCloudFunctionMetricsRequest req)
        {
            return InternalRequestAsync<DescribeCloudFunctionMetricsResponse>(req, "DescribeCloudFunctionMetrics");
        }

        /// <summary>
        /// 查询云函数或 Agent 的调用次数、执行时长、内存占用、资源使用量、状态码分布、错误率与路径 Top 时序数据。
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudFunctionMetricsRequest"/></param>
        /// <returns><see cref="DescribeCloudFunctionMetricsResponse"/></returns>
        public DescribeCloudFunctionMetricsResponse DescribeCloudFunctionMetricsSync(DescribeCloudFunctionMetricsRequest req)
        {
            return InternalRequestAsync<DescribeCloudFunctionMetricsResponse>(req, "DescribeCloudFunctionMetrics")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询指定时间范围内站点下各项目的云函数或 Agent 请求总数，按请求数倒序返回最多 1000 个项目。
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudFunctionProjectRequestCountRequest"/></param>
        /// <returns><see cref="DescribeCloudFunctionProjectRequestCountResponse"/></returns>
        public Task<DescribeCloudFunctionProjectRequestCountResponse> DescribeCloudFunctionProjectRequestCount(DescribeCloudFunctionProjectRequestCountRequest req)
        {
            return InternalRequestAsync<DescribeCloudFunctionProjectRequestCountResponse>(req, "DescribeCloudFunctionProjectRequestCount");
        }

        /// <summary>
        /// 查询指定时间范围内站点下各项目的云函数或 Agent 请求总数，按请求数倒序返回最多 1000 个项目。
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudFunctionProjectRequestCountRequest"/></param>
        /// <returns><see cref="DescribeCloudFunctionProjectRequestCountResponse"/></returns>
        public DescribeCloudFunctionProjectRequestCountResponse DescribeCloudFunctionProjectRequestCountSync(DescribeCloudFunctionProjectRequestCountRequest req)
        {
            return InternalRequestAsync<DescribeCloudFunctionProjectRequestCountResponse>(req, "DescribeCloudFunctionProjectRequestCount")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取上传制品用的 COS 桶、地域、目标路径和临时密钥。
        /// </summary>
        /// <param name="req"><see cref="DescribeCosTempTokenRequest"/></param>
        /// <returns><see cref="DescribeCosTempTokenResponse"/></returns>
        public Task<DescribeCosTempTokenResponse> DescribeCosTempToken(DescribeCosTempTokenRequest req)
        {
            return InternalRequestAsync<DescribeCosTempTokenResponse>(req, "DescribeCosTempToken");
        }

        /// <summary>
        /// 获取上传制品用的 COS 桶、地域、目标路径和临时密钥。
        /// </summary>
        /// <param name="req"><see cref="DescribeCosTempTokenRequest"/></param>
        /// <returns><see cref="DescribeCosTempTokenResponse"/></returns>
        public DescribeCosTempTokenResponse DescribeCosTempTokenSync(DescribeCosTempTokenRequest req)
        {
            return InternalRequestAsync<DescribeCosTempTokenResponse>(req, "DescribeCosTempToken")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 列出某库已绑定的项目，按绑定时间降序。
        /// </summary>
        /// <param name="req"><see cref="DescribeDatabaseBindingsRequest"/></param>
        /// <returns><see cref="DescribeDatabaseBindingsResponse"/></returns>
        public Task<DescribeDatabaseBindingsResponse> DescribeDatabaseBindings(DescribeDatabaseBindingsRequest req)
        {
            return InternalRequestAsync<DescribeDatabaseBindingsResponse>(req, "DescribeDatabaseBindings");
        }

        /// <summary>
        /// 列出某库已绑定的项目，按绑定时间降序。
        /// </summary>
        /// <param name="req"><see cref="DescribeDatabaseBindingsRequest"/></param>
        /// <returns><see cref="DescribeDatabaseBindingsResponse"/></returns>
        public DescribeDatabaseBindingsResponse DescribeDatabaseBindingsSync(DescribeDatabaseBindingsRequest req)
        {
            return InternalRequestAsync<DescribeDatabaseBindingsResponse>(req, "DescribeDatabaseBindings")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询单个平台托管 PostgreSQL。不存在或不属于当前账号时返回 InvalidParameter。
        /// </summary>
        /// <param name="req"><see cref="DescribeDatabaseDetailRequest"/></param>
        /// <returns><see cref="DescribeDatabaseDetailResponse"/></returns>
        public Task<DescribeDatabaseDetailResponse> DescribeDatabaseDetail(DescribeDatabaseDetailRequest req)
        {
            return InternalRequestAsync<DescribeDatabaseDetailResponse>(req, "DescribeDatabaseDetail");
        }

        /// <summary>
        /// 查询单个平台托管 PostgreSQL。不存在或不属于当前账号时返回 InvalidParameter。
        /// </summary>
        /// <param name="req"><see cref="DescribeDatabaseDetailRequest"/></param>
        /// <returns><see cref="DescribeDatabaseDetailResponse"/></returns>
        public DescribeDatabaseDetailResponse DescribeDatabaseDetailSync(DescribeDatabaseDetailRequest req)
        {
            return InternalRequestAsync<DescribeDatabaseDetailResponse>(req, "DescribeDatabaseDetail")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 列出 public 下的表和视图。库必须 READY。
        /// </summary>
        /// <param name="req"><see cref="DescribeDatabaseObjectsRequest"/></param>
        /// <returns><see cref="DescribeDatabaseObjectsResponse"/></returns>
        public Task<DescribeDatabaseObjectsResponse> DescribeDatabaseObjects(DescribeDatabaseObjectsRequest req)
        {
            return InternalRequestAsync<DescribeDatabaseObjectsResponse>(req, "DescribeDatabaseObjects");
        }

        /// <summary>
        /// 列出 public 下的表和视图。库必须 READY。
        /// </summary>
        /// <param name="req"><see cref="DescribeDatabaseObjectsRequest"/></param>
        /// <returns><see cref="DescribeDatabaseObjectsResponse"/></returns>
        public DescribeDatabaseObjectsResponse DescribeDatabaseObjectsSync(DescribeDatabaseObjectsRequest req)
        {
            return InternalRequestAsync<DescribeDatabaseObjectsResponse>(req, "DescribeDatabaseObjects")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询账号库数配额。Used 按 AppId 统计未删除的库。Limit 由入参 Plan 决定，缺省 plan-free。
        /// </summary>
        /// <param name="req"><see cref="DescribeDatabaseQuotaRequest"/></param>
        /// <returns><see cref="DescribeDatabaseQuotaResponse"/></returns>
        public Task<DescribeDatabaseQuotaResponse> DescribeDatabaseQuota(DescribeDatabaseQuotaRequest req)
        {
            return InternalRequestAsync<DescribeDatabaseQuotaResponse>(req, "DescribeDatabaseQuota");
        }

        /// <summary>
        /// 查询账号库数配额。Used 按 AppId 统计未删除的库。Limit 由入参 Plan 决定，缺省 plan-free。
        /// </summary>
        /// <param name="req"><see cref="DescribeDatabaseQuotaRequest"/></param>
        /// <returns><see cref="DescribeDatabaseQuotaResponse"/></returns>
        public DescribeDatabaseQuotaResponse DescribeDatabaseQuotaSync(DescribeDatabaseQuotaRequest req)
        {
            return InternalRequestAsync<DescribeDatabaseQuotaResponse>(req, "DescribeDatabaseQuota")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 列出该 AppId 下未删除的库，按创建时间降序。不传 PageSize 时返回全部。
        /// </summary>
        /// <param name="req"><see cref="DescribeDatabasesRequest"/></param>
        /// <returns><see cref="DescribeDatabasesResponse"/></returns>
        public Task<DescribeDatabasesResponse> DescribeDatabases(DescribeDatabasesRequest req)
        {
            return InternalRequestAsync<DescribeDatabasesResponse>(req, "DescribeDatabases");
        }

        /// <summary>
        /// 列出该 AppId 下未删除的库，按创建时间降序。不传 PageSize 时返回全部。
        /// </summary>
        /// <param name="req"><see cref="DescribeDatabasesRequest"/></param>
        /// <returns><see cref="DescribeDatabasesResponse"/></returns>
        public DescribeDatabasesResponse DescribeDatabasesSync(DescribeDatabasesRequest req)
        {
            return InternalRequestAsync<DescribeDatabasesResponse>(req, "DescribeDatabases")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 返回构建日志的访问地址。
        /// </summary>
        /// <param name="req"><see cref="DescribeDeploymentLogRequest"/></param>
        /// <returns><see cref="DescribeDeploymentLogResponse"/></returns>
        public Task<DescribeDeploymentLogResponse> DescribeDeploymentLog(DescribeDeploymentLogRequest req)
        {
            return InternalRequestAsync<DescribeDeploymentLogResponse>(req, "DescribeDeploymentLog");
        }

        /// <summary>
        /// 返回构建日志的访问地址。
        /// </summary>
        /// <param name="req"><see cref="DescribeDeploymentLogRequest"/></param>
        /// <returns><see cref="DescribeDeploymentLogResponse"/></returns>
        public DescribeDeploymentLogResponse DescribeDeploymentLogSync(DescribeDeploymentLogRequest req)
        {
            return InternalRequestAsync<DescribeDeploymentLogResponse>(req, "DescribeDeploymentLog")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询项目的部署记录。
        /// </summary>
        /// <param name="req"><see cref="DescribeDeploymentsRequest"/></param>
        /// <returns><see cref="DescribeDeploymentsResponse"/></returns>
        public Task<DescribeDeploymentsResponse> DescribeDeployments(DescribeDeploymentsRequest req)
        {
            return InternalRequestAsync<DescribeDeploymentsResponse>(req, "DescribeDeployments");
        }

        /// <summary>
        /// 查询项目的部署记录。
        /// </summary>
        /// <param name="req"><see cref="DescribeDeploymentsRequest"/></param>
        /// <returns><see cref="DescribeDeploymentsResponse"/></returns>
        public DescribeDeploymentsResponse DescribeDeploymentsSync(DescribeDeploymentsRequest req)
        {
            return InternalRequestAsync<DescribeDeploymentsResponse>(req, "DescribeDeployments")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询项目下的环境，含内置 Production、Preview 和自定义环境。
        /// </summary>
        /// <param name="req"><see cref="DescribeEnvironmentsRequest"/></param>
        /// <returns><see cref="DescribeEnvironmentsResponse"/></returns>
        public Task<DescribeEnvironmentsResponse> DescribeEnvironments(DescribeEnvironmentsRequest req)
        {
            return InternalRequestAsync<DescribeEnvironmentsResponse>(req, "DescribeEnvironments");
        }

        /// <summary>
        /// 查询项目下的环境，含内置 Production、Preview 和自定义环境。
        /// </summary>
        /// <param name="req"><see cref="DescribeEnvironmentsRequest"/></param>
        /// <returns><see cref="DescribeEnvironmentsResponse"/></returns>
        public DescribeEnvironmentsResponse DescribeEnvironmentsSync(DescribeEnvironmentsRequest req)
        {
            return InternalRequestAsync<DescribeEnvironmentsResponse>(req, "DescribeEnvironments")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 分页查询站点下的事件订阅，支持按项目、事件类型、通知方式和启用状态筛选，按订阅 ID 升序返回。
        /// </summary>
        /// <param name="req"><see cref="DescribeEventSubscriptionsRequest"/></param>
        /// <returns><see cref="DescribeEventSubscriptionsResponse"/></returns>
        public Task<DescribeEventSubscriptionsResponse> DescribeEventSubscriptions(DescribeEventSubscriptionsRequest req)
        {
            return InternalRequestAsync<DescribeEventSubscriptionsResponse>(req, "DescribeEventSubscriptions");
        }

        /// <summary>
        /// 分页查询站点下的事件订阅，支持按项目、事件类型、通知方式和启用状态筛选，按订阅 ID 升序返回。
        /// </summary>
        /// <param name="req"><see cref="DescribeEventSubscriptionsRequest"/></param>
        /// <returns><see cref="DescribeEventSubscriptionsResponse"/></returns>
        public DescribeEventSubscriptionsResponse DescribeEventSubscriptionsSync(DescribeEventSubscriptionsRequest req)
        {
            return InternalRequestAsync<DescribeEventSubscriptionsResponse>(req, "DescribeEventSubscriptions")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询当前账号在指定站点的新 KV 项目绑定。省略所有过滤条件时列出本站新 KV 的绑定；同时传入 NamespaceId 和 ProjectId 时取交集。按 ProjectId 查询时，项目校验可能返回 ResourceNotFound。
        /// </summary>
        /// <param name="req"><see cref="DescribeKVBindingsRequest"/></param>
        /// <returns><see cref="DescribeKVBindingsResponse"/></returns>
        public Task<DescribeKVBindingsResponse> DescribeKVBindings(DescribeKVBindingsRequest req)
        {
            return InternalRequestAsync<DescribeKVBindingsResponse>(req, "DescribeKVBindings");
        }

        /// <summary>
        /// 查询当前账号在指定站点的新 KV 项目绑定。省略所有过滤条件时列出本站新 KV 的绑定；同时传入 NamespaceId 和 ProjectId 时取交集。按 ProjectId 查询时，项目校验可能返回 ResourceNotFound。
        /// </summary>
        /// <param name="req"><see cref="DescribeKVBindingsRequest"/></param>
        /// <returns><see cref="DescribeKVBindingsResponse"/></returns>
        public DescribeKVBindingsResponse DescribeKVBindingsSync(DescribeKVBindingsRequest req)
        {
            return InternalRequestAsync<DescribeKVBindingsResponse>(req, "DescribeKVBindings")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 在指定命名空间内分页列出键名，可按前缀过滤；不返回值。NextCursor 为空字符串时停止翻页。
        /// </summary>
        /// <param name="req"><see cref="DescribeKVKeysRequest"/></param>
        /// <returns><see cref="DescribeKVKeysResponse"/></returns>
        public Task<DescribeKVKeysResponse> DescribeKVKeys(DescribeKVKeysRequest req)
        {
            return InternalRequestAsync<DescribeKVKeysResponse>(req, "DescribeKVKeys");
        }

        /// <summary>
        /// 在指定命名空间内分页列出键名，可按前缀过滤；不返回值。NextCursor 为空字符串时停止翻页。
        /// </summary>
        /// <param name="req"><see cref="DescribeKVKeysRequest"/></param>
        /// <returns><see cref="DescribeKVKeysResponse"/></returns>
        public DescribeKVKeysResponse DescribeKVKeysSync(DescribeKVKeysRequest req)
        {
            return InternalRequestAsync<DescribeKVKeysResponse>(req, "DescribeKVKeys")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询当前账号在指定站点的新 KV 命名空间。省略所有过滤条件时列出本站新 KV；同时传入 NamespaceId 和 Name 时取交集，Name 精确相等，不支持 LIKE 模糊匹配。
        /// </summary>
        /// <param name="req"><see cref="DescribeKVNamespacesRequest"/></param>
        /// <returns><see cref="DescribeKVNamespacesResponse"/></returns>
        public Task<DescribeKVNamespacesResponse> DescribeKVNamespaces(DescribeKVNamespacesRequest req)
        {
            return InternalRequestAsync<DescribeKVNamespacesResponse>(req, "DescribeKVNamespaces");
        }

        /// <summary>
        /// 查询当前账号在指定站点的新 KV 命名空间。省略所有过滤条件时列出本站新 KV；同时传入 NamespaceId 和 Name 时取交集，Name 精确相等，不支持 LIKE 模糊匹配。
        /// </summary>
        /// <param name="req"><see cref="DescribeKVNamespacesRequest"/></param>
        /// <returns><see cref="DescribeKVNamespacesResponse"/></returns>
        public DescribeKVNamespacesResponse DescribeKVNamespacesSync(DescribeKVNamespacesRequest req)
        {
            return InternalRequestAsync<DescribeKVNamespacesResponse>(req, "DescribeKVNamespaces")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 按完整键名读取单条记录。仅确认键不存在时返回 Found=false、Value=null；无权限、命名空间不存在或服务出错均不算缺键。
        /// </summary>
        /// <param name="req"><see cref="DescribeKVRecordRequest"/></param>
        /// <returns><see cref="DescribeKVRecordResponse"/></returns>
        public Task<DescribeKVRecordResponse> DescribeKVRecord(DescribeKVRecordRequest req)
        {
            return InternalRequestAsync<DescribeKVRecordResponse>(req, "DescribeKVRecord");
        }

        /// <summary>
        /// 按完整键名读取单条记录。仅确认键不存在时返回 Found=false、Value=null；无权限、命名空间不存在或服务出错均不算缺键。
        /// </summary>
        /// <param name="req"><see cref="DescribeKVRecordRequest"/></param>
        /// <returns><see cref="DescribeKVRecordResponse"/></returns>
        public DescribeKVRecordResponse DescribeKVRecordSync(DescribeKVRecordRequest req)
        {
            return InternalRequestAsync<DescribeKVRecordResponse>(req, "DescribeKVRecord")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询平台请求中间件。
        /// </summary>
        /// <param name="req"><see cref="DescribePlatformMiddlewareRequest"/></param>
        /// <returns><see cref="DescribePlatformMiddlewareResponse"/></returns>
        public Task<DescribePlatformMiddlewareResponse> DescribePlatformMiddleware(DescribePlatformMiddlewareRequest req)
        {
            return InternalRequestAsync<DescribePlatformMiddlewareResponse>(req, "DescribePlatformMiddleware");
        }

        /// <summary>
        /// 查询平台请求中间件。
        /// </summary>
        /// <param name="req"><see cref="DescribePlatformMiddlewareRequest"/></param>
        /// <returns><see cref="DescribePlatformMiddlewareResponse"/></returns>
        public DescribePlatformMiddlewareResponse DescribePlatformMiddlewareSync(DescribePlatformMiddlewareRequest req)
        {
            return InternalRequestAsync<DescribePlatformMiddlewareResponse>(req, "DescribePlatformMiddleware")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询指定工作空间（站点）下平台请求中间件的环境变量列表，按创建时间倒序。加密变量的 Value 固定返回空字符串；环境变量注入到 fetch(request, env, ctx) 的 env 上，最多 64 个。
        /// </summary>
        /// <param name="req"><see cref="DescribePlatformMiddlewareEnvsRequest"/></param>
        /// <returns><see cref="DescribePlatformMiddlewareEnvsResponse"/></returns>
        public Task<DescribePlatformMiddlewareEnvsResponse> DescribePlatformMiddlewareEnvs(DescribePlatformMiddlewareEnvsRequest req)
        {
            return InternalRequestAsync<DescribePlatformMiddlewareEnvsResponse>(req, "DescribePlatformMiddlewareEnvs");
        }

        /// <summary>
        /// 查询指定工作空间（站点）下平台请求中间件的环境变量列表，按创建时间倒序。加密变量的 Value 固定返回空字符串；环境变量注入到 fetch(request, env, ctx) 的 env 上，最多 64 个。
        /// </summary>
        /// <param name="req"><see cref="DescribePlatformMiddlewareEnvsRequest"/></param>
        /// <returns><see cref="DescribePlatformMiddlewareEnvsResponse"/></returns>
        public DescribePlatformMiddlewareEnvsResponse DescribePlatformMiddlewareEnvsSync(DescribePlatformMiddlewareEnvsRequest req)
        {
            return InternalRequestAsync<DescribePlatformMiddlewareEnvsResponse>(req, "DescribePlatformMiddlewareEnvs")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询指定工作空间（站点）下平台请求中间件的 KV 命名空间绑定列表。绑定变量名会以 js_binding 注入运行时成为全局变量，供中间件脚本调用 KV 方法；NamespaceId 即其它 KV 接口里的 OeKvNsId。
        /// </summary>
        /// <param name="req"><see cref="DescribePlatformMiddlewareKvBindsRequest"/></param>
        /// <returns><see cref="DescribePlatformMiddlewareKvBindsResponse"/></returns>
        public Task<DescribePlatformMiddlewareKvBindsResponse> DescribePlatformMiddlewareKvBinds(DescribePlatformMiddlewareKvBindsRequest req)
        {
            return InternalRequestAsync<DescribePlatformMiddlewareKvBindsResponse>(req, "DescribePlatformMiddlewareKvBinds");
        }

        /// <summary>
        /// 查询指定工作空间（站点）下平台请求中间件的 KV 命名空间绑定列表。绑定变量名会以 js_binding 注入运行时成为全局变量，供中间件脚本调用 KV 方法；NamespaceId 即其它 KV 接口里的 OeKvNsId。
        /// </summary>
        /// <param name="req"><see cref="DescribePlatformMiddlewareKvBindsRequest"/></param>
        /// <returns><see cref="DescribePlatformMiddlewareKvBindsResponse"/></returns>
        public DescribePlatformMiddlewareKvBindsResponse DescribePlatformMiddlewareKvBindsSync(DescribePlatformMiddlewareKvBindsRequest req)
        {
            return InternalRequestAsync<DescribePlatformMiddlewareKvBindsResponse>(req, "DescribePlatformMiddlewareKvBinds")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询平台中间件上传Token。
        /// </summary>
        /// <param name="req"><see cref="DescribePlatformMiddlewareTokenRequest"/></param>
        /// <returns><see cref="DescribePlatformMiddlewareTokenResponse"/></returns>
        public Task<DescribePlatformMiddlewareTokenResponse> DescribePlatformMiddlewareToken(DescribePlatformMiddlewareTokenRequest req)
        {
            return InternalRequestAsync<DescribePlatformMiddlewareTokenResponse>(req, "DescribePlatformMiddlewareToken");
        }

        /// <summary>
        /// 查询平台中间件上传Token。
        /// </summary>
        /// <param name="req"><see cref="DescribePlatformMiddlewareTokenRequest"/></param>
        /// <returns><see cref="DescribePlatformMiddlewareTokenResponse"/></returns>
        public DescribePlatformMiddlewareTokenResponse DescribePlatformMiddlewareTokenSync(DescribePlatformMiddlewareTokenRequest req)
        {
            return InternalRequestAsync<DescribePlatformMiddlewareTokenResponse>(req, "DescribePlatformMiddlewareToken")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 列出某项目已绑定的库，按绑定时间降序。已删除的库不出现。
        /// </summary>
        /// <param name="req"><see cref="DescribeProjectDatabasesRequest"/></param>
        /// <returns><see cref="DescribeProjectDatabasesResponse"/></returns>
        public Task<DescribeProjectDatabasesResponse> DescribeProjectDatabases(DescribeProjectDatabasesRequest req)
        {
            return InternalRequestAsync<DescribeProjectDatabasesResponse>(req, "DescribeProjectDatabases");
        }

        /// <summary>
        /// 列出某项目已绑定的库，按绑定时间降序。已删除的库不出现。
        /// </summary>
        /// <param name="req"><see cref="DescribeProjectDatabasesRequest"/></param>
        /// <returns><see cref="DescribeProjectDatabasesResponse"/></returns>
        public DescribeProjectDatabasesResponse DescribeProjectDatabasesSync(DescribeProjectDatabasesRequest req)
        {
            return InternalRequestAsync<DescribeProjectDatabasesResponse>(req, "DescribeProjectDatabases")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询项目环境变量。不传 Env 时返回全部作用域。
        /// </summary>
        /// <param name="req"><see cref="DescribeProjectEnvsRequest"/></param>
        /// <returns><see cref="DescribeProjectEnvsResponse"/></returns>
        public Task<DescribeProjectEnvsResponse> DescribeProjectEnvs(DescribeProjectEnvsRequest req)
        {
            return InternalRequestAsync<DescribeProjectEnvsResponse>(req, "DescribeProjectEnvs");
        }

        /// <summary>
        /// 查询项目环境变量。不传 Env 时返回全部作用域。
        /// </summary>
        /// <param name="req"><see cref="DescribeProjectEnvsRequest"/></param>
        /// <returns><see cref="DescribeProjectEnvsResponse"/></returns>
        public DescribeProjectEnvsResponse DescribeProjectEnvsSync(DescribeProjectEnvsRequest req)
        {
            return InternalRequestAsync<DescribeProjectEnvsResponse>(req, "DescribeProjectEnvs")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 分页查询站点下的项目。Offset 是页码偏移，后端按 Offset * Limit 跳过。
        /// </summary>
        /// <param name="req"><see cref="DescribeProjectsRequest"/></param>
        /// <returns><see cref="DescribeProjectsResponse"/></returns>
        public Task<DescribeProjectsResponse> DescribeProjects(DescribeProjectsRequest req)
        {
            return InternalRequestAsync<DescribeProjectsResponse>(req, "DescribeProjects");
        }

        /// <summary>
        /// 分页查询站点下的项目。Offset 是页码偏移，后端按 Offset * Limit 跳过。
        /// </summary>
        /// <param name="req"><see cref="DescribeProjectsRequest"/></param>
        /// <returns><see cref="DescribeProjectsResponse"/></returns>
        public DescribeProjectsResponse DescribeProjectsSync(DescribeProjectsRequest req)
        {
            return InternalRequestAsync<DescribeProjectsResponse>(req, "DescribeProjects")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询站点或项目下边缘函数的执行次数、CPU 耗时、挂钟耗时及分位时序数据。
        /// </summary>
        /// <param name="req"><see cref="DescribeTimingFunctionAnalysisDataRequest"/></param>
        /// <returns><see cref="DescribeTimingFunctionAnalysisDataResponse"/></returns>
        public Task<DescribeTimingFunctionAnalysisDataResponse> DescribeTimingFunctionAnalysisData(DescribeTimingFunctionAnalysisDataRequest req)
        {
            return InternalRequestAsync<DescribeTimingFunctionAnalysisDataResponse>(req, "DescribeTimingFunctionAnalysisData");
        }

        /// <summary>
        /// 查询站点或项目下边缘函数的执行次数、CPU 耗时、挂钟耗时及分位时序数据。
        /// </summary>
        /// <param name="req"><see cref="DescribeTimingFunctionAnalysisDataRequest"/></param>
        /// <returns><see cref="DescribeTimingFunctionAnalysisDataResponse"/></returns>
        public DescribeTimingFunctionAnalysisDataResponse DescribeTimingFunctionAnalysisDataSync(DescribeTimingFunctionAnalysisDataRequest req)
        {
            return InternalRequestAsync<DescribeTimingFunctionAnalysisDataResponse>(req, "DescribeTimingFunctionAnalysisData")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询站点或项目下边缘函数总请求数、执行成功数与执行异常数三条时序曲线。
        /// </summary>
        /// <param name="req"><see cref="DescribeTimingFunctionRequestCountDataRequest"/></param>
        /// <returns><see cref="DescribeTimingFunctionRequestCountDataResponse"/></returns>
        public Task<DescribeTimingFunctionRequestCountDataResponse> DescribeTimingFunctionRequestCountData(DescribeTimingFunctionRequestCountDataRequest req)
        {
            return InternalRequestAsync<DescribeTimingFunctionRequestCountDataResponse>(req, "DescribeTimingFunctionRequestCountData");
        }

        /// <summary>
        /// 查询站点或项目下边缘函数总请求数、执行成功数与执行异常数三条时序曲线。
        /// </summary>
        /// <param name="req"><see cref="DescribeTimingFunctionRequestCountDataRequest"/></param>
        /// <returns><see cref="DescribeTimingFunctionRequestCountDataResponse"/></returns>
        public DescribeTimingFunctionRequestCountDataResponse DescribeTimingFunctionRequestCountDataSync(DescribeTimingFunctionRequestCountDataRequest req)
        {
            return InternalRequestAsync<DescribeTimingFunctionRequestCountDataResponse>(req, "DescribeTimingFunctionRequestCountData")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询站点或指定项目下 1XX、2XX、3XX、4XX、5XX 五类 L7 状态码请求数时序曲线。
        /// </summary>
        /// <param name="req"><see cref="DescribeTimingL7StatusCategoryDataRequest"/></param>
        /// <returns><see cref="DescribeTimingL7StatusCategoryDataResponse"/></returns>
        public Task<DescribeTimingL7StatusCategoryDataResponse> DescribeTimingL7StatusCategoryData(DescribeTimingL7StatusCategoryDataRequest req)
        {
            return InternalRequestAsync<DescribeTimingL7StatusCategoryDataResponse>(req, "DescribeTimingL7StatusCategoryData");
        }

        /// <summary>
        /// 查询站点或指定项目下 1XX、2XX、3XX、4XX、5XX 五类 L7 状态码请求数时序曲线。
        /// </summary>
        /// <param name="req"><see cref="DescribeTimingL7StatusCategoryDataRequest"/></param>
        /// <returns><see cref="DescribeTimingL7StatusCategoryDataResponse"/></returns>
        public DescribeTimingL7StatusCategoryDataResponse DescribeTimingL7StatusCategoryDataSync(DescribeTimingL7StatusCategoryDataRequest req)
        {
            return InternalRequestAsync<DescribeTimingL7StatusCategoryDataResponse>(req, "DescribeTimingL7StatusCategoryData")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询项目在站点下的自定义域名和预设域名。
        /// </summary>
        /// <param name="req"><see cref="DescribeZoneCustomDomainsRequest"/></param>
        /// <returns><see cref="DescribeZoneCustomDomainsResponse"/></returns>
        public Task<DescribeZoneCustomDomainsResponse> DescribeZoneCustomDomains(DescribeZoneCustomDomainsRequest req)
        {
            return InternalRequestAsync<DescribeZoneCustomDomainsResponse>(req, "DescribeZoneCustomDomains");
        }

        /// <summary>
        /// 查询项目在站点下的自定义域名和预设域名。
        /// </summary>
        /// <param name="req"><see cref="DescribeZoneCustomDomainsRequest"/></param>
        /// <returns><see cref="DescribeZoneCustomDomainsResponse"/></returns>
        public DescribeZoneCustomDomainsResponse DescribeZoneCustomDomainsSync(DescribeZoneCustomDomainsRequest req)
        {
            return InternalRequestAsync<DescribeZoneCustomDomainsResponse>(req, "DescribeZoneCustomDomains")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询 Makers 站点级 L7 访问时序数据（流量、请求数、带宽），后台自动合并泛域名与非泛域名用量。
        /// </summary>
        /// <param name="req"><see cref="DescribeZoneL7AnalysisDataRequest"/></param>
        /// <returns><see cref="DescribeZoneL7AnalysisDataResponse"/></returns>
        public Task<DescribeZoneL7AnalysisDataResponse> DescribeZoneL7AnalysisData(DescribeZoneL7AnalysisDataRequest req)
        {
            return InternalRequestAsync<DescribeZoneL7AnalysisDataResponse>(req, "DescribeZoneL7AnalysisData");
        }

        /// <summary>
        /// 查询 Makers 站点级 L7 访问时序数据（流量、请求数、带宽），后台自动合并泛域名与非泛域名用量。
        /// </summary>
        /// <param name="req"><see cref="DescribeZoneL7AnalysisDataRequest"/></param>
        /// <returns><see cref="DescribeZoneL7AnalysisDataResponse"/></returns>
        public DescribeZoneL7AnalysisDataResponse DescribeZoneL7AnalysisDataSync(DescribeZoneL7AnalysisDataRequest req)
        {
            return InternalRequestAsync<DescribeZoneL7AnalysisDataResponse>(req, "DescribeZoneL7AnalysisData")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 通过客户本身的 admin 账号来执行 PostgreSQL 数据库的管理操作。
        /// </summary>
        /// <param name="req"><see cref="ExecuteDatabaseStatementRequest"/></param>
        /// <returns><see cref="ExecuteDatabaseStatementResponse"/></returns>
        public Task<ExecuteDatabaseStatementResponse> ExecuteDatabaseStatement(ExecuteDatabaseStatementRequest req)
        {
            return InternalRequestAsync<ExecuteDatabaseStatementResponse>(req, "ExecuteDatabaseStatement");
        }

        /// <summary>
        /// 通过客户本身的 admin 账号来执行 PostgreSQL 数据库的管理操作。
        /// </summary>
        /// <param name="req"><see cref="ExecuteDatabaseStatementRequest"/></param>
        /// <returns><see cref="ExecuteDatabaseStatementResponse"/></returns>
        public ExecuteDatabaseStatementResponse ExecuteDatabaseStatementSync(ExecuteDatabaseStatementRequest req)
        {
            return InternalRequestAsync<ExecuteDatabaseStatementResponse>(req, "ExecuteDatabaseStatement")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改已有绑定的别名。别名不变时直接成功。没有这条绑定返回 ResourceNotFound。
        /// </summary>
        /// <param name="req"><see cref="ModifyDatabaseBindingRequest"/></param>
        /// <returns><see cref="ModifyDatabaseBindingResponse"/></returns>
        public Task<ModifyDatabaseBindingResponse> ModifyDatabaseBinding(ModifyDatabaseBindingRequest req)
        {
            return InternalRequestAsync<ModifyDatabaseBindingResponse>(req, "ModifyDatabaseBinding");
        }

        /// <summary>
        /// 修改已有绑定的别名。别名不变时直接成功。没有这条绑定返回 ResourceNotFound。
        /// </summary>
        /// <param name="req"><see cref="ModifyDatabaseBindingRequest"/></param>
        /// <returns><see cref="ModifyDatabaseBindingResponse"/></returns>
        public ModifyDatabaseBindingResponse ModifyDatabaseBindingSync(ModifyDatabaseBindingRequest req)
        {
            return InternalRequestAsync<ModifyDatabaseBindingResponse>(req, "ModifyDatabaseBinding")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改域名的 HTTP 配置，包括 IPv6、HTTP/2、OCSP 装订、强制 HTTPS 跳转与 HSTS。未传的配置项保持原值。
        /// </summary>
        /// <param name="req"><see cref="ModifyDomainHttpConfigRequest"/></param>
        /// <returns><see cref="ModifyDomainHttpConfigResponse"/></returns>
        public Task<ModifyDomainHttpConfigResponse> ModifyDomainHttpConfig(ModifyDomainHttpConfigRequest req)
        {
            return InternalRequestAsync<ModifyDomainHttpConfigResponse>(req, "ModifyDomainHttpConfig");
        }

        /// <summary>
        /// 修改域名的 HTTP 配置，包括 IPv6、HTTP/2、OCSP 装订、强制 HTTPS 跳转与 HSTS。未传的配置项保持原值。
        /// </summary>
        /// <param name="req"><see cref="ModifyDomainHttpConfigRequest"/></param>
        /// <returns><see cref="ModifyDomainHttpConfigResponse"/></returns>
        public ModifyDomainHttpConfigResponse ModifyDomainHttpConfigSync(ModifyDomainHttpConfigRequest req)
        {
            return InternalRequestAsync<ModifyDomainHttpConfigResponse>(req, "ModifyDomainHttpConfig")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改项目环境的名称、关联分支、自动部署开关或环境专属环境变量，通过 ProjectId + Slug 定位环境，Slug 不可修改。内置环境（Production、Preview）不允许修改名称；Production 始终自动部署，AutoDeploy 对其不生效。传入 EnvVars 时全量替换该环境下可见的环境变量。
        /// </summary>
        /// <param name="req"><see cref="ModifyEnvironmentRequest"/></param>
        /// <returns><see cref="ModifyEnvironmentResponse"/></returns>
        public Task<ModifyEnvironmentResponse> ModifyEnvironment(ModifyEnvironmentRequest req)
        {
            return InternalRequestAsync<ModifyEnvironmentResponse>(req, "ModifyEnvironment");
        }

        /// <summary>
        /// 修改项目环境的名称、关联分支、自动部署开关或环境专属环境变量，通过 ProjectId + Slug 定位环境，Slug 不可修改。内置环境（Production、Preview）不允许修改名称；Production 始终自动部署，AutoDeploy 对其不生效。传入 EnvVars 时全量替换该环境下可见的环境变量。
        /// </summary>
        /// <param name="req"><see cref="ModifyEnvironmentRequest"/></param>
        /// <returns><see cref="ModifyEnvironmentResponse"/></returns>
        public ModifyEnvironmentResponse ModifyEnvironmentSync(ModifyEnvironmentRequest req)
        {
            return InternalRequestAsync<ModifyEnvironmentResponse>(req, "ModifyEnvironment")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改站点下已有事件订阅的项目范围、事件类型、推送地址、鉴权 Token 或启用状态，通过 SubscriptionId 定位订阅，通知方式不可修改。未传入的字段保持不变，ProjectIds、EventTypes 传入即整体替换；至少需要传入一个可修改字段。
        /// </summary>
        /// <param name="req"><see cref="ModifyEventSubscriptionsRequest"/></param>
        /// <returns><see cref="ModifyEventSubscriptionsResponse"/></returns>
        public Task<ModifyEventSubscriptionsResponse> ModifyEventSubscriptions(ModifyEventSubscriptionsRequest req)
        {
            return InternalRequestAsync<ModifyEventSubscriptionsResponse>(req, "ModifyEventSubscriptions");
        }

        /// <summary>
        /// 修改站点下已有事件订阅的项目范围、事件类型、推送地址、鉴权 Token 或启用状态，通过 SubscriptionId 定位订阅，通知方式不可修改。未传入的字段保持不变，ProjectIds、EventTypes 传入即整体替换；至少需要传入一个可修改字段。
        /// </summary>
        /// <param name="req"><see cref="ModifyEventSubscriptionsRequest"/></param>
        /// <returns><see cref="ModifyEventSubscriptionsResponse"/></returns>
        public ModifyEventSubscriptionsResponse ModifyEventSubscriptionsSync(ModifyEventSubscriptionsRequest req)
        {
            return InternalRequestAsync<ModifyEventSubscriptionsResponse>(req, "ModifyEventSubscriptions")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改平台请求中间件。
        /// 此接口无法直接上传文件或上传代码内容，正确步骤如下：
        /// 
        /// 1. 先使用DescribePlatformMiddlewareToken查询腾讯云COS临时秘钥
        /// 2. 使用第一步的临时秘钥将中间件内容传至平台COS桶。
        /// 3. 调用此接口传入DescribePlatformMiddlewareToken返回的SourceKey和FileName。
        /// 
        /// 否则此接口会报错。
        /// </summary>
        /// <param name="req"><see cref="ModifyPlatformMiddlewareRequest"/></param>
        /// <returns><see cref="ModifyPlatformMiddlewareResponse"/></returns>
        public Task<ModifyPlatformMiddlewareResponse> ModifyPlatformMiddleware(ModifyPlatformMiddlewareRequest req)
        {
            return InternalRequestAsync<ModifyPlatformMiddlewareResponse>(req, "ModifyPlatformMiddleware");
        }

        /// <summary>
        /// 修改平台请求中间件。
        /// 此接口无法直接上传文件或上传代码内容，正确步骤如下：
        /// 
        /// 1. 先使用DescribePlatformMiddlewareToken查询腾讯云COS临时秘钥
        /// 2. 使用第一步的临时秘钥将中间件内容传至平台COS桶。
        /// 3. 调用此接口传入DescribePlatformMiddlewareToken返回的SourceKey和FileName。
        /// 
        /// 否则此接口会报错。
        /// </summary>
        /// <param name="req"><see cref="ModifyPlatformMiddlewareRequest"/></param>
        /// <returns><see cref="ModifyPlatformMiddlewareResponse"/></returns>
        public ModifyPlatformMiddlewareResponse ModifyPlatformMiddlewareSync(ModifyPlatformMiddlewareRequest req)
        {
            return InternalRequestAsync<ModifyPlatformMiddlewareResponse>(req, "ModifyPlatformMiddleware")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 按完整目标列表全量覆盖本站点平台请求中间件的环境变量，最多 64 项；漏传的变量会被删除。保存成功后若中间件已发布，会从 COS 重读原文并重新编译下发 js_mod，不刷新泛域名。成功时返回与查询接口相同的 Envs 结构。
        /// </summary>
        /// <param name="req"><see cref="ModifyPlatformMiddlewareEnvsRequest"/></param>
        /// <returns><see cref="ModifyPlatformMiddlewareEnvsResponse"/></returns>
        public Task<ModifyPlatformMiddlewareEnvsResponse> ModifyPlatformMiddlewareEnvs(ModifyPlatformMiddlewareEnvsRequest req)
        {
            return InternalRequestAsync<ModifyPlatformMiddlewareEnvsResponse>(req, "ModifyPlatformMiddlewareEnvs");
        }

        /// <summary>
        /// 按完整目标列表全量覆盖本站点平台请求中间件的环境变量，最多 64 项；漏传的变量会被删除。保存成功后若中间件已发布，会从 COS 重读原文并重新编译下发 js_mod，不刷新泛域名。成功时返回与查询接口相同的 Envs 结构。
        /// </summary>
        /// <param name="req"><see cref="ModifyPlatformMiddlewareEnvsRequest"/></param>
        /// <returns><see cref="ModifyPlatformMiddlewareEnvsResponse"/></returns>
        public ModifyPlatformMiddlewareEnvsResponse ModifyPlatformMiddlewareEnvsSync(ModifyPlatformMiddlewareEnvsRequest req)
        {
            return InternalRequestAsync<ModifyPlatformMiddlewareEnvsResponse>(req, "ModifyPlatformMiddlewareEnvs")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 按完整目标列表全量覆盖本站点平台请求中间件的 KV 绑定，并刷新本站点全部平台泛域名；传空数组清空全部绑定。一个命名空间在同一站点只能绑定一次，变量名也不能重复。
        /// </summary>
        /// <param name="req"><see cref="ModifyPlatformMiddlewareKvBindsRequest"/></param>
        /// <returns><see cref="ModifyPlatformMiddlewareKvBindsResponse"/></returns>
        public Task<ModifyPlatformMiddlewareKvBindsResponse> ModifyPlatformMiddlewareKvBinds(ModifyPlatformMiddlewareKvBindsRequest req)
        {
            return InternalRequestAsync<ModifyPlatformMiddlewareKvBindsResponse>(req, "ModifyPlatformMiddlewareKvBinds");
        }

        /// <summary>
        /// 按完整目标列表全量覆盖本站点平台请求中间件的 KV 绑定，并刷新本站点全部平台泛域名；传空数组清空全部绑定。一个命名空间在同一站点只能绑定一次，变量名也不能重复。
        /// </summary>
        /// <param name="req"><see cref="ModifyPlatformMiddlewareKvBindsRequest"/></param>
        /// <returns><see cref="ModifyPlatformMiddlewareKvBindsResponse"/></returns>
        public ModifyPlatformMiddlewareKvBindsResponse ModifyPlatformMiddlewareKvBindsSync(ModifyPlatformMiddlewareKvBindsRequest req)
        {
            return InternalRequestAsync<ModifyPlatformMiddlewareKvBindsResponse>(req, "ModifyPlatformMiddlewareKvBinds")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改项目名称和构建配置。未传的字段保持原值。
        /// </summary>
        /// <param name="req"><see cref="ModifyProjectRequest"/></param>
        /// <returns><see cref="ModifyProjectResponse"/></returns>
        public Task<ModifyProjectResponse> ModifyProject(ModifyProjectRequest req)
        {
            return InternalRequestAsync<ModifyProjectResponse>(req, "ModifyProject");
        }

        /// <summary>
        /// 修改项目名称和构建配置。未传的字段保持原值。
        /// </summary>
        /// <param name="req"><see cref="ModifyProjectRequest"/></param>
        /// <returns><see cref="ModifyProjectResponse"/></returns>
        public ModifyProjectResponse ModifyProjectSync(ModifyProjectRequest req)
        {
            return InternalRequestAsync<ModifyProjectResponse>(req, "ModifyProject")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 按传入的 EnvVars 写入环境变量。
        /// </summary>
        /// <param name="req"><see cref="ModifyProjectEnvsRequest"/></param>
        /// <returns><see cref="ModifyProjectEnvsResponse"/></returns>
        public Task<ModifyProjectEnvsResponse> ModifyProjectEnvs(ModifyProjectEnvsRequest req)
        {
            return InternalRequestAsync<ModifyProjectEnvsResponse>(req, "ModifyProjectEnvs");
        }

        /// <summary>
        /// 按传入的 EnvVars 写入环境变量。
        /// </summary>
        /// <param name="req"><see cref="ModifyProjectEnvsRequest"/></param>
        /// <returns><see cref="ModifyProjectEnvsResponse"/></returns>
        public ModifyProjectEnvsResponse ModifyProjectEnvsSync(ModifyProjectEnvsRequest req)
        {
            return InternalRequestAsync<ModifyProjectEnvsResponse>(req, "ModifyProjectEnvs")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 把已绑定的自定义域名切到另一个环境。
        /// </summary>
        /// <param name="req"><see cref="ModifyZoneCustomDomainEnvRequest"/></param>
        /// <returns><see cref="ModifyZoneCustomDomainEnvResponse"/></returns>
        public Task<ModifyZoneCustomDomainEnvResponse> ModifyZoneCustomDomainEnv(ModifyZoneCustomDomainEnvRequest req)
        {
            return InternalRequestAsync<ModifyZoneCustomDomainEnvResponse>(req, "ModifyZoneCustomDomainEnv");
        }

        /// <summary>
        /// 把已绑定的自定义域名切到另一个环境。
        /// </summary>
        /// <param name="req"><see cref="ModifyZoneCustomDomainEnvRequest"/></param>
        /// <returns><see cref="ModifyZoneCustomDomainEnvResponse"/></returns>
        public ModifyZoneCustomDomainEnvResponse ModifyZoneCustomDomainEnvSync(ModifyZoneCustomDomainEnvRequest req)
        {
            return InternalRequestAsync<ModifyZoneCustomDomainEnvResponse>(req, "ModifyZoneCustomDomainEnv")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 写入单条文本记录；键已存在时覆盖其值。不支持设置过期时间。存储容量限制只阻止写入；同时达到写操作配额时优先返回 LimitExceeded.CreateKvStorageQuotaExceeded。成功时无业务返回字段。
        /// </summary>
        /// <param name="req"><see cref="PutKVRecordRequest"/></param>
        /// <returns><see cref="PutKVRecordResponse"/></returns>
        public Task<PutKVRecordResponse> PutKVRecord(PutKVRecordRequest req)
        {
            return InternalRequestAsync<PutKVRecordResponse>(req, "PutKVRecord");
        }

        /// <summary>
        /// 写入单条文本记录；键已存在时覆盖其值。不支持设置过期时间。存储容量限制只阻止写入；同时达到写操作配额时优先返回 LimitExceeded.CreateKvStorageQuotaExceeded。成功时无业务返回字段。
        /// </summary>
        /// <param name="req"><see cref="PutKVRecordRequest"/></param>
        /// <returns><see cref="PutKVRecordResponse"/></returns>
        public PutKVRecordResponse PutKVRecordSync(PutKVRecordRequest req)
        {
            return InternalRequestAsync<PutKVRecordResponse>(req, "PutKVRecord")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 下发 Data API 的 pk_、sk_ 和地址。库必须 READY。Scope 只接受 authenticator。不返回数据库密码。
        /// </summary>
        /// <param name="req"><see cref="RevealDatabaseCredentialRequest"/></param>
        /// <returns><see cref="RevealDatabaseCredentialResponse"/></returns>
        public Task<RevealDatabaseCredentialResponse> RevealDatabaseCredential(RevealDatabaseCredentialRequest req)
        {
            return InternalRequestAsync<RevealDatabaseCredentialResponse>(req, "RevealDatabaseCredential");
        }

        /// <summary>
        /// 下发 Data API 的 pk_、sk_ 和地址。库必须 READY。Scope 只接受 authenticator。不返回数据库密码。
        /// </summary>
        /// <param name="req"><see cref="RevealDatabaseCredentialRequest"/></param>
        /// <returns><see cref="RevealDatabaseCredentialResponse"/></returns>
        public RevealDatabaseCredentialResponse RevealDatabaseCredentialSync(RevealDatabaseCredentialRequest req)
        {
            return InternalRequestAsync<RevealDatabaseCredentialResponse>(req, "RevealDatabaseCredential")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 把生产环境切到指定的历史部署：预设域名和 Production 自定义域名指向它，并设为当前生产版本。只能切到 Env 为 Production 且 Status 为 Success 的部署，否则返回 ResourceNotFound。
        /// </summary>
        /// <param name="req"><see cref="RevertDeploymentRequest"/></param>
        /// <returns><see cref="RevertDeploymentResponse"/></returns>
        public Task<RevertDeploymentResponse> RevertDeployment(RevertDeploymentRequest req)
        {
            return InternalRequestAsync<RevertDeploymentResponse>(req, "RevertDeployment");
        }

        /// <summary>
        /// 把生产环境切到指定的历史部署：预设域名和 Production 自定义域名指向它，并设为当前生产版本。只能切到 Env 为 Production 且 Status 为 Success 的部署，否则返回 ResourceNotFound。
        /// </summary>
        /// <param name="req"><see cref="RevertDeploymentRequest"/></param>
        /// <returns><see cref="RevertDeploymentResponse"/></returns>
        public RevertDeploymentResponse RevertDeploymentSync(RevertDeploymentRequest req)
        {
            return InternalRequestAsync<RevertDeploymentResponse>(req, "RevertDeployment")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 更新密钥信息 PUBLISHABLE_KEY ，SECRET_KEY，更新后旧密钥立即失效。项目需要重新部署才能更新到新的密钥，过程中访问会中断。
        /// </summary>
        /// <param name="req"><see cref="RotateDatabaseCredentialRequest"/></param>
        /// <returns><see cref="RotateDatabaseCredentialResponse"/></returns>
        public Task<RotateDatabaseCredentialResponse> RotateDatabaseCredential(RotateDatabaseCredentialRequest req)
        {
            return InternalRequestAsync<RotateDatabaseCredentialResponse>(req, "RotateDatabaseCredential");
        }

        /// <summary>
        /// 更新密钥信息 PUBLISHABLE_KEY ，SECRET_KEY，更新后旧密钥立即失效。项目需要重新部署才能更新到新的密钥，过程中访问会中断。
        /// </summary>
        /// <param name="req"><see cref="RotateDatabaseCredentialRequest"/></param>
        /// <returns><see cref="RotateDatabaseCredentialResponse"/></returns>
        public RotateDatabaseCredentialResponse RotateDatabaseCredentialSync(RotateDatabaseCredentialRequest req)
        {
            return InternalRequestAsync<RotateDatabaseCredentialResponse>(req, "RotateDatabaseCredential")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除一条数据库和项目的绑定。不删库、不删项目。没有这条绑定返回 ResourceNotFound。
        /// </summary>
        /// <param name="req"><see cref="UnbindDatabaseRequest"/></param>
        /// <returns><see cref="UnbindDatabaseResponse"/></returns>
        public Task<UnbindDatabaseResponse> UnbindDatabase(UnbindDatabaseRequest req)
        {
            return InternalRequestAsync<UnbindDatabaseResponse>(req, "UnbindDatabase");
        }

        /// <summary>
        /// 删除一条数据库和项目的绑定。不删库、不删项目。没有这条绑定返回 ResourceNotFound。
        /// </summary>
        /// <param name="req"><see cref="UnbindDatabaseRequest"/></param>
        /// <returns><see cref="UnbindDatabaseResponse"/></returns>
        public UnbindDatabaseResponse UnbindDatabaseSync(UnbindDatabaseRequest req)
        {
            return InternalRequestAsync<UnbindDatabaseResponse>(req, "UnbindDatabase")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 解除指定站点内新 KV 命名空间与项目的绑定。两者均仍有效时，即使绑定已不存在，重复解绑也成功；项目校验可能返回 ResourceNotFound。解绑只修改管理面配置，不会实时撤销已部署版本的访问权；原部署需重新部署或刷新相关配置后才生效。成功时无业务返回字段。
        /// </summary>
        /// <param name="req"><see cref="UnbindKVNamespaceFromProjectRequest"/></param>
        /// <returns><see cref="UnbindKVNamespaceFromProjectResponse"/></returns>
        public Task<UnbindKVNamespaceFromProjectResponse> UnbindKVNamespaceFromProject(UnbindKVNamespaceFromProjectRequest req)
        {
            return InternalRequestAsync<UnbindKVNamespaceFromProjectResponse>(req, "UnbindKVNamespaceFromProject");
        }

        /// <summary>
        /// 解除指定站点内新 KV 命名空间与项目的绑定。两者均仍有效时，即使绑定已不存在，重复解绑也成功；项目校验可能返回 ResourceNotFound。解绑只修改管理面配置，不会实时撤销已部署版本的访问权；原部署需重新部署或刷新相关配置后才生效。成功时无业务返回字段。
        /// </summary>
        /// <param name="req"><see cref="UnbindKVNamespaceFromProjectRequest"/></param>
        /// <returns><see cref="UnbindKVNamespaceFromProjectResponse"/></returns>
        public UnbindKVNamespaceFromProjectResponse UnbindKVNamespaceFromProjectSync(UnbindKVNamespaceFromProjectRequest req)
        {
            return InternalRequestAsync<UnbindKVNamespaceFromProjectResponse>(req, "UnbindKVNamespaceFromProject")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

    }
}
