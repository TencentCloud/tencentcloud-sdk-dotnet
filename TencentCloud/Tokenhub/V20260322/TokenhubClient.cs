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

namespace TencentCloud.Tokenhub.V20260322
{

   using System.Threading.Tasks;
   using TencentCloud.Tokenhub.V20260322.Models;

   public class TokenhubClient : TencentCloud.Common.AbstractClient{

       private const string endpoint = "tokenhub.tencentcloudapi.com";
       private const string version = "2026-03-22";
       private const string sdkVersion = "SDK_NET_3.0.1564";

        /// <summary>
        /// Client constructor.
        /// </summary>
        /// <param name="credential">Credentials.</param>
        /// <param name="region">Region name, such as "ap-guangzhou".</param>
        public TokenhubClient(TencentCloud.Common.Credential credential, string region)
            : this(credential, region, new TencentCloud.Common.Profile.ClientProfile { Language = TencentCloud.Common.Profile.Language.ZH_CN })
        {

        }

        /// <summary>
        /// Client Constructor.
        /// </summary>
        /// <param name="credential">Credentials.</param>
        /// <param name="region">Region name, such as "ap-guangzhou".</param>
        /// <param name="profile">Client profiles.</param>
        public TokenhubClient(TencentCloud.Common.Credential credential, string region, TencentCloud.Common.Profile.ClientProfile profile)
            : base(endpoint, version, credential, region, profile)
        {
            SdkVersion = sdkVersion;
        }

        /// <summary>
        /// 创建 API 密钥。
        /// 
        /// 创建一个新的 API 密钥，创建成功后返回 API 密钥 ID。需指定平台类型、绑定方式和初始状态。
        /// </summary>
        /// <param name="req"><see cref="CreateApiKeyRequest"/></param>
        /// <returns><see cref="CreateApiKeyResponse"/></returns>
        public Task<CreateApiKeyResponse> CreateApiKey(CreateApiKeyRequest req)
        {
            return InternalRequestAsync<CreateApiKeyResponse>(req, "CreateApiKey");
        }

        /// <summary>
        /// 创建 API 密钥。
        /// 
        /// 创建一个新的 API 密钥，创建成功后返回 API 密钥 ID。需指定平台类型、绑定方式和初始状态。
        /// </summary>
        /// <param name="req"><see cref="CreateApiKeyRequest"/></param>
        /// <returns><see cref="CreateApiKeyResponse"/></returns>
        public CreateApiKeyResponse CreateApiKeySync(CreateApiKeyRequest req)
        {
            return InternalRequestAsync<CreateApiKeyResponse>(req, "CreateApiKey")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// <p>创建推理服务，并可指定所属企业空间。不传 WorkspaceId 时，推理服务会创建在账号默认空间。</p>
        /// </summary>
        /// <param name="req"><see cref="CreateEndpointRequest"/></param>
        /// <returns><see cref="CreateEndpointResponse"/></returns>
        public Task<CreateEndpointResponse> CreateEndpoint(CreateEndpointRequest req)
        {
            return InternalRequestAsync<CreateEndpointResponse>(req, "CreateEndpoint");
        }

        /// <summary>
        /// <p>创建推理服务，并可指定所属企业空间。不传 WorkspaceId 时，推理服务会创建在账号默认空间。</p>
        /// </summary>
        /// <param name="req"><see cref="CreateEndpointRequest"/></param>
        /// <returns><see cref="CreateEndpointResponse"/></returns>
        public CreateEndpointResponse CreateEndpointSync(CreateEndpointRequest req)
        {
            return InternalRequestAsync<CreateEndpointResponse>(req, "CreateEndpoint")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建术语库。(单个用户默认最多可以创建50个术语库)
        /// 
        /// 在当前应用下创建一个新的翻译术语库，用于自定义源语言到目标语言的术语映射。创建成功后返回术语库 ID，可通过该 ID 进一步管理术语条目。
        /// </summary>
        /// <param name="req"><see cref="CreateGlossaryRequest"/></param>
        /// <returns><see cref="CreateGlossaryResponse"/></returns>
        public Task<CreateGlossaryResponse> CreateGlossary(CreateGlossaryRequest req)
        {
            return InternalRequestAsync<CreateGlossaryResponse>(req, "CreateGlossary");
        }

        /// <summary>
        /// 创建术语库。(单个用户默认最多可以创建50个术语库)
        /// 
        /// 在当前应用下创建一个新的翻译术语库，用于自定义源语言到目标语言的术语映射。创建成功后返回术语库 ID，可通过该 ID 进一步管理术语条目。
        /// </summary>
        /// <param name="req"><see cref="CreateGlossaryRequest"/></param>
        /// <returns><see cref="CreateGlossaryResponse"/></returns>
        public CreateGlossaryResponse CreateGlossarySync(CreateGlossaryRequest req)
        {
            return InternalRequestAsync<CreateGlossaryResponse>(req, "CreateGlossary")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 批量创建术语条目。
        /// 
        /// 在指定术语库下批量创建术语条目。单次最多创建 100 条。
        /// 单个术语库默认最多总共可以创建10000个术语对
        /// </summary>
        /// <param name="req"><see cref="CreateGlossaryEntriesRequest"/></param>
        /// <returns><see cref="CreateGlossaryEntriesResponse"/></returns>
        public Task<CreateGlossaryEntriesResponse> CreateGlossaryEntries(CreateGlossaryEntriesRequest req)
        {
            return InternalRequestAsync<CreateGlossaryEntriesResponse>(req, "CreateGlossaryEntries");
        }

        /// <summary>
        /// 批量创建术语条目。
        /// 
        /// 在指定术语库下批量创建术语条目。单次最多创建 100 条。
        /// 单个术语库默认最多总共可以创建10000个术语对
        /// </summary>
        /// <param name="req"><see cref="CreateGlossaryEntriesRequest"/></param>
        /// <returns><see cref="CreateGlossaryEntriesResponse"/></returns>
        public CreateGlossaryEntriesResponse CreateGlossaryEntriesSync(CreateGlossaryEntriesRequest req)
        {
            return InternalRequestAsync<CreateGlossaryEntriesResponse>(req, "CreateGlossaryEntries")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建 TokenHub / TokenPlan 调用明细的异步导出任务。
        /// 
        /// 用于将调用明细导出为 CSV 文件，导出内容与 DescribeLogUsageDetail 列表一致（相同的筛选条件），并额外包含 is_postpaid（是否后付费）与 settlement_status（结算状态）两列。
        /// 
        /// 任务创建成功后返回 ExportId，前端通过 DescribeLogUsageDetailExport 轮询任务状态，状态为 Completed 时返回下载链接（COS 签名地址，1 小时有效）。
        /// 
        /// 约束说明：
        /// - 可导出时间跨度上限为主题实际保留期（通过 DescribeLogUsageDetailExport 的 RetentionDays 获知），超出保留期的部分会被自动裁剪，并在响应中通过 Truncated 标记
        /// - 若请求的时间范围完全早于保留期，返回 InvalidParameter
        /// - 导出为异步任务，单次数据量较大时耗时为分钟级，请轮询获取结果
        /// - 结算状态需调用 billing-api 查询，若其不可用则该列留空，不影响导出本身
        /// </summary>
        /// <param name="req"><see cref="CreateLogUsageDetailExportRequest"/></param>
        /// <returns><see cref="CreateLogUsageDetailExportResponse"/></returns>
        public Task<CreateLogUsageDetailExportResponse> CreateLogUsageDetailExport(CreateLogUsageDetailExportRequest req)
        {
            return InternalRequestAsync<CreateLogUsageDetailExportResponse>(req, "CreateLogUsageDetailExport");
        }

        /// <summary>
        /// 创建 TokenHub / TokenPlan 调用明细的异步导出任务。
        /// 
        /// 用于将调用明细导出为 CSV 文件，导出内容与 DescribeLogUsageDetail 列表一致（相同的筛选条件），并额外包含 is_postpaid（是否后付费）与 settlement_status（结算状态）两列。
        /// 
        /// 任务创建成功后返回 ExportId，前端通过 DescribeLogUsageDetailExport 轮询任务状态，状态为 Completed 时返回下载链接（COS 签名地址，1 小时有效）。
        /// 
        /// 约束说明：
        /// - 可导出时间跨度上限为主题实际保留期（通过 DescribeLogUsageDetailExport 的 RetentionDays 获知），超出保留期的部分会被自动裁剪，并在响应中通过 Truncated 标记
        /// - 若请求的时间范围完全早于保留期，返回 InvalidParameter
        /// - 导出为异步任务，单次数据量较大时耗时为分钟级，请轮询获取结果
        /// - 结算状态需调用 billing-api 查询，若其不可用则该列留空，不影响导出本身
        /// </summary>
        /// <param name="req"><see cref="CreateLogUsageDetailExportRequest"/></param>
        /// <returns><see cref="CreateLogUsageDetailExportResponse"/></returns>
        public CreateLogUsageDetailExportResponse CreateLogUsageDetailExportSync(CreateLogUsageDetailExportRequest req)
        {
            return InternalRequestAsync<CreateLogUsageDetailExportResponse>(req, "CreateLogUsageDetailExport")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 批量创建 TokenPlan APIKey。
        /// 
        /// 传入名称前缀和数量，自动按 {ApiKeyName}-{序号} 格式生成名称（如 aaa-1, aaa-2）。允许同名。支持部分成功，最多 100 条。
        /// </summary>
        /// <param name="req"><see cref="CreateTokenPlanApiKeysRequest"/></param>
        /// <returns><see cref="CreateTokenPlanApiKeysResponse"/></returns>
        public Task<CreateTokenPlanApiKeysResponse> CreateTokenPlanApiKeys(CreateTokenPlanApiKeysRequest req)
        {
            return InternalRequestAsync<CreateTokenPlanApiKeysResponse>(req, "CreateTokenPlanApiKeys");
        }

        /// <summary>
        /// 批量创建 TokenPlan APIKey。
        /// 
        /// 传入名称前缀和数量，自动按 {ApiKeyName}-{序号} 格式生成名称（如 aaa-1, aaa-2）。允许同名。支持部分成功，最多 100 条。
        /// </summary>
        /// <param name="req"><see cref="CreateTokenPlanApiKeysRequest"/></param>
        /// <returns><see cref="CreateTokenPlanApiKeysResponse"/></returns>
        public CreateTokenPlanApiKeysResponse CreateTokenPlanApiKeysSync(CreateTokenPlanApiKeysRequest req)
        {
            return InternalRequestAsync<CreateTokenPlanApiKeysResponse>(req, "CreateTokenPlanApiKeys")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 购买套餐（重新开通过期的套餐续费也通过该接口实现，需要额外传已过期套餐teamId。注：续费成功后套餐包总周期数（TotalCycles）会包含历史周期数，实际套餐包生效周期以生效时间（StartTime）和到期时间（ExpireTime）为准）。
        /// 
        /// 发起 TokenPlan 套餐下单并完成支付，成功后返回大订单 ID 及关联的子订单、资源信息。
        /// </summary>
        /// <param name="req"><see cref="CreateTokenPlanTeamOrderAndBuyRequest"/></param>
        /// <returns><see cref="CreateTokenPlanTeamOrderAndBuyResponse"/></returns>
        public Task<CreateTokenPlanTeamOrderAndBuyResponse> CreateTokenPlanTeamOrderAndBuy(CreateTokenPlanTeamOrderAndBuyRequest req)
        {
            return InternalRequestAsync<CreateTokenPlanTeamOrderAndBuyResponse>(req, "CreateTokenPlanTeamOrderAndBuy");
        }

        /// <summary>
        /// 购买套餐（重新开通过期的套餐续费也通过该接口实现，需要额外传已过期套餐teamId。注：续费成功后套餐包总周期数（TotalCycles）会包含历史周期数，实际套餐包生效周期以生效时间（StartTime）和到期时间（ExpireTime）为准）。
        /// 
        /// 发起 TokenPlan 套餐下单并完成支付，成功后返回大订单 ID 及关联的子订单、资源信息。
        /// </summary>
        /// <param name="req"><see cref="CreateTokenPlanTeamOrderAndBuyRequest"/></param>
        /// <returns><see cref="CreateTokenPlanTeamOrderAndBuyResponse"/></returns>
        public CreateTokenPlanTeamOrderAndBuyResponse CreateTokenPlanTeamOrderAndBuySync(CreateTokenPlanTeamOrderAndBuyRequest req)
        {
            return InternalRequestAsync<CreateTokenPlanTeamOrderAndBuyResponse>(req, "CreateTokenPlanTeamOrderAndBuy")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除指定的 API 密钥，同时清理关联的模型绑定关系。
        /// </summary>
        /// <param name="req"><see cref="DeleteApiKeyRequest"/></param>
        /// <returns><see cref="DeleteApiKeyResponse"/></returns>
        public Task<DeleteApiKeyResponse> DeleteApiKey(DeleteApiKeyRequest req)
        {
            return InternalRequestAsync<DeleteApiKeyResponse>(req, "DeleteApiKey");
        }

        /// <summary>
        /// 删除指定的 API 密钥，同时清理关联的模型绑定关系。
        /// </summary>
        /// <param name="req"><see cref="DeleteApiKeyRequest"/></param>
        /// <returns><see cref="DeleteApiKeyResponse"/></returns>
        public DeleteApiKeyResponse DeleteApiKeySync(DeleteApiKeyRequest req)
        {
            return InternalRequestAsync<DeleteApiKeyResponse>(req, "DeleteApiKey")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// <p>删除推理服务。 删除指定的推理服务端点，操作不可逆。调用接口后，若通过 DescribeEndpoint 接口查询不到对应的端点，则表示删除成功。</p>
        /// </summary>
        /// <param name="req"><see cref="DeleteEndpointRequest"/></param>
        /// <returns><see cref="DeleteEndpointResponse"/></returns>
        public Task<DeleteEndpointResponse> DeleteEndpoint(DeleteEndpointRequest req)
        {
            return InternalRequestAsync<DeleteEndpointResponse>(req, "DeleteEndpoint");
        }

        /// <summary>
        /// <p>删除推理服务。 删除指定的推理服务端点，操作不可逆。调用接口后，若通过 DescribeEndpoint 接口查询不到对应的端点，则表示删除成功。</p>
        /// </summary>
        /// <param name="req"><see cref="DeleteEndpointRequest"/></param>
        /// <returns><see cref="DeleteEndpointResponse"/></returns>
        public DeleteEndpointResponse DeleteEndpointSync(DeleteEndpointRequest req)
        {
            return InternalRequestAsync<DeleteEndpointResponse>(req, "DeleteEndpoint")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除术语库。
        /// 
        /// 删除指定的术语库及其下所有术语条目。删除操作幂等，对不存在的术语库返回成功。调用接口后，若通过 DescribeGlossaries 接口查询不到对应术语库，则表示删除成功。
        /// </summary>
        /// <param name="req"><see cref="DeleteGlossaryRequest"/></param>
        /// <returns><see cref="DeleteGlossaryResponse"/></returns>
        public Task<DeleteGlossaryResponse> DeleteGlossary(DeleteGlossaryRequest req)
        {
            return InternalRequestAsync<DeleteGlossaryResponse>(req, "DeleteGlossary");
        }

        /// <summary>
        /// 删除术语库。
        /// 
        /// 删除指定的术语库及其下所有术语条目。删除操作幂等，对不存在的术语库返回成功。调用接口后，若通过 DescribeGlossaries 接口查询不到对应术语库，则表示删除成功。
        /// </summary>
        /// <param name="req"><see cref="DeleteGlossaryRequest"/></param>
        /// <returns><see cref="DeleteGlossaryResponse"/></returns>
        public DeleteGlossaryResponse DeleteGlossarySync(DeleteGlossaryRequest req)
        {
            return InternalRequestAsync<DeleteGlossaryResponse>(req, "DeleteGlossary")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 批量删除术语条目。
        /// 
        /// 在指定术语库下批量删除术语条目。单次最多删除 200 条。若术语库不存在或不属于当前应用，返回 ResourceNotFound 错误。
        /// </summary>
        /// <param name="req"><see cref="DeleteGlossaryEntriesRequest"/></param>
        /// <returns><see cref="DeleteGlossaryEntriesResponse"/></returns>
        public Task<DeleteGlossaryEntriesResponse> DeleteGlossaryEntries(DeleteGlossaryEntriesRequest req)
        {
            return InternalRequestAsync<DeleteGlossaryEntriesResponse>(req, "DeleteGlossaryEntries");
        }

        /// <summary>
        /// 批量删除术语条目。
        /// 
        /// 在指定术语库下批量删除术语条目。单次最多删除 200 条。若术语库不存在或不属于当前应用，返回 ResourceNotFound 错误。
        /// </summary>
        /// <param name="req"><see cref="DeleteGlossaryEntriesRequest"/></param>
        /// <returns><see cref="DeleteGlossaryEntriesResponse"/></returns>
        public DeleteGlossaryEntriesResponse DeleteGlossaryEntriesSync(DeleteGlossaryEntriesRequest req)
        {
            return InternalRequestAsync<DeleteGlossaryEntriesResponse>(req, "DeleteGlossaryEntries")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除 TokenPlan APIKey。
        /// 
        /// 同时删除额度中心子额度包并通知网关清除缓存。
        /// </summary>
        /// <param name="req"><see cref="DeleteTokenPlanApiKeyRequest"/></param>
        /// <returns><see cref="DeleteTokenPlanApiKeyResponse"/></returns>
        public Task<DeleteTokenPlanApiKeyResponse> DeleteTokenPlanApiKey(DeleteTokenPlanApiKeyRequest req)
        {
            return InternalRequestAsync<DeleteTokenPlanApiKeyResponse>(req, "DeleteTokenPlanApiKey");
        }

        /// <summary>
        /// 删除 TokenPlan APIKey。
        /// 
        /// 同时删除额度中心子额度包并通知网关清除缓存。
        /// </summary>
        /// <param name="req"><see cref="DeleteTokenPlanApiKeyRequest"/></param>
        /// <returns><see cref="DeleteTokenPlanApiKeyResponse"/></returns>
        public DeleteTokenPlanApiKeyResponse DeleteTokenPlanApiKeySync(DeleteTokenPlanApiKeyRequest req)
        {
            return InternalRequestAsync<DeleteTokenPlanApiKeyResponse>(req, "DeleteTokenPlanApiKey")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 根据 API 密钥 ID 或密钥值查询 API 密钥详情，返回明文密钥。ApiKeyId 和 ApiKey 至少需传入其一，优先使用 ApiKeyId。
        /// </summary>
        /// <param name="req"><see cref="DescribeApiKeyRequest"/></param>
        /// <returns><see cref="DescribeApiKeyResponse"/></returns>
        public Task<DescribeApiKeyResponse> DescribeApiKey(DescribeApiKeyRequest req)
        {
            return InternalRequestAsync<DescribeApiKeyResponse>(req, "DescribeApiKey");
        }

        /// <summary>
        /// 根据 API 密钥 ID 或密钥值查询 API 密钥详情，返回明文密钥。ApiKeyId 和 ApiKey 至少需传入其一，优先使用 ApiKeyId。
        /// </summary>
        /// <param name="req"><see cref="DescribeApiKeyRequest"/></param>
        /// <returns><see cref="DescribeApiKeyResponse"/></returns>
        public DescribeApiKeyResponse DescribeApiKeySync(DescribeApiKeyRequest req)
        {
            return InternalRequestAsync<DescribeApiKeyResponse>(req, "DescribeApiKey")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// <p>查询 API 密钥列表。
        /// 
        /// 查询当前用户的 API 密钥列表，密钥值脱敏展示。支持分页、过滤和排序。</p>
        /// </summary>
        /// <param name="req"><see cref="DescribeApiKeyListRequest"/></param>
        /// <returns><see cref="DescribeApiKeyListResponse"/></returns>
        public Task<DescribeApiKeyListResponse> DescribeApiKeyList(DescribeApiKeyListRequest req)
        {
            return InternalRequestAsync<DescribeApiKeyListResponse>(req, "DescribeApiKeyList");
        }

        /// <summary>
        /// <p>查询 API 密钥列表。
        /// 
        /// 查询当前用户的 API 密钥列表，密钥值脱敏展示。支持分页、过滤和排序。</p>
        /// </summary>
        /// <param name="req"><see cref="DescribeApiKeyListRequest"/></param>
        /// <returns><see cref="DescribeApiKeyListResponse"/></returns>
        public DescribeApiKeyListResponse DescribeApiKeyListSync(DescribeApiKeyListRequest req)
        {
            return InternalRequestAsync<DescribeApiKeyListResponse>(req, "DescribeApiKeyList")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询推理服务详情。
        /// 
        /// 根据推理服务 ID 查询推理服务的详细信息，包括计费信息、免费额度、API 调用地址等。
        /// </summary>
        /// <param name="req"><see cref="DescribeEndpointRequest"/></param>
        /// <returns><see cref="DescribeEndpointResponse"/></returns>
        public Task<DescribeEndpointResponse> DescribeEndpoint(DescribeEndpointRequest req)
        {
            return InternalRequestAsync<DescribeEndpointResponse>(req, "DescribeEndpoint");
        }

        /// <summary>
        /// 查询推理服务详情。
        /// 
        /// 根据推理服务 ID 查询推理服务的详细信息，包括计费信息、免费额度、API 调用地址等。
        /// </summary>
        /// <param name="req"><see cref="DescribeEndpointRequest"/></param>
        /// <returns><see cref="DescribeEndpointResponse"/></returns>
        public DescribeEndpointResponse DescribeEndpointSync(DescribeEndpointRequest req)
        {
            return InternalRequestAsync<DescribeEndpointResponse>(req, "DescribeEndpoint")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询术语库列表。
        /// 
        /// 查询当前应用下的术语库列表。支持分页、过滤和排序。
        /// </summary>
        /// <param name="req"><see cref="DescribeGlossariesRequest"/></param>
        /// <returns><see cref="DescribeGlossariesResponse"/></returns>
        public Task<DescribeGlossariesResponse> DescribeGlossaries(DescribeGlossariesRequest req)
        {
            return InternalRequestAsync<DescribeGlossariesResponse>(req, "DescribeGlossaries");
        }

        /// <summary>
        /// 查询术语库列表。
        /// 
        /// 查询当前应用下的术语库列表。支持分页、过滤和排序。
        /// </summary>
        /// <param name="req"><see cref="DescribeGlossariesRequest"/></param>
        /// <returns><see cref="DescribeGlossariesResponse"/></returns>
        public DescribeGlossariesResponse DescribeGlossariesSync(DescribeGlossariesRequest req)
        {
            return InternalRequestAsync<DescribeGlossariesResponse>(req, "DescribeGlossaries")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询术语条目列表。
        /// 
        /// 查询指定术语库下的术语条目。支持分页。
        /// </summary>
        /// <param name="req"><see cref="DescribeGlossaryEntriesRequest"/></param>
        /// <returns><see cref="DescribeGlossaryEntriesResponse"/></returns>
        public Task<DescribeGlossaryEntriesResponse> DescribeGlossaryEntries(DescribeGlossaryEntriesRequest req)
        {
            return InternalRequestAsync<DescribeGlossaryEntriesResponse>(req, "DescribeGlossaryEntries");
        }

        /// <summary>
        /// 查询术语条目列表。
        /// 
        /// 查询指定术语库下的术语条目。支持分页。
        /// </summary>
        /// <param name="req"><see cref="DescribeGlossaryEntriesRequest"/></param>
        /// <returns><see cref="DescribeGlossaryEntriesResponse"/></returns>
        public DescribeGlossaryEntriesResponse DescribeGlossaryEntriesSync(DescribeGlossaryEntriesRequest req)
        {
            return InternalRequestAsync<DescribeGlossaryEntriesResponse>(req, "DescribeGlossaryEntries")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询模型能力列表。
        /// 
        /// 支持查询所有能力或指定模型的能力列表，支持分页。
        /// </summary>
        /// <param name="req"><see cref="DescribeModelCapabilityListRequest"/></param>
        /// <returns><see cref="DescribeModelCapabilityListResponse"/></returns>
        public Task<DescribeModelCapabilityListResponse> DescribeModelCapabilityList(DescribeModelCapabilityListRequest req)
        {
            return InternalRequestAsync<DescribeModelCapabilityListResponse>(req, "DescribeModelCapabilityList");
        }

        /// <summary>
        /// 查询模型能力列表。
        /// 
        /// 支持查询所有能力或指定模型的能力列表，支持分页。
        /// </summary>
        /// <param name="req"><see cref="DescribeModelCapabilityListRequest"/></param>
        /// <returns><see cref="DescribeModelCapabilityListResponse"/></returns>
        public DescribeModelCapabilityListResponse DescribeModelCapabilityListSync(DescribeModelCapabilityListRequest req)
        {
            return InternalRequestAsync<DescribeModelCapabilityListResponse>(req, "DescribeModelCapabilityList")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询模型接入点列表。
        /// 
        /// 以模型为基准展示所有在线文本类型模型的接入点概览，支持按状态、计费方式、创建来源等条件筛选，使用 Offset/Limit 分页。支持按 Scope、WorkspaceId 控制查询范围。
        /// </summary>
        /// <param name="req"><see cref="DescribeModelEndpointListRequest"/></param>
        /// <returns><see cref="DescribeModelEndpointListResponse"/></returns>
        public Task<DescribeModelEndpointListResponse> DescribeModelEndpointList(DescribeModelEndpointListRequest req)
        {
            return InternalRequestAsync<DescribeModelEndpointListResponse>(req, "DescribeModelEndpointList");
        }

        /// <summary>
        /// 查询模型接入点列表。
        /// 
        /// 以模型为基准展示所有在线文本类型模型的接入点概览，支持按状态、计费方式、创建来源等条件筛选，使用 Offset/Limit 分页。支持按 Scope、WorkspaceId 控制查询范围。
        /// </summary>
        /// <param name="req"><see cref="DescribeModelEndpointListRequest"/></param>
        /// <returns><see cref="DescribeModelEndpointListResponse"/></returns>
        public DescribeModelEndpointListResponse DescribeModelEndpointListSync(DescribeModelEndpointListRequest req)
        {
            return InternalRequestAsync<DescribeModelEndpointListResponse>(req, "DescribeModelEndpointList")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// <p>查询模型列表。
        /// 
        /// 支持按模型 ID、模型名称等条件筛选，支持分页和排序。</p>
        /// </summary>
        /// <param name="req"><see cref="DescribeModelListRequest"/></param>
        /// <returns><see cref="DescribeModelListResponse"/></returns>
        public Task<DescribeModelListResponse> DescribeModelList(DescribeModelListRequest req)
        {
            return InternalRequestAsync<DescribeModelListResponse>(req, "DescribeModelList");
        }

        /// <summary>
        /// <p>查询模型列表。
        /// 
        /// 支持按模型 ID、模型名称等条件筛选，支持分页和排序。</p>
        /// </summary>
        /// <param name="req"><see cref="DescribeModelListRequest"/></param>
        /// <returns><see cref="DescribeModelListResponse"/></returns>
        public DescribeModelListResponse DescribeModelListSync(DescribeModelListRequest req)
        {
            return InternalRequestAsync<DescribeModelListResponse>(req, "DescribeModelList")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询指定模型的 TPM 和 QPM 配额上限。
        /// </summary>
        /// <param name="req"><see cref="DescribeModelQuotaRequest"/></param>
        /// <returns><see cref="DescribeModelQuotaResponse"/></returns>
        public Task<DescribeModelQuotaResponse> DescribeModelQuota(DescribeModelQuotaRequest req)
        {
            return InternalRequestAsync<DescribeModelQuotaResponse>(req, "DescribeModelQuota");
        }

        /// <summary>
        /// 查询指定模型的 TPM 和 QPM 配额上限。
        /// </summary>
        /// <param name="req"><see cref="DescribeModelQuotaRequest"/></param>
        /// <returns><see cref="DescribeModelQuotaResponse"/></returns>
        public DescribeModelQuotaResponse DescribeModelQuotaSync(DescribeModelQuotaRequest req)
        {
            return InternalRequestAsync<DescribeModelQuotaResponse>(req, "DescribeModelQuota")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询 TokenPlan 套餐详情。
        /// 
        /// 返回套餐基本信息及额度中心主额度包余量。
        /// </summary>
        /// <param name="req"><see cref="DescribeTokenPlanRequest"/></param>
        /// <returns><see cref="DescribeTokenPlanResponse"/></returns>
        public Task<DescribeTokenPlanResponse> DescribeTokenPlan(DescribeTokenPlanRequest req)
        {
            return InternalRequestAsync<DescribeTokenPlanResponse>(req, "DescribeTokenPlan");
        }

        /// <summary>
        /// 查询 TokenPlan 套餐详情。
        /// 
        /// 返回套餐基本信息及额度中心主额度包余量。
        /// </summary>
        /// <param name="req"><see cref="DescribeTokenPlanRequest"/></param>
        /// <returns><see cref="DescribeTokenPlanResponse"/></returns>
        public DescribeTokenPlanResponse DescribeTokenPlanSync(DescribeTokenPlanRequest req)
        {
            return InternalRequestAsync<DescribeTokenPlanResponse>(req, "DescribeTokenPlan")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询 TokenPlan APIKey 详情。
        /// 
        /// 返回 APIKey 完整信息（含明文密钥）及子额度包余量。
        /// </summary>
        /// <param name="req"><see cref="DescribeTokenPlanApiKeyRequest"/></param>
        /// <returns><see cref="DescribeTokenPlanApiKeyResponse"/></returns>
        public Task<DescribeTokenPlanApiKeyResponse> DescribeTokenPlanApiKey(DescribeTokenPlanApiKeyRequest req)
        {
            return InternalRequestAsync<DescribeTokenPlanApiKeyResponse>(req, "DescribeTokenPlanApiKey");
        }

        /// <summary>
        /// 查询 TokenPlan APIKey 详情。
        /// 
        /// 返回 APIKey 完整信息（含明文密钥）及子额度包余量。
        /// </summary>
        /// <param name="req"><see cref="DescribeTokenPlanApiKeyRequest"/></param>
        /// <returns><see cref="DescribeTokenPlanApiKeyResponse"/></returns>
        public DescribeTokenPlanApiKeyResponse DescribeTokenPlanApiKeySync(DescribeTokenPlanApiKeyRequest req)
        {
            return InternalRequestAsync<DescribeTokenPlanApiKeyResponse>(req, "DescribeTokenPlanApiKey")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询 TokenPlan APIKey 列表。
        /// 
        /// 返回指定套餐下的 APIKey 列表，密钥已脱敏。主账号可查看全部，子账号仅可查看自己创建的。
        /// </summary>
        /// <param name="req"><see cref="DescribeTokenPlanApiKeyListRequest"/></param>
        /// <returns><see cref="DescribeTokenPlanApiKeyListResponse"/></returns>
        public Task<DescribeTokenPlanApiKeyListResponse> DescribeTokenPlanApiKeyList(DescribeTokenPlanApiKeyListRequest req)
        {
            return InternalRequestAsync<DescribeTokenPlanApiKeyListResponse>(req, "DescribeTokenPlanApiKeyList");
        }

        /// <summary>
        /// 查询 TokenPlan APIKey 列表。
        /// 
        /// 返回指定套餐下的 APIKey 列表，密钥已脱敏。主账号可查看全部，子账号仅可查看自己创建的。
        /// </summary>
        /// <param name="req"><see cref="DescribeTokenPlanApiKeyListRequest"/></param>
        /// <returns><see cref="DescribeTokenPlanApiKeyListResponse"/></returns>
        public DescribeTokenPlanApiKeyListResponse DescribeTokenPlanApiKeyListSync(DescribeTokenPlanApiKeyListRequest req)
        {
            return InternalRequestAsync<DescribeTokenPlanApiKeyListResponse>(req, "DescribeTokenPlanApiKeyList")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询 TokenPlan APIKey 密钥（明文）。
        /// 
        /// 返回指定 APIKey 的明文密钥值，请妥善保管。
        /// </summary>
        /// <param name="req"><see cref="DescribeTokenPlanApiKeySecretRequest"/></param>
        /// <returns><see cref="DescribeTokenPlanApiKeySecretResponse"/></returns>
        public Task<DescribeTokenPlanApiKeySecretResponse> DescribeTokenPlanApiKeySecret(DescribeTokenPlanApiKeySecretRequest req)
        {
            return InternalRequestAsync<DescribeTokenPlanApiKeySecretResponse>(req, "DescribeTokenPlanApiKeySecret");
        }

        /// <summary>
        /// 查询 TokenPlan APIKey 密钥（明文）。
        /// 
        /// 返回指定 APIKey 的明文密钥值，请妥善保管。
        /// </summary>
        /// <param name="req"><see cref="DescribeTokenPlanApiKeySecretRequest"/></param>
        /// <returns><see cref="DescribeTokenPlanApiKeySecretResponse"/></returns>
        public DescribeTokenPlanApiKeySecretResponse DescribeTokenPlanApiKeySecretSync(DescribeTokenPlanApiKeySecretRequest req)
        {
            return InternalRequestAsync<DescribeTokenPlanApiKeySecretResponse>(req, "DescribeTokenPlanApiKeySecret")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询 TokenPlan APIKey 调用明细。
        /// 
        /// 从 CLS 日志服务查询套餐下的调用明细，按 team_id 过滤，支持游标分页。
        /// </summary>
        /// <param name="req"><see cref="DescribeTokenPlanApiKeyUsageDetailRequest"/></param>
        /// <returns><see cref="DescribeTokenPlanApiKeyUsageDetailResponse"/></returns>
        public Task<DescribeTokenPlanApiKeyUsageDetailResponse> DescribeTokenPlanApiKeyUsageDetail(DescribeTokenPlanApiKeyUsageDetailRequest req)
        {
            return InternalRequestAsync<DescribeTokenPlanApiKeyUsageDetailResponse>(req, "DescribeTokenPlanApiKeyUsageDetail");
        }

        /// <summary>
        /// 查询 TokenPlan APIKey 调用明细。
        /// 
        /// 从 CLS 日志服务查询套餐下的调用明细，按 team_id 过滤，支持游标分页。
        /// </summary>
        /// <param name="req"><see cref="DescribeTokenPlanApiKeyUsageDetailRequest"/></param>
        /// <returns><see cref="DescribeTokenPlanApiKeyUsageDetailResponse"/></returns>
        public DescribeTokenPlanApiKeyUsageDetailResponse DescribeTokenPlanApiKeyUsageDetailSync(DescribeTokenPlanApiKeyUsageDetailRequest req)
        {
            return InternalRequestAsync<DescribeTokenPlanApiKeyUsageDetailResponse>(req, "DescribeTokenPlanApiKeyUsageDetail")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询 TokenPlan 套餐列表。
        /// 
        /// 支持分页、过滤和排序。主账号可查看全部，子账号仅可查看自己创建的。返回结果包含每个套餐关联的额度中心主额度包详情。
        /// </summary>
        /// <param name="req"><see cref="DescribeTokenPlanListRequest"/></param>
        /// <returns><see cref="DescribeTokenPlanListResponse"/></returns>
        public Task<DescribeTokenPlanListResponse> DescribeTokenPlanList(DescribeTokenPlanListRequest req)
        {
            return InternalRequestAsync<DescribeTokenPlanListResponse>(req, "DescribeTokenPlanList");
        }

        /// <summary>
        /// 查询 TokenPlan 套餐列表。
        /// 
        /// 支持分页、过滤和排序。主账号可查看全部，子账号仅可查看自己创建的。返回结果包含每个套餐关联的额度中心主额度包详情。
        /// </summary>
        /// <param name="req"><see cref="DescribeTokenPlanListRequest"/></param>
        /// <returns><see cref="DescribeTokenPlanListResponse"/></returns>
        public DescribeTokenPlanListResponse DescribeTokenPlanListSync(DescribeTokenPlanListRequest req)
        {
            return InternalRequestAsync<DescribeTokenPlanListResponse>(req, "DescribeTokenPlanList")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询个人版套餐详情。
        /// 
        /// 查询指定产品类型的个人版 Token Plan 套餐状态、额度及续费信息。
        /// </summary>
        /// <param name="req"><see cref="DescribeTokenPlanPersonalPackageRequest"/></param>
        /// <returns><see cref="DescribeTokenPlanPersonalPackageResponse"/></returns>
        public Task<DescribeTokenPlanPersonalPackageResponse> DescribeTokenPlanPersonalPackage(DescribeTokenPlanPersonalPackageRequest req)
        {
            return InternalRequestAsync<DescribeTokenPlanPersonalPackageResponse>(req, "DescribeTokenPlanPersonalPackage");
        }

        /// <summary>
        /// 查询个人版套餐详情。
        /// 
        /// 查询指定产品类型的个人版 Token Plan 套餐状态、额度及续费信息。
        /// </summary>
        /// <param name="req"><see cref="DescribeTokenPlanPersonalPackageRequest"/></param>
        /// <returns><see cref="DescribeTokenPlanPersonalPackageResponse"/></returns>
        public DescribeTokenPlanPersonalPackageResponse DescribeTokenPlanPersonalPackageSync(DescribeTokenPlanPersonalPackageRequest req)
        {
            return InternalRequestAsync<DescribeTokenPlanPersonalPackageResponse>(req, "DescribeTokenPlanPersonalPackage")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// <p>查询用量排行列表。
        /// 
        /// 指标族（MetricType）
        /// - `tokens`（默认）：Token 用量统计。支持 Dimension = apikey / endpoint / model。
        ///   返回指标：TotalToken（总）/ InputTotalToken（输入）/ OutputTotalToken（输出）/ CacheTotalToken（读缓存）。
        /// - `search`：联网搜索用量统计。支持 Dimension = apikey / endpoint / model。
        ///   返回指标：SearchRequestCount（搜索请求数）/ SearchCount（搜索引擎调用次数）。
        /// - `apikey_usage`：APIKey 锚定用量统计（某 APIKey 下按模型或接入点展开）。支持 Dimension = endpoint / model。
        ///   返回指标：TotalToken（总 Token）/ InputTotalToken（输入 Token）/ OutputTotalToken（输出 Token）/ CacheTotalToken（读缓存）/ RequestCount（请求次数）/ SuccessCount（成功次数）。
        /// 
        /// 响应内容
        /// - MetricType 字段用于切换指标族，响应回显 MetricType 与 MetricKeys。
        /// - TotalStats：时间窗内全部对象的整段聚合值。
        /// - PageStats：当前翻页内对象的整段聚合值。
        /// - TopList：按MetricKeys[0]降序的对象列表，含整段聚合值与逐时间点曲线。</p>
        /// </summary>
        /// <param name="req"><see cref="DescribeUsageRankListRequest"/></param>
        /// <returns><see cref="DescribeUsageRankListResponse"/></returns>
        public Task<DescribeUsageRankListResponse> DescribeUsageRankList(DescribeUsageRankListRequest req)
        {
            return InternalRequestAsync<DescribeUsageRankListResponse>(req, "DescribeUsageRankList");
        }

        /// <summary>
        /// <p>查询用量排行列表。
        /// 
        /// 指标族（MetricType）
        /// - `tokens`（默认）：Token 用量统计。支持 Dimension = apikey / endpoint / model。
        ///   返回指标：TotalToken（总）/ InputTotalToken（输入）/ OutputTotalToken（输出）/ CacheTotalToken（读缓存）。
        /// - `search`：联网搜索用量统计。支持 Dimension = apikey / endpoint / model。
        ///   返回指标：SearchRequestCount（搜索请求数）/ SearchCount（搜索引擎调用次数）。
        /// - `apikey_usage`：APIKey 锚定用量统计（某 APIKey 下按模型或接入点展开）。支持 Dimension = endpoint / model。
        ///   返回指标：TotalToken（总 Token）/ InputTotalToken（输入 Token）/ OutputTotalToken（输出 Token）/ CacheTotalToken（读缓存）/ RequestCount（请求次数）/ SuccessCount（成功次数）。
        /// 
        /// 响应内容
        /// - MetricType 字段用于切换指标族，响应回显 MetricType 与 MetricKeys。
        /// - TotalStats：时间窗内全部对象的整段聚合值。
        /// - PageStats：当前翻页内对象的整段聚合值。
        /// - TopList：按MetricKeys[0]降序的对象列表，含整段聚合值与逐时间点曲线。</p>
        /// </summary>
        /// <param name="req"><see cref="DescribeUsageRankListRequest"/></param>
        /// <returns><see cref="DescribeUsageRankListResponse"/></returns>
        public DescribeUsageRankListResponse DescribeUsageRankListSync(DescribeUsageRankListRequest req)
        {
            return InternalRequestAsync<DescribeUsageRankListResponse>(req, "DescribeUsageRankList")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 更新 API 密钥绑定。
        /// 
        /// 更新 API 密钥的绑定关系和绑定类型。BindType 为 all 时 Bindings 必须为空，BindType含 custom 时 Bindings 为绑定列表。
        /// </summary>
        /// <param name="req"><see cref="ModifyApiKeyBindingsRequest"/></param>
        /// <returns><see cref="ModifyApiKeyBindingsResponse"/></returns>
        public Task<ModifyApiKeyBindingsResponse> ModifyApiKeyBindings(ModifyApiKeyBindingsRequest req)
        {
            return InternalRequestAsync<ModifyApiKeyBindingsResponse>(req, "ModifyApiKeyBindings");
        }

        /// <summary>
        /// 更新 API 密钥绑定。
        /// 
        /// 更新 API 密钥的绑定关系和绑定类型。BindType 为 all 时 Bindings 必须为空，BindType含 custom 时 Bindings 为绑定列表。
        /// </summary>
        /// <param name="req"><see cref="ModifyApiKeyBindingsRequest"/></param>
        /// <returns><see cref="ModifyApiKeyBindingsResponse"/></returns>
        public ModifyApiKeyBindingsResponse ModifyApiKeyBindingsSync(ModifyApiKeyBindingsRequest req)
        {
            return InternalRequestAsync<ModifyApiKeyBindingsResponse>(req, "ModifyApiKeyBindings")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 更新 API 密钥信息。
        /// 
        /// 更新 API 密钥的备注信息、 IP 白名单和 Token 限额（修改限额推荐使用QuotaDesired参数）。所有可选参数不传表示不修改。
        /// </summary>
        /// <param name="req"><see cref="ModifyApiKeyInfoRequest"/></param>
        /// <returns><see cref="ModifyApiKeyInfoResponse"/></returns>
        public Task<ModifyApiKeyInfoResponse> ModifyApiKeyInfo(ModifyApiKeyInfoRequest req)
        {
            return InternalRequestAsync<ModifyApiKeyInfoResponse>(req, "ModifyApiKeyInfo");
        }

        /// <summary>
        /// 更新 API 密钥信息。
        /// 
        /// 更新 API 密钥的备注信息、 IP 白名单和 Token 限额（修改限额推荐使用QuotaDesired参数）。所有可选参数不传表示不修改。
        /// </summary>
        /// <param name="req"><see cref="ModifyApiKeyInfoRequest"/></param>
        /// <returns><see cref="ModifyApiKeyInfoResponse"/></returns>
        public ModifyApiKeyInfoResponse ModifyApiKeyInfoSync(ModifyApiKeyInfoRequest req)
        {
            return InternalRequestAsync<ModifyApiKeyInfoResponse>(req, "ModifyApiKeyInfo")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 更新 API 密钥的启用或禁用状态。
        /// </summary>
        /// <param name="req"><see cref="ModifyApiKeyStatusRequest"/></param>
        /// <returns><see cref="ModifyApiKeyStatusResponse"/></returns>
        public Task<ModifyApiKeyStatusResponse> ModifyApiKeyStatus(ModifyApiKeyStatusRequest req)
        {
            return InternalRequestAsync<ModifyApiKeyStatusResponse>(req, "ModifyApiKeyStatus");
        }

        /// <summary>
        /// 更新 API 密钥的启用或禁用状态。
        /// </summary>
        /// <param name="req"><see cref="ModifyApiKeyStatusRequest"/></param>
        /// <returns><see cref="ModifyApiKeyStatusResponse"/></returns>
        public ModifyApiKeyStatusResponse ModifyApiKeyStatusSync(ModifyApiKeyStatusRequest req)
        {
            return InternalRequestAsync<ModifyApiKeyStatusResponse>(req, "ModifyApiKeyStatus")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// <p>修改推理服务。
        /// 
        /// 修改推理服务的属性，支持修改服务名称、QPM/TPM 限流上限、TPM 包续费设置、智能路由开关和手动重试 TPM 购买。
        /// 
        /// 注意事项：
        /// - 不支持通过本接口切换计费类型（ChargeType），计费类型仅可在创建推理服务（CreateEndpoint）时指定。
        /// - 不支持通过本接口修改 TPM 预付费保障包的 quota（TpmInputLimit/TpmOutputLimit/TimeSpan），这些值仅可在创建推理服务时指定。
        /// - 当 RetryTPMPurchase 为 true 时，系统会异步重试 TPM 包购买，调用后需轮询推理服务状态确认结果。</p>
        /// </summary>
        /// <param name="req"><see cref="ModifyEndpointRequest"/></param>
        /// <returns><see cref="ModifyEndpointResponse"/></returns>
        public Task<ModifyEndpointResponse> ModifyEndpoint(ModifyEndpointRequest req)
        {
            return InternalRequestAsync<ModifyEndpointResponse>(req, "ModifyEndpoint");
        }

        /// <summary>
        /// <p>修改推理服务。
        /// 
        /// 修改推理服务的属性，支持修改服务名称、QPM/TPM 限流上限、TPM 包续费设置、智能路由开关和手动重试 TPM 购买。
        /// 
        /// 注意事项：
        /// - 不支持通过本接口切换计费类型（ChargeType），计费类型仅可在创建推理服务（CreateEndpoint）时指定。
        /// - 不支持通过本接口修改 TPM 预付费保障包的 quota（TpmInputLimit/TpmOutputLimit/TimeSpan），这些值仅可在创建推理服务时指定。
        /// - 当 RetryTPMPurchase 为 true 时，系统会异步重试 TPM 包购买，调用后需轮询推理服务状态确认结果。</p>
        /// </summary>
        /// <param name="req"><see cref="ModifyEndpointRequest"/></param>
        /// <returns><see cref="ModifyEndpointResponse"/></returns>
        public ModifyEndpointResponse ModifyEndpointSync(ModifyEndpointRequest req)
        {
            return InternalRequestAsync<ModifyEndpointResponse>(req, "ModifyEndpoint")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 批量修改术语条目。
        /// 
        /// 在指定术语库下批量修改术语条目。单次最多修改 200 条。
        /// </summary>
        /// <param name="req"><see cref="ModifyGlossaryEntriesRequest"/></param>
        /// <returns><see cref="ModifyGlossaryEntriesResponse"/></returns>
        public Task<ModifyGlossaryEntriesResponse> ModifyGlossaryEntries(ModifyGlossaryEntriesRequest req)
        {
            return InternalRequestAsync<ModifyGlossaryEntriesResponse>(req, "ModifyGlossaryEntries");
        }

        /// <summary>
        /// 批量修改术语条目。
        /// 
        /// 在指定术语库下批量修改术语条目。单次最多修改 200 条。
        /// </summary>
        /// <param name="req"><see cref="ModifyGlossaryEntriesRequest"/></param>
        /// <returns><see cref="ModifyGlossaryEntriesResponse"/></returns>
        public ModifyGlossaryEntriesResponse ModifyGlossaryEntriesSync(ModifyGlossaryEntriesRequest req)
        {
            return InternalRequestAsync<ModifyGlossaryEntriesResponse>(req, "ModifyGlossaryEntries")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改 TokenPlan APIKey 配置（网关关注字段）。
        /// 
        /// 修改后自动通知网关更新缓存并同步额度中心。
        /// </summary>
        /// <param name="req"><see cref="ModifyTokenPlanApiKeyRequest"/></param>
        /// <returns><see cref="ModifyTokenPlanApiKeyResponse"/></returns>
        public Task<ModifyTokenPlanApiKeyResponse> ModifyTokenPlanApiKey(ModifyTokenPlanApiKeyRequest req)
        {
            return InternalRequestAsync<ModifyTokenPlanApiKeyResponse>(req, "ModifyTokenPlanApiKey");
        }

        /// <summary>
        /// 修改 TokenPlan APIKey 配置（网关关注字段）。
        /// 
        /// 修改后自动通知网关更新缓存并同步额度中心。
        /// </summary>
        /// <param name="req"><see cref="ModifyTokenPlanApiKeyRequest"/></param>
        /// <returns><see cref="ModifyTokenPlanApiKeyResponse"/></returns>
        public ModifyTokenPlanApiKeyResponse ModifyTokenPlanApiKeySync(ModifyTokenPlanApiKeyRequest req)
        {
            return InternalRequestAsync<ModifyTokenPlanApiKeyResponse>(req, "ModifyTokenPlanApiKey")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 重置 TokenPlan APIKey 密钥。
        /// 
        /// 重新生成密钥值，密钥版本号递增，旧密钥立即失效。APIKey ID 不变。重置后需通过 DescribeTokenPlanApiKeySecret 查询新密钥。
        /// </summary>
        /// <param name="req"><see cref="ModifyTokenPlanApiKeySecretRequest"/></param>
        /// <returns><see cref="ModifyTokenPlanApiKeySecretResponse"/></returns>
        public Task<ModifyTokenPlanApiKeySecretResponse> ModifyTokenPlanApiKeySecret(ModifyTokenPlanApiKeySecretRequest req)
        {
            return InternalRequestAsync<ModifyTokenPlanApiKeySecretResponse>(req, "ModifyTokenPlanApiKeySecret");
        }

        /// <summary>
        /// 重置 TokenPlan APIKey 密钥。
        /// 
        /// 重新生成密钥值，密钥版本号递增，旧密钥立即失效。APIKey ID 不变。重置后需通过 DescribeTokenPlanApiKeySecret 查询新密钥。
        /// </summary>
        /// <param name="req"><see cref="ModifyTokenPlanApiKeySecretRequest"/></param>
        /// <returns><see cref="ModifyTokenPlanApiKeySecretResponse"/></returns>
        public ModifyTokenPlanApiKeySecretResponse ModifyTokenPlanApiKeySecretSync(ModifyTokenPlanApiKeySecretRequest req)
        {
            return InternalRequestAsync<ModifyTokenPlanApiKeySecretResponse>(req, "ModifyTokenPlanApiKeySecret")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 续费套餐。
        /// 
        /// 对已有的 TokenPlan 套餐发起续费下单并完成支付，成功后返回大订单 ID 及关联的子订单、资源信息。
        /// </summary>
        /// <param name="req"><see cref="RenewTokenPlanTeamOrderRequest"/></param>
        /// <returns><see cref="RenewTokenPlanTeamOrderResponse"/></returns>
        public Task<RenewTokenPlanTeamOrderResponse> RenewTokenPlanTeamOrder(RenewTokenPlanTeamOrderRequest req)
        {
            return InternalRequestAsync<RenewTokenPlanTeamOrderResponse>(req, "RenewTokenPlanTeamOrder");
        }

        /// <summary>
        /// 续费套餐。
        /// 
        /// 对已有的 TokenPlan 套餐发起续费下单并完成支付，成功后返回大订单 ID 及关联的子订单、资源信息。
        /// </summary>
        /// <param name="req"><see cref="RenewTokenPlanTeamOrderRequest"/></param>
        /// <returns><see cref="RenewTokenPlanTeamOrderResponse"/></returns>
        public RenewTokenPlanTeamOrderResponse RenewTokenPlanTeamOrderSync(RenewTokenPlanTeamOrderRequest req)
        {
            return InternalRequestAsync<RenewTokenPlanTeamOrderResponse>(req, "RenewTokenPlanTeamOrder")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 升配套餐。
        /// 
        /// 对已有的 TokenPlan 套餐发起升配下单并完成支付，扩容积分或 Token 额度，成功后返回大订单 ID 及关联的子订单、资源信息。新额度必须大于当前额度。
        /// </summary>
        /// <param name="req"><see cref="UpgradeTokenPlanTeamOrderRequest"/></param>
        /// <returns><see cref="UpgradeTokenPlanTeamOrderResponse"/></returns>
        public Task<UpgradeTokenPlanTeamOrderResponse> UpgradeTokenPlanTeamOrder(UpgradeTokenPlanTeamOrderRequest req)
        {
            return InternalRequestAsync<UpgradeTokenPlanTeamOrderResponse>(req, "UpgradeTokenPlanTeamOrder");
        }

        /// <summary>
        /// 升配套餐。
        /// 
        /// 对已有的 TokenPlan 套餐发起升配下单并完成支付，扩容积分或 Token 额度，成功后返回大订单 ID 及关联的子订单、资源信息。新额度必须大于当前额度。
        /// </summary>
        /// <param name="req"><see cref="UpgradeTokenPlanTeamOrderRequest"/></param>
        /// <returns><see cref="UpgradeTokenPlanTeamOrderResponse"/></returns>
        public UpgradeTokenPlanTeamOrderResponse UpgradeTokenPlanTeamOrderSync(UpgradeTokenPlanTeamOrderRequest req)
        {
            return InternalRequestAsync<UpgradeTokenPlanTeamOrderResponse>(req, "UpgradeTokenPlanTeamOrder")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

    }
}
