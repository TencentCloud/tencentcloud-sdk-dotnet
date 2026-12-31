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

namespace TencentCloud.Tione.V20211111
{

   using System.Threading.Tasks;
   using TencentCloud.Tione.V20211111.Models;

   public class TioneClient : TencentCloud.Common.AbstractClient{

       private const string endpoint = "tione.tencentcloudapi.com";
       private const string version = "2021-11-11";
       private const string sdkVersion = "SDK_NET_3.0.1563";

        /// <summary>
        /// Client constructor.
        /// </summary>
        /// <param name="credential">Credentials.</param>
        /// <param name="region">Region name, such as "ap-guangzhou".</param>
        public TioneClient(TencentCloud.Common.Credential credential, string region)
            : this(credential, region, new TencentCloud.Common.Profile.ClientProfile { Language = TencentCloud.Common.Profile.Language.ZH_CN })
        {

        }

        /// <summary>
        /// Client Constructor.
        /// </summary>
        /// <param name="credential">Credentials.</param>
        /// <param name="region">Region name, such as "ap-guangzhou".</param>
        /// <param name="profile">Client profiles.</param>
        public TioneClient(TencentCloud.Common.Credential credential, string region, TencentCloud.Common.Profile.ClientProfile profile)
            : base(endpoint, version, credential, region, profile)
        {
            SdkVersion = sdkVersion;
        }

        /// <summary>
        /// 该接口支持与自行部署的大模型的聊天。
        /// 
        /// 使用该接口调用时需要携带腾讯云的密钥信息用于身份信息鉴权，建议通过腾讯云的云 API SDK调用，具体可以参考
        /// https://cloud.tencent.com/document/product/1278/85305
        /// </summary>
        /// <param name="req"><see cref="ChatCompletionRequest"/></param>
        /// <returns><see cref="ChatCompletionResponse"/></returns>
        public Task<ChatCompletionResponse> ChatCompletion(ChatCompletionRequest req)
        {
            return InternalRequestAsync<ChatCompletionResponse>(req, "ChatCompletion");
        }

        /// <summary>
        /// 该接口支持与自行部署的大模型的聊天。
        /// 
        /// 使用该接口调用时需要携带腾讯云的密钥信息用于身份信息鉴权，建议通过腾讯云的云 API SDK调用，具体可以参考
        /// https://cloud.tencent.com/document/product/1278/85305
        /// </summary>
        /// <param name="req"><see cref="ChatCompletionRequest"/></param>
        /// <returns><see cref="ChatCompletionResponse"/></returns>
        public ChatCompletionResponse ChatCompletionSync(ChatCompletionRequest req)
        {
            return InternalRequestAsync<ChatCompletionResponse>(req, "ChatCompletion")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建聚合指标配置
        /// </summary>
        /// <param name="req"><see cref="CreateAggregatedMetricConfigRequest"/></param>
        /// <returns><see cref="CreateAggregatedMetricConfigResponse"/></returns>
        public Task<CreateAggregatedMetricConfigResponse> CreateAggregatedMetricConfig(CreateAggregatedMetricConfigRequest req)
        {
            return InternalRequestAsync<CreateAggregatedMetricConfigResponse>(req, "CreateAggregatedMetricConfig");
        }

        /// <summary>
        /// 创建聚合指标配置
        /// </summary>
        /// <param name="req"><see cref="CreateAggregatedMetricConfigRequest"/></param>
        /// <returns><see cref="CreateAggregatedMetricConfigResponse"/></returns>
        public CreateAggregatedMetricConfigResponse CreateAggregatedMetricConfigSync(CreateAggregatedMetricConfigRequest req)
        {
            return InternalRequestAsync<CreateAggregatedMetricConfigResponse>(req, "CreateAggregatedMetricConfig")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建基线标准
        /// </summary>
        /// <param name="req"><see cref="CreateBaselineRequest"/></param>
        /// <returns><see cref="CreateBaselineResponse"/></returns>
        public Task<CreateBaselineResponse> CreateBaseline(CreateBaselineRequest req)
        {
            return InternalRequestAsync<CreateBaselineResponse>(req, "CreateBaseline");
        }

        /// <summary>
        /// 创建基线标准
        /// </summary>
        /// <param name="req"><see cref="CreateBaselineRequest"/></param>
        /// <returns><see cref="CreateBaselineResponse"/></returns>
        public CreateBaselineResponse CreateBaselineSync(CreateBaselineRequest req)
        {
            return InternalRequestAsync<CreateBaselineResponse>(req, "CreateBaseline")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建纳管预检查任务
        /// </summary>
        /// <param name="req"><see cref="CreateBillingInstanceSemiCheckTaskRequest"/></param>
        /// <returns><see cref="CreateBillingInstanceSemiCheckTaskResponse"/></returns>
        public Task<CreateBillingInstanceSemiCheckTaskResponse> CreateBillingInstanceSemiCheckTask(CreateBillingInstanceSemiCheckTaskRequest req)
        {
            return InternalRequestAsync<CreateBillingInstanceSemiCheckTaskResponse>(req, "CreateBillingInstanceSemiCheckTask");
        }

        /// <summary>
        /// 创建纳管预检查任务
        /// </summary>
        /// <param name="req"><see cref="CreateBillingInstanceSemiCheckTaskRequest"/></param>
        /// <returns><see cref="CreateBillingInstanceSemiCheckTaskResponse"/></returns>
        public CreateBillingInstanceSemiCheckTaskResponse CreateBillingInstanceSemiCheckTaskSync(CreateBillingInstanceSemiCheckTaskRequest req)
        {
            return InternalRequestAsync<CreateBillingInstanceSemiCheckTaskResponse>(req, "CreateBillingInstanceSemiCheckTask")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建按量计费的资源组纳管节点
        /// </summary>
        /// <param name="req"><see cref="CreateBillingPostpaidSWInstancesRequest"/></param>
        /// <returns><see cref="CreateBillingPostpaidSWInstancesResponse"/></returns>
        public Task<CreateBillingPostpaidSWInstancesResponse> CreateBillingPostpaidSWInstances(CreateBillingPostpaidSWInstancesRequest req)
        {
            return InternalRequestAsync<CreateBillingPostpaidSWInstancesResponse>(req, "CreateBillingPostpaidSWInstances");
        }

        /// <summary>
        /// 创建按量计费的资源组纳管节点
        /// </summary>
        /// <param name="req"><see cref="CreateBillingPostpaidSWInstancesRequest"/></param>
        /// <returns><see cref="CreateBillingPostpaidSWInstancesResponse"/></returns>
        public CreateBillingPostpaidSWInstancesResponse CreateBillingPostpaidSWInstancesSync(CreateBillingPostpaidSWInstancesRequest req)
        {
            return InternalRequestAsync<CreateBillingPostpaidSWInstancesResponse>(req, "CreateBillingPostpaidSWInstances")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建资源组
        /// </summary>
        /// <param name="req"><see cref="CreateBillingResourceGroupRequest"/></param>
        /// <returns><see cref="CreateBillingResourceGroupResponse"/></returns>
        public Task<CreateBillingResourceGroupResponse> CreateBillingResourceGroup(CreateBillingResourceGroupRequest req)
        {
            return InternalRequestAsync<CreateBillingResourceGroupResponse>(req, "CreateBillingResourceGroup");
        }

        /// <summary>
        /// 创建资源组
        /// </summary>
        /// <param name="req"><see cref="CreateBillingResourceGroupRequest"/></param>
        /// <returns><see cref="CreateBillingResourceGroupResponse"/></returns>
        public CreateBillingResourceGroupResponse CreateBillingResourceGroupSync(CreateBillingResourceGroupRequest req)
        {
            return InternalRequestAsync<CreateBillingResourceGroupResponse>(req, "CreateBillingResourceGroup")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 真实下单购买节点请至控制台！
        /// 此接口仅用于校验子账号添加资源组节点资格(CAM鉴权)；
        /// 支持场景(资源组添加节点);
        /// </summary>
        /// <param name="req"><see cref="CreateBillingResourceInstanceRequest"/></param>
        /// <returns><see cref="CreateBillingResourceInstanceResponse"/></returns>
        public Task<CreateBillingResourceInstanceResponse> CreateBillingResourceInstance(CreateBillingResourceInstanceRequest req)
        {
            return InternalRequestAsync<CreateBillingResourceInstanceResponse>(req, "CreateBillingResourceInstance");
        }

        /// <summary>
        /// 真实下单购买节点请至控制台！
        /// 此接口仅用于校验子账号添加资源组节点资格(CAM鉴权)；
        /// 支持场景(资源组添加节点);
        /// </summary>
        /// <param name="req"><see cref="CreateBillingResourceInstanceRequest"/></param>
        /// <returns><see cref="CreateBillingResourceInstanceResponse"/></returns>
        public CreateBillingResourceInstanceResponse CreateBillingResourceInstanceSync(CreateBillingResourceInstanceRequest req)
        {
            return InternalRequestAsync<CreateBillingResourceInstanceResponse>(req, "CreateBillingResourceInstance")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建资源组节点健康检测任务
        /// </summary>
        /// <param name="req"><see cref="CreateBillingResourceInstanceHealthCheckTaskRequest"/></param>
        /// <returns><see cref="CreateBillingResourceInstanceHealthCheckTaskResponse"/></returns>
        public Task<CreateBillingResourceInstanceHealthCheckTaskResponse> CreateBillingResourceInstanceHealthCheckTask(CreateBillingResourceInstanceHealthCheckTaskRequest req)
        {
            return InternalRequestAsync<CreateBillingResourceInstanceHealthCheckTaskResponse>(req, "CreateBillingResourceInstanceHealthCheckTask");
        }

        /// <summary>
        /// 创建资源组节点健康检测任务
        /// </summary>
        /// <param name="req"><see cref="CreateBillingResourceInstanceHealthCheckTaskRequest"/></param>
        /// <returns><see cref="CreateBillingResourceInstanceHealthCheckTaskResponse"/></returns>
        public CreateBillingResourceInstanceHealthCheckTaskResponse CreateBillingResourceInstanceHealthCheckTaskSync(CreateBillingResourceInstanceHealthCheckTaskRequest req)
        {
            return InternalRequestAsync<CreateBillingResourceInstanceHealthCheckTaskResponse>(req, "CreateBillingResourceInstanceHealthCheckTask")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建数据源
        /// </summary>
        /// <param name="req"><see cref="CreateDataSourceRequest"/></param>
        /// <returns><see cref="CreateDataSourceResponse"/></returns>
        public Task<CreateDataSourceResponse> CreateDataSource(CreateDataSourceRequest req)
        {
            return InternalRequestAsync<CreateDataSourceResponse>(req, "CreateDataSource");
        }

        /// <summary>
        /// 创建数据源
        /// </summary>
        /// <param name="req"><see cref="CreateDataSourceRequest"/></param>
        /// <returns><see cref="CreateDataSourceResponse"/></returns>
        public CreateDataSourceResponse CreateDataSourceSync(CreateDataSourceRequest req)
        {
            return InternalRequestAsync<CreateDataSourceResponse>(req, "CreateDataSource")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建数据集
        /// </summary>
        /// <param name="req"><see cref="CreateDatasetRequest"/></param>
        /// <returns><see cref="CreateDatasetResponse"/></returns>
        public Task<CreateDatasetResponse> CreateDataset(CreateDatasetRequest req)
        {
            return InternalRequestAsync<CreateDatasetResponse>(req, "CreateDataset");
        }

        /// <summary>
        /// 创建数据集
        /// </summary>
        /// <param name="req"><see cref="CreateDatasetRequest"/></param>
        /// <returns><see cref="CreateDatasetResponse"/></returns>
        public CreateDatasetResponse CreateDatasetSync(CreateDatasetRequest req)
        {
            return InternalRequestAsync<CreateDatasetResponse>(req, "CreateDataset")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建评测任务配置
        /// </summary>
        /// <param name="req"><see cref="CreateEvaluationCustomSpecRequest"/></param>
        /// <returns><see cref="CreateEvaluationCustomSpecResponse"/></returns>
        public Task<CreateEvaluationCustomSpecResponse> CreateEvaluationCustomSpec(CreateEvaluationCustomSpecRequest req)
        {
            return InternalRequestAsync<CreateEvaluationCustomSpecResponse>(req, "CreateEvaluationCustomSpec");
        }

        /// <summary>
        /// 创建评测任务配置
        /// </summary>
        /// <param name="req"><see cref="CreateEvaluationCustomSpecRequest"/></param>
        /// <returns><see cref="CreateEvaluationCustomSpecResponse"/></returns>
        public CreateEvaluationCustomSpecResponse CreateEvaluationCustomSpecSync(CreateEvaluationCustomSpecRequest req)
        {
            return InternalRequestAsync<CreateEvaluationCustomSpecResponse>(req, "CreateEvaluationCustomSpec")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建评测的数据集指标配置
        /// 备注：因为数据集可能含有15个指标，每个指标可能含有10个步骤，每个步骤可能最长可配置400000字符的脚本/打分模板。
        /// 因此需要单独创建每个数据集的配置，否则一个请求体可能装不下
        /// </summary>
        /// <param name="req"><see cref="CreateEvaluationDatasetMetricsRequest"/></param>
        /// <returns><see cref="CreateEvaluationDatasetMetricsResponse"/></returns>
        public Task<CreateEvaluationDatasetMetricsResponse> CreateEvaluationDatasetMetrics(CreateEvaluationDatasetMetricsRequest req)
        {
            return InternalRequestAsync<CreateEvaluationDatasetMetricsResponse>(req, "CreateEvaluationDatasetMetrics");
        }

        /// <summary>
        /// 创建评测的数据集指标配置
        /// 备注：因为数据集可能含有15个指标，每个指标可能含有10个步骤，每个步骤可能最长可配置400000字符的脚本/打分模板。
        /// 因此需要单独创建每个数据集的配置，否则一个请求体可能装不下
        /// </summary>
        /// <param name="req"><see cref="CreateEvaluationDatasetMetricsRequest"/></param>
        /// <returns><see cref="CreateEvaluationDatasetMetricsResponse"/></returns>
        public CreateEvaluationDatasetMetricsResponse CreateEvaluationDatasetMetricsSync(CreateEvaluationDatasetMetricsRequest req)
        {
            return InternalRequestAsync<CreateEvaluationDatasetMetricsResponse>(req, "CreateEvaluationDatasetMetrics")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建评测打分模板
        /// </summary>
        /// <param name="req"><see cref="CreateEvaluationJudgeTemplateRequest"/></param>
        /// <returns><see cref="CreateEvaluationJudgeTemplateResponse"/></returns>
        public Task<CreateEvaluationJudgeTemplateResponse> CreateEvaluationJudgeTemplate(CreateEvaluationJudgeTemplateRequest req)
        {
            return InternalRequestAsync<CreateEvaluationJudgeTemplateResponse>(req, "CreateEvaluationJudgeTemplate");
        }

        /// <summary>
        /// 创建评测打分模板
        /// </summary>
        /// <param name="req"><see cref="CreateEvaluationJudgeTemplateRequest"/></param>
        /// <returns><see cref="CreateEvaluationJudgeTemplateResponse"/></returns>
        public CreateEvaluationJudgeTemplateResponse CreateEvaluationJudgeTemplateSync(CreateEvaluationJudgeTemplateRequest req)
        {
            return InternalRequestAsync<CreateEvaluationJudgeTemplateResponse>(req, "CreateEvaluationJudgeTemplate")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建一个供应商及其下至少一个模型配置，返回供应商 ID 和模型 ID 列表
        /// </summary>
        /// <param name="req"><see cref="CreateEvaluationModelInfoRequest"/></param>
        /// <returns><see cref="CreateEvaluationModelInfoResponse"/></returns>
        public Task<CreateEvaluationModelInfoResponse> CreateEvaluationModelInfo(CreateEvaluationModelInfoRequest req)
        {
            return InternalRequestAsync<CreateEvaluationModelInfoResponse>(req, "CreateEvaluationModelInfo");
        }

        /// <summary>
        /// 创建一个供应商及其下至少一个模型配置，返回供应商 ID 和模型 ID 列表
        /// </summary>
        /// <param name="req"><see cref="CreateEvaluationModelInfoRequest"/></param>
        /// <returns><see cref="CreateEvaluationModelInfoResponse"/></returns>
        public CreateEvaluationModelInfoResponse CreateEvaluationModelInfoSync(CreateEvaluationModelInfoRequest req)
        {
            return InternalRequestAsync<CreateEvaluationModelInfoResponse>(req, "CreateEvaluationModelInfo")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建评测项
        /// </summary>
        /// <param name="req"><see cref="CreateEvaluationSetRequest"/></param>
        /// <returns><see cref="CreateEvaluationSetResponse"/></returns>
        public Task<CreateEvaluationSetResponse> CreateEvaluationSet(CreateEvaluationSetRequest req)
        {
            return InternalRequestAsync<CreateEvaluationSetResponse>(req, "CreateEvaluationSet");
        }

        /// <summary>
        /// 创建评测项
        /// </summary>
        /// <param name="req"><see cref="CreateEvaluationSetRequest"/></param>
        /// <returns><see cref="CreateEvaluationSetResponse"/></returns>
        public CreateEvaluationSetResponse CreateEvaluationSetSync(CreateEvaluationSetRequest req)
        {
            return InternalRequestAsync<CreateEvaluationSetResponse>(req, "CreateEvaluationSet")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建评测模板
        /// </summary>
        /// <param name="req"><see cref="CreateEvaluationTemplateRequest"/></param>
        /// <returns><see cref="CreateEvaluationTemplateResponse"/></returns>
        public Task<CreateEvaluationTemplateResponse> CreateEvaluationTemplate(CreateEvaluationTemplateRequest req)
        {
            return InternalRequestAsync<CreateEvaluationTemplateResponse>(req, "CreateEvaluationTemplate");
        }

        /// <summary>
        /// 创建评测模板
        /// </summary>
        /// <param name="req"><see cref="CreateEvaluationTemplateRequest"/></param>
        /// <returns><see cref="CreateEvaluationTemplateResponse"/></returns>
        public CreateEvaluationTemplateResponse CreateEvaluationTemplateSync(CreateEvaluationTemplateRequest req)
        {
            return InternalRequestAsync<CreateEvaluationTemplateResponse>(req, "CreateEvaluationTemplate")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建任务式建模训练任务，Notebook，在线服务和批量预测任务日志下载任务API
        /// </summary>
        /// <param name="req"><see cref="CreateExportRequest"/></param>
        /// <returns><see cref="CreateExportResponse"/></returns>
        public Task<CreateExportResponse> CreateExport(CreateExportRequest req)
        {
            return InternalRequestAsync<CreateExportResponse>(req, "CreateExport");
        }

        /// <summary>
        /// 创建任务式建模训练任务，Notebook，在线服务和批量预测任务日志下载任务API
        /// </summary>
        /// <param name="req"><see cref="CreateExportRequest"/></param>
        /// <returns><see cref="CreateExportResponse"/></returns>
        public CreateExportResponse CreateExportSync(CreateExportRequest req)
        {
            return InternalRequestAsync<CreateExportResponse>(req, "CreateExport")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 用于创建、发布一个新的模型服务
        /// </summary>
        /// <param name="req"><see cref="CreateModelServiceRequest"/></param>
        /// <returns><see cref="CreateModelServiceResponse"/></returns>
        public Task<CreateModelServiceResponse> CreateModelService(CreateModelServiceRequest req)
        {
            return InternalRequestAsync<CreateModelServiceResponse>(req, "CreateModelService");
        }

        /// <summary>
        /// 用于创建、发布一个新的模型服务
        /// </summary>
        /// <param name="req"><see cref="CreateModelServiceRequest"/></param>
        /// <returns><see cref="CreateModelServiceResponse"/></returns>
        public CreateModelServiceResponse CreateModelServiceSync(CreateModelServiceRequest req)
        {
            return InternalRequestAsync<CreateModelServiceResponse>(req, "CreateModelService")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建一个 AuthToken
        /// </summary>
        /// <param name="req"><see cref="CreateModelServiceAuthTokenRequest"/></param>
        /// <returns><see cref="CreateModelServiceAuthTokenResponse"/></returns>
        public Task<CreateModelServiceAuthTokenResponse> CreateModelServiceAuthToken(CreateModelServiceAuthTokenRequest req)
        {
            return InternalRequestAsync<CreateModelServiceAuthTokenResponse>(req, "CreateModelServiceAuthToken");
        }

        /// <summary>
        /// 创建一个 AuthToken
        /// </summary>
        /// <param name="req"><see cref="CreateModelServiceAuthTokenRequest"/></param>
        /// <returns><see cref="CreateModelServiceAuthTokenResponse"/></returns>
        public CreateModelServiceAuthTokenResponse CreateModelServiceAuthTokenSync(CreateModelServiceAuthTokenRequest req)
        {
            return InternalRequestAsync<CreateModelServiceAuthTokenResponse>(req, "CreateModelServiceAuthToken")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建挂载限制
        /// </summary>
        /// <param name="req"><see cref="CreateMountLimitRequest"/></param>
        /// <returns><see cref="CreateMountLimitResponse"/></returns>
        public Task<CreateMountLimitResponse> CreateMountLimit(CreateMountLimitRequest req)
        {
            return InternalRequestAsync<CreateMountLimitResponse>(req, "CreateMountLimit");
        }

        /// <summary>
        /// 创建挂载限制
        /// </summary>
        /// <param name="req"><see cref="CreateMountLimitRequest"/></param>
        /// <returns><see cref="CreateMountLimitResponse"/></returns>
        public CreateMountLimitResponse CreateMountLimitSync(CreateMountLimitRequest req)
        {
            return InternalRequestAsync<CreateMountLimitResponse>(req, "CreateMountLimit")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建Notebook
        /// </summary>
        /// <param name="req"><see cref="CreateNotebookRequest"/></param>
        /// <returns><see cref="CreateNotebookResponse"/></returns>
        public Task<CreateNotebookResponse> CreateNotebook(CreateNotebookRequest req)
        {
            return InternalRequestAsync<CreateNotebookResponse>(req, "CreateNotebook");
        }

        /// <summary>
        /// 创建Notebook
        /// </summary>
        /// <param name="req"><see cref="CreateNotebookRequest"/></param>
        /// <returns><see cref="CreateNotebookResponse"/></returns>
        public CreateNotebookResponse CreateNotebookSync(CreateNotebookRequest req)
        {
            return InternalRequestAsync<CreateNotebookResponse>(req, "CreateNotebook")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 保存镜像
        /// </summary>
        /// <param name="req"><see cref="CreateNotebookImageRequest"/></param>
        /// <returns><see cref="CreateNotebookImageResponse"/></returns>
        public Task<CreateNotebookImageResponse> CreateNotebookImage(CreateNotebookImageRequest req)
        {
            return InternalRequestAsync<CreateNotebookImageResponse>(req, "CreateNotebookImage");
        }

        /// <summary>
        /// 保存镜像
        /// </summary>
        /// <param name="req"><see cref="CreateNotebookImageRequest"/></param>
        /// <returns><see cref="CreateNotebookImageResponse"/></returns>
        public CreateNotebookImageResponse CreateNotebookImageSync(CreateNotebookImageRequest req)
        {
            return InternalRequestAsync<CreateNotebookImageResponse>(req, "CreateNotebookImage")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建客观评测接口
        /// </summary>
        /// <param name="req"><see cref="CreateObjectiveEvaluationRequest"/></param>
        /// <returns><see cref="CreateObjectiveEvaluationResponse"/></returns>
        public Task<CreateObjectiveEvaluationResponse> CreateObjectiveEvaluation(CreateObjectiveEvaluationRequest req)
        {
            return InternalRequestAsync<CreateObjectiveEvaluationResponse>(req, "CreateObjectiveEvaluation");
        }

        /// <summary>
        /// 创建客观评测接口
        /// </summary>
        /// <param name="req"><see cref="CreateObjectiveEvaluationRequest"/></param>
        /// <returns><see cref="CreateObjectiveEvaluationResponse"/></returns>
        public CreateObjectiveEvaluationResponse CreateObjectiveEvaluationSync(CreateObjectiveEvaluationRequest req)
        {
            return InternalRequestAsync<CreateObjectiveEvaluationResponse>(req, "CreateObjectiveEvaluation")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建客观评测草稿
        /// </summary>
        /// <param name="req"><see cref="CreateObjectiveEvaluationDraftRequest"/></param>
        /// <returns><see cref="CreateObjectiveEvaluationDraftResponse"/></returns>
        public Task<CreateObjectiveEvaluationDraftResponse> CreateObjectiveEvaluationDraft(CreateObjectiveEvaluationDraftRequest req)
        {
            return InternalRequestAsync<CreateObjectiveEvaluationDraftResponse>(req, "CreateObjectiveEvaluationDraft");
        }

        /// <summary>
        /// 创建客观评测草稿
        /// </summary>
        /// <param name="req"><see cref="CreateObjectiveEvaluationDraftRequest"/></param>
        /// <returns><see cref="CreateObjectiveEvaluationDraftResponse"/></returns>
        public CreateObjectiveEvaluationDraftResponse CreateObjectiveEvaluationDraftSync(CreateObjectiveEvaluationDraftRequest req)
        {
            return InternalRequestAsync<CreateObjectiveEvaluationDraftResponse>(req, "CreateObjectiveEvaluationDraft")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建性能评测接口
        /// </summary>
        /// <param name="req"><see cref="CreatePerformanceEvaluationRequest"/></param>
        /// <returns><see cref="CreatePerformanceEvaluationResponse"/></returns>
        public Task<CreatePerformanceEvaluationResponse> CreatePerformanceEvaluation(CreatePerformanceEvaluationRequest req)
        {
            return InternalRequestAsync<CreatePerformanceEvaluationResponse>(req, "CreatePerformanceEvaluation");
        }

        /// <summary>
        /// 创建性能评测接口
        /// </summary>
        /// <param name="req"><see cref="CreatePerformanceEvaluationRequest"/></param>
        /// <returns><see cref="CreatePerformanceEvaluationResponse"/></returns>
        public CreatePerformanceEvaluationResponse CreatePerformanceEvaluationSync(CreatePerformanceEvaluationRequest req)
        {
            return InternalRequestAsync<CreatePerformanceEvaluationResponse>(req, "CreatePerformanceEvaluation")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 生成Notebook访问链接
        /// </summary>
        /// <param name="req"><see cref="CreatePresignedNotebookUrlRequest"/></param>
        /// <returns><see cref="CreatePresignedNotebookUrlResponse"/></returns>
        public Task<CreatePresignedNotebookUrlResponse> CreatePresignedNotebookUrl(CreatePresignedNotebookUrlRequest req)
        {
            return InternalRequestAsync<CreatePresignedNotebookUrlResponse>(req, "CreatePresignedNotebookUrl");
        }

        /// <summary>
        /// 生成Notebook访问链接
        /// </summary>
        /// <param name="req"><see cref="CreatePresignedNotebookUrlRequest"/></param>
        /// <returns><see cref="CreatePresignedNotebookUrlResponse"/></returns>
        public CreatePresignedNotebookUrlResponse CreatePresignedNotebookUrlSync(CreatePresignedNotebookUrlRequest req)
        {
            return InternalRequestAsync<CreatePresignedNotebookUrlResponse>(req, "CreatePresignedNotebookUrl")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建自定义角色
        /// </summary>
        /// <param name="req"><see cref="CreateRoleRequest"/></param>
        /// <returns><see cref="CreateRoleResponse"/></returns>
        public Task<CreateRoleResponse> CreateRole(CreateRoleRequest req)
        {
            return InternalRequestAsync<CreateRoleResponse>(req, "CreateRole");
        }

        /// <summary>
        /// 创建自定义角色
        /// </summary>
        /// <param name="req"><see cref="CreateRoleRequest"/></param>
        /// <returns><see cref="CreateRoleResponse"/></returns>
        public CreateRoleResponse CreateRoleSync(CreateRoleRequest req)
        {
            return InternalRequestAsync<CreateRoleResponse>(req, "CreateRole")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建主观评测接口
        /// </summary>
        /// <param name="req"><see cref="CreateSubjectiveEvaluationRequest"/></param>
        /// <returns><see cref="CreateSubjectiveEvaluationResponse"/></returns>
        public Task<CreateSubjectiveEvaluationResponse> CreateSubjectiveEvaluation(CreateSubjectiveEvaluationRequest req)
        {
            return InternalRequestAsync<CreateSubjectiveEvaluationResponse>(req, "CreateSubjectiveEvaluation");
        }

        /// <summary>
        /// 创建主观评测接口
        /// </summary>
        /// <param name="req"><see cref="CreateSubjectiveEvaluationRequest"/></param>
        /// <returns><see cref="CreateSubjectiveEvaluationResponse"/></returns>
        public CreateSubjectiveEvaluationResponse CreateSubjectiveEvaluationSync(CreateSubjectiveEvaluationRequest req)
        {
            return InternalRequestAsync<CreateSubjectiveEvaluationResponse>(req, "CreateSubjectiveEvaluation")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 导入模型
        /// </summary>
        /// <param name="req"><see cref="CreateTrainingModelRequest"/></param>
        /// <returns><see cref="CreateTrainingModelResponse"/></returns>
        public Task<CreateTrainingModelResponse> CreateTrainingModel(CreateTrainingModelRequest req)
        {
            return InternalRequestAsync<CreateTrainingModelResponse>(req, "CreateTrainingModel");
        }

        /// <summary>
        /// 导入模型
        /// </summary>
        /// <param name="req"><see cref="CreateTrainingModelRequest"/></param>
        /// <returns><see cref="CreateTrainingModelResponse"/></returns>
        public CreateTrainingModelResponse CreateTrainingModelSync(CreateTrainingModelRequest req)
        {
            return InternalRequestAsync<CreateTrainingModelResponse>(req, "CreateTrainingModel")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建模型训练任务
        /// </summary>
        /// <param name="req"><see cref="CreateTrainingTaskRequest"/></param>
        /// <returns><see cref="CreateTrainingTaskResponse"/></returns>
        public Task<CreateTrainingTaskResponse> CreateTrainingTask(CreateTrainingTaskRequest req)
        {
            return InternalRequestAsync<CreateTrainingTaskResponse>(req, "CreateTrainingTask");
        }

        /// <summary>
        /// 创建模型训练任务
        /// </summary>
        /// <param name="req"><see cref="CreateTrainingTaskRequest"/></param>
        /// <returns><see cref="CreateTrainingTaskResponse"/></returns>
        public CreateTrainingTaskResponse CreateTrainingTaskSync(CreateTrainingTaskRequest req)
        {
            return InternalRequestAsync<CreateTrainingTaskResponse>(req, "CreateTrainingTask")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除聚合指标配置
        /// </summary>
        /// <param name="req"><see cref="DeleteAggregatedMetricConfigRequest"/></param>
        /// <returns><see cref="DeleteAggregatedMetricConfigResponse"/></returns>
        public Task<DeleteAggregatedMetricConfigResponse> DeleteAggregatedMetricConfig(DeleteAggregatedMetricConfigRequest req)
        {
            return InternalRequestAsync<DeleteAggregatedMetricConfigResponse>(req, "DeleteAggregatedMetricConfig");
        }

        /// <summary>
        /// 删除聚合指标配置
        /// </summary>
        /// <param name="req"><see cref="DeleteAggregatedMetricConfigRequest"/></param>
        /// <returns><see cref="DeleteAggregatedMetricConfigResponse"/></returns>
        public DeleteAggregatedMetricConfigResponse DeleteAggregatedMetricConfigSync(DeleteAggregatedMetricConfigRequest req)
        {
            return InternalRequestAsync<DeleteAggregatedMetricConfigResponse>(req, "DeleteAggregatedMetricConfig")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除基线标准
        /// </summary>
        /// <param name="req"><see cref="DeleteBaselineRequest"/></param>
        /// <returns><see cref="DeleteBaselineResponse"/></returns>
        public Task<DeleteBaselineResponse> DeleteBaseline(DeleteBaselineRequest req)
        {
            return InternalRequestAsync<DeleteBaselineResponse>(req, "DeleteBaseline");
        }

        /// <summary>
        /// 删除基线标准
        /// </summary>
        /// <param name="req"><see cref="DeleteBaselineRequest"/></param>
        /// <returns><see cref="DeleteBaselineResponse"/></returns>
        public DeleteBaselineResponse DeleteBaselineSync(DeleteBaselineRequest req)
        {
            return InternalRequestAsync<DeleteBaselineResponse>(req, "DeleteBaseline")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除资源组，支持场景：资源组下节点不存在部署中，运行中，释放中状态
        /// </summary>
        /// <param name="req"><see cref="DeleteBillingResourceGroupRequest"/></param>
        /// <returns><see cref="DeleteBillingResourceGroupResponse"/></returns>
        public Task<DeleteBillingResourceGroupResponse> DeleteBillingResourceGroup(DeleteBillingResourceGroupRequest req)
        {
            return InternalRequestAsync<DeleteBillingResourceGroupResponse>(req, "DeleteBillingResourceGroup");
        }

        /// <summary>
        /// 删除资源组，支持场景：资源组下节点不存在部署中，运行中，释放中状态
        /// </summary>
        /// <param name="req"><see cref="DeleteBillingResourceGroupRequest"/></param>
        /// <returns><see cref="DeleteBillingResourceGroupResponse"/></returns>
        public DeleteBillingResourceGroupResponse DeleteBillingResourceGroupSync(DeleteBillingResourceGroupRequest req)
        {
            return InternalRequestAsync<DeleteBillingResourceGroupResponse>(req, "DeleteBillingResourceGroup")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除数据源
        /// </summary>
        /// <param name="req"><see cref="DeleteDataSourceRequest"/></param>
        /// <returns><see cref="DeleteDataSourceResponse"/></returns>
        public Task<DeleteDataSourceResponse> DeleteDataSource(DeleteDataSourceRequest req)
        {
            return InternalRequestAsync<DeleteDataSourceResponse>(req, "DeleteDataSource");
        }

        /// <summary>
        /// 删除数据源
        /// </summary>
        /// <param name="req"><see cref="DeleteDataSourceRequest"/></param>
        /// <returns><see cref="DeleteDataSourceResponse"/></returns>
        public DeleteDataSourceResponse DeleteDataSourceSync(DeleteDataSourceRequest req)
        {
            return InternalRequestAsync<DeleteDataSourceResponse>(req, "DeleteDataSource")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除数据集
        /// </summary>
        /// <param name="req"><see cref="DeleteDatasetRequest"/></param>
        /// <returns><see cref="DeleteDatasetResponse"/></returns>
        public Task<DeleteDatasetResponse> DeleteDataset(DeleteDatasetRequest req)
        {
            return InternalRequestAsync<DeleteDatasetResponse>(req, "DeleteDataset");
        }

        /// <summary>
        /// 删除数据集
        /// </summary>
        /// <param name="req"><see cref="DeleteDatasetRequest"/></param>
        /// <returns><see cref="DeleteDatasetResponse"/></returns>
        public DeleteDatasetResponse DeleteDatasetSync(DeleteDatasetRequest req)
        {
            return InternalRequestAsync<DeleteDatasetResponse>(req, "DeleteDataset")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除评测任务配置
        /// </summary>
        /// <param name="req"><see cref="DeleteEvaluationCustomSpecRequest"/></param>
        /// <returns><see cref="DeleteEvaluationCustomSpecResponse"/></returns>
        public Task<DeleteEvaluationCustomSpecResponse> DeleteEvaluationCustomSpec(DeleteEvaluationCustomSpecRequest req)
        {
            return InternalRequestAsync<DeleteEvaluationCustomSpecResponse>(req, "DeleteEvaluationCustomSpec");
        }

        /// <summary>
        /// 删除评测任务配置
        /// </summary>
        /// <param name="req"><see cref="DeleteEvaluationCustomSpecRequest"/></param>
        /// <returns><see cref="DeleteEvaluationCustomSpecResponse"/></returns>
        public DeleteEvaluationCustomSpecResponse DeleteEvaluationCustomSpecSync(DeleteEvaluationCustomSpecRequest req)
        {
            return InternalRequestAsync<DeleteEvaluationCustomSpecResponse>(req, "DeleteEvaluationCustomSpec")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除评测打分模板
        /// </summary>
        /// <param name="req"><see cref="DeleteEvaluationJudgeTemplateRequest"/></param>
        /// <returns><see cref="DeleteEvaluationJudgeTemplateResponse"/></returns>
        public Task<DeleteEvaluationJudgeTemplateResponse> DeleteEvaluationJudgeTemplate(DeleteEvaluationJudgeTemplateRequest req)
        {
            return InternalRequestAsync<DeleteEvaluationJudgeTemplateResponse>(req, "DeleteEvaluationJudgeTemplate");
        }

        /// <summary>
        /// 删除评测打分模板
        /// </summary>
        /// <param name="req"><see cref="DeleteEvaluationJudgeTemplateRequest"/></param>
        /// <returns><see cref="DeleteEvaluationJudgeTemplateResponse"/></returns>
        public DeleteEvaluationJudgeTemplateResponse DeleteEvaluationJudgeTemplateSync(DeleteEvaluationJudgeTemplateRequest req)
        {
            return InternalRequestAsync<DeleteEvaluationJudgeTemplateResponse>(req, "DeleteEvaluationJudgeTemplate")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 按供应商删除待评测模型服务配置，并同步删除其下所属模型
        /// </summary>
        /// <param name="req"><see cref="DeleteEvaluationModelInfoRequest"/></param>
        /// <returns><see cref="DeleteEvaluationModelInfoResponse"/></returns>
        public Task<DeleteEvaluationModelInfoResponse> DeleteEvaluationModelInfo(DeleteEvaluationModelInfoRequest req)
        {
            return InternalRequestAsync<DeleteEvaluationModelInfoResponse>(req, "DeleteEvaluationModelInfo");
        }

        /// <summary>
        /// 按供应商删除待评测模型服务配置，并同步删除其下所属模型
        /// </summary>
        /// <param name="req"><see cref="DeleteEvaluationModelInfoRequest"/></param>
        /// <returns><see cref="DeleteEvaluationModelInfoResponse"/></returns>
        public DeleteEvaluationModelInfoResponse DeleteEvaluationModelInfoSync(DeleteEvaluationModelInfoRequest req)
        {
            return InternalRequestAsync<DeleteEvaluationModelInfoResponse>(req, "DeleteEvaluationModelInfo")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除评测项
        /// </summary>
        /// <param name="req"><see cref="DeleteEvaluationSetRequest"/></param>
        /// <returns><see cref="DeleteEvaluationSetResponse"/></returns>
        public Task<DeleteEvaluationSetResponse> DeleteEvaluationSet(DeleteEvaluationSetRequest req)
        {
            return InternalRequestAsync<DeleteEvaluationSetResponse>(req, "DeleteEvaluationSet");
        }

        /// <summary>
        /// 删除评测项
        /// </summary>
        /// <param name="req"><see cref="DeleteEvaluationSetRequest"/></param>
        /// <returns><see cref="DeleteEvaluationSetResponse"/></returns>
        public DeleteEvaluationSetResponse DeleteEvaluationSetSync(DeleteEvaluationSetRequest req)
        {
            return InternalRequestAsync<DeleteEvaluationSetResponse>(req, "DeleteEvaluationSet")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除评测模板
        /// </summary>
        /// <param name="req"><see cref="DeleteEvaluationTemplateRequest"/></param>
        /// <returns><see cref="DeleteEvaluationTemplateResponse"/></returns>
        public Task<DeleteEvaluationTemplateResponse> DeleteEvaluationTemplate(DeleteEvaluationTemplateRequest req)
        {
            return InternalRequestAsync<DeleteEvaluationTemplateResponse>(req, "DeleteEvaluationTemplate");
        }

        /// <summary>
        /// 删除评测模板
        /// </summary>
        /// <param name="req"><see cref="DeleteEvaluationTemplateRequest"/></param>
        /// <returns><see cref="DeleteEvaluationTemplateResponse"/></returns>
        public DeleteEvaluationTemplateResponse DeleteEvaluationTemplateSync(DeleteEvaluationTemplateRequest req)
        {
            return InternalRequestAsync<DeleteEvaluationTemplateResponse>(req, "DeleteEvaluationTemplate")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除任务式建模训练任务，Notebook，在线服务和批量预测任务日志导出任务API
        /// </summary>
        /// <param name="req"><see cref="DeleteExportRequest"/></param>
        /// <returns><see cref="DeleteExportResponse"/></returns>
        public Task<DeleteExportResponse> DeleteExport(DeleteExportRequest req)
        {
            return InternalRequestAsync<DeleteExportResponse>(req, "DeleteExport");
        }

        /// <summary>
        /// 删除任务式建模训练任务，Notebook，在线服务和批量预测任务日志导出任务API
        /// </summary>
        /// <param name="req"><see cref="DeleteExportRequest"/></param>
        /// <returns><see cref="DeleteExportResponse"/></returns>
        public DeleteExportResponse DeleteExportSync(DeleteExportRequest req)
        {
            return InternalRequestAsync<DeleteExportResponse>(req, "DeleteExport")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 根据服务id删除模型服务
        /// </summary>
        /// <param name="req"><see cref="DeleteModelServiceRequest"/></param>
        /// <returns><see cref="DeleteModelServiceResponse"/></returns>
        public Task<DeleteModelServiceResponse> DeleteModelService(DeleteModelServiceRequest req)
        {
            return InternalRequestAsync<DeleteModelServiceResponse>(req, "DeleteModelService");
        }

        /// <summary>
        /// 根据服务id删除模型服务
        /// </summary>
        /// <param name="req"><see cref="DeleteModelServiceRequest"/></param>
        /// <returns><see cref="DeleteModelServiceResponse"/></returns>
        public DeleteModelServiceResponse DeleteModelServiceSync(DeleteModelServiceRequest req)
        {
            return InternalRequestAsync<DeleteModelServiceResponse>(req, "DeleteModelService")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除一个 AuthToken
        /// </summary>
        /// <param name="req"><see cref="DeleteModelServiceAuthTokenRequest"/></param>
        /// <returns><see cref="DeleteModelServiceAuthTokenResponse"/></returns>
        public Task<DeleteModelServiceAuthTokenResponse> DeleteModelServiceAuthToken(DeleteModelServiceAuthTokenRequest req)
        {
            return InternalRequestAsync<DeleteModelServiceAuthTokenResponse>(req, "DeleteModelServiceAuthToken");
        }

        /// <summary>
        /// 删除一个 AuthToken
        /// </summary>
        /// <param name="req"><see cref="DeleteModelServiceAuthTokenRequest"/></param>
        /// <returns><see cref="DeleteModelServiceAuthTokenResponse"/></returns>
        public DeleteModelServiceAuthTokenResponse DeleteModelServiceAuthTokenSync(DeleteModelServiceAuthTokenRequest req)
        {
            return InternalRequestAsync<DeleteModelServiceAuthTokenResponse>(req, "DeleteModelServiceAuthToken")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 根据服务组id删除服务组下所有模型服务
        /// </summary>
        /// <param name="req"><see cref="DeleteModelServiceGroupRequest"/></param>
        /// <returns><see cref="DeleteModelServiceGroupResponse"/></returns>
        public Task<DeleteModelServiceGroupResponse> DeleteModelServiceGroup(DeleteModelServiceGroupRequest req)
        {
            return InternalRequestAsync<DeleteModelServiceGroupResponse>(req, "DeleteModelServiceGroup");
        }

        /// <summary>
        /// 根据服务组id删除服务组下所有模型服务
        /// </summary>
        /// <param name="req"><see cref="DeleteModelServiceGroupRequest"/></param>
        /// <returns><see cref="DeleteModelServiceGroupResponse"/></returns>
        public DeleteModelServiceGroupResponse DeleteModelServiceGroupSync(DeleteModelServiceGroupRequest req)
        {
            return InternalRequestAsync<DeleteModelServiceGroupResponse>(req, "DeleteModelServiceGroup")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除挂载限制。注意：删除挂载限制后，该存储对应的所有数据源也会被删除
        /// </summary>
        /// <param name="req"><see cref="DeleteMountLimitRequest"/></param>
        /// <returns><see cref="DeleteMountLimitResponse"/></returns>
        public Task<DeleteMountLimitResponse> DeleteMountLimit(DeleteMountLimitRequest req)
        {
            return InternalRequestAsync<DeleteMountLimitResponse>(req, "DeleteMountLimit");
        }

        /// <summary>
        /// 删除挂载限制。注意：删除挂载限制后，该存储对应的所有数据源也会被删除
        /// </summary>
        /// <param name="req"><see cref="DeleteMountLimitRequest"/></param>
        /// <returns><see cref="DeleteMountLimitResponse"/></returns>
        public DeleteMountLimitResponse DeleteMountLimitSync(DeleteMountLimitRequest req)
        {
            return InternalRequestAsync<DeleteMountLimitResponse>(req, "DeleteMountLimit")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除Notebook
        /// </summary>
        /// <param name="req"><see cref="DeleteNotebookRequest"/></param>
        /// <returns><see cref="DeleteNotebookResponse"/></returns>
        public Task<DeleteNotebookResponse> DeleteNotebook(DeleteNotebookRequest req)
        {
            return InternalRequestAsync<DeleteNotebookResponse>(req, "DeleteNotebook");
        }

        /// <summary>
        /// 删除Notebook
        /// </summary>
        /// <param name="req"><see cref="DeleteNotebookRequest"/></param>
        /// <returns><see cref="DeleteNotebookResponse"/></returns>
        public DeleteNotebookResponse DeleteNotebookSync(DeleteNotebookRequest req)
        {
            return InternalRequestAsync<DeleteNotebookResponse>(req, "DeleteNotebook")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除客观评测接口
        /// </summary>
        /// <param name="req"><see cref="DeleteObjectiveEvaluationRequest"/></param>
        /// <returns><see cref="DeleteObjectiveEvaluationResponse"/></returns>
        public Task<DeleteObjectiveEvaluationResponse> DeleteObjectiveEvaluation(DeleteObjectiveEvaluationRequest req)
        {
            return InternalRequestAsync<DeleteObjectiveEvaluationResponse>(req, "DeleteObjectiveEvaluation");
        }

        /// <summary>
        /// 删除客观评测接口
        /// </summary>
        /// <param name="req"><see cref="DeleteObjectiveEvaluationRequest"/></param>
        /// <returns><see cref="DeleteObjectiveEvaluationResponse"/></returns>
        public DeleteObjectiveEvaluationResponse DeleteObjectiveEvaluationSync(DeleteObjectiveEvaluationRequest req)
        {
            return InternalRequestAsync<DeleteObjectiveEvaluationResponse>(req, "DeleteObjectiveEvaluation")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除性能评测接口
        /// </summary>
        /// <param name="req"><see cref="DeletePerformanceEvaluationRequest"/></param>
        /// <returns><see cref="DeletePerformanceEvaluationResponse"/></returns>
        public Task<DeletePerformanceEvaluationResponse> DeletePerformanceEvaluation(DeletePerformanceEvaluationRequest req)
        {
            return InternalRequestAsync<DeletePerformanceEvaluationResponse>(req, "DeletePerformanceEvaluation");
        }

        /// <summary>
        /// 删除性能评测接口
        /// </summary>
        /// <param name="req"><see cref="DeletePerformanceEvaluationRequest"/></param>
        /// <returns><see cref="DeletePerformanceEvaluationResponse"/></returns>
        public DeletePerformanceEvaluationResponse DeletePerformanceEvaluationSync(DeletePerformanceEvaluationRequest req)
        {
            return InternalRequestAsync<DeletePerformanceEvaluationResponse>(req, "DeletePerformanceEvaluation")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除权限角色
        /// </summary>
        /// <param name="req"><see cref="DeleteRoleRequest"/></param>
        /// <returns><see cref="DeleteRoleResponse"/></returns>
        public Task<DeleteRoleResponse> DeleteRole(DeleteRoleRequest req)
        {
            return InternalRequestAsync<DeleteRoleResponse>(req, "DeleteRole");
        }

        /// <summary>
        /// 删除权限角色
        /// </summary>
        /// <param name="req"><see cref="DeleteRoleRequest"/></param>
        /// <returns><see cref="DeleteRoleResponse"/></returns>
        public DeleteRoleResponse DeleteRoleSync(DeleteRoleRequest req)
        {
            return InternalRequestAsync<DeleteRoleResponse>(req, "DeleteRole")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除主观评测接口
        /// </summary>
        /// <param name="req"><see cref="DeleteSubjectiveEvaluationRequest"/></param>
        /// <returns><see cref="DeleteSubjectiveEvaluationResponse"/></returns>
        public Task<DeleteSubjectiveEvaluationResponse> DeleteSubjectiveEvaluation(DeleteSubjectiveEvaluationRequest req)
        {
            return InternalRequestAsync<DeleteSubjectiveEvaluationResponse>(req, "DeleteSubjectiveEvaluation");
        }

        /// <summary>
        /// 删除主观评测接口
        /// </summary>
        /// <param name="req"><see cref="DeleteSubjectiveEvaluationRequest"/></param>
        /// <returns><see cref="DeleteSubjectiveEvaluationResponse"/></returns>
        public DeleteSubjectiveEvaluationResponse DeleteSubjectiveEvaluationSync(DeleteSubjectiveEvaluationRequest req)
        {
            return InternalRequestAsync<DeleteSubjectiveEvaluationResponse>(req, "DeleteSubjectiveEvaluation")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除模型
        /// </summary>
        /// <param name="req"><see cref="DeleteTrainingModelRequest"/></param>
        /// <returns><see cref="DeleteTrainingModelResponse"/></returns>
        public Task<DeleteTrainingModelResponse> DeleteTrainingModel(DeleteTrainingModelRequest req)
        {
            return InternalRequestAsync<DeleteTrainingModelResponse>(req, "DeleteTrainingModel");
        }

        /// <summary>
        /// 删除模型
        /// </summary>
        /// <param name="req"><see cref="DeleteTrainingModelRequest"/></param>
        /// <returns><see cref="DeleteTrainingModelResponse"/></returns>
        public DeleteTrainingModelResponse DeleteTrainingModelSync(DeleteTrainingModelRequest req)
        {
            return InternalRequestAsync<DeleteTrainingModelResponse>(req, "DeleteTrainingModel")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除模型版本
        /// </summary>
        /// <param name="req"><see cref="DeleteTrainingModelVersionRequest"/></param>
        /// <returns><see cref="DeleteTrainingModelVersionResponse"/></returns>
        public Task<DeleteTrainingModelVersionResponse> DeleteTrainingModelVersion(DeleteTrainingModelVersionRequest req)
        {
            return InternalRequestAsync<DeleteTrainingModelVersionResponse>(req, "DeleteTrainingModelVersion");
        }

        /// <summary>
        /// 删除模型版本
        /// </summary>
        /// <param name="req"><see cref="DeleteTrainingModelVersionRequest"/></param>
        /// <returns><see cref="DeleteTrainingModelVersionResponse"/></returns>
        public DeleteTrainingModelVersionResponse DeleteTrainingModelVersionSync(DeleteTrainingModelVersionRequest req)
        {
            return InternalRequestAsync<DeleteTrainingModelVersionResponse>(req, "DeleteTrainingModelVersion")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除训练任务
        /// </summary>
        /// <param name="req"><see cref="DeleteTrainingTaskRequest"/></param>
        /// <returns><see cref="DeleteTrainingTaskResponse"/></returns>
        public Task<DeleteTrainingTaskResponse> DeleteTrainingTask(DeleteTrainingTaskRequest req)
        {
            return InternalRequestAsync<DeleteTrainingTaskResponse>(req, "DeleteTrainingTask");
        }

        /// <summary>
        /// 删除训练任务
        /// </summary>
        /// <param name="req"><see cref="DeleteTrainingTaskRequest"/></param>
        /// <returns><see cref="DeleteTrainingTaskResponse"/></returns>
        public DeleteTrainingTaskResponse DeleteTrainingTaskSync(DeleteTrainingTaskRequest req)
        {
            return InternalRequestAsync<DeleteTrainingTaskResponse>(req, "DeleteTrainingTask")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除已上传的聚合指标配置文件
        /// </summary>
        /// <param name="req"><see cref="DeleteUploadedAggregatedMetricsFileRequest"/></param>
        /// <returns><see cref="DeleteUploadedAggregatedMetricsFileResponse"/></returns>
        public Task<DeleteUploadedAggregatedMetricsFileResponse> DeleteUploadedAggregatedMetricsFile(DeleteUploadedAggregatedMetricsFileRequest req)
        {
            return InternalRequestAsync<DeleteUploadedAggregatedMetricsFileResponse>(req, "DeleteUploadedAggregatedMetricsFile");
        }

        /// <summary>
        /// 删除已上传的聚合指标配置文件
        /// </summary>
        /// <param name="req"><see cref="DeleteUploadedAggregatedMetricsFileRequest"/></param>
        /// <returns><see cref="DeleteUploadedAggregatedMetricsFileResponse"/></returns>
        public DeleteUploadedAggregatedMetricsFileResponse DeleteUploadedAggregatedMetricsFileSync(DeleteUploadedAggregatedMetricsFileRequest req)
        {
            return InternalRequestAsync<DeleteUploadedAggregatedMetricsFileResponse>(req, "DeleteUploadedAggregatedMetricsFile")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除已上传的指标配置文件
        /// </summary>
        /// <param name="req"><see cref="DeleteUploadedDatasetMetricsFileRequest"/></param>
        /// <returns><see cref="DeleteUploadedDatasetMetricsFileResponse"/></returns>
        public Task<DeleteUploadedDatasetMetricsFileResponse> DeleteUploadedDatasetMetricsFile(DeleteUploadedDatasetMetricsFileRequest req)
        {
            return InternalRequestAsync<DeleteUploadedDatasetMetricsFileResponse>(req, "DeleteUploadedDatasetMetricsFile");
        }

        /// <summary>
        /// 删除已上传的指标配置文件
        /// </summary>
        /// <param name="req"><see cref="DeleteUploadedDatasetMetricsFileRequest"/></param>
        /// <returns><see cref="DeleteUploadedDatasetMetricsFileResponse"/></returns>
        public DeleteUploadedDatasetMetricsFileResponse DeleteUploadedDatasetMetricsFileSync(DeleteUploadedDatasetMetricsFileRequest req)
        {
            return InternalRequestAsync<DeleteUploadedDatasetMetricsFileResponse>(req, "DeleteUploadedDatasetMetricsFile")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 列取访问权限规则列表
        /// </summary>
        /// <param name="req"><see cref="DescribeAccessRulesRequest"/></param>
        /// <returns><see cref="DescribeAccessRulesResponse"/></returns>
        public Task<DescribeAccessRulesResponse> DescribeAccessRules(DescribeAccessRulesRequest req)
        {
            return InternalRequestAsync<DescribeAccessRulesResponse>(req, "DescribeAccessRules");
        }

        /// <summary>
        /// 列取访问权限规则列表
        /// </summary>
        /// <param name="req"><see cref="DescribeAccessRulesRequest"/></param>
        /// <returns><see cref="DescribeAccessRulesResponse"/></returns>
        public DescribeAccessRulesResponse DescribeAccessRulesSync(DescribeAccessRulesRequest req)
        {
            return InternalRequestAsync<DescribeAccessRulesResponse>(req, "DescribeAccessRules")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取聚合指标配置
        /// </summary>
        /// <param name="req"><see cref="DescribeAggregatedMetricConfigsRequest"/></param>
        /// <returns><see cref="DescribeAggregatedMetricConfigsResponse"/></returns>
        public Task<DescribeAggregatedMetricConfigsResponse> DescribeAggregatedMetricConfigs(DescribeAggregatedMetricConfigsRequest req)
        {
            return InternalRequestAsync<DescribeAggregatedMetricConfigsResponse>(req, "DescribeAggregatedMetricConfigs");
        }

        /// <summary>
        /// 获取聚合指标配置
        /// </summary>
        /// <param name="req"><see cref="DescribeAggregatedMetricConfigsRequest"/></param>
        /// <returns><see cref="DescribeAggregatedMetricConfigsResponse"/></returns>
        public DescribeAggregatedMetricConfigsResponse DescribeAggregatedMetricConfigsSync(DescribeAggregatedMetricConfigsRequest req)
        {
            return InternalRequestAsync<DescribeAggregatedMetricConfigsResponse>(req, "DescribeAggregatedMetricConfigs")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取聚合指标配置文件上传密钥
        /// </summary>
        /// <param name="req"><see cref="DescribeAggregatedMetricsFilesCredentialRequest"/></param>
        /// <returns><see cref="DescribeAggregatedMetricsFilesCredentialResponse"/></returns>
        public Task<DescribeAggregatedMetricsFilesCredentialResponse> DescribeAggregatedMetricsFilesCredential(DescribeAggregatedMetricsFilesCredentialRequest req)
        {
            return InternalRequestAsync<DescribeAggregatedMetricsFilesCredentialResponse>(req, "DescribeAggregatedMetricsFilesCredential");
        }

        /// <summary>
        /// 获取聚合指标配置文件上传密钥
        /// </summary>
        /// <param name="req"><see cref="DescribeAggregatedMetricsFilesCredentialRequest"/></param>
        /// <returns><see cref="DescribeAggregatedMetricsFilesCredentialResponse"/></returns>
        public DescribeAggregatedMetricsFilesCredentialResponse DescribeAggregatedMetricsFilesCredentialSync(DescribeAggregatedMetricsFilesCredentialRequest req)
        {
            return InternalRequestAsync<DescribeAggregatedMetricsFilesCredentialResponse>(req, "DescribeAggregatedMetricsFilesCredential")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取聚合指标对比结果
        /// </summary>
        /// <param name="req"><see cref="DescribeAggregatedMetricsOutputFileRequest"/></param>
        /// <returns><see cref="DescribeAggregatedMetricsOutputFileResponse"/></returns>
        public Task<DescribeAggregatedMetricsOutputFileResponse> DescribeAggregatedMetricsOutputFile(DescribeAggregatedMetricsOutputFileRequest req)
        {
            return InternalRequestAsync<DescribeAggregatedMetricsOutputFileResponse>(req, "DescribeAggregatedMetricsOutputFile");
        }

        /// <summary>
        /// 获取聚合指标对比结果
        /// </summary>
        /// <param name="req"><see cref="DescribeAggregatedMetricsOutputFileRequest"/></param>
        /// <returns><see cref="DescribeAggregatedMetricsOutputFileResponse"/></returns>
        public DescribeAggregatedMetricsOutputFileResponse DescribeAggregatedMetricsOutputFileSync(DescribeAggregatedMetricsOutputFileRequest req)
        {
            return InternalRequestAsync<DescribeAggregatedMetricsOutputFileResponse>(req, "DescribeAggregatedMetricsOutputFile")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（DescribeAnnotatedTaskList）用于查询用户标注任务详细信息列表；支持各种过滤条件；
        /// </summary>
        /// <param name="req"><see cref="DescribeAnnotatedTaskListRequest"/></param>
        /// <returns><see cref="DescribeAnnotatedTaskListResponse"/></returns>
        public Task<DescribeAnnotatedTaskListResponse> DescribeAnnotatedTaskList(DescribeAnnotatedTaskListRequest req)
        {
            return InternalRequestAsync<DescribeAnnotatedTaskListResponse>(req, "DescribeAnnotatedTaskList");
        }

        /// <summary>
        /// 本接口（DescribeAnnotatedTaskList）用于查询用户标注任务详细信息列表；支持各种过滤条件；
        /// </summary>
        /// <param name="req"><see cref="DescribeAnnotatedTaskListRequest"/></param>
        /// <returns><see cref="DescribeAnnotatedTaskListResponse"/></returns>
        public DescribeAnnotatedTaskListResponse DescribeAnnotatedTaskListSync(DescribeAnnotatedTaskListRequest req)
        {
            return InternalRequestAsync<DescribeAnnotatedTaskListResponse>(req, "DescribeAnnotatedTaskList")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取可纳管实例
        /// </summary>
        /// <param name="req"><see cref="DescribeAvailableSWInstancesRequest"/></param>
        /// <returns><see cref="DescribeAvailableSWInstancesResponse"/></returns>
        public Task<DescribeAvailableSWInstancesResponse> DescribeAvailableSWInstances(DescribeAvailableSWInstancesRequest req)
        {
            return InternalRequestAsync<DescribeAvailableSWInstancesResponse>(req, "DescribeAvailableSWInstances");
        }

        /// <summary>
        /// 获取可纳管实例
        /// </summary>
        /// <param name="req"><see cref="DescribeAvailableSWInstancesRequest"/></param>
        /// <returns><see cref="DescribeAvailableSWInstancesResponse"/></returns>
        public DescribeAvailableSWInstancesResponse DescribeAvailableSWInstancesSync(DescribeAvailableSWInstancesRequest req)
        {
            return InternalRequestAsync<DescribeAvailableSWInstancesResponse>(req, "DescribeAvailableSWInstances")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 按已选基线查询可对比的评测项、指标选项和基线指标值；任一基线不存在、无权限或类别为 CAPABILITY 时整体失败，不返回部分结果
        /// </summary>
        /// <param name="req"><see cref="DescribeBaselineComparisonDataRequest"/></param>
        /// <returns><see cref="DescribeBaselineComparisonDataResponse"/></returns>
        public Task<DescribeBaselineComparisonDataResponse> DescribeBaselineComparisonData(DescribeBaselineComparisonDataRequest req)
        {
            return InternalRequestAsync<DescribeBaselineComparisonDataResponse>(req, "DescribeBaselineComparisonData");
        }

        /// <summary>
        /// 按已选基线查询可对比的评测项、指标选项和基线指标值；任一基线不存在、无权限或类别为 CAPABILITY 时整体失败，不返回部分结果
        /// </summary>
        /// <param name="req"><see cref="DescribeBaselineComparisonDataRequest"/></param>
        /// <returns><see cref="DescribeBaselineComparisonDataResponse"/></returns>
        public DescribeBaselineComparisonDataResponse DescribeBaselineComparisonDataSync(DescribeBaselineComparisonDataRequest req)
        {
            return InternalRequestAsync<DescribeBaselineComparisonDataResponse>(req, "DescribeBaselineComparisonData")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询基线标准模型能力对比的入口概览；不分页，统计和模型摘要覆盖调用方有读取权限的全部可对比基线，只统计类别为 QUALITY 或 EFFICIENCY 的基线
        /// </summary>
        /// <param name="req"><see cref="DescribeBaselineComparisonOverviewRequest"/></param>
        /// <returns><see cref="DescribeBaselineComparisonOverviewResponse"/></returns>
        public Task<DescribeBaselineComparisonOverviewResponse> DescribeBaselineComparisonOverview(DescribeBaselineComparisonOverviewRequest req)
        {
            return InternalRequestAsync<DescribeBaselineComparisonOverviewResponse>(req, "DescribeBaselineComparisonOverview");
        }

        /// <summary>
        /// 查询基线标准模型能力对比的入口概览；不分页，统计和模型摘要覆盖调用方有读取权限的全部可对比基线，只统计类别为 QUALITY 或 EFFICIENCY 的基线
        /// </summary>
        /// <param name="req"><see cref="DescribeBaselineComparisonOverviewRequest"/></param>
        /// <returns><see cref="DescribeBaselineComparisonOverviewResponse"/></returns>
        public DescribeBaselineComparisonOverviewResponse DescribeBaselineComparisonOverviewSync(DescribeBaselineComparisonOverviewRequest req)
        {
            return InternalRequestAsync<DescribeBaselineComparisonOverviewResponse>(req, "DescribeBaselineComparisonOverview")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取基线标准列表
        /// </summary>
        /// <param name="req"><see cref="DescribeBaselineListRequest"/></param>
        /// <returns><see cref="DescribeBaselineListResponse"/></returns>
        public Task<DescribeBaselineListResponse> DescribeBaselineList(DescribeBaselineListRequest req)
        {
            return InternalRequestAsync<DescribeBaselineListResponse>(req, "DescribeBaselineList");
        }

        /// <summary>
        /// 获取基线标准列表
        /// </summary>
        /// <param name="req"><see cref="DescribeBaselineListRequest"/></param>
        /// <returns><see cref="DescribeBaselineListResponse"/></returns>
        public DescribeBaselineListResponse DescribeBaselineListSync(DescribeBaselineListRequest req)
        {
            return InternalRequestAsync<DescribeBaselineListResponse>(req, "DescribeBaselineList")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取有权限的资源组
        /// </summary>
        /// <param name="req"><see cref="DescribeBillingPermissionResourceGroupsRequest"/></param>
        /// <returns><see cref="DescribeBillingPermissionResourceGroupsResponse"/></returns>
        public Task<DescribeBillingPermissionResourceGroupsResponse> DescribeBillingPermissionResourceGroups(DescribeBillingPermissionResourceGroupsRequest req)
        {
            return InternalRequestAsync<DescribeBillingPermissionResourceGroupsResponse>(req, "DescribeBillingPermissionResourceGroups");
        }

        /// <summary>
        /// 获取有权限的资源组
        /// </summary>
        /// <param name="req"><see cref="DescribeBillingPermissionResourceGroupsRequest"/></param>
        /// <returns><see cref="DescribeBillingPermissionResourceGroupsResponse"/></returns>
        public DescribeBillingPermissionResourceGroupsResponse DescribeBillingPermissionResourceGroupsSync(DescribeBillingPermissionResourceGroupsRequest req)
        {
            return InternalRequestAsync<DescribeBillingPermissionResourceGroupsResponse>(req, "DescribeBillingPermissionResourceGroups")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询资源组节点列表
        /// </summary>
        /// <param name="req"><see cref="DescribeBillingResourceGroupRequest"/></param>
        /// <returns><see cref="DescribeBillingResourceGroupResponse"/></returns>
        public Task<DescribeBillingResourceGroupResponse> DescribeBillingResourceGroup(DescribeBillingResourceGroupRequest req)
        {
            return InternalRequestAsync<DescribeBillingResourceGroupResponse>(req, "DescribeBillingResourceGroup");
        }

        /// <summary>
        /// 查询资源组节点列表
        /// </summary>
        /// <param name="req"><see cref="DescribeBillingResourceGroupRequest"/></param>
        /// <returns><see cref="DescribeBillingResourceGroupResponse"/></returns>
        public DescribeBillingResourceGroupResponse DescribeBillingResourceGroupSync(DescribeBillingResourceGroupRequest req)
        {
            return InternalRequestAsync<DescribeBillingResourceGroupResponse>(req, "DescribeBillingResourceGroup")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询资源组关联的工作空间列表
        /// </summary>
        /// <param name="req"><see cref="DescribeBillingResourceGroupAttachedWorkspacesRequest"/></param>
        /// <returns><see cref="DescribeBillingResourceGroupAttachedWorkspacesResponse"/></returns>
        public Task<DescribeBillingResourceGroupAttachedWorkspacesResponse> DescribeBillingResourceGroupAttachedWorkspaces(DescribeBillingResourceGroupAttachedWorkspacesRequest req)
        {
            return InternalRequestAsync<DescribeBillingResourceGroupAttachedWorkspacesResponse>(req, "DescribeBillingResourceGroupAttachedWorkspaces");
        }

        /// <summary>
        /// 查询资源组关联的工作空间列表
        /// </summary>
        /// <param name="req"><see cref="DescribeBillingResourceGroupAttachedWorkspacesRequest"/></param>
        /// <returns><see cref="DescribeBillingResourceGroupAttachedWorkspacesResponse"/></returns>
        public DescribeBillingResourceGroupAttachedWorkspacesResponse DescribeBillingResourceGroupAttachedWorkspacesSync(DescribeBillingResourceGroupAttachedWorkspacesRequest req)
        {
            return InternalRequestAsync<DescribeBillingResourceGroupAttachedWorkspacesResponse>(req, "DescribeBillingResourceGroupAttachedWorkspaces")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询资源组运行中的任务
        /// </summary>
        /// <param name="req"><see cref="DescribeBillingResourceGroupRunningJobsRequest"/></param>
        /// <returns><see cref="DescribeBillingResourceGroupRunningJobsResponse"/></returns>
        public Task<DescribeBillingResourceGroupRunningJobsResponse> DescribeBillingResourceGroupRunningJobs(DescribeBillingResourceGroupRunningJobsRequest req)
        {
            return InternalRequestAsync<DescribeBillingResourceGroupRunningJobsResponse>(req, "DescribeBillingResourceGroupRunningJobs");
        }

        /// <summary>
        /// 查询资源组运行中的任务
        /// </summary>
        /// <param name="req"><see cref="DescribeBillingResourceGroupRunningJobsRequest"/></param>
        /// <returns><see cref="DescribeBillingResourceGroupRunningJobsResponse"/></returns>
        public DescribeBillingResourceGroupRunningJobsResponse DescribeBillingResourceGroupRunningJobsSync(DescribeBillingResourceGroupRunningJobsRequest req)
        {
            return InternalRequestAsync<DescribeBillingResourceGroupRunningJobsResponse>(req, "DescribeBillingResourceGroupRunningJobs")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询资源组列表
        /// </summary>
        /// <param name="req"><see cref="DescribeBillingResourceGroupsRequest"/></param>
        /// <returns><see cref="DescribeBillingResourceGroupsResponse"/></returns>
        public Task<DescribeBillingResourceGroupsResponse> DescribeBillingResourceGroups(DescribeBillingResourceGroupsRequest req)
        {
            return InternalRequestAsync<DescribeBillingResourceGroupsResponse>(req, "DescribeBillingResourceGroups");
        }

        /// <summary>
        /// 查询资源组列表
        /// </summary>
        /// <param name="req"><see cref="DescribeBillingResourceGroupsRequest"/></param>
        /// <returns><see cref="DescribeBillingResourceGroupsResponse"/></returns>
        public DescribeBillingResourceGroupsResponse DescribeBillingResourceGroupsSync(DescribeBillingResourceGroupsRequest req)
        {
            return InternalRequestAsync<DescribeBillingResourceGroupsResponse>(req, "DescribeBillingResourceGroups")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询资源组节点运行中的任务
        /// </summary>
        /// <param name="req"><see cref="DescribeBillingResourceInstanceRunningJobsRequest"/></param>
        /// <returns><see cref="DescribeBillingResourceInstanceRunningJobsResponse"/></returns>
        public Task<DescribeBillingResourceInstanceRunningJobsResponse> DescribeBillingResourceInstanceRunningJobs(DescribeBillingResourceInstanceRunningJobsRequest req)
        {
            return InternalRequestAsync<DescribeBillingResourceInstanceRunningJobsResponse>(req, "DescribeBillingResourceInstanceRunningJobs");
        }

        /// <summary>
        /// 查询资源组节点运行中的任务
        /// </summary>
        /// <param name="req"><see cref="DescribeBillingResourceInstanceRunningJobsRequest"/></param>
        /// <returns><see cref="DescribeBillingResourceInstanceRunningJobsResponse"/></returns>
        public DescribeBillingResourceInstanceRunningJobsResponse DescribeBillingResourceInstanceRunningJobsSync(DescribeBillingResourceInstanceRunningJobsRequest req)
        {
            return InternalRequestAsync<DescribeBillingResourceInstanceRunningJobsResponse>(req, "DescribeBillingResourceInstanceRunningJobs")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询资源组节点状态统计
        /// </summary>
        /// <param name="req"><see cref="DescribeBillingResourceInstanceStatusStatisticRequest"/></param>
        /// <returns><see cref="DescribeBillingResourceInstanceStatusStatisticResponse"/></returns>
        public Task<DescribeBillingResourceInstanceStatusStatisticResponse> DescribeBillingResourceInstanceStatusStatistic(DescribeBillingResourceInstanceStatusStatisticRequest req)
        {
            return InternalRequestAsync<DescribeBillingResourceInstanceStatusStatisticResponse>(req, "DescribeBillingResourceInstanceStatusStatistic");
        }

        /// <summary>
        /// 查询资源组节点状态统计
        /// </summary>
        /// <param name="req"><see cref="DescribeBillingResourceInstanceStatusStatisticRequest"/></param>
        /// <returns><see cref="DescribeBillingResourceInstanceStatusStatisticResponse"/></returns>
        public DescribeBillingResourceInstanceStatusStatisticResponse DescribeBillingResourceInstanceStatusStatisticSync(DescribeBillingResourceInstanceStatusStatisticRequest req)
        {
            return InternalRequestAsync<DescribeBillingResourceInstanceStatusStatisticResponse>(req, "DescribeBillingResourceInstanceStatusStatistic")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口(DescribeBillingSpecs) 提供查询计费项列表
        /// </summary>
        /// <param name="req"><see cref="DescribeBillingSpecsRequest"/></param>
        /// <returns><see cref="DescribeBillingSpecsResponse"/></returns>
        public Task<DescribeBillingSpecsResponse> DescribeBillingSpecs(DescribeBillingSpecsRequest req)
        {
            return InternalRequestAsync<DescribeBillingSpecsResponse>(req, "DescribeBillingSpecs");
        }

        /// <summary>
        /// 本接口(DescribeBillingSpecs) 提供查询计费项列表
        /// </summary>
        /// <param name="req"><see cref="DescribeBillingSpecsRequest"/></param>
        /// <returns><see cref="DescribeBillingSpecsResponse"/></returns>
        public DescribeBillingSpecsResponse DescribeBillingSpecsSync(DescribeBillingSpecsRequest req)
        {
            return InternalRequestAsync<DescribeBillingSpecsResponse>(req, "DescribeBillingSpecs")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口(DescribeBillingSpecsPrice)用于查询按量计费计费项价格。
        /// </summary>
        /// <param name="req"><see cref="DescribeBillingSpecsPriceRequest"/></param>
        /// <returns><see cref="DescribeBillingSpecsPriceResponse"/></returns>
        public Task<DescribeBillingSpecsPriceResponse> DescribeBillingSpecsPrice(DescribeBillingSpecsPriceRequest req)
        {
            return InternalRequestAsync<DescribeBillingSpecsPriceResponse>(req, "DescribeBillingSpecsPrice");
        }

        /// <summary>
        /// 本接口(DescribeBillingSpecsPrice)用于查询按量计费计费项价格。
        /// </summary>
        /// <param name="req"><see cref="DescribeBillingSpecsPriceRequest"/></param>
        /// <returns><see cref="DescribeBillingSpecsPriceResponse"/></returns>
        public DescribeBillingSpecsPriceResponse DescribeBillingSpecsPriceSync(DescribeBillingSpecsPriceRequest req)
        {
            return InternalRequestAsync<DescribeBillingSpecsPriceResponse>(req, "DescribeBillingSpecsPrice")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取内置镜像列表
        /// </summary>
        /// <param name="req"><see cref="DescribeBuildInImagesRequest"/></param>
        /// <returns><see cref="DescribeBuildInImagesResponse"/></returns>
        public Task<DescribeBuildInImagesResponse> DescribeBuildInImages(DescribeBuildInImagesRequest req)
        {
            return InternalRequestAsync<DescribeBuildInImagesResponse>(req, "DescribeBuildInImages");
        }

        /// <summary>
        /// 获取内置镜像列表
        /// </summary>
        /// <param name="req"><see cref="DescribeBuildInImagesRequest"/></param>
        /// <returns><see cref="DescribeBuildInImagesResponse"/></returns>
        public DescribeBuildInImagesResponse DescribeBuildInImagesSync(DescribeBuildInImagesRequest req)
        {
            return InternalRequestAsync<DescribeBuildInImagesResponse>(req, "DescribeBuildInImages")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 在纳管CVM节点前，检查CVM节点的配置是否符合纳管要求
        /// </summary>
        /// <param name="req"><see cref="DescribeCVMSemiPrecheckRequest"/></param>
        /// <returns><see cref="DescribeCVMSemiPrecheckResponse"/></returns>
        public Task<DescribeCVMSemiPrecheckResponse> DescribeCVMSemiPrecheck(DescribeCVMSemiPrecheckRequest req)
        {
            return InternalRequestAsync<DescribeCVMSemiPrecheckResponse>(req, "DescribeCVMSemiPrecheck");
        }

        /// <summary>
        /// 在纳管CVM节点前，检查CVM节点的配置是否符合纳管要求
        /// </summary>
        /// <param name="req"><see cref="DescribeCVMSemiPrecheckRequest"/></param>
        /// <returns><see cref="DescribeCVMSemiPrecheckResponse"/></returns>
        public DescribeCVMSemiPrecheckResponse DescribeCVMSemiPrecheckSync(DescribeCVMSemiPrecheckRequest req)
        {
            return InternalRequestAsync<DescribeCVMSemiPrecheckResponse>(req, "DescribeCVMSemiPrecheck")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 对比大模型评测
        /// </summary>
        /// <param name="req"><see cref="DescribeComparisonResultsRequest"/></param>
        /// <returns><see cref="DescribeComparisonResultsResponse"/></returns>
        public Task<DescribeComparisonResultsResponse> DescribeComparisonResults(DescribeComparisonResultsRequest req)
        {
            return InternalRequestAsync<DescribeComparisonResultsResponse>(req, "DescribeComparisonResults");
        }

        /// <summary>
        /// 对比大模型评测
        /// </summary>
        /// <param name="req"><see cref="DescribeComparisonResultsRequest"/></param>
        /// <returns><see cref="DescribeComparisonResultsResponse"/></returns>
        public DescribeComparisonResultsResponse DescribeComparisonResultsSync(DescribeComparisonResultsRequest req)
        {
            return InternalRequestAsync<DescribeComparisonResultsResponse>(req, "DescribeComparisonResults")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 下载对比结果
        /// </summary>
        /// <param name="req"><see cref="DescribeComparisonsOutputsRequest"/></param>
        /// <returns><see cref="DescribeComparisonsOutputsResponse"/></returns>
        public Task<DescribeComparisonsOutputsResponse> DescribeComparisonsOutputs(DescribeComparisonsOutputsRequest req)
        {
            return InternalRequestAsync<DescribeComparisonsOutputsResponse>(req, "DescribeComparisonsOutputs");
        }

        /// <summary>
        /// 下载对比结果
        /// </summary>
        /// <param name="req"><see cref="DescribeComparisonsOutputsRequest"/></param>
        /// <returns><see cref="DescribeComparisonsOutputsResponse"/></returns>
        public DescribeComparisonsOutputsResponse DescribeComparisonsOutputsSync(DescribeComparisonsOutputsRequest req)
        {
            return InternalRequestAsync<DescribeComparisonsOutputsResponse>(req, "DescribeComparisonsOutputs")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取跨账号日志数量直方图
        /// </summary>
        /// <param name="req"><see cref="DescribeCrossAccountLogHistogramRequest"/></param>
        /// <returns><see cref="DescribeCrossAccountLogHistogramResponse"/></returns>
        public Task<DescribeCrossAccountLogHistogramResponse> DescribeCrossAccountLogHistogram(DescribeCrossAccountLogHistogramRequest req)
        {
            return InternalRequestAsync<DescribeCrossAccountLogHistogramResponse>(req, "DescribeCrossAccountLogHistogram");
        }

        /// <summary>
        /// 获取跨账号日志数量直方图
        /// </summary>
        /// <param name="req"><see cref="DescribeCrossAccountLogHistogramRequest"/></param>
        /// <returns><see cref="DescribeCrossAccountLogHistogramResponse"/></returns>
        public DescribeCrossAccountLogHistogramResponse DescribeCrossAccountLogHistogramSync(DescribeCrossAccountLogHistogramRequest req)
        {
            return InternalRequestAsync<DescribeCrossAccountLogHistogramResponse>(req, "DescribeCrossAccountLogHistogram")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 跨账号检索分析日志
        /// </summary>
        /// <param name="req"><see cref="DescribeCrossAccountLogsRequest"/></param>
        /// <returns><see cref="DescribeCrossAccountLogsResponse"/></returns>
        public Task<DescribeCrossAccountLogsResponse> DescribeCrossAccountLogs(DescribeCrossAccountLogsRequest req)
        {
            return InternalRequestAsync<DescribeCrossAccountLogsResponse>(req, "DescribeCrossAccountLogs");
        }

        /// <summary>
        /// 跨账号检索分析日志
        /// </summary>
        /// <param name="req"><see cref="DescribeCrossAccountLogsRequest"/></param>
        /// <returns><see cref="DescribeCrossAccountLogsResponse"/></returns>
        public DescribeCrossAccountLogsResponse DescribeCrossAccountLogsSync(DescribeCrossAccountLogsRequest req)
        {
            return InternalRequestAsync<DescribeCrossAccountLogsResponse>(req, "DescribeCrossAccountLogs")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取跨账号日志集列表
        /// </summary>
        /// <param name="req"><see cref="DescribeCrossAccountLogsetsRequest"/></param>
        /// <returns><see cref="DescribeCrossAccountLogsetsResponse"/></returns>
        public Task<DescribeCrossAccountLogsetsResponse> DescribeCrossAccountLogsets(DescribeCrossAccountLogsetsRequest req)
        {
            return InternalRequestAsync<DescribeCrossAccountLogsetsResponse>(req, "DescribeCrossAccountLogsets");
        }

        /// <summary>
        /// 获取跨账号日志集列表
        /// </summary>
        /// <param name="req"><see cref="DescribeCrossAccountLogsetsRequest"/></param>
        /// <returns><see cref="DescribeCrossAccountLogsetsResponse"/></returns>
        public DescribeCrossAccountLogsetsResponse DescribeCrossAccountLogsetsSync(DescribeCrossAccountLogsetsRequest req)
        {
            return InternalRequestAsync<DescribeCrossAccountLogsetsResponse>(req, "DescribeCrossAccountLogsets")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取跨账号日志主题列表
        /// </summary>
        /// <param name="req"><see cref="DescribeCrossAccountTopicsRequest"/></param>
        /// <returns><see cref="DescribeCrossAccountTopicsResponse"/></returns>
        public Task<DescribeCrossAccountTopicsResponse> DescribeCrossAccountTopics(DescribeCrossAccountTopicsRequest req)
        {
            return InternalRequestAsync<DescribeCrossAccountTopicsResponse>(req, "DescribeCrossAccountTopics");
        }

        /// <summary>
        /// 获取跨账号日志主题列表
        /// </summary>
        /// <param name="req"><see cref="DescribeCrossAccountTopicsRequest"/></param>
        /// <returns><see cref="DescribeCrossAccountTopicsResponse"/></returns>
        public DescribeCrossAccountTopicsResponse DescribeCrossAccountTopicsSync(DescribeCrossAccountTopicsRequest req)
        {
            return InternalRequestAsync<DescribeCrossAccountTopicsResponse>(req, "DescribeCrossAccountTopics")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取数据源详情
        /// </summary>
        /// <param name="req"><see cref="DescribeDataSourceRequest"/></param>
        /// <returns><see cref="DescribeDataSourceResponse"/></returns>
        public Task<DescribeDataSourceResponse> DescribeDataSource(DescribeDataSourceRequest req)
        {
            return InternalRequestAsync<DescribeDataSourceResponse>(req, "DescribeDataSource");
        }

        /// <summary>
        /// 获取数据源详情
        /// </summary>
        /// <param name="req"><see cref="DescribeDataSourceRequest"/></param>
        /// <returns><see cref="DescribeDataSourceResponse"/></returns>
        public DescribeDataSourceResponse DescribeDataSourceSync(DescribeDataSourceRequest req)
        {
            return InternalRequestAsync<DescribeDataSourceResponse>(req, "DescribeDataSource")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取数据源列表
        /// </summary>
        /// <param name="req"><see cref="DescribeDataSourcesRequest"/></param>
        /// <returns><see cref="DescribeDataSourcesResponse"/></returns>
        public Task<DescribeDataSourcesResponse> DescribeDataSources(DescribeDataSourcesRequest req)
        {
            return InternalRequestAsync<DescribeDataSourcesResponse>(req, "DescribeDataSources");
        }

        /// <summary>
        /// 获取数据源列表
        /// </summary>
        /// <param name="req"><see cref="DescribeDataSourcesRequest"/></param>
        /// <returns><see cref="DescribeDataSourcesResponse"/></returns>
        public DescribeDataSourcesResponse DescribeDataSourcesSync(DescribeDataSourcesRequest req)
        {
            return InternalRequestAsync<DescribeDataSourcesResponse>(req, "DescribeDataSources")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取上传指标配置COS临时目录凭证
        /// </summary>
        /// <param name="req"><see cref="DescribeDatasetMetricsFilesCredentialRequest"/></param>
        /// <returns><see cref="DescribeDatasetMetricsFilesCredentialResponse"/></returns>
        public Task<DescribeDatasetMetricsFilesCredentialResponse> DescribeDatasetMetricsFilesCredential(DescribeDatasetMetricsFilesCredentialRequest req)
        {
            return InternalRequestAsync<DescribeDatasetMetricsFilesCredentialResponse>(req, "DescribeDatasetMetricsFilesCredential");
        }

        /// <summary>
        /// 获取上传指标配置COS临时目录凭证
        /// </summary>
        /// <param name="req"><see cref="DescribeDatasetMetricsFilesCredentialRequest"/></param>
        /// <returns><see cref="DescribeDatasetMetricsFilesCredentialResponse"/></returns>
        public DescribeDatasetMetricsFilesCredentialResponse DescribeDatasetMetricsFilesCredentialSync(DescribeDatasetMetricsFilesCredentialRequest req)
        {
            return InternalRequestAsync<DescribeDatasetMetricsFilesCredentialResponse>(req, "DescribeDatasetMetricsFilesCredential")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询数据集列表
        /// </summary>
        /// <param name="req"><see cref="DescribeDatasetsRequest"/></param>
        /// <returns><see cref="DescribeDatasetsResponse"/></returns>
        public Task<DescribeDatasetsResponse> DescribeDatasets(DescribeDatasetsRequest req)
        {
            return InternalRequestAsync<DescribeDatasetsResponse>(req, "DescribeDatasets");
        }

        /// <summary>
        /// 查询数据集列表
        /// </summary>
        /// <param name="req"><see cref="DescribeDatasetsRequest"/></param>
        /// <returns><see cref="DescribeDatasetsResponse"/></returns>
        public DescribeDatasetsResponse DescribeDatasetsSync(DescribeDatasetsRequest req)
        {
            return InternalRequestAsync<DescribeDatasetsResponse>(req, "DescribeDatasets")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取内置评测集
        /// </summary>
        /// <param name="req"><see cref="DescribeEvaluationBuiltInDatasetsRequest"/></param>
        /// <returns><see cref="DescribeEvaluationBuiltInDatasetsResponse"/></returns>
        public Task<DescribeEvaluationBuiltInDatasetsResponse> DescribeEvaluationBuiltInDatasets(DescribeEvaluationBuiltInDatasetsRequest req)
        {
            return InternalRequestAsync<DescribeEvaluationBuiltInDatasetsResponse>(req, "DescribeEvaluationBuiltInDatasets");
        }

        /// <summary>
        /// 获取内置评测集
        /// </summary>
        /// <param name="req"><see cref="DescribeEvaluationBuiltInDatasetsRequest"/></param>
        /// <returns><see cref="DescribeEvaluationBuiltInDatasetsResponse"/></returns>
        public DescribeEvaluationBuiltInDatasetsResponse DescribeEvaluationBuiltInDatasetsSync(DescribeEvaluationBuiltInDatasetsRequest req)
        {
            return InternalRequestAsync<DescribeEvaluationBuiltInDatasetsResponse>(req, "DescribeEvaluationBuiltInDatasets")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 按已选模型返回模板清单、对比分组的执行记录候选与评测项指标选项；Models 与 ModelTemplateSelections 必须且只能填写一个
        /// </summary>
        /// <param name="req"><see cref="DescribeEvaluationComparisonContextRequest"/></param>
        /// <returns><see cref="DescribeEvaluationComparisonContextResponse"/></returns>
        public Task<DescribeEvaluationComparisonContextResponse> DescribeEvaluationComparisonContext(DescribeEvaluationComparisonContextRequest req)
        {
            return InternalRequestAsync<DescribeEvaluationComparisonContextResponse>(req, "DescribeEvaluationComparisonContext");
        }

        /// <summary>
        /// 按已选模型返回模板清单、对比分组的执行记录候选与评测项指标选项；Models 与 ModelTemplateSelections 必须且只能填写一个
        /// </summary>
        /// <param name="req"><see cref="DescribeEvaluationComparisonContextRequest"/></param>
        /// <returns><see cref="DescribeEvaluationComparisonContextResponse"/></returns>
        public DescribeEvaluationComparisonContextResponse DescribeEvaluationComparisonContextSync(DescribeEvaluationComparisonContextRequest req)
        {
            return InternalRequestAsync<DescribeEvaluationComparisonContextResponse>(req, "DescribeEvaluationComparisonContext")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 按模型身份聚合评测模板任务，返回可参与任务报告对比的模型列表；筛选在服务端聚合与分页之前生效
        /// </summary>
        /// <param name="req"><see cref="DescribeEvaluationComparisonModelListRequest"/></param>
        /// <returns><see cref="DescribeEvaluationComparisonModelListResponse"/></returns>
        public Task<DescribeEvaluationComparisonModelListResponse> DescribeEvaluationComparisonModelList(DescribeEvaluationComparisonModelListRequest req)
        {
            return InternalRequestAsync<DescribeEvaluationComparisonModelListResponse>(req, "DescribeEvaluationComparisonModelList");
        }

        /// <summary>
        /// 按模型身份聚合评测模板任务，返回可参与任务报告对比的模型列表；筛选在服务端聚合与分页之前生效
        /// </summary>
        /// <param name="req"><see cref="DescribeEvaluationComparisonModelListRequest"/></param>
        /// <returns><see cref="DescribeEvaluationComparisonModelListResponse"/></returns>
        public DescribeEvaluationComparisonModelListResponse DescribeEvaluationComparisonModelListSync(DescribeEvaluationComparisonModelListRequest req)
        {
            return InternalRequestAsync<DescribeEvaluationComparisonModelListResponse>(req, "DescribeEvaluationComparisonModelList")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 按执行记录、模型下标和评测项指标范围查询对比取值；任一执行记录不存在、无权限或模型下标越界时整体失败，不返回部分结果
        /// </summary>
        /// <param name="req"><see cref="DescribeEvaluationComparisonResultsRequest"/></param>
        /// <returns><see cref="DescribeEvaluationComparisonResultsResponse"/></returns>
        public Task<DescribeEvaluationComparisonResultsResponse> DescribeEvaluationComparisonResults(DescribeEvaluationComparisonResultsRequest req)
        {
            return InternalRequestAsync<DescribeEvaluationComparisonResultsResponse>(req, "DescribeEvaluationComparisonResults");
        }

        /// <summary>
        /// 按执行记录、模型下标和评测项指标范围查询对比取值；任一执行记录不存在、无权限或模型下标越界时整体失败，不返回部分结果
        /// </summary>
        /// <param name="req"><see cref="DescribeEvaluationComparisonResultsRequest"/></param>
        /// <returns><see cref="DescribeEvaluationComparisonResultsResponse"/></returns>
        public DescribeEvaluationComparisonResultsResponse DescribeEvaluationComparisonResultsSync(DescribeEvaluationComparisonResultsRequest req)
        {
            return InternalRequestAsync<DescribeEvaluationComparisonResultsResponse>(req, "DescribeEvaluationComparisonResults")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取评测任务配置
        /// </summary>
        /// <param name="req"><see cref="DescribeEvaluationCustomSpecListRequest"/></param>
        /// <returns><see cref="DescribeEvaluationCustomSpecListResponse"/></returns>
        public Task<DescribeEvaluationCustomSpecListResponse> DescribeEvaluationCustomSpecList(DescribeEvaluationCustomSpecListRequest req)
        {
            return InternalRequestAsync<DescribeEvaluationCustomSpecListResponse>(req, "DescribeEvaluationCustomSpecList");
        }

        /// <summary>
        /// 获取评测任务配置
        /// </summary>
        /// <param name="req"><see cref="DescribeEvaluationCustomSpecListRequest"/></param>
        /// <returns><see cref="DescribeEvaluationCustomSpecListResponse"/></returns>
        public DescribeEvaluationCustomSpecListResponse DescribeEvaluationCustomSpecListSync(DescribeEvaluationCustomSpecListRequest req)
        {
            return InternalRequestAsync<DescribeEvaluationCustomSpecListResponse>(req, "DescribeEvaluationCustomSpecList")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取指标配置详情（根据指标配置ID）
        /// </summary>
        /// <param name="req"><see cref="DescribeEvaluationDatasetMetricsRequest"/></param>
        /// <returns><see cref="DescribeEvaluationDatasetMetricsResponse"/></returns>
        public Task<DescribeEvaluationDatasetMetricsResponse> DescribeEvaluationDatasetMetrics(DescribeEvaluationDatasetMetricsRequest req)
        {
            return InternalRequestAsync<DescribeEvaluationDatasetMetricsResponse>(req, "DescribeEvaluationDatasetMetrics");
        }

        /// <summary>
        /// 获取指标配置详情（根据指标配置ID）
        /// </summary>
        /// <param name="req"><see cref="DescribeEvaluationDatasetMetricsRequest"/></param>
        /// <returns><see cref="DescribeEvaluationDatasetMetricsResponse"/></returns>
        public DescribeEvaluationDatasetMetricsResponse DescribeEvaluationDatasetMetricsSync(DescribeEvaluationDatasetMetricsRequest req)
        {
            return InternalRequestAsync<DescribeEvaluationDatasetMetricsResponse>(req, "DescribeEvaluationDatasetMetrics")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取指标调试待评测服务响应：获取异步结果
        /// </summary>
        /// <param name="req"><see cref="DescribeEvaluationJudgeAdjustmentAsyncResponseRequest"/></param>
        /// <returns><see cref="DescribeEvaluationJudgeAdjustmentAsyncResponseResponse"/></returns>
        public Task<DescribeEvaluationJudgeAdjustmentAsyncResponseResponse> DescribeEvaluationJudgeAdjustmentAsyncResponse(DescribeEvaluationJudgeAdjustmentAsyncResponseRequest req)
        {
            return InternalRequestAsync<DescribeEvaluationJudgeAdjustmentAsyncResponseResponse>(req, "DescribeEvaluationJudgeAdjustmentAsyncResponse");
        }

        /// <summary>
        /// 获取指标调试待评测服务响应：获取异步结果
        /// </summary>
        /// <param name="req"><see cref="DescribeEvaluationJudgeAdjustmentAsyncResponseRequest"/></param>
        /// <returns><see cref="DescribeEvaluationJudgeAdjustmentAsyncResponseResponse"/></returns>
        public DescribeEvaluationJudgeAdjustmentAsyncResponseResponse DescribeEvaluationJudgeAdjustmentAsyncResponseSync(DescribeEvaluationJudgeAdjustmentAsyncResponseRequest req)
        {
            return InternalRequestAsync<DescribeEvaluationJudgeAdjustmentAsyncResponseResponse>(req, "DescribeEvaluationJudgeAdjustmentAsyncResponse")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取指标调试的异步打分：获取异步结果
        /// </summary>
        /// <param name="req"><see cref="DescribeEvaluationJudgeAdjustmentAsyncScoreRequest"/></param>
        /// <returns><see cref="DescribeEvaluationJudgeAdjustmentAsyncScoreResponse"/></returns>
        public Task<DescribeEvaluationJudgeAdjustmentAsyncScoreResponse> DescribeEvaluationJudgeAdjustmentAsyncScore(DescribeEvaluationJudgeAdjustmentAsyncScoreRequest req)
        {
            return InternalRequestAsync<DescribeEvaluationJudgeAdjustmentAsyncScoreResponse>(req, "DescribeEvaluationJudgeAdjustmentAsyncScore");
        }

        /// <summary>
        /// 获取指标调试的异步打分：获取异步结果
        /// </summary>
        /// <param name="req"><see cref="DescribeEvaluationJudgeAdjustmentAsyncScoreRequest"/></param>
        /// <returns><see cref="DescribeEvaluationJudgeAdjustmentAsyncScoreResponse"/></returns>
        public DescribeEvaluationJudgeAdjustmentAsyncScoreResponse DescribeEvaluationJudgeAdjustmentAsyncScoreSync(DescribeEvaluationJudgeAdjustmentAsyncScoreRequest req)
        {
            return InternalRequestAsync<DescribeEvaluationJudgeAdjustmentAsyncScoreResponse>(req, "DescribeEvaluationJudgeAdjustmentAsyncScore")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取指标调试待评测服务响应：创建异步请求
        /// </summary>
        /// <param name="req"><see cref="DescribeEvaluationJudgeAdjustmentResponseRequest"/></param>
        /// <returns><see cref="DescribeEvaluationJudgeAdjustmentResponseResponse"/></returns>
        public Task<DescribeEvaluationJudgeAdjustmentResponseResponse> DescribeEvaluationJudgeAdjustmentResponse(DescribeEvaluationJudgeAdjustmentResponseRequest req)
        {
            return InternalRequestAsync<DescribeEvaluationJudgeAdjustmentResponseResponse>(req, "DescribeEvaluationJudgeAdjustmentResponse");
        }

        /// <summary>
        /// 获取指标调试待评测服务响应：创建异步请求
        /// </summary>
        /// <param name="req"><see cref="DescribeEvaluationJudgeAdjustmentResponseRequest"/></param>
        /// <returns><see cref="DescribeEvaluationJudgeAdjustmentResponseResponse"/></returns>
        public DescribeEvaluationJudgeAdjustmentResponseResponse DescribeEvaluationJudgeAdjustmentResponseSync(DescribeEvaluationJudgeAdjustmentResponseRequest req)
        {
            return InternalRequestAsync<DescribeEvaluationJudgeAdjustmentResponseResponse>(req, "DescribeEvaluationJudgeAdjustmentResponse")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取指标调试的异步打分：创建异步请求
        /// </summary>
        /// <param name="req"><see cref="DescribeEvaluationJudgeAdjustmentScoreRequest"/></param>
        /// <returns><see cref="DescribeEvaluationJudgeAdjustmentScoreResponse"/></returns>
        public Task<DescribeEvaluationJudgeAdjustmentScoreResponse> DescribeEvaluationJudgeAdjustmentScore(DescribeEvaluationJudgeAdjustmentScoreRequest req)
        {
            return InternalRequestAsync<DescribeEvaluationJudgeAdjustmentScoreResponse>(req, "DescribeEvaluationJudgeAdjustmentScore");
        }

        /// <summary>
        /// 获取指标调试的异步打分：创建异步请求
        /// </summary>
        /// <param name="req"><see cref="DescribeEvaluationJudgeAdjustmentScoreRequest"/></param>
        /// <returns><see cref="DescribeEvaluationJudgeAdjustmentScoreResponse"/></returns>
        public DescribeEvaluationJudgeAdjustmentScoreResponse DescribeEvaluationJudgeAdjustmentScoreSync(DescribeEvaluationJudgeAdjustmentScoreRequest req)
        {
            return InternalRequestAsync<DescribeEvaluationJudgeAdjustmentScoreResponse>(req, "DescribeEvaluationJudgeAdjustmentScore")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取评测打分模板内容
        /// </summary>
        /// <param name="req"><see cref="DescribeEvaluationJudgeTemplateContentRequest"/></param>
        /// <returns><see cref="DescribeEvaluationJudgeTemplateContentResponse"/></returns>
        public Task<DescribeEvaluationJudgeTemplateContentResponse> DescribeEvaluationJudgeTemplateContent(DescribeEvaluationJudgeTemplateContentRequest req)
        {
            return InternalRequestAsync<DescribeEvaluationJudgeTemplateContentResponse>(req, "DescribeEvaluationJudgeTemplateContent");
        }

        /// <summary>
        /// 获取评测打分模板内容
        /// </summary>
        /// <param name="req"><see cref="DescribeEvaluationJudgeTemplateContentRequest"/></param>
        /// <returns><see cref="DescribeEvaluationJudgeTemplateContentResponse"/></returns>
        public DescribeEvaluationJudgeTemplateContentResponse DescribeEvaluationJudgeTemplateContentSync(DescribeEvaluationJudgeTemplateContentRequest req)
        {
            return InternalRequestAsync<DescribeEvaluationJudgeTemplateContentResponse>(req, "DescribeEvaluationJudgeTemplateContent")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取评测打分模板名称列表
        /// </summary>
        /// <param name="req"><see cref="DescribeEvaluationJudgeTemplateListRequest"/></param>
        /// <returns><see cref="DescribeEvaluationJudgeTemplateListResponse"/></returns>
        public Task<DescribeEvaluationJudgeTemplateListResponse> DescribeEvaluationJudgeTemplateList(DescribeEvaluationJudgeTemplateListRequest req)
        {
            return InternalRequestAsync<DescribeEvaluationJudgeTemplateListResponse>(req, "DescribeEvaluationJudgeTemplateList");
        }

        /// <summary>
        /// 获取评测打分模板名称列表
        /// </summary>
        /// <param name="req"><see cref="DescribeEvaluationJudgeTemplateListRequest"/></param>
        /// <returns><see cref="DescribeEvaluationJudgeTemplateListResponse"/></returns>
        public DescribeEvaluationJudgeTemplateListResponse DescribeEvaluationJudgeTemplateListSync(DescribeEvaluationJudgeTemplateListRequest req)
        {
            return InternalRequestAsync<DescribeEvaluationJudgeTemplateListResponse>(req, "DescribeEvaluationJudgeTemplateList")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 按 BY_SUPPLIER 或 BY_MODEL 查询待评测模型服务配置；响应不返回鉴权值
        /// </summary>
        /// <param name="req"><see cref="DescribeEvaluationModelInfoListRequest"/></param>
        /// <returns><see cref="DescribeEvaluationModelInfoListResponse"/></returns>
        public Task<DescribeEvaluationModelInfoListResponse> DescribeEvaluationModelInfoList(DescribeEvaluationModelInfoListRequest req)
        {
            return InternalRequestAsync<DescribeEvaluationModelInfoListResponse>(req, "DescribeEvaluationModelInfoList");
        }

        /// <summary>
        /// 按 BY_SUPPLIER 或 BY_MODEL 查询待评测模型服务配置；响应不返回鉴权值
        /// </summary>
        /// <param name="req"><see cref="DescribeEvaluationModelInfoListRequest"/></param>
        /// <returns><see cref="DescribeEvaluationModelInfoListResponse"/></returns>
        public DescribeEvaluationModelInfoListResponse DescribeEvaluationModelInfoListSync(DescribeEvaluationModelInfoListRequest req)
        {
            return InternalRequestAsync<DescribeEvaluationModelInfoListResponse>(req, "DescribeEvaluationModelInfoList")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询评测路径名称
        /// </summary>
        /// <param name="req"><see cref="DescribeEvaluationPathNameRequest"/></param>
        /// <returns><see cref="DescribeEvaluationPathNameResponse"/></returns>
        public Task<DescribeEvaluationPathNameResponse> DescribeEvaluationPathName(DescribeEvaluationPathNameRequest req)
        {
            return InternalRequestAsync<DescribeEvaluationPathNameResponse>(req, "DescribeEvaluationPathName");
        }

        /// <summary>
        /// 查询评测路径名称
        /// </summary>
        /// <param name="req"><see cref="DescribeEvaluationPathNameRequest"/></param>
        /// <returns><see cref="DescribeEvaluationPathNameResponse"/></returns>
        public DescribeEvaluationPathNameResponse DescribeEvaluationPathNameSync(DescribeEvaluationPathNameRequest req)
        {
            return InternalRequestAsync<DescribeEvaluationPathNameResponse>(req, "DescribeEvaluationPathName")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取评测项
        /// </summary>
        /// <param name="req"><see cref="DescribeEvaluationSetListRequest"/></param>
        /// <returns><see cref="DescribeEvaluationSetListResponse"/></returns>
        public Task<DescribeEvaluationSetListResponse> DescribeEvaluationSetList(DescribeEvaluationSetListRequest req)
        {
            return InternalRequestAsync<DescribeEvaluationSetListResponse>(req, "DescribeEvaluationSetList");
        }

        /// <summary>
        /// 获取评测项
        /// </summary>
        /// <param name="req"><see cref="DescribeEvaluationSetListRequest"/></param>
        /// <returns><see cref="DescribeEvaluationSetListResponse"/></returns>
        public DescribeEvaluationSetListResponse DescribeEvaluationSetListSync(DescribeEvaluationSetListRequest req)
        {
            return InternalRequestAsync<DescribeEvaluationSetListResponse>(req, "DescribeEvaluationSetList")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取评测结果
        /// </summary>
        /// <param name="req"><see cref="DescribeEvaluationSummariesRequest"/></param>
        /// <returns><see cref="DescribeEvaluationSummariesResponse"/></returns>
        public Task<DescribeEvaluationSummariesResponse> DescribeEvaluationSummaries(DescribeEvaluationSummariesRequest req)
        {
            return InternalRequestAsync<DescribeEvaluationSummariesResponse>(req, "DescribeEvaluationSummaries");
        }

        /// <summary>
        /// 获取评测结果
        /// </summary>
        /// <param name="req"><see cref="DescribeEvaluationSummariesRequest"/></param>
        /// <returns><see cref="DescribeEvaluationSummariesResponse"/></returns>
        public DescribeEvaluationSummariesResponse DescribeEvaluationSummariesSync(DescribeEvaluationSummariesRequest req)
        {
            return InternalRequestAsync<DescribeEvaluationSummariesResponse>(req, "DescribeEvaluationSummaries")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取评测模板
        /// </summary>
        /// <param name="req"><see cref="DescribeEvaluationTemplateListRequest"/></param>
        /// <returns><see cref="DescribeEvaluationTemplateListResponse"/></returns>
        public Task<DescribeEvaluationTemplateListResponse> DescribeEvaluationTemplateList(DescribeEvaluationTemplateListRequest req)
        {
            return InternalRequestAsync<DescribeEvaluationTemplateListResponse>(req, "DescribeEvaluationTemplateList");
        }

        /// <summary>
        /// 获取评测模板
        /// </summary>
        /// <param name="req"><see cref="DescribeEvaluationTemplateListRequest"/></param>
        /// <returns><see cref="DescribeEvaluationTemplateListResponse"/></returns>
        public DescribeEvaluationTemplateListResponse DescribeEvaluationTemplateListSync(DescribeEvaluationTemplateListRequest req)
        {
            return InternalRequestAsync<DescribeEvaluationTemplateListResponse>(req, "DescribeEvaluationTemplateList")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取评测任务对应的所有评测指标
        /// </summary>
        /// <param name="req"><see cref="DescribeEvaluationsMetricsRequest"/></param>
        /// <returns><see cref="DescribeEvaluationsMetricsResponse"/></returns>
        public Task<DescribeEvaluationsMetricsResponse> DescribeEvaluationsMetrics(DescribeEvaluationsMetricsRequest req)
        {
            return InternalRequestAsync<DescribeEvaluationsMetricsResponse>(req, "DescribeEvaluationsMetrics");
        }

        /// <summary>
        /// 获取评测任务对应的所有评测指标
        /// </summary>
        /// <param name="req"><see cref="DescribeEvaluationsMetricsRequest"/></param>
        /// <returns><see cref="DescribeEvaluationsMetricsResponse"/></returns>
        public DescribeEvaluationsMetricsResponse DescribeEvaluationsMetricsSync(DescribeEvaluationsMetricsRequest req)
        {
            return InternalRequestAsync<DescribeEvaluationsMetricsResponse>(req, "DescribeEvaluationsMetrics")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取任务式建模训练任务，Notebook，在线服务和批量预测任务的事件API
        /// </summary>
        /// <param name="req"><see cref="DescribeEventsRequest"/></param>
        /// <returns><see cref="DescribeEventsResponse"/></returns>
        public Task<DescribeEventsResponse> DescribeEvents(DescribeEventsRequest req)
        {
            return InternalRequestAsync<DescribeEventsResponse>(req, "DescribeEvents");
        }

        /// <summary>
        /// 获取任务式建模训练任务，Notebook，在线服务和批量预测任务的事件API
        /// </summary>
        /// <param name="req"><see cref="DescribeEventsRequest"/></param>
        /// <returns><see cref="DescribeEventsResponse"/></returns>
        public DescribeEventsResponse DescribeEventsSync(DescribeEventsRequest req)
        {
            return InternalRequestAsync<DescribeEventsResponse>(req, "DescribeEvents")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查看任务式建模训练任务，Notebook，在线服务和批量预测任务日志下载任务状态API
        /// </summary>
        /// <param name="req"><see cref="DescribeExportRequest"/></param>
        /// <returns><see cref="DescribeExportResponse"/></returns>
        public Task<DescribeExportResponse> DescribeExport(DescribeExportRequest req)
        {
            return InternalRequestAsync<DescribeExportResponse>(req, "DescribeExport");
        }

        /// <summary>
        /// 查看任务式建模训练任务，Notebook，在线服务和批量预测任务日志下载任务状态API
        /// </summary>
        /// <param name="req"><see cref="DescribeExportRequest"/></param>
        /// <returns><see cref="DescribeExportResponse"/></returns>
        public DescribeExportResponse DescribeExportSync(DescribeExportRequest req)
        {
            return InternalRequestAsync<DescribeExportResponse>(req, "DescribeExport")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 已废弃，收敛到统一接口
        /// 
        /// 查询推理镜像模板
        /// </summary>
        /// <param name="req"><see cref="DescribeInferTemplatesRequest"/></param>
        /// <returns><see cref="DescribeInferTemplatesResponse"/></returns>
        public Task<DescribeInferTemplatesResponse> DescribeInferTemplates(DescribeInferTemplatesRequest req)
        {
            return InternalRequestAsync<DescribeInferTemplatesResponse>(req, "DescribeInferTemplates");
        }

        /// <summary>
        /// 已废弃，收敛到统一接口
        /// 
        /// 查询推理镜像模板
        /// </summary>
        /// <param name="req"><see cref="DescribeInferTemplatesRequest"/></param>
        /// <returns><see cref="DescribeInferTemplatesResponse"/></returns>
        public DescribeInferTemplatesResponse DescribeInferTemplatesSync(DescribeInferTemplatesRequest req)
        {
            return InternalRequestAsync<DescribeInferTemplatesResponse>(req, "DescribeInferTemplates")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取打分模板输入提示
        /// </summary>
        /// <param name="req"><see cref="DescribeJudgeTemplateHintsRequest"/></param>
        /// <returns><see cref="DescribeJudgeTemplateHintsResponse"/></returns>
        public Task<DescribeJudgeTemplateHintsResponse> DescribeJudgeTemplateHints(DescribeJudgeTemplateHintsRequest req)
        {
            return InternalRequestAsync<DescribeJudgeTemplateHintsResponse>(req, "DescribeJudgeTemplateHints");
        }

        /// <summary>
        /// 获取打分模板输入提示
        /// </summary>
        /// <param name="req"><see cref="DescribeJudgeTemplateHintsRequest"/></param>
        /// <returns><see cref="DescribeJudgeTemplateHintsResponse"/></returns>
        public DescribeJudgeTemplateHintsResponse DescribeJudgeTemplateHintsSync(DescribeJudgeTemplateHintsRequest req)
        {
            return InternalRequestAsync<DescribeJudgeTemplateHintsResponse>(req, "DescribeJudgeTemplateHints")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取评测后单条评测数据集内容
        /// </summary>
        /// <param name="req"><see cref="DescribeJudgedDatumRequest"/></param>
        /// <returns><see cref="DescribeJudgedDatumResponse"/></returns>
        public Task<DescribeJudgedDatumResponse> DescribeJudgedDatum(DescribeJudgedDatumRequest req)
        {
            return InternalRequestAsync<DescribeJudgedDatumResponse>(req, "DescribeJudgedDatum");
        }

        /// <summary>
        /// 获取评测后单条评测数据集内容
        /// </summary>
        /// <param name="req"><see cref="DescribeJudgedDatumRequest"/></param>
        /// <returns><see cref="DescribeJudgedDatumResponse"/></returns>
        public DescribeJudgedDatumResponse DescribeJudgedDatumSync(DescribeJudgedDatumRequest req)
        {
            return InternalRequestAsync<DescribeJudgedDatumResponse>(req, "DescribeJudgedDatum")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取单条评测结果详情
        /// </summary>
        /// <param name="req"><see cref="DescribeJudgedDatumScoringDetailRequest"/></param>
        /// <returns><see cref="DescribeJudgedDatumScoringDetailResponse"/></returns>
        public Task<DescribeJudgedDatumScoringDetailResponse> DescribeJudgedDatumScoringDetail(DescribeJudgedDatumScoringDetailRequest req)
        {
            return InternalRequestAsync<DescribeJudgedDatumScoringDetailResponse>(req, "DescribeJudgedDatumScoringDetail");
        }

        /// <summary>
        /// 获取单条评测结果详情
        /// </summary>
        /// <param name="req"><see cref="DescribeJudgedDatumScoringDetailRequest"/></param>
        /// <returns><see cref="DescribeJudgedDatumScoringDetailResponse"/></returns>
        public DescribeJudgedDatumScoringDetailResponse DescribeJudgedDatumScoringDetailSync(DescribeJudgedDatumScoringDetailRequest req)
        {
            return InternalRequestAsync<DescribeJudgedDatumScoringDetailResponse>(req, "DescribeJudgedDatumScoringDetail")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 模型评测第三方API连通性测试
        /// </summary>
        /// <param name="req"><see cref="DescribeLLMAPIConnectivityRequest"/></param>
        /// <returns><see cref="DescribeLLMAPIConnectivityResponse"/></returns>
        public Task<DescribeLLMAPIConnectivityResponse> DescribeLLMAPIConnectivity(DescribeLLMAPIConnectivityRequest req)
        {
            return InternalRequestAsync<DescribeLLMAPIConnectivityResponse>(req, "DescribeLLMAPIConnectivity");
        }

        /// <summary>
        /// 模型评测第三方API连通性测试
        /// </summary>
        /// <param name="req"><see cref="DescribeLLMAPIConnectivityRequest"/></param>
        /// <returns><see cref="DescribeLLMAPIConnectivityResponse"/></returns>
        public DescribeLLMAPIConnectivityResponse DescribeLLMAPIConnectivitySync(DescribeLLMAPIConnectivityRequest req)
        {
            return InternalRequestAsync<DescribeLLMAPIConnectivityResponse>(req, "DescribeLLMAPIConnectivity")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取该子用户上一次的模型对比情况，包括所选的任务，以及对应任务包含的模型、CFS评测集/开源数据集
        /// </summary>
        /// <param name="req"><see cref="DescribeLatestComparisonEvaluationsRequest"/></param>
        /// <returns><see cref="DescribeLatestComparisonEvaluationsResponse"/></returns>
        public Task<DescribeLatestComparisonEvaluationsResponse> DescribeLatestComparisonEvaluations(DescribeLatestComparisonEvaluationsRequest req)
        {
            return InternalRequestAsync<DescribeLatestComparisonEvaluationsResponse>(req, "DescribeLatestComparisonEvaluations");
        }

        /// <summary>
        /// 获取该子用户上一次的模型对比情况，包括所选的任务，以及对应任务包含的模型、CFS评测集/开源数据集
        /// </summary>
        /// <param name="req"><see cref="DescribeLatestComparisonEvaluationsRequest"/></param>
        /// <returns><see cref="DescribeLatestComparisonEvaluationsResponse"/></returns>
        public DescribeLatestComparisonEvaluationsResponse DescribeLatestComparisonEvaluationsSync(DescribeLatestComparisonEvaluationsRequest req)
        {
            return InternalRequestAsync<DescribeLatestComparisonEvaluationsResponse>(req, "DescribeLatestComparisonEvaluations")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取任务式建模训练任务，Notebook，在线服务和批量预测任务的日志API
        /// </summary>
        /// <param name="req"><see cref="DescribeLogsRequest"/></param>
        /// <returns><see cref="DescribeLogsResponse"/></returns>
        public Task<DescribeLogsResponse> DescribeLogs(DescribeLogsRequest req)
        {
            return InternalRequestAsync<DescribeLogsResponse>(req, "DescribeLogs");
        }

        /// <summary>
        /// 获取任务式建模训练任务，Notebook，在线服务和批量预测任务的日志API
        /// </summary>
        /// <param name="req"><see cref="DescribeLogsRequest"/></param>
        /// <returns><see cref="DescribeLogsResponse"/></returns>
        public DescribeLogsResponse DescribeLogsSync(DescribeLogsRequest req)
        {
            return InternalRequestAsync<DescribeLogsResponse>(req, "DescribeLogs")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询模型优化任务详情
        /// </summary>
        /// <param name="req"><see cref="DescribeModelAccelerateTaskRequest"/></param>
        /// <returns><see cref="DescribeModelAccelerateTaskResponse"/></returns>
        public Task<DescribeModelAccelerateTaskResponse> DescribeModelAccelerateTask(DescribeModelAccelerateTaskRequest req)
        {
            return InternalRequestAsync<DescribeModelAccelerateTaskResponse>(req, "DescribeModelAccelerateTask");
        }

        /// <summary>
        /// 查询模型优化任务详情
        /// </summary>
        /// <param name="req"><see cref="DescribeModelAccelerateTaskRequest"/></param>
        /// <returns><see cref="DescribeModelAccelerateTaskResponse"/></returns>
        public DescribeModelAccelerateTaskResponse DescribeModelAccelerateTaskSync(DescribeModelAccelerateTaskRequest req)
        {
            return InternalRequestAsync<DescribeModelAccelerateTaskResponse>(req, "DescribeModelAccelerateTask")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 模型加速之后的模型版本列表
        /// </summary>
        /// <param name="req"><see cref="DescribeModelAccelerateVersionsRequest"/></param>
        /// <returns><see cref="DescribeModelAccelerateVersionsResponse"/></returns>
        public Task<DescribeModelAccelerateVersionsResponse> DescribeModelAccelerateVersions(DescribeModelAccelerateVersionsRequest req)
        {
            return InternalRequestAsync<DescribeModelAccelerateVersionsResponse>(req, "DescribeModelAccelerateVersions");
        }

        /// <summary>
        /// 模型加速之后的模型版本列表
        /// </summary>
        /// <param name="req"><see cref="DescribeModelAccelerateVersionsRequest"/></param>
        /// <returns><see cref="DescribeModelAccelerateVersionsResponse"/></returns>
        public DescribeModelAccelerateVersionsResponse DescribeModelAccelerateVersionsSync(DescribeModelAccelerateVersionsRequest req)
        {
            return InternalRequestAsync<DescribeModelAccelerateVersionsResponse>(req, "DescribeModelAccelerateVersions")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询单个服务
        /// </summary>
        /// <param name="req"><see cref="DescribeModelServiceRequest"/></param>
        /// <returns><see cref="DescribeModelServiceResponse"/></returns>
        public Task<DescribeModelServiceResponse> DescribeModelService(DescribeModelServiceRequest req)
        {
            return InternalRequestAsync<DescribeModelServiceResponse>(req, "DescribeModelService");
        }

        /// <summary>
        /// 查询单个服务
        /// </summary>
        /// <param name="req"><see cref="DescribeModelServiceRequest"/></param>
        /// <returns><see cref="DescribeModelServiceResponse"/></returns>
        public DescribeModelServiceResponse DescribeModelServiceSync(DescribeModelServiceRequest req)
        {
            return InternalRequestAsync<DescribeModelServiceResponse>(req, "DescribeModelService")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 展示服务的调用信息
        /// </summary>
        /// <param name="req"><see cref="DescribeModelServiceCallInfoRequest"/></param>
        /// <returns><see cref="DescribeModelServiceCallInfoResponse"/></returns>
        public Task<DescribeModelServiceCallInfoResponse> DescribeModelServiceCallInfo(DescribeModelServiceCallInfoRequest req)
        {
            return InternalRequestAsync<DescribeModelServiceCallInfoResponse>(req, "DescribeModelServiceCallInfo");
        }

        /// <summary>
        /// 展示服务的调用信息
        /// </summary>
        /// <param name="req"><see cref="DescribeModelServiceCallInfoRequest"/></param>
        /// <returns><see cref="DescribeModelServiceCallInfoResponse"/></returns>
        public DescribeModelServiceCallInfoResponse DescribeModelServiceCallInfoSync(DescribeModelServiceCallInfoRequest req)
        {
            return InternalRequestAsync<DescribeModelServiceCallInfoResponse>(req, "DescribeModelServiceCallInfo")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询单个服务组
        /// </summary>
        /// <param name="req"><see cref="DescribeModelServiceGroupRequest"/></param>
        /// <returns><see cref="DescribeModelServiceGroupResponse"/></returns>
        public Task<DescribeModelServiceGroupResponse> DescribeModelServiceGroup(DescribeModelServiceGroupRequest req)
        {
            return InternalRequestAsync<DescribeModelServiceGroupResponse>(req, "DescribeModelServiceGroup");
        }

        /// <summary>
        /// 查询单个服务组
        /// </summary>
        /// <param name="req"><see cref="DescribeModelServiceGroupRequest"/></param>
        /// <returns><see cref="DescribeModelServiceGroupResponse"/></returns>
        public DescribeModelServiceGroupResponse DescribeModelServiceGroupSync(DescribeModelServiceGroupRequest req)
        {
            return InternalRequestAsync<DescribeModelServiceGroupResponse>(req, "DescribeModelServiceGroup")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 列举在线推理服务组
        /// </summary>
        /// <param name="req"><see cref="DescribeModelServiceGroupsRequest"/></param>
        /// <returns><see cref="DescribeModelServiceGroupsResponse"/></returns>
        public Task<DescribeModelServiceGroupsResponse> DescribeModelServiceGroups(DescribeModelServiceGroupsRequest req)
        {
            return InternalRequestAsync<DescribeModelServiceGroupsResponse>(req, "DescribeModelServiceGroups");
        }

        /// <summary>
        /// 列举在线推理服务组
        /// </summary>
        /// <param name="req"><see cref="DescribeModelServiceGroupsRequest"/></param>
        /// <returns><see cref="DescribeModelServiceGroupsResponse"/></returns>
        public DescribeModelServiceGroupsResponse DescribeModelServiceGroupsSync(DescribeModelServiceGroupsRequest req)
        {
            return InternalRequestAsync<DescribeModelServiceGroupsResponse>(req, "DescribeModelServiceGroups")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 用于查询模型服务能否开启热更新
        /// </summary>
        /// <param name="req"><see cref="DescribeModelServiceHotUpdatedRequest"/></param>
        /// <returns><see cref="DescribeModelServiceHotUpdatedResponse"/></returns>
        public Task<DescribeModelServiceHotUpdatedResponse> DescribeModelServiceHotUpdated(DescribeModelServiceHotUpdatedRequest req)
        {
            return InternalRequestAsync<DescribeModelServiceHotUpdatedResponse>(req, "DescribeModelServiceHotUpdated");
        }

        /// <summary>
        /// 用于查询模型服务能否开启热更新
        /// </summary>
        /// <param name="req"><see cref="DescribeModelServiceHotUpdatedRequest"/></param>
        /// <returns><see cref="DescribeModelServiceHotUpdatedResponse"/></returns>
        public DescribeModelServiceHotUpdatedResponse DescribeModelServiceHotUpdatedSync(DescribeModelServiceHotUpdatedRequest req)
        {
            return InternalRequestAsync<DescribeModelServiceHotUpdatedResponse>(req, "DescribeModelServiceHotUpdated")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// DescribeMountInstance
        /// </summary>
        /// <param name="req"><see cref="DescribeMountInstanceRequest"/></param>
        /// <returns><see cref="DescribeMountInstanceResponse"/></returns>
        public Task<DescribeMountInstanceResponse> DescribeMountInstance(DescribeMountInstanceRequest req)
        {
            return InternalRequestAsync<DescribeMountInstanceResponse>(req, "DescribeMountInstance");
        }

        /// <summary>
        /// DescribeMountInstance
        /// </summary>
        /// <param name="req"><see cref="DescribeMountInstanceRequest"/></param>
        /// <returns><see cref="DescribeMountInstanceResponse"/></returns>
        public DescribeMountInstanceResponse DescribeMountInstanceSync(DescribeMountInstanceRequest req)
        {
            return InternalRequestAsync<DescribeMountInstanceResponse>(req, "DescribeMountInstance")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 非数据源挂载时获取实例列表
        /// </summary>
        /// <param name="req"><see cref="DescribeMountInstancesRequest"/></param>
        /// <returns><see cref="DescribeMountInstancesResponse"/></returns>
        public Task<DescribeMountInstancesResponse> DescribeMountInstances(DescribeMountInstancesRequest req)
        {
            return InternalRequestAsync<DescribeMountInstancesResponse>(req, "DescribeMountInstances");
        }

        /// <summary>
        /// 非数据源挂载时获取实例列表
        /// </summary>
        /// <param name="req"><see cref="DescribeMountInstancesRequest"/></param>
        /// <returns><see cref="DescribeMountInstancesResponse"/></returns>
        public DescribeMountInstancesResponse DescribeMountInstancesSync(DescribeMountInstancesRequest req)
        {
            return InternalRequestAsync<DescribeMountInstancesResponse>(req, "DescribeMountInstances")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取挂载限制列表
        /// </summary>
        /// <param name="req"><see cref="DescribeMountLimitsRequest"/></param>
        /// <returns><see cref="DescribeMountLimitsResponse"/></returns>
        public Task<DescribeMountLimitsResponse> DescribeMountLimits(DescribeMountLimitsRequest req)
        {
            return InternalRequestAsync<DescribeMountLimitsResponse>(req, "DescribeMountLimits");
        }

        /// <summary>
        /// 获取挂载限制列表
        /// </summary>
        /// <param name="req"><see cref="DescribeMountLimitsRequest"/></param>
        /// <returns><see cref="DescribeMountLimitsResponse"/></returns>
        public DescribeMountLimitsResponse DescribeMountLimitsSync(DescribeMountLimitsRequest req)
        {
            return InternalRequestAsync<DescribeMountLimitsResponse>(req, "DescribeMountLimits")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// Notebook详情
        /// </summary>
        /// <param name="req"><see cref="DescribeNotebookRequest"/></param>
        /// <returns><see cref="DescribeNotebookResponse"/></returns>
        public Task<DescribeNotebookResponse> DescribeNotebook(DescribeNotebookRequest req)
        {
            return InternalRequestAsync<DescribeNotebookResponse>(req, "DescribeNotebook");
        }

        /// <summary>
        /// Notebook详情
        /// </summary>
        /// <param name="req"><see cref="DescribeNotebookRequest"/></param>
        /// <returns><see cref="DescribeNotebookResponse"/></returns>
        public DescribeNotebookResponse DescribeNotebookSync(DescribeNotebookRequest req)
        {
            return InternalRequestAsync<DescribeNotebookResponse>(req, "DescribeNotebook")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// Notebook列表
        /// </summary>
        /// <param name="req"><see cref="DescribeNotebooksRequest"/></param>
        /// <returns><see cref="DescribeNotebooksResponse"/></returns>
        public Task<DescribeNotebooksResponse> DescribeNotebooks(DescribeNotebooksRequest req)
        {
            return InternalRequestAsync<DescribeNotebooksResponse>(req, "DescribeNotebooks");
        }

        /// <summary>
        /// Notebook列表
        /// </summary>
        /// <param name="req"><see cref="DescribeNotebooksRequest"/></param>
        /// <returns><see cref="DescribeNotebooksResponse"/></returns>
        public DescribeNotebooksResponse DescribeNotebooksSync(DescribeNotebooksRequest req)
        {
            return InternalRequestAsync<DescribeNotebooksResponse>(req, "DescribeNotebooks")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取客观评测详情
        /// </summary>
        /// <param name="req"><see cref="DescribeObjectiveEvaluationRequest"/></param>
        /// <returns><see cref="DescribeObjectiveEvaluationResponse"/></returns>
        public Task<DescribeObjectiveEvaluationResponse> DescribeObjectiveEvaluation(DescribeObjectiveEvaluationRequest req)
        {
            return InternalRequestAsync<DescribeObjectiveEvaluationResponse>(req, "DescribeObjectiveEvaluation");
        }

        /// <summary>
        /// 获取客观评测详情
        /// </summary>
        /// <param name="req"><see cref="DescribeObjectiveEvaluationRequest"/></param>
        /// <returns><see cref="DescribeObjectiveEvaluationResponse"/></returns>
        public DescribeObjectiveEvaluationResponse DescribeObjectiveEvaluationSync(DescribeObjectiveEvaluationRequest req)
        {
            return InternalRequestAsync<DescribeObjectiveEvaluationResponse>(req, "DescribeObjectiveEvaluation")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取客观评测草稿
        /// </summary>
        /// <param name="req"><see cref="DescribeObjectiveEvaluationDraftRequest"/></param>
        /// <returns><see cref="DescribeObjectiveEvaluationDraftResponse"/></returns>
        public Task<DescribeObjectiveEvaluationDraftResponse> DescribeObjectiveEvaluationDraft(DescribeObjectiveEvaluationDraftRequest req)
        {
            return InternalRequestAsync<DescribeObjectiveEvaluationDraftResponse>(req, "DescribeObjectiveEvaluationDraft");
        }

        /// <summary>
        /// 获取客观评测草稿
        /// </summary>
        /// <param name="req"><see cref="DescribeObjectiveEvaluationDraftRequest"/></param>
        /// <returns><see cref="DescribeObjectiveEvaluationDraftResponse"/></returns>
        public DescribeObjectiveEvaluationDraftResponse DescribeObjectiveEvaluationDraftSync(DescribeObjectiveEvaluationDraftRequest req)
        {
            return InternalRequestAsync<DescribeObjectiveEvaluationDraftResponse>(req, "DescribeObjectiveEvaluationDraft")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取自动评测整体指标
        /// </summary>
        /// <param name="req"><see cref="DescribeObjectiveEvaluationMetricsRequest"/></param>
        /// <returns><see cref="DescribeObjectiveEvaluationMetricsResponse"/></returns>
        public Task<DescribeObjectiveEvaluationMetricsResponse> DescribeObjectiveEvaluationMetrics(DescribeObjectiveEvaluationMetricsRequest req)
        {
            return InternalRequestAsync<DescribeObjectiveEvaluationMetricsResponse>(req, "DescribeObjectiveEvaluationMetrics");
        }

        /// <summary>
        /// 获取自动评测整体指标
        /// </summary>
        /// <param name="req"><see cref="DescribeObjectiveEvaluationMetricsRequest"/></param>
        /// <returns><see cref="DescribeObjectiveEvaluationMetricsResponse"/></returns>
        public DescribeObjectiveEvaluationMetricsResponse DescribeObjectiveEvaluationMetricsSync(DescribeObjectiveEvaluationMetricsRequest req)
        {
            return InternalRequestAsync<DescribeObjectiveEvaluationMetricsResponse>(req, "DescribeObjectiveEvaluationMetrics")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取客观评测模型推理输出
        /// </summary>
        /// <param name="req"><see cref="DescribeObjectiveEvaluationOutputsRequest"/></param>
        /// <returns><see cref="DescribeObjectiveEvaluationOutputsResponse"/></returns>
        public Task<DescribeObjectiveEvaluationOutputsResponse> DescribeObjectiveEvaluationOutputs(DescribeObjectiveEvaluationOutputsRequest req)
        {
            return InternalRequestAsync<DescribeObjectiveEvaluationOutputsResponse>(req, "DescribeObjectiveEvaluationOutputs");
        }

        /// <summary>
        /// 获取客观评测模型推理输出
        /// </summary>
        /// <param name="req"><see cref="DescribeObjectiveEvaluationOutputsRequest"/></param>
        /// <returns><see cref="DescribeObjectiveEvaluationOutputsResponse"/></returns>
        public DescribeObjectiveEvaluationOutputsResponse DescribeObjectiveEvaluationOutputsSync(DescribeObjectiveEvaluationOutputsRequest req)
        {
            return InternalRequestAsync<DescribeObjectiveEvaluationOutputsResponse>(req, "DescribeObjectiveEvaluationOutputs")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取客观评测推理进度
        /// </summary>
        /// <param name="req"><see cref="DescribeObjectiveEvaluationProgressRequest"/></param>
        /// <returns><see cref="DescribeObjectiveEvaluationProgressResponse"/></returns>
        public Task<DescribeObjectiveEvaluationProgressResponse> DescribeObjectiveEvaluationProgress(DescribeObjectiveEvaluationProgressRequest req)
        {
            return InternalRequestAsync<DescribeObjectiveEvaluationProgressResponse>(req, "DescribeObjectiveEvaluationProgress");
        }

        /// <summary>
        /// 获取客观评测推理进度
        /// </summary>
        /// <param name="req"><see cref="DescribeObjectiveEvaluationProgressRequest"/></param>
        /// <returns><see cref="DescribeObjectiveEvaluationProgressResponse"/></returns>
        public DescribeObjectiveEvaluationProgressResponse DescribeObjectiveEvaluationProgressSync(DescribeObjectiveEvaluationProgressRequest req)
        {
            return InternalRequestAsync<DescribeObjectiveEvaluationProgressResponse>(req, "DescribeObjectiveEvaluationProgress")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取自动评测复用已有结果的 execution 候选
        /// </summary>
        /// <param name="req"><see cref="DescribeObjectiveEvaluationReuseCandidatesRequest"/></param>
        /// <returns><see cref="DescribeObjectiveEvaluationReuseCandidatesResponse"/></returns>
        public Task<DescribeObjectiveEvaluationReuseCandidatesResponse> DescribeObjectiveEvaluationReuseCandidates(DescribeObjectiveEvaluationReuseCandidatesRequest req)
        {
            return InternalRequestAsync<DescribeObjectiveEvaluationReuseCandidatesResponse>(req, "DescribeObjectiveEvaluationReuseCandidates");
        }

        /// <summary>
        /// 获取自动评测复用已有结果的 execution 候选
        /// </summary>
        /// <param name="req"><see cref="DescribeObjectiveEvaluationReuseCandidatesRequest"/></param>
        /// <returns><see cref="DescribeObjectiveEvaluationReuseCandidatesResponse"/></returns>
        public DescribeObjectiveEvaluationReuseCandidatesResponse DescribeObjectiveEvaluationReuseCandidatesSync(DescribeObjectiveEvaluationReuseCandidatesRequest req)
        {
            return InternalRequestAsync<DescribeObjectiveEvaluationReuseCandidatesResponse>(req, "DescribeObjectiveEvaluationReuseCandidates")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取客观评测任务列表
        /// </summary>
        /// <param name="req"><see cref="DescribeObjectiveEvaluationsRequest"/></param>
        /// <returns><see cref="DescribeObjectiveEvaluationsResponse"/></returns>
        public Task<DescribeObjectiveEvaluationsResponse> DescribeObjectiveEvaluations(DescribeObjectiveEvaluationsRequest req)
        {
            return InternalRequestAsync<DescribeObjectiveEvaluationsResponse>(req, "DescribeObjectiveEvaluations");
        }

        /// <summary>
        /// 获取客观评测任务列表
        /// </summary>
        /// <param name="req"><see cref="DescribeObjectiveEvaluationsRequest"/></param>
        /// <returns><see cref="DescribeObjectiveEvaluationsResponse"/></returns>
        public DescribeObjectiveEvaluationsResponse DescribeObjectiveEvaluationsSync(DescribeObjectiveEvaluationsRequest req)
        {
            return InternalRequestAsync<DescribeObjectiveEvaluationsResponse>(req, "DescribeObjectiveEvaluations")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取性能评测详情
        /// </summary>
        /// <param name="req"><see cref="DescribePerformanceEvaluationRequest"/></param>
        /// <returns><see cref="DescribePerformanceEvaluationResponse"/></returns>
        public Task<DescribePerformanceEvaluationResponse> DescribePerformanceEvaluation(DescribePerformanceEvaluationRequest req)
        {
            return InternalRequestAsync<DescribePerformanceEvaluationResponse>(req, "DescribePerformanceEvaluation");
        }

        /// <summary>
        /// 获取性能评测详情
        /// </summary>
        /// <param name="req"><see cref="DescribePerformanceEvaluationRequest"/></param>
        /// <returns><see cref="DescribePerformanceEvaluationResponse"/></returns>
        public DescribePerformanceEvaluationResponse DescribePerformanceEvaluationSync(DescribePerformanceEvaluationRequest req)
        {
            return InternalRequestAsync<DescribePerformanceEvaluationResponse>(req, "DescribePerformanceEvaluation")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取性能评测任务列表
        /// </summary>
        /// <param name="req"><see cref="DescribePerformanceEvaluationListRequest"/></param>
        /// <returns><see cref="DescribePerformanceEvaluationListResponse"/></returns>
        public Task<DescribePerformanceEvaluationListResponse> DescribePerformanceEvaluationList(DescribePerformanceEvaluationListRequest req)
        {
            return InternalRequestAsync<DescribePerformanceEvaluationListResponse>(req, "DescribePerformanceEvaluationList");
        }

        /// <summary>
        /// 获取性能评测任务列表
        /// </summary>
        /// <param name="req"><see cref="DescribePerformanceEvaluationListRequest"/></param>
        /// <returns><see cref="DescribePerformanceEvaluationListResponse"/></returns>
        public DescribePerformanceEvaluationListResponse DescribePerformanceEvaluationListSync(DescribePerformanceEvaluationListRequest req)
        {
            return InternalRequestAsync<DescribePerformanceEvaluationListResponse>(req, "DescribePerformanceEvaluationList")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取性能评测整体结果
        /// </summary>
        /// <param name="req"><see cref="DescribePerformanceEvaluationMetricsRequest"/></param>
        /// <returns><see cref="DescribePerformanceEvaluationMetricsResponse"/></returns>
        public Task<DescribePerformanceEvaluationMetricsResponse> DescribePerformanceEvaluationMetrics(DescribePerformanceEvaluationMetricsRequest req)
        {
            return InternalRequestAsync<DescribePerformanceEvaluationMetricsResponse>(req, "DescribePerformanceEvaluationMetrics");
        }

        /// <summary>
        /// 获取性能评测整体结果
        /// </summary>
        /// <param name="req"><see cref="DescribePerformanceEvaluationMetricsRequest"/></param>
        /// <returns><see cref="DescribePerformanceEvaluationMetricsResponse"/></returns>
        public DescribePerformanceEvaluationMetricsResponse DescribePerformanceEvaluationMetricsSync(DescribePerformanceEvaluationMetricsRequest req)
        {
            return InternalRequestAsync<DescribePerformanceEvaluationMetricsResponse>(req, "DescribePerformanceEvaluationMetrics")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取性能评测结果下载链接
        /// </summary>
        /// <param name="req"><see cref="DescribePerformanceEvaluationOutputsRequest"/></param>
        /// <returns><see cref="DescribePerformanceEvaluationOutputsResponse"/></returns>
        public Task<DescribePerformanceEvaluationOutputsResponse> DescribePerformanceEvaluationOutputs(DescribePerformanceEvaluationOutputsRequest req)
        {
            return InternalRequestAsync<DescribePerformanceEvaluationOutputsResponse>(req, "DescribePerformanceEvaluationOutputs");
        }

        /// <summary>
        /// 获取性能评测结果下载链接
        /// </summary>
        /// <param name="req"><see cref="DescribePerformanceEvaluationOutputsRequest"/></param>
        /// <returns><see cref="DescribePerformanceEvaluationOutputsResponse"/></returns>
        public DescribePerformanceEvaluationOutputsResponse DescribePerformanceEvaluationOutputsSync(DescribePerformanceEvaluationOutputsRequest req)
        {
            return InternalRequestAsync<DescribePerformanceEvaluationOutputsResponse>(req, "DescribePerformanceEvaluationOutputs")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取性能评测复用已有结果的执行记录候选结果
        /// </summary>
        /// <param name="req"><see cref="DescribePerformanceEvaluationReuseCandidatesRequest"/></param>
        /// <returns><see cref="DescribePerformanceEvaluationReuseCandidatesResponse"/></returns>
        public Task<DescribePerformanceEvaluationReuseCandidatesResponse> DescribePerformanceEvaluationReuseCandidates(DescribePerformanceEvaluationReuseCandidatesRequest req)
        {
            return InternalRequestAsync<DescribePerformanceEvaluationReuseCandidatesResponse>(req, "DescribePerformanceEvaluationReuseCandidates");
        }

        /// <summary>
        /// 获取性能评测复用已有结果的执行记录候选结果
        /// </summary>
        /// <param name="req"><see cref="DescribePerformanceEvaluationReuseCandidatesRequest"/></param>
        /// <returns><see cref="DescribePerformanceEvaluationReuseCandidatesResponse"/></returns>
        public DescribePerformanceEvaluationReuseCandidatesResponse DescribePerformanceEvaluationReuseCandidatesSync(DescribePerformanceEvaluationReuseCandidatesRequest req)
        {
            return InternalRequestAsync<DescribePerformanceEvaluationReuseCandidatesResponse>(req, "DescribePerformanceEvaluationReuseCandidates")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询平台镜像信息
        /// </summary>
        /// <param name="req"><see cref="DescribePlatformImagesRequest"/></param>
        /// <returns><see cref="DescribePlatformImagesResponse"/></returns>
        public Task<DescribePlatformImagesResponse> DescribePlatformImages(DescribePlatformImagesRequest req)
        {
            return InternalRequestAsync<DescribePlatformImagesResponse>(req, "DescribePlatformImages");
        }

        /// <summary>
        /// 查询平台镜像信息
        /// </summary>
        /// <param name="req"><see cref="DescribePlatformImagesRequest"/></param>
        /// <returns><see cref="DescribePlatformImagesResponse"/></returns>
        public DescribePlatformImagesResponse DescribePlatformImagesSync(DescribePlatformImagesRequest req)
        {
            return InternalRequestAsync<DescribePlatformImagesResponse>(req, "DescribePlatformImages")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 该接口用于查询内置镜像列表
        /// </summary>
        /// <param name="req"><see cref="DescribePresetImageListRequest"/></param>
        /// <returns><see cref="DescribePresetImageListResponse"/></returns>
        public Task<DescribePresetImageListResponse> DescribePresetImageList(DescribePresetImageListRequest req)
        {
            return InternalRequestAsync<DescribePresetImageListResponse>(req, "DescribePresetImageList");
        }

        /// <summary>
        /// 该接口用于查询内置镜像列表
        /// </summary>
        /// <param name="req"><see cref="DescribePresetImageListRequest"/></param>
        /// <returns><see cref="DescribePresetImageListResponse"/></returns>
        public DescribePresetImageListResponse DescribePresetImageListSync(DescribePresetImageListRequest req)
        {
            return InternalRequestAsync<DescribePresetImageListResponse>(req, "DescribePresetImageList")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 公共算法版本列表
        /// </summary>
        /// <param name="req"><see cref="DescribePublicAlgoVersionListRequest"/></param>
        /// <returns><see cref="DescribePublicAlgoVersionListResponse"/></returns>
        public Task<DescribePublicAlgoVersionListResponse> DescribePublicAlgoVersionList(DescribePublicAlgoVersionListRequest req)
        {
            return InternalRequestAsync<DescribePublicAlgoVersionListResponse>(req, "DescribePublicAlgoVersionList");
        }

        /// <summary>
        /// 公共算法版本列表
        /// </summary>
        /// <param name="req"><see cref="DescribePublicAlgoVersionListRequest"/></param>
        /// <returns><see cref="DescribePublicAlgoVersionListResponse"/></returns>
        public DescribePublicAlgoVersionListResponse DescribePublicAlgoVersionListSync(DescribePublicAlgoVersionListRequest req)
        {
            return InternalRequestAsync<DescribePublicAlgoVersionListResponse>(req, "DescribePublicAlgoVersionList")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取角色详情
        /// </summary>
        /// <param name="req"><see cref="DescribeRoleRequest"/></param>
        /// <returns><see cref="DescribeRoleResponse"/></returns>
        public Task<DescribeRoleResponse> DescribeRole(DescribeRoleRequest req)
        {
            return InternalRequestAsync<DescribeRoleResponse>(req, "DescribeRole");
        }

        /// <summary>
        /// 获取角色详情
        /// </summary>
        /// <param name="req"><see cref="DescribeRoleRequest"/></param>
        /// <returns><see cref="DescribeRoleResponse"/></returns>
        public DescribeRoleResponse DescribeRoleSync(DescribeRoleRequest req)
        {
            return InternalRequestAsync<DescribeRoleResponse>(req, "DescribeRole")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取角色下已授权的用户列表
        /// </summary>
        /// <param name="req"><see cref="DescribeRoleUsersRequest"/></param>
        /// <returns><see cref="DescribeRoleUsersResponse"/></returns>
        public Task<DescribeRoleUsersResponse> DescribeRoleUsers(DescribeRoleUsersRequest req)
        {
            return InternalRequestAsync<DescribeRoleUsersResponse>(req, "DescribeRoleUsers");
        }

        /// <summary>
        /// 获取角色下已授权的用户列表
        /// </summary>
        /// <param name="req"><see cref="DescribeRoleUsersRequest"/></param>
        /// <returns><see cref="DescribeRoleUsersResponse"/></returns>
        public DescribeRoleUsersResponse DescribeRoleUsersSync(DescribeRoleUsersRequest req)
        {
            return InternalRequestAsync<DescribeRoleUsersResponse>(req, "DescribeRoleUsers")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取角色列表
        /// </summary>
        /// <param name="req"><see cref="DescribeRolesRequest"/></param>
        /// <returns><see cref="DescribeRolesResponse"/></returns>
        public Task<DescribeRolesResponse> DescribeRoles(DescribeRolesRequest req)
        {
            return InternalRequestAsync<DescribeRolesResponse>(req, "DescribeRoles");
        }

        /// <summary>
        /// 获取角色列表
        /// </summary>
        /// <param name="req"><see cref="DescribeRolesRequest"/></param>
        /// <returns><see cref="DescribeRolesResponse"/></returns>
        public DescribeRolesResponse DescribeRolesSync(DescribeRolesRequest req)
        {
            return InternalRequestAsync<DescribeRolesResponse>(req, "DescribeRoles")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取打分页面的信息
        /// </summary>
        /// <param name="req"><see cref="DescribeScoringDetailRequest"/></param>
        /// <returns><see cref="DescribeScoringDetailResponse"/></returns>
        public Task<DescribeScoringDetailResponse> DescribeScoringDetail(DescribeScoringDetailRequest req)
        {
            return InternalRequestAsync<DescribeScoringDetailResponse>(req, "DescribeScoringDetail");
        }

        /// <summary>
        /// 获取打分页面的信息
        /// </summary>
        /// <param name="req"><see cref="DescribeScoringDetailRequest"/></param>
        /// <returns><see cref="DescribeScoringDetailResponse"/></returns>
        public DescribeScoringDetailResponse DescribeScoringDetailSync(DescribeScoringDetailRequest req)
        {
            return InternalRequestAsync<DescribeScoringDetailResponse>(req, "DescribeScoringDetail")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 批量查询子账号Linux用户信息
        /// </summary>
        /// <param name="req"><see cref="DescribeSubAccountLinuxUserInfosRequest"/></param>
        /// <returns><see cref="DescribeSubAccountLinuxUserInfosResponse"/></returns>
        public Task<DescribeSubAccountLinuxUserInfosResponse> DescribeSubAccountLinuxUserInfos(DescribeSubAccountLinuxUserInfosRequest req)
        {
            return InternalRequestAsync<DescribeSubAccountLinuxUserInfosResponse>(req, "DescribeSubAccountLinuxUserInfos");
        }

        /// <summary>
        /// 批量查询子账号Linux用户信息
        /// </summary>
        /// <param name="req"><see cref="DescribeSubAccountLinuxUserInfosRequest"/></param>
        /// <returns><see cref="DescribeSubAccountLinuxUserInfosResponse"/></returns>
        public DescribeSubAccountLinuxUserInfosResponse DescribeSubAccountLinuxUserInfosSync(DescribeSubAccountLinuxUserInfosRequest req)
        {
            return InternalRequestAsync<DescribeSubAccountLinuxUserInfosResponse>(req, "DescribeSubAccountLinuxUserInfos")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取主观评测详情
        /// </summary>
        /// <param name="req"><see cref="DescribeSubjectiveEvaluationRequest"/></param>
        /// <returns><see cref="DescribeSubjectiveEvaluationResponse"/></returns>
        public Task<DescribeSubjectiveEvaluationResponse> DescribeSubjectiveEvaluation(DescribeSubjectiveEvaluationRequest req)
        {
            return InternalRequestAsync<DescribeSubjectiveEvaluationResponse>(req, "DescribeSubjectiveEvaluation");
        }

        /// <summary>
        /// 获取主观评测详情
        /// </summary>
        /// <param name="req"><see cref="DescribeSubjectiveEvaluationRequest"/></param>
        /// <returns><see cref="DescribeSubjectiveEvaluationResponse"/></returns>
        public DescribeSubjectiveEvaluationResponse DescribeSubjectiveEvaluationSync(DescribeSubjectiveEvaluationRequest req)
        {
            return InternalRequestAsync<DescribeSubjectiveEvaluationResponse>(req, "DescribeSubjectiveEvaluation")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取主观评测模型推理输出
        /// </summary>
        /// <param name="req"><see cref="DescribeSubjectiveEvaluationOutputsRequest"/></param>
        /// <returns><see cref="DescribeSubjectiveEvaluationOutputsResponse"/></returns>
        public Task<DescribeSubjectiveEvaluationOutputsResponse> DescribeSubjectiveEvaluationOutputs(DescribeSubjectiveEvaluationOutputsRequest req)
        {
            return InternalRequestAsync<DescribeSubjectiveEvaluationOutputsResponse>(req, "DescribeSubjectiveEvaluationOutputs");
        }

        /// <summary>
        /// 获取主观评测模型推理输出
        /// </summary>
        /// <param name="req"><see cref="DescribeSubjectiveEvaluationOutputsRequest"/></param>
        /// <returns><see cref="DescribeSubjectiveEvaluationOutputsResponse"/></returns>
        public DescribeSubjectiveEvaluationOutputsResponse DescribeSubjectiveEvaluationOutputsSync(DescribeSubjectiveEvaluationOutputsRequest req)
        {
            return InternalRequestAsync<DescribeSubjectiveEvaluationOutputsResponse>(req, "DescribeSubjectiveEvaluationOutputs")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取主观评测推理进度接口
        /// </summary>
        /// <param name="req"><see cref="DescribeSubjectiveEvaluationProgressRequest"/></param>
        /// <returns><see cref="DescribeSubjectiveEvaluationProgressResponse"/></returns>
        public Task<DescribeSubjectiveEvaluationProgressResponse> DescribeSubjectiveEvaluationProgress(DescribeSubjectiveEvaluationProgressRequest req)
        {
            return InternalRequestAsync<DescribeSubjectiveEvaluationProgressResponse>(req, "DescribeSubjectiveEvaluationProgress");
        }

        /// <summary>
        /// 获取主观评测推理进度接口
        /// </summary>
        /// <param name="req"><see cref="DescribeSubjectiveEvaluationProgressRequest"/></param>
        /// <returns><see cref="DescribeSubjectiveEvaluationProgressResponse"/></returns>
        public DescribeSubjectiveEvaluationProgressResponse DescribeSubjectiveEvaluationProgressSync(DescribeSubjectiveEvaluationProgressRequest req)
        {
            return InternalRequestAsync<DescribeSubjectiveEvaluationProgressResponse>(req, "DescribeSubjectiveEvaluationProgress")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取主观评测任务列表
        /// </summary>
        /// <param name="req"><see cref="DescribeSubjectiveEvaluationsRequest"/></param>
        /// <returns><see cref="DescribeSubjectiveEvaluationsResponse"/></returns>
        public Task<DescribeSubjectiveEvaluationsResponse> DescribeSubjectiveEvaluations(DescribeSubjectiveEvaluationsRequest req)
        {
            return InternalRequestAsync<DescribeSubjectiveEvaluationsResponse>(req, "DescribeSubjectiveEvaluations");
        }

        /// <summary>
        /// 获取主观评测任务列表
        /// </summary>
        /// <param name="req"><see cref="DescribeSubjectiveEvaluationsRequest"/></param>
        /// <returns><see cref="DescribeSubjectiveEvaluationsResponse"/></returns>
        public DescribeSubjectiveEvaluationsResponse DescribeSubjectiveEvaluationsSync(DescribeSubjectiveEvaluationsRequest req)
        {
            return InternalRequestAsync<DescribeSubjectiveEvaluationsResponse>(req, "DescribeSubjectiveEvaluations")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询模型版本
        /// </summary>
        /// <param name="req"><see cref="DescribeTrainingModelVersionRequest"/></param>
        /// <returns><see cref="DescribeTrainingModelVersionResponse"/></returns>
        public Task<DescribeTrainingModelVersionResponse> DescribeTrainingModelVersion(DescribeTrainingModelVersionRequest req)
        {
            return InternalRequestAsync<DescribeTrainingModelVersionResponse>(req, "DescribeTrainingModelVersion");
        }

        /// <summary>
        /// 查询模型版本
        /// </summary>
        /// <param name="req"><see cref="DescribeTrainingModelVersionRequest"/></param>
        /// <returns><see cref="DescribeTrainingModelVersionResponse"/></returns>
        public DescribeTrainingModelVersionResponse DescribeTrainingModelVersionSync(DescribeTrainingModelVersionRequest req)
        {
            return InternalRequestAsync<DescribeTrainingModelVersionResponse>(req, "DescribeTrainingModelVersion")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 模型版本列表
        /// </summary>
        /// <param name="req"><see cref="DescribeTrainingModelVersionsRequest"/></param>
        /// <returns><see cref="DescribeTrainingModelVersionsResponse"/></returns>
        public Task<DescribeTrainingModelVersionsResponse> DescribeTrainingModelVersions(DescribeTrainingModelVersionsRequest req)
        {
            return InternalRequestAsync<DescribeTrainingModelVersionsResponse>(req, "DescribeTrainingModelVersions");
        }

        /// <summary>
        /// 模型版本列表
        /// </summary>
        /// <param name="req"><see cref="DescribeTrainingModelVersionsRequest"/></param>
        /// <returns><see cref="DescribeTrainingModelVersionsResponse"/></returns>
        public DescribeTrainingModelVersionsResponse DescribeTrainingModelVersionsSync(DescribeTrainingModelVersionsRequest req)
        {
            return InternalRequestAsync<DescribeTrainingModelVersionsResponse>(req, "DescribeTrainingModelVersions")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 训练任务详情
        /// </summary>
        /// <param name="req"><see cref="DescribeTrainingTaskRequest"/></param>
        /// <returns><see cref="DescribeTrainingTaskResponse"/></returns>
        public Task<DescribeTrainingTaskResponse> DescribeTrainingTask(DescribeTrainingTaskRequest req)
        {
            return InternalRequestAsync<DescribeTrainingTaskResponse>(req, "DescribeTrainingTask");
        }

        /// <summary>
        /// 训练任务详情
        /// </summary>
        /// <param name="req"><see cref="DescribeTrainingTaskRequest"/></param>
        /// <returns><see cref="DescribeTrainingTaskResponse"/></returns>
        public DescribeTrainingTaskResponse DescribeTrainingTaskSync(DescribeTrainingTaskRequest req)
        {
            return InternalRequestAsync<DescribeTrainingTaskResponse>(req, "DescribeTrainingTask")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取单个训练任务实例的登录链接
        /// </summary>
        /// <param name="req"><see cref="DescribeTrainingTaskPodUrlRequest"/></param>
        /// <returns><see cref="DescribeTrainingTaskPodUrlResponse"/></returns>
        public Task<DescribeTrainingTaskPodUrlResponse> DescribeTrainingTaskPodUrl(DescribeTrainingTaskPodUrlRequest req)
        {
            return InternalRequestAsync<DescribeTrainingTaskPodUrlResponse>(req, "DescribeTrainingTaskPodUrl");
        }

        /// <summary>
        /// 获取单个训练任务实例的登录链接
        /// </summary>
        /// <param name="req"><see cref="DescribeTrainingTaskPodUrlRequest"/></param>
        /// <returns><see cref="DescribeTrainingTaskPodUrlResponse"/></returns>
        public DescribeTrainingTaskPodUrlResponse DescribeTrainingTaskPodUrlSync(DescribeTrainingTaskPodUrlRequest req)
        {
            return InternalRequestAsync<DescribeTrainingTaskPodUrlResponse>(req, "DescribeTrainingTaskPodUrl")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 训练任务pod列表
        /// </summary>
        /// <param name="req"><see cref="DescribeTrainingTaskPodsRequest"/></param>
        /// <returns><see cref="DescribeTrainingTaskPodsResponse"/></returns>
        public Task<DescribeTrainingTaskPodsResponse> DescribeTrainingTaskPods(DescribeTrainingTaskPodsRequest req)
        {
            return InternalRequestAsync<DescribeTrainingTaskPodsResponse>(req, "DescribeTrainingTaskPods");
        }

        /// <summary>
        /// 训练任务pod列表
        /// </summary>
        /// <param name="req"><see cref="DescribeTrainingTaskPodsRequest"/></param>
        /// <returns><see cref="DescribeTrainingTaskPodsResponse"/></returns>
        public DescribeTrainingTaskPodsResponse DescribeTrainingTaskPodsSync(DescribeTrainingTaskPodsRequest req)
        {
            return InternalRequestAsync<DescribeTrainingTaskPodsResponse>(req, "DescribeTrainingTaskPods")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 训练任务列表
        /// </summary>
        /// <param name="req"><see cref="DescribeTrainingTasksRequest"/></param>
        /// <returns><see cref="DescribeTrainingTasksResponse"/></returns>
        public Task<DescribeTrainingTasksResponse> DescribeTrainingTasks(DescribeTrainingTasksRequest req)
        {
            return InternalRequestAsync<DescribeTrainingTasksResponse>(req, "DescribeTrainingTasks");
        }

        /// <summary>
        /// 训练任务列表
        /// </summary>
        /// <param name="req"><see cref="DescribeTrainingTasksRequest"/></param>
        /// <returns><see cref="DescribeTrainingTasksResponse"/></returns>
        public DescribeTrainingTasksResponse DescribeTrainingTasksSync(DescribeTrainingTasksRequest req)
        {
            return InternalRequestAsync<DescribeTrainingTasksResponse>(req, "DescribeTrainingTasks")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取已上传文件解析后的指标配置
        /// </summary>
        /// <param name="req"><see cref="DescribeUploadedAggregatedMetricsConfigRequest"/></param>
        /// <returns><see cref="DescribeUploadedAggregatedMetricsConfigResponse"/></returns>
        public Task<DescribeUploadedAggregatedMetricsConfigResponse> DescribeUploadedAggregatedMetricsConfig(DescribeUploadedAggregatedMetricsConfigRequest req)
        {
            return InternalRequestAsync<DescribeUploadedAggregatedMetricsConfigResponse>(req, "DescribeUploadedAggregatedMetricsConfig");
        }

        /// <summary>
        /// 获取已上传文件解析后的指标配置
        /// </summary>
        /// <param name="req"><see cref="DescribeUploadedAggregatedMetricsConfigRequest"/></param>
        /// <returns><see cref="DescribeUploadedAggregatedMetricsConfigResponse"/></returns>
        public DescribeUploadedAggregatedMetricsConfigResponse DescribeUploadedAggregatedMetricsConfigSync(DescribeUploadedAggregatedMetricsConfigRequest req)
        {
            return InternalRequestAsync<DescribeUploadedAggregatedMetricsConfigResponse>(req, "DescribeUploadedAggregatedMetricsConfig")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取已上传的聚合指标配置文件
        /// </summary>
        /// <param name="req"><see cref="DescribeUploadedAggregatedMetricsFilesRequest"/></param>
        /// <returns><see cref="DescribeUploadedAggregatedMetricsFilesResponse"/></returns>
        public Task<DescribeUploadedAggregatedMetricsFilesResponse> DescribeUploadedAggregatedMetricsFiles(DescribeUploadedAggregatedMetricsFilesRequest req)
        {
            return InternalRequestAsync<DescribeUploadedAggregatedMetricsFilesResponse>(req, "DescribeUploadedAggregatedMetricsFiles");
        }

        /// <summary>
        /// 获取已上传的聚合指标配置文件
        /// </summary>
        /// <param name="req"><see cref="DescribeUploadedAggregatedMetricsFilesRequest"/></param>
        /// <returns><see cref="DescribeUploadedAggregatedMetricsFilesResponse"/></returns>
        public DescribeUploadedAggregatedMetricsFilesResponse DescribeUploadedAggregatedMetricsFilesSync(DescribeUploadedAggregatedMetricsFilesRequest req)
        {
            return InternalRequestAsync<DescribeUploadedAggregatedMetricsFilesResponse>(req, "DescribeUploadedAggregatedMetricsFiles")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取已上传文件解析后的指标配置
        /// </summary>
        /// <param name="req"><see cref="DescribeUploadedDatasetMetricsConfigRequest"/></param>
        /// <returns><see cref="DescribeUploadedDatasetMetricsConfigResponse"/></returns>
        public Task<DescribeUploadedDatasetMetricsConfigResponse> DescribeUploadedDatasetMetricsConfig(DescribeUploadedDatasetMetricsConfigRequest req)
        {
            return InternalRequestAsync<DescribeUploadedDatasetMetricsConfigResponse>(req, "DescribeUploadedDatasetMetricsConfig");
        }

        /// <summary>
        /// 获取已上传文件解析后的指标配置
        /// </summary>
        /// <param name="req"><see cref="DescribeUploadedDatasetMetricsConfigRequest"/></param>
        /// <returns><see cref="DescribeUploadedDatasetMetricsConfigResponse"/></returns>
        public DescribeUploadedDatasetMetricsConfigResponse DescribeUploadedDatasetMetricsConfigSync(DescribeUploadedDatasetMetricsConfigRequest req)
        {
            return InternalRequestAsync<DescribeUploadedDatasetMetricsConfigResponse>(req, "DescribeUploadedDatasetMetricsConfig")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取已上传的指标配置文件
        /// </summary>
        /// <param name="req"><see cref="DescribeUploadedDatasetMetricsFilesRequest"/></param>
        /// <returns><see cref="DescribeUploadedDatasetMetricsFilesResponse"/></returns>
        public Task<DescribeUploadedDatasetMetricsFilesResponse> DescribeUploadedDatasetMetricsFiles(DescribeUploadedDatasetMetricsFilesRequest req)
        {
            return InternalRequestAsync<DescribeUploadedDatasetMetricsFilesResponse>(req, "DescribeUploadedDatasetMetricsFiles");
        }

        /// <summary>
        /// 获取已上传的指标配置文件
        /// </summary>
        /// <param name="req"><see cref="DescribeUploadedDatasetMetricsFilesRequest"/></param>
        /// <returns><see cref="DescribeUploadedDatasetMetricsFilesResponse"/></returns>
        public DescribeUploadedDatasetMetricsFilesResponse DescribeUploadedDatasetMetricsFilesSync(DescribeUploadedDatasetMetricsFilesRequest req)
        {
            return InternalRequestAsync<DescribeUploadedDatasetMetricsFilesResponse>(req, "DescribeUploadedDatasetMetricsFiles")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询工作空间详情
        /// </summary>
        /// <param name="req"><see cref="DescribeWorkspaceRequest"/></param>
        /// <returns><see cref="DescribeWorkspaceResponse"/></returns>
        public Task<DescribeWorkspaceResponse> DescribeWorkspace(DescribeWorkspaceRequest req)
        {
            return InternalRequestAsync<DescribeWorkspaceResponse>(req, "DescribeWorkspace");
        }

        /// <summary>
        /// 查询工作空间详情
        /// </summary>
        /// <param name="req"><see cref="DescribeWorkspaceRequest"/></param>
        /// <returns><see cref="DescribeWorkspaceResponse"/></returns>
        public DescribeWorkspaceResponse DescribeWorkspaceSync(DescribeWorkspaceRequest req)
        {
            return InternalRequestAsync<DescribeWorkspaceResponse>(req, "DescribeWorkspace")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询空间成员列表
        /// </summary>
        /// <param name="req"><see cref="DescribeWorkspaceMembersRequest"/></param>
        /// <returns><see cref="DescribeWorkspaceMembersResponse"/></returns>
        public Task<DescribeWorkspaceMembersResponse> DescribeWorkspaceMembers(DescribeWorkspaceMembersRequest req)
        {
            return InternalRequestAsync<DescribeWorkspaceMembersResponse>(req, "DescribeWorkspaceMembers");
        }

        /// <summary>
        /// 查询空间成员列表
        /// </summary>
        /// <param name="req"><see cref="DescribeWorkspaceMembersRequest"/></param>
        /// <returns><see cref="DescribeWorkspaceMembersResponse"/></returns>
        public DescribeWorkspaceMembersResponse DescribeWorkspaceMembersSync(DescribeWorkspaceMembersRequest req)
        {
            return InternalRequestAsync<DescribeWorkspaceMembersResponse>(req, "DescribeWorkspaceMembers")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// ## DescribeWorkspaceQuotaUsage 接口文档
        /// 
        /// ### 接口描述
        /// 查询工作空间配额用量信息。该接口用于查询指定工作空间下某个子账号的配额使用情况，支持多种配额类型（CBS存储配额、Notebook开发机数量配额、托管按量资源规格限制）。
        /// 
        /// ### 错误码
        /// 
        /// | 错误码 | 说明 |
        /// |--------|------|
        /// | InvalidParameterValue | 参数值无效（如必填参数为空、QuotaType不在枚举范围内） |
        /// | FailedOperation.QueryDatabaseFail | 数据库查询失败 |
        /// 
        /// ### 示例
        /// 
        /// **请求示例**：
        /// ```json
        /// {
        ///   "QuotaType": "Notebook",
        ///   "SupervisorUin": "100012345678",
        ///   "SupervisorSubUin": "100012345679",
        ///   "TiProjectId": "ti-proj-123456"
        /// }
        /// ```
        /// 
        /// **响应示例**：
        /// ```json
        /// {
        ///   "QuotaType": "Notebook",
        ///   "QuotaEnabled": true,
        ///   "TotalQuota": 10,
        ///   "UsedQuota": 3,
        /// }
        /// ```
        /// </summary>
        /// <param name="req"><see cref="DescribeWorkspaceQuotaUsageRequest"/></param>
        /// <returns><see cref="DescribeWorkspaceQuotaUsageResponse"/></returns>
        public Task<DescribeWorkspaceQuotaUsageResponse> DescribeWorkspaceQuotaUsage(DescribeWorkspaceQuotaUsageRequest req)
        {
            return InternalRequestAsync<DescribeWorkspaceQuotaUsageResponse>(req, "DescribeWorkspaceQuotaUsage");
        }

        /// <summary>
        /// ## DescribeWorkspaceQuotaUsage 接口文档
        /// 
        /// ### 接口描述
        /// 查询工作空间配额用量信息。该接口用于查询指定工作空间下某个子账号的配额使用情况，支持多种配额类型（CBS存储配额、Notebook开发机数量配额、托管按量资源规格限制）。
        /// 
        /// ### 错误码
        /// 
        /// | 错误码 | 说明 |
        /// |--------|------|
        /// | InvalidParameterValue | 参数值无效（如必填参数为空、QuotaType不在枚举范围内） |
        /// | FailedOperation.QueryDatabaseFail | 数据库查询失败 |
        /// 
        /// ### 示例
        /// 
        /// **请求示例**：
        /// ```json
        /// {
        ///   "QuotaType": "Notebook",
        ///   "SupervisorUin": "100012345678",
        ///   "SupervisorSubUin": "100012345679",
        ///   "TiProjectId": "ti-proj-123456"
        /// }
        /// ```
        /// 
        /// **响应示例**：
        /// ```json
        /// {
        ///   "QuotaType": "Notebook",
        ///   "QuotaEnabled": true,
        ///   "TotalQuota": 10,
        ///   "UsedQuota": 3,
        /// }
        /// ```
        /// </summary>
        /// <param name="req"><see cref="DescribeWorkspaceQuotaUsageRequest"/></param>
        /// <returns><see cref="DescribeWorkspaceQuotaUsageResponse"/></returns>
        public DescribeWorkspaceQuotaUsageResponse DescribeWorkspaceQuotaUsageSync(DescribeWorkspaceQuotaUsageRequest req)
        {
            return InternalRequestAsync<DescribeWorkspaceQuotaUsageResponse>(req, "DescribeWorkspaceQuotaUsage")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// # DescribeWorkspaceQuotas 接口文档
        /// 
        /// ## 接口描述
        /// 
        /// 查询指定工作空间下的配额配置和配额列表。该接口用于获取主账号在某个工作空间下的配额管理配置，包括是否启用配额管理、默认配额值以及针对子账号或用户组的具体配额分配情况。
        /// 
        /// 支持三种配额类型：
        /// - **CBS**：CBS存储配额管理
        /// - **Notebook**：开发机数量配额管理
        /// - **PostPaySpec**：托管按量资源规格限制
        /// 
        /// 
        /// 
        /// ## 请求参数
        /// 
        /// ### 公共参数（HTTP Header）
        /// | 参数名 | 类型 | 必填 | 描述 |
        /// |--------|------|------|------|
        /// | X-TC-Uin | string | 是 | 主账号Uin |
        /// | X-TC-ProjectId | uint32 | 是 | 工作空间ID |
        /// 
        /// ### 请求体参数
        /// | 参数名 | 类型 | 必填 | 描述 |
        /// |--------|------|------|------|
        /// | QuotaType | string | 是 | 配额类型，可选值：<br>- `CBS`：CBS存储配额<br>- `Notebook`：开发机数量配额<br>- `PostPaySpec`：托管按量资源规格限制 |
        /// 
        /// ## 响应参数
        /// 
        /// | 参数名 | 类型 | 描述 |
        /// |--------|------|------|
        /// | QuotaType | string | 配额类型 |
        /// | QuotaEnabled | bool | 是否启用配额管理功能 |
        /// | DefaultQuota | WorkspaceQuota | 默认配额配置（当QuotaEnabled为false时为空对象） |
        /// | Quotas | ][WorkspaceQuota | 配额列表，包含所有子账号或用户组的配额配置（仅当QuotaEnabled为true时返回） |
        /// 
        /// ### WorkspaceQuota
        /// 
        /// | 参数名 | 类型 | 描述 |
        /// |--------|------|------|
        /// | Id | string | 配额ID，格式：<br>- 用户配额：`{quota_type}-{uin}-{subuin}-{TiProjectId}`<br>- 用户组配额：`{quota_type}-{uin}-{groupid}-{TiProjectId}`<br>- 默认配额：`{quota_type}-{uin}-default-{TiProjectId}` |
        /// | QuotaType | string | 配额类型 |
        /// | Uin | string | 主账号Uin |
        /// | SubUin | string | 子账号Uin（当TargetType为USER时有值） |
        /// | SubUinName | string | 子账号名称（当TargetType为USER时有值） |
        /// | QuotaValue | uint32 | 配额值：<br>- CBS：容量（GiB），默认100，范围10-10000<br>- Notebook：数量（个），默认1，范围1-999<br>- PostPaySpec：无意义，关注QuotaData字段 |
        /// | QuotaData | []string | 配额数据（JSON数组格式）：<br>- 当QuotaType为PostPaySpec时，存储允许使用的规格ID列表 |
        /// | TargetType | string | 配额目标类型：<br>- `USER`：用户配额<br>- `USER_GROUP`：用户组配额 |
        /// | GroupId | string | 用户组ID（当TargetType为USER_GROUP时有值） |
        /// | GroupName | string | 用户组名称（当TargetType为USER_GROUP时有值） |
        /// | TiProjectId | string | 工作空间ID |
        /// 
        /// ## 业务逻辑
        /// 
        /// 1. **参数校验**：验证QuotaType参数是否合法
        /// 2. **查询配额配置**：根据主账号Uin、工作空间ID和配额类型查询配额配置
        /// 3. **配置不存在**：
        ///    - 返回系统默认的配额启用状态和默认配额值
        ///    - CBS默认启用，默认值100GiB
        ///    - Notebook默认启用，默认值1个
        ///    - PostPaySpec默认不启用
        /// 4. **配置存在但未启用**：
        ///    - QuotaEnabled返回false
        ///    - DefaultQuota返回空对象
        ///    - Quotas不返回
        /// 5. **配置存在且已启用**：
        ///    - QuotaEnabled返回true
        ///    - DefaultQuota返回配置的默认配额值
        ///    - Quotas返回所有子账号或用户组的配额列表
        ///    - 自动反序列化QuotaData字段（JSON数组）
        /// 
        /// ## 使用场景
        /// 
        /// 1. **配额管理页面初始化**：获取当前工作空间的配额配置状态
        /// 2. **配额列表展示**：展示所有子账号或用户组的配额分配情况
        /// 3. **配额编辑前查询**：在修改配额前获取当前配置
        /// 4. **权限控制判断**：判断是否启用了配额管理功能
        /// 
        /// ## 错误码
        /// 
        /// | 错误码 | 描述 | 解决方案 |
        /// |--------|------|----------|
        /// | InvalidParameterValue | 参数值错误 | 检查QuotaType参数是否为合法值（CBS/Notebook/PostPaySpec） |
        /// | FailedOperation.QueryDatabaseFail | 数据库查询失败 | 稍后重试或联系管理员 |
        /// 
        /// ## 请求示例
        /// 
        /// ```json
        /// {
        ///   "QuotaType": "CBS"
        /// }
        /// ```
        /// 
        /// **HTTP Header:**
        /// ```
        /// X-TC-Uin: 100012345678
        /// X-TC-ProjectId: 123456
        /// ```
        /// 
        /// ## 响应示例
        /// 
        /// ### 示例1：配额已启用且有配额列表
        /// 
        /// ```json
        /// {
        ///   "QuotaType": "CBS",
        ///   "QuotaEnabled": true,
        ///   "DefaultQuota": {
        ///     "Id": "CBS-100012345678-default-123456",
        ///     "QuotaType": "CBS",
        ///     "Uin": "100012345678",
        ///     "SubUin": "",
        ///     "SubUinName": "",
        ///     "QuotaValue": 100,
        ///     "QuotaData": [],
        ///     "TargetType": "",
        ///     "GroupId": "",
        ///     "GroupName": "",
        ///     "TiProjectId": "123456"
        ///   },
        ///   "Quotas": [
        ///     {
        ///       "Id": "CBS-100012345678-100012345679-123456",
        ///       "QuotaType": "CBS",
        ///       "Uin": "100012345678",
        ///       "SubUin": "100012345679",
        ///       "SubUinName": "张三",
        ///       "QuotaValue": 200,
        ///       "QuotaData": [],
        ///       "TargetType": "USER",
        ///       "GroupId": "",
        ///       "GroupName": "",
        ///       "TiProjectId": "123456"
        ///     },
        ///     {
        ///       "Id": "CBS-100012345678-group001-123456",
        ///       "QuotaType": "CBS",
        ///       "Uin": "100012345678",
        ///       "SubUin": "",
        ///       "SubUinName": "",
        ///       "QuotaValue": 500,
        ///       "QuotaData": [],
        ///       "TargetType": "USER_GROUP",
        ///       "GroupId": "group001",
        ///       "GroupName": "开发组",
        ///       "TiProjectId": "123456"
        ///     }
        ///   ]
        /// }
        /// ```
        /// 
        /// ### 示例2：配额未启用
        /// 
        /// ```json
        /// {
        ///   "QuotaType": "PostPaySpec",
        ///   "QuotaEnabled": false,
        ///   "DefaultQuota": {},
        ///   "Quotas": []
        /// }
        /// ```
        /// 
        /// ### 示例3：PostPaySpec类型配额（带QuotaData）
        /// 
        /// ```json
        /// {
        ///   "QuotaType": "PostPaySpec",
        ///   "QuotaEnabled": true,
        ///   "DefaultQuota": {
        ///     "Id": "PostPaySpec-100012345678-default-123456",
        ///     "QuotaType": "PostPaySpec",
        ///     "Uin": "100012345678",
        ///     "SubUin": "",
        ///     "SubUinName": "",
        ///     "QuotaValue": 0,
        ///     "QuotaData": ["spec-001", "spec-002", "spec-003"],
        ///     "TargetType": "",
        ///     "GroupId": "",
        ///     "GroupName": "",
        ///     "TiProjectId": "123456"
        ///   },
        ///   "Quotas": [
        ///     {
        ///       "Id": "PostPaySpec-100012345678-100012345679-123456",
        ///       "QuotaType": "PostPaySpec",
        ///       "Uin": "100012345678",
        ///       "SubUin": "100012345679",
        ///       "SubUinName": "李四",
        ///       "QuotaValue": 0,
        ///       "QuotaData": ["spec-001", "spec-002"],
        ///       "TargetType": "USER",
        ///       "GroupId": "",
        ///       "GroupName": "",
        ///       "TiProjectId": "123456"
        ///     }
        ///   ]
        /// }
        /// ```
        /// 
        /// ## 注意事项
        /// 
        /// 1. **配额继承规则**：
        ///    - 如果子账号或用户组没有单独配置配额，则使用DefaultQuota的值
        ///    - 用户组配额优先级高于默认配额，用户配额优先级最高
        /// 
        /// 2. **QuotaData字段**：
        ///    - 仅在QuotaType为PostPaySpec时有实际意义
        ///    - 存储的是允许使用的规格ID列表
        ///    - 其他类型的配额该字段为空数组
        /// 
        /// 3. **TargetType字段**：
        ///    - DefaultQuota的TargetType为空字符串
        ///    - Quotas列表中的每个配额都有明确的TargetType
        /// 
        /// 4. **配额值单位**：
        ///    - CBS配额：GiB（1 GiB = 1024 MiB）
        ///    - Notebook配额：个数
        /// 
        /// 5. **性能优化**：
        ///    - 接口会一次性返回所有配额列表，避免多次查询
        ///    - 建议前端做好缓存，减少重复请求
        /// </summary>
        /// <param name="req"><see cref="DescribeWorkspaceQuotasRequest"/></param>
        /// <returns><see cref="DescribeWorkspaceQuotasResponse"/></returns>
        public Task<DescribeWorkspaceQuotasResponse> DescribeWorkspaceQuotas(DescribeWorkspaceQuotasRequest req)
        {
            return InternalRequestAsync<DescribeWorkspaceQuotasResponse>(req, "DescribeWorkspaceQuotas");
        }

        /// <summary>
        /// # DescribeWorkspaceQuotas 接口文档
        /// 
        /// ## 接口描述
        /// 
        /// 查询指定工作空间下的配额配置和配额列表。该接口用于获取主账号在某个工作空间下的配额管理配置，包括是否启用配额管理、默认配额值以及针对子账号或用户组的具体配额分配情况。
        /// 
        /// 支持三种配额类型：
        /// - **CBS**：CBS存储配额管理
        /// - **Notebook**：开发机数量配额管理
        /// - **PostPaySpec**：托管按量资源规格限制
        /// 
        /// 
        /// 
        /// ## 请求参数
        /// 
        /// ### 公共参数（HTTP Header）
        /// | 参数名 | 类型 | 必填 | 描述 |
        /// |--------|------|------|------|
        /// | X-TC-Uin | string | 是 | 主账号Uin |
        /// | X-TC-ProjectId | uint32 | 是 | 工作空间ID |
        /// 
        /// ### 请求体参数
        /// | 参数名 | 类型 | 必填 | 描述 |
        /// |--------|------|------|------|
        /// | QuotaType | string | 是 | 配额类型，可选值：<br>- `CBS`：CBS存储配额<br>- `Notebook`：开发机数量配额<br>- `PostPaySpec`：托管按量资源规格限制 |
        /// 
        /// ## 响应参数
        /// 
        /// | 参数名 | 类型 | 描述 |
        /// |--------|------|------|
        /// | QuotaType | string | 配额类型 |
        /// | QuotaEnabled | bool | 是否启用配额管理功能 |
        /// | DefaultQuota | WorkspaceQuota | 默认配额配置（当QuotaEnabled为false时为空对象） |
        /// | Quotas | ][WorkspaceQuota | 配额列表，包含所有子账号或用户组的配额配置（仅当QuotaEnabled为true时返回） |
        /// 
        /// ### WorkspaceQuota
        /// 
        /// | 参数名 | 类型 | 描述 |
        /// |--------|------|------|
        /// | Id | string | 配额ID，格式：<br>- 用户配额：`{quota_type}-{uin}-{subuin}-{TiProjectId}`<br>- 用户组配额：`{quota_type}-{uin}-{groupid}-{TiProjectId}`<br>- 默认配额：`{quota_type}-{uin}-default-{TiProjectId}` |
        /// | QuotaType | string | 配额类型 |
        /// | Uin | string | 主账号Uin |
        /// | SubUin | string | 子账号Uin（当TargetType为USER时有值） |
        /// | SubUinName | string | 子账号名称（当TargetType为USER时有值） |
        /// | QuotaValue | uint32 | 配额值：<br>- CBS：容量（GiB），默认100，范围10-10000<br>- Notebook：数量（个），默认1，范围1-999<br>- PostPaySpec：无意义，关注QuotaData字段 |
        /// | QuotaData | []string | 配额数据（JSON数组格式）：<br>- 当QuotaType为PostPaySpec时，存储允许使用的规格ID列表 |
        /// | TargetType | string | 配额目标类型：<br>- `USER`：用户配额<br>- `USER_GROUP`：用户组配额 |
        /// | GroupId | string | 用户组ID（当TargetType为USER_GROUP时有值） |
        /// | GroupName | string | 用户组名称（当TargetType为USER_GROUP时有值） |
        /// | TiProjectId | string | 工作空间ID |
        /// 
        /// ## 业务逻辑
        /// 
        /// 1. **参数校验**：验证QuotaType参数是否合法
        /// 2. **查询配额配置**：根据主账号Uin、工作空间ID和配额类型查询配额配置
        /// 3. **配置不存在**：
        ///    - 返回系统默认的配额启用状态和默认配额值
        ///    - CBS默认启用，默认值100GiB
        ///    - Notebook默认启用，默认值1个
        ///    - PostPaySpec默认不启用
        /// 4. **配置存在但未启用**：
        ///    - QuotaEnabled返回false
        ///    - DefaultQuota返回空对象
        ///    - Quotas不返回
        /// 5. **配置存在且已启用**：
        ///    - QuotaEnabled返回true
        ///    - DefaultQuota返回配置的默认配额值
        ///    - Quotas返回所有子账号或用户组的配额列表
        ///    - 自动反序列化QuotaData字段（JSON数组）
        /// 
        /// ## 使用场景
        /// 
        /// 1. **配额管理页面初始化**：获取当前工作空间的配额配置状态
        /// 2. **配额列表展示**：展示所有子账号或用户组的配额分配情况
        /// 3. **配额编辑前查询**：在修改配额前获取当前配置
        /// 4. **权限控制判断**：判断是否启用了配额管理功能
        /// 
        /// ## 错误码
        /// 
        /// | 错误码 | 描述 | 解决方案 |
        /// |--------|------|----------|
        /// | InvalidParameterValue | 参数值错误 | 检查QuotaType参数是否为合法值（CBS/Notebook/PostPaySpec） |
        /// | FailedOperation.QueryDatabaseFail | 数据库查询失败 | 稍后重试或联系管理员 |
        /// 
        /// ## 请求示例
        /// 
        /// ```json
        /// {
        ///   "QuotaType": "CBS"
        /// }
        /// ```
        /// 
        /// **HTTP Header:**
        /// ```
        /// X-TC-Uin: 100012345678
        /// X-TC-ProjectId: 123456
        /// ```
        /// 
        /// ## 响应示例
        /// 
        /// ### 示例1：配额已启用且有配额列表
        /// 
        /// ```json
        /// {
        ///   "QuotaType": "CBS",
        ///   "QuotaEnabled": true,
        ///   "DefaultQuota": {
        ///     "Id": "CBS-100012345678-default-123456",
        ///     "QuotaType": "CBS",
        ///     "Uin": "100012345678",
        ///     "SubUin": "",
        ///     "SubUinName": "",
        ///     "QuotaValue": 100,
        ///     "QuotaData": [],
        ///     "TargetType": "",
        ///     "GroupId": "",
        ///     "GroupName": "",
        ///     "TiProjectId": "123456"
        ///   },
        ///   "Quotas": [
        ///     {
        ///       "Id": "CBS-100012345678-100012345679-123456",
        ///       "QuotaType": "CBS",
        ///       "Uin": "100012345678",
        ///       "SubUin": "100012345679",
        ///       "SubUinName": "张三",
        ///       "QuotaValue": 200,
        ///       "QuotaData": [],
        ///       "TargetType": "USER",
        ///       "GroupId": "",
        ///       "GroupName": "",
        ///       "TiProjectId": "123456"
        ///     },
        ///     {
        ///       "Id": "CBS-100012345678-group001-123456",
        ///       "QuotaType": "CBS",
        ///       "Uin": "100012345678",
        ///       "SubUin": "",
        ///       "SubUinName": "",
        ///       "QuotaValue": 500,
        ///       "QuotaData": [],
        ///       "TargetType": "USER_GROUP",
        ///       "GroupId": "group001",
        ///       "GroupName": "开发组",
        ///       "TiProjectId": "123456"
        ///     }
        ///   ]
        /// }
        /// ```
        /// 
        /// ### 示例2：配额未启用
        /// 
        /// ```json
        /// {
        ///   "QuotaType": "PostPaySpec",
        ///   "QuotaEnabled": false,
        ///   "DefaultQuota": {},
        ///   "Quotas": []
        /// }
        /// ```
        /// 
        /// ### 示例3：PostPaySpec类型配额（带QuotaData）
        /// 
        /// ```json
        /// {
        ///   "QuotaType": "PostPaySpec",
        ///   "QuotaEnabled": true,
        ///   "DefaultQuota": {
        ///     "Id": "PostPaySpec-100012345678-default-123456",
        ///     "QuotaType": "PostPaySpec",
        ///     "Uin": "100012345678",
        ///     "SubUin": "",
        ///     "SubUinName": "",
        ///     "QuotaValue": 0,
        ///     "QuotaData": ["spec-001", "spec-002", "spec-003"],
        ///     "TargetType": "",
        ///     "GroupId": "",
        ///     "GroupName": "",
        ///     "TiProjectId": "123456"
        ///   },
        ///   "Quotas": [
        ///     {
        ///       "Id": "PostPaySpec-100012345678-100012345679-123456",
        ///       "QuotaType": "PostPaySpec",
        ///       "Uin": "100012345678",
        ///       "SubUin": "100012345679",
        ///       "SubUinName": "李四",
        ///       "QuotaValue": 0,
        ///       "QuotaData": ["spec-001", "spec-002"],
        ///       "TargetType": "USER",
        ///       "GroupId": "",
        ///       "GroupName": "",
        ///       "TiProjectId": "123456"
        ///     }
        ///   ]
        /// }
        /// ```
        /// 
        /// ## 注意事项
        /// 
        /// 1. **配额继承规则**：
        ///    - 如果子账号或用户组没有单独配置配额，则使用DefaultQuota的值
        ///    - 用户组配额优先级高于默认配额，用户配额优先级最高
        /// 
        /// 2. **QuotaData字段**：
        ///    - 仅在QuotaType为PostPaySpec时有实际意义
        ///    - 存储的是允许使用的规格ID列表
        ///    - 其他类型的配额该字段为空数组
        /// 
        /// 3. **TargetType字段**：
        ///    - DefaultQuota的TargetType为空字符串
        ///    - Quotas列表中的每个配额都有明确的TargetType
        /// 
        /// 4. **配额值单位**：
        ///    - CBS配额：GiB（1 GiB = 1024 MiB）
        ///    - Notebook配额：个数
        /// 
        /// 5. **性能优化**：
        ///    - 接口会一次性返回所有配额列表，避免多次查询
        ///    - 建议前端做好缓存，减少重复请求
        /// </summary>
        /// <param name="req"><see cref="DescribeWorkspaceQuotasRequest"/></param>
        /// <returns><see cref="DescribeWorkspaceQuotasResponse"/></returns>
        public DescribeWorkspaceQuotasResponse DescribeWorkspaceQuotasSync(DescribeWorkspaceQuotasRequest req)
        {
            return InternalRequestAsync<DescribeWorkspaceQuotasResponse>(req, "DescribeWorkspaceQuotas")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询工作空间列表
        /// </summary>
        /// <param name="req"><see cref="DescribeWorkspacesRequest"/></param>
        /// <returns><see cref="DescribeWorkspacesResponse"/></returns>
        public Task<DescribeWorkspacesResponse> DescribeWorkspaces(DescribeWorkspacesRequest req)
        {
            return InternalRequestAsync<DescribeWorkspacesResponse>(req, "DescribeWorkspaces");
        }

        /// <summary>
        /// 查询工作空间列表
        /// </summary>
        /// <param name="req"><see cref="DescribeWorkspacesRequest"/></param>
        /// <returns><see cref="DescribeWorkspacesResponse"/></returns>
        public DescribeWorkspacesResponse DescribeWorkspacesSync(DescribeWorkspacesRequest req)
        {
            return InternalRequestAsync<DescribeWorkspacesResponse>(req, "DescribeWorkspaces")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 释放资源组节点; 适用场景：运行中和异常状态的节点
        /// </summary>
        /// <param name="req"><see cref="DestroyBillingResourceRequest"/></param>
        /// <returns><see cref="DestroyBillingResourceResponse"/></returns>
        public Task<DestroyBillingResourceResponse> DestroyBillingResource(DestroyBillingResourceRequest req)
        {
            return InternalRequestAsync<DestroyBillingResourceResponse>(req, "DestroyBillingResource");
        }

        /// <summary>
        /// 释放资源组节点; 适用场景：运行中和异常状态的节点
        /// </summary>
        /// <param name="req"><see cref="DestroyBillingResourceRequest"/></param>
        /// <returns><see cref="DestroyBillingResourceResponse"/></returns>
        public DestroyBillingResourceResponse DestroyBillingResourceSync(DestroyBillingResourceRequest req)
        {
            return InternalRequestAsync<DestroyBillingResourceResponse>(req, "DestroyBillingResource")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 开启CLS日志投递
        /// </summary>
        /// <param name="req"><see cref="EnableTrainingTaskClsConfigRequest"/></param>
        /// <returns><see cref="EnableTrainingTaskClsConfigResponse"/></returns>
        public Task<EnableTrainingTaskClsConfigResponse> EnableTrainingTaskClsConfig(EnableTrainingTaskClsConfigRequest req)
        {
            return InternalRequestAsync<EnableTrainingTaskClsConfigResponse>(req, "EnableTrainingTaskClsConfig");
        }

        /// <summary>
        /// 开启CLS日志投递
        /// </summary>
        /// <param name="req"><see cref="EnableTrainingTaskClsConfigRequest"/></param>
        /// <returns><see cref="EnableTrainingTaskClsConfigResponse"/></returns>
        public EnableTrainingTaskClsConfigResponse EnableTrainingTaskClsConfigSync(EnableTrainingTaskClsConfigRequest req)
        {
            return InternalRequestAsync<EnableTrainingTaskClsConfigResponse>(req, "EnableTrainingTaskClsConfig")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 编辑基线标准
        /// </summary>
        /// <param name="req"><see cref="ModifyBaselineRequest"/></param>
        /// <returns><see cref="ModifyBaselineResponse"/></returns>
        public Task<ModifyBaselineResponse> ModifyBaseline(ModifyBaselineRequest req)
        {
            return InternalRequestAsync<ModifyBaselineResponse>(req, "ModifyBaseline");
        }

        /// <summary>
        /// 编辑基线标准
        /// </summary>
        /// <param name="req"><see cref="ModifyBaselineRequest"/></param>
        /// <returns><see cref="ModifyBaselineResponse"/></returns>
        public ModifyBaselineResponse ModifyBaselineSync(ModifyBaselineRequest req)
        {
            return InternalRequestAsync<ModifyBaselineResponse>(req, "ModifyBaseline")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 更新资源组名称以及标签绑定
        /// </summary>
        /// <param name="req"><see cref="ModifyBillingResourceGroupRequest"/></param>
        /// <returns><see cref="ModifyBillingResourceGroupResponse"/></returns>
        public Task<ModifyBillingResourceGroupResponse> ModifyBillingResourceGroup(ModifyBillingResourceGroupRequest req)
        {
            return InternalRequestAsync<ModifyBillingResourceGroupResponse>(req, "ModifyBillingResourceGroup");
        }

        /// <summary>
        /// 更新资源组名称以及标签绑定
        /// </summary>
        /// <param name="req"><see cref="ModifyBillingResourceGroupRequest"/></param>
        /// <returns><see cref="ModifyBillingResourceGroupResponse"/></returns>
        public ModifyBillingResourceGroupResponse ModifyBillingResourceGroupSync(ModifyBillingResourceGroupRequest req)
        {
            return InternalRequestAsync<ModifyBillingResourceGroupResponse>(req, "ModifyBillingResourceGroup")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改资源组关联的工作空间列表
        /// </summary>
        /// <param name="req"><see cref="ModifyBillingResourceGroupAttachedWorkspacesRequest"/></param>
        /// <returns><see cref="ModifyBillingResourceGroupAttachedWorkspacesResponse"/></returns>
        public Task<ModifyBillingResourceGroupAttachedWorkspacesResponse> ModifyBillingResourceGroupAttachedWorkspaces(ModifyBillingResourceGroupAttachedWorkspacesRequest req)
        {
            return InternalRequestAsync<ModifyBillingResourceGroupAttachedWorkspacesResponse>(req, "ModifyBillingResourceGroupAttachedWorkspaces");
        }

        /// <summary>
        /// 修改资源组关联的工作空间列表
        /// </summary>
        /// <param name="req"><see cref="ModifyBillingResourceGroupAttachedWorkspacesRequest"/></param>
        /// <returns><see cref="ModifyBillingResourceGroupAttachedWorkspacesResponse"/></returns>
        public ModifyBillingResourceGroupAttachedWorkspacesResponse ModifyBillingResourceGroupAttachedWorkspacesSync(ModifyBillingResourceGroupAttachedWorkspacesRequest req)
        {
            return InternalRequestAsync<ModifyBillingResourceGroupAttachedWorkspacesResponse>(req, "ModifyBillingResourceGroupAttachedWorkspaces")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 更新第三方资源组独立容器网络配置
        /// </summary>
        /// <param name="req"><see cref="ModifyBillingResourceGroupContainerNetworkRequest"/></param>
        /// <returns><see cref="ModifyBillingResourceGroupContainerNetworkResponse"/></returns>
        public Task<ModifyBillingResourceGroupContainerNetworkResponse> ModifyBillingResourceGroupContainerNetwork(ModifyBillingResourceGroupContainerNetworkRequest req)
        {
            return InternalRequestAsync<ModifyBillingResourceGroupContainerNetworkResponse>(req, "ModifyBillingResourceGroupContainerNetwork");
        }

        /// <summary>
        /// 更新第三方资源组独立容器网络配置
        /// </summary>
        /// <param name="req"><see cref="ModifyBillingResourceGroupContainerNetworkRequest"/></param>
        /// <returns><see cref="ModifyBillingResourceGroupContainerNetworkResponse"/></returns>
        public ModifyBillingResourceGroupContainerNetworkResponse ModifyBillingResourceGroupContainerNetworkSync(ModifyBillingResourceGroupContainerNetworkRequest req)
        {
            return InternalRequestAsync<ModifyBillingResourceGroupContainerNetworkResponse>(req, "ModifyBillingResourceGroupContainerNetwork")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 更新资源组可用模块
        /// </summary>
        /// <param name="req"><see cref="ModifyBillingResourceGroupEnableModelsRequest"/></param>
        /// <returns><see cref="ModifyBillingResourceGroupEnableModelsResponse"/></returns>
        public Task<ModifyBillingResourceGroupEnableModelsResponse> ModifyBillingResourceGroupEnableModels(ModifyBillingResourceGroupEnableModelsRequest req)
        {
            return InternalRequestAsync<ModifyBillingResourceGroupEnableModelsResponse>(req, "ModifyBillingResourceGroupEnableModels");
        }

        /// <summary>
        /// 更新资源组可用模块
        /// </summary>
        /// <param name="req"><see cref="ModifyBillingResourceGroupEnableModelsRequest"/></param>
        /// <returns><see cref="ModifyBillingResourceGroupEnableModelsResponse"/></returns>
        public ModifyBillingResourceGroupEnableModelsResponse ModifyBillingResourceGroupEnableModelsSync(ModifyBillingResourceGroupEnableModelsRequest req)
        {
            return InternalRequestAsync<ModifyBillingResourceGroupEnableModelsResponse>(req, "ModifyBillingResourceGroupEnableModels")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 更新是否热备资源组
        /// </summary>
        /// <param name="req"><see cref="ModifyBillingResourceGroupHotBackupRequest"/></param>
        /// <returns><see cref="ModifyBillingResourceGroupHotBackupResponse"/></returns>
        public Task<ModifyBillingResourceGroupHotBackupResponse> ModifyBillingResourceGroupHotBackup(ModifyBillingResourceGroupHotBackupRequest req)
        {
            return InternalRequestAsync<ModifyBillingResourceGroupHotBackupResponse>(req, "ModifyBillingResourceGroupHotBackup");
        }

        /// <summary>
        /// 更新是否热备资源组
        /// </summary>
        /// <param name="req"><see cref="ModifyBillingResourceGroupHotBackupRequest"/></param>
        /// <returns><see cref="ModifyBillingResourceGroupHotBackupResponse"/></returns>
        public ModifyBillingResourceGroupHotBackupResponse ModifyBillingResourceGroupHotBackupSync(ModifyBillingResourceGroupHotBackupRequest req)
        {
            return InternalRequestAsync<ModifyBillingResourceGroupHotBackupResponse>(req, "ModifyBillingResourceGroupHotBackup")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 更新资源组预设资源
        /// </summary>
        /// <param name="req"><see cref="ModifyBillingResourceGroupPresetResourceRequest"/></param>
        /// <returns><see cref="ModifyBillingResourceGroupPresetResourceResponse"/></returns>
        public Task<ModifyBillingResourceGroupPresetResourceResponse> ModifyBillingResourceGroupPresetResource(ModifyBillingResourceGroupPresetResourceRequest req)
        {
            return InternalRequestAsync<ModifyBillingResourceGroupPresetResourceResponse>(req, "ModifyBillingResourceGroupPresetResource");
        }

        /// <summary>
        /// 更新资源组预设资源
        /// </summary>
        /// <param name="req"><see cref="ModifyBillingResourceGroupPresetResourceRequest"/></param>
        /// <returns><see cref="ModifyBillingResourceGroupPresetResourceResponse"/></returns>
        public ModifyBillingResourceGroupPresetResourceResponse ModifyBillingResourceGroupPresetResourceSync(ModifyBillingResourceGroupPresetResourceRequest req)
        {
            return InternalRequestAsync<ModifyBillingResourceGroupPresetResourceResponse>(req, "ModifyBillingResourceGroupPresetResource")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改资源组配额
        /// </summary>
        /// <param name="req"><see cref="ModifyBillingResourceGroupQuotaRequest"/></param>
        /// <returns><see cref="ModifyBillingResourceGroupQuotaResponse"/></returns>
        public Task<ModifyBillingResourceGroupQuotaResponse> ModifyBillingResourceGroupQuota(ModifyBillingResourceGroupQuotaRequest req)
        {
            return InternalRequestAsync<ModifyBillingResourceGroupQuotaResponse>(req, "ModifyBillingResourceGroupQuota");
        }

        /// <summary>
        /// 修改资源组配额
        /// </summary>
        /// <param name="req"><see cref="ModifyBillingResourceGroupQuotaRequest"/></param>
        /// <returns><see cref="ModifyBillingResourceGroupQuotaResponse"/></returns>
        public ModifyBillingResourceGroupQuotaResponse ModifyBillingResourceGroupQuotaSync(ModifyBillingResourceGroupQuotaRequest req)
        {
            return InternalRequestAsync<ModifyBillingResourceGroupQuotaResponse>(req, "ModifyBillingResourceGroupQuota")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 更新资源组资源出借范围、调度策略、回收策略
        /// </summary>
        /// <param name="req"><see cref="ModifyBillingResourceGroupScheduleStrategyRequest"/></param>
        /// <returns><see cref="ModifyBillingResourceGroupScheduleStrategyResponse"/></returns>
        public Task<ModifyBillingResourceGroupScheduleStrategyResponse> ModifyBillingResourceGroupScheduleStrategy(ModifyBillingResourceGroupScheduleStrategyRequest req)
        {
            return InternalRequestAsync<ModifyBillingResourceGroupScheduleStrategyResponse>(req, "ModifyBillingResourceGroupScheduleStrategy");
        }

        /// <summary>
        /// 更新资源组资源出借范围、调度策略、回收策略
        /// </summary>
        /// <param name="req"><see cref="ModifyBillingResourceGroupScheduleStrategyRequest"/></param>
        /// <returns><see cref="ModifyBillingResourceGroupScheduleStrategyResponse"/></returns>
        public ModifyBillingResourceGroupScheduleStrategyResponse ModifyBillingResourceGroupScheduleStrategySync(ModifyBillingResourceGroupScheduleStrategyRequest req)
        {
            return InternalRequestAsync<ModifyBillingResourceGroupScheduleStrategyResponse>(req, "ModifyBillingResourceGroupScheduleStrategy")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改资源组空间内编辑开关
        /// </summary>
        /// <param name="req"><see cref="ModifyBillingResourceGroupSpaceEditEnabledRequest"/></param>
        /// <returns><see cref="ModifyBillingResourceGroupSpaceEditEnabledResponse"/></returns>
        public Task<ModifyBillingResourceGroupSpaceEditEnabledResponse> ModifyBillingResourceGroupSpaceEditEnabled(ModifyBillingResourceGroupSpaceEditEnabledRequest req)
        {
            return InternalRequestAsync<ModifyBillingResourceGroupSpaceEditEnabledResponse>(req, "ModifyBillingResourceGroupSpaceEditEnabled");
        }

        /// <summary>
        /// 修改资源组空间内编辑开关
        /// </summary>
        /// <param name="req"><see cref="ModifyBillingResourceGroupSpaceEditEnabledRequest"/></param>
        /// <returns><see cref="ModifyBillingResourceGroupSpaceEditEnabledResponse"/></returns>
        public ModifyBillingResourceGroupSpaceEditEnabledResponse ModifyBillingResourceGroupSpaceEditEnabledSync(ModifyBillingResourceGroupSpaceEditEnabledRequest req)
        {
            return InternalRequestAsync<ModifyBillingResourceGroupSpaceEditEnabledResponse>(req, "ModifyBillingResourceGroupSpaceEditEnabled")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 编辑待评测模型服务配置；按供应商编辑与单独编辑模型互斥，Supplier 与 ModelInfo 必须且只能填写一个
        /// </summary>
        /// <param name="req"><see cref="ModifyEvaluationModelInfoRequest"/></param>
        /// <returns><see cref="ModifyEvaluationModelInfoResponse"/></returns>
        public Task<ModifyEvaluationModelInfoResponse> ModifyEvaluationModelInfo(ModifyEvaluationModelInfoRequest req)
        {
            return InternalRequestAsync<ModifyEvaluationModelInfoResponse>(req, "ModifyEvaluationModelInfo");
        }

        /// <summary>
        /// 编辑待评测模型服务配置；按供应商编辑与单独编辑模型互斥，Supplier 与 ModelInfo 必须且只能填写一个
        /// </summary>
        /// <param name="req"><see cref="ModifyEvaluationModelInfoRequest"/></param>
        /// <returns><see cref="ModifyEvaluationModelInfoResponse"/></returns>
        public ModifyEvaluationModelInfoResponse ModifyEvaluationModelInfoSync(ModifyEvaluationModelInfoRequest req)
        {
            return InternalRequestAsync<ModifyEvaluationModelInfoResponse>(req, "ModifyEvaluationModelInfo")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 编辑评测项
        /// </summary>
        /// <param name="req"><see cref="ModifyEvaluationSetRequest"/></param>
        /// <returns><see cref="ModifyEvaluationSetResponse"/></returns>
        public Task<ModifyEvaluationSetResponse> ModifyEvaluationSet(ModifyEvaluationSetRequest req)
        {
            return InternalRequestAsync<ModifyEvaluationSetResponse>(req, "ModifyEvaluationSet");
        }

        /// <summary>
        /// 编辑评测项
        /// </summary>
        /// <param name="req"><see cref="ModifyEvaluationSetRequest"/></param>
        /// <returns><see cref="ModifyEvaluationSetResponse"/></returns>
        public ModifyEvaluationSetResponse ModifyEvaluationSetSync(ModifyEvaluationSetRequest req)
        {
            return InternalRequestAsync<ModifyEvaluationSetResponse>(req, "ModifyEvaluationSet")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 编辑评测模板
        /// </summary>
        /// <param name="req"><see cref="ModifyEvaluationTemplateRequest"/></param>
        /// <returns><see cref="ModifyEvaluationTemplateResponse"/></returns>
        public Task<ModifyEvaluationTemplateResponse> ModifyEvaluationTemplate(ModifyEvaluationTemplateRequest req)
        {
            return InternalRequestAsync<ModifyEvaluationTemplateResponse>(req, "ModifyEvaluationTemplate");
        }

        /// <summary>
        /// 编辑评测模板
        /// </summary>
        /// <param name="req"><see cref="ModifyEvaluationTemplateRequest"/></param>
        /// <returns><see cref="ModifyEvaluationTemplateResponse"/></returns>
        public ModifyEvaluationTemplateResponse ModifyEvaluationTemplateSync(ModifyEvaluationTemplateRequest req)
        {
            return InternalRequestAsync<ModifyEvaluationTemplateResponse>(req, "ModifyEvaluationTemplate")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 用于更新模型服务
        /// </summary>
        /// <param name="req"><see cref="ModifyModelServiceRequest"/></param>
        /// <returns><see cref="ModifyModelServiceResponse"/></returns>
        public Task<ModifyModelServiceResponse> ModifyModelService(ModifyModelServiceRequest req)
        {
            return InternalRequestAsync<ModifyModelServiceResponse>(req, "ModifyModelService");
        }

        /// <summary>
        /// 用于更新模型服务
        /// </summary>
        /// <param name="req"><see cref="ModifyModelServiceRequest"/></param>
        /// <returns><see cref="ModifyModelServiceResponse"/></returns>
        public ModifyModelServiceResponse ModifyModelServiceSync(ModifyModelServiceRequest req)
        {
            return InternalRequestAsync<ModifyModelServiceResponse>(req, "ModifyModelService")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改一个 AuthToken
        /// </summary>
        /// <param name="req"><see cref="ModifyModelServiceAuthTokenRequest"/></param>
        /// <returns><see cref="ModifyModelServiceAuthTokenResponse"/></returns>
        public Task<ModifyModelServiceAuthTokenResponse> ModifyModelServiceAuthToken(ModifyModelServiceAuthTokenRequest req)
        {
            return InternalRequestAsync<ModifyModelServiceAuthTokenResponse>(req, "ModifyModelServiceAuthToken");
        }

        /// <summary>
        /// 修改一个 AuthToken
        /// </summary>
        /// <param name="req"><see cref="ModifyModelServiceAuthTokenRequest"/></param>
        /// <returns><see cref="ModifyModelServiceAuthTokenResponse"/></returns>
        public ModifyModelServiceAuthTokenResponse ModifyModelServiceAuthTokenSync(ModifyModelServiceAuthTokenRequest req)
        {
            return InternalRequestAsync<ModifyModelServiceAuthTokenResponse>(req, "ModifyModelServiceAuthToken")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改服务鉴权配置
        /// </summary>
        /// <param name="req"><see cref="ModifyModelServiceAuthorizationRequest"/></param>
        /// <returns><see cref="ModifyModelServiceAuthorizationResponse"/></returns>
        public Task<ModifyModelServiceAuthorizationResponse> ModifyModelServiceAuthorization(ModifyModelServiceAuthorizationRequest req)
        {
            return InternalRequestAsync<ModifyModelServiceAuthorizationResponse>(req, "ModifyModelServiceAuthorization");
        }

        /// <summary>
        /// 修改服务鉴权配置
        /// </summary>
        /// <param name="req"><see cref="ModifyModelServiceAuthorizationRequest"/></param>
        /// <returns><see cref="ModifyModelServiceAuthorizationResponse"/></returns>
        public ModifyModelServiceAuthorizationResponse ModifyModelServiceAuthorizationSync(ModifyModelServiceAuthorizationRequest req)
        {
            return InternalRequestAsync<ModifyModelServiceAuthorizationResponse>(req, "ModifyModelServiceAuthorization")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改Notebook
        /// </summary>
        /// <param name="req"><see cref="ModifyNotebookRequest"/></param>
        /// <returns><see cref="ModifyNotebookResponse"/></returns>
        public Task<ModifyNotebookResponse> ModifyNotebook(ModifyNotebookRequest req)
        {
            return InternalRequestAsync<ModifyNotebookResponse>(req, "ModifyNotebook");
        }

        /// <summary>
        /// 修改Notebook
        /// </summary>
        /// <param name="req"><see cref="ModifyNotebookRequest"/></param>
        /// <returns><see cref="ModifyNotebookResponse"/></returns>
        public ModifyNotebookResponse ModifyNotebookSync(ModifyNotebookRequest req)
        {
            return InternalRequestAsync<ModifyNotebookResponse>(req, "ModifyNotebook")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改Notebook标签
        /// </summary>
        /// <param name="req"><see cref="ModifyNotebookTagsRequest"/></param>
        /// <returns><see cref="ModifyNotebookTagsResponse"/></returns>
        public Task<ModifyNotebookTagsResponse> ModifyNotebookTags(ModifyNotebookTagsRequest req)
        {
            return InternalRequestAsync<ModifyNotebookTagsResponse>(req, "ModifyNotebookTags");
        }

        /// <summary>
        /// 修改Notebook标签
        /// </summary>
        /// <param name="req"><see cref="ModifyNotebookTagsRequest"/></param>
        /// <returns><see cref="ModifyNotebookTagsResponse"/></returns>
        public ModifyNotebookTagsResponse ModifyNotebookTagsSync(ModifyNotebookTagsRequest req)
        {
            return InternalRequestAsync<ModifyNotebookTagsResponse>(req, "ModifyNotebookTags")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 编辑客观评测接口
        /// </summary>
        /// <param name="req"><see cref="ModifyObjectiveEvaluationRequest"/></param>
        /// <returns><see cref="ModifyObjectiveEvaluationResponse"/></returns>
        public Task<ModifyObjectiveEvaluationResponse> ModifyObjectiveEvaluation(ModifyObjectiveEvaluationRequest req)
        {
            return InternalRequestAsync<ModifyObjectiveEvaluationResponse>(req, "ModifyObjectiveEvaluation");
        }

        /// <summary>
        /// 编辑客观评测接口
        /// </summary>
        /// <param name="req"><see cref="ModifyObjectiveEvaluationRequest"/></param>
        /// <returns><see cref="ModifyObjectiveEvaluationResponse"/></returns>
        public ModifyObjectiveEvaluationResponse ModifyObjectiveEvaluationSync(ModifyObjectiveEvaluationRequest req)
        {
            return InternalRequestAsync<ModifyObjectiveEvaluationResponse>(req, "ModifyObjectiveEvaluation")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改评测整体指标权重
        /// </summary>
        /// <param name="req"><see cref="ModifyObjectiveEvaluationMetricsWeightsRequest"/></param>
        /// <returns><see cref="ModifyObjectiveEvaluationMetricsWeightsResponse"/></returns>
        public Task<ModifyObjectiveEvaluationMetricsWeightsResponse> ModifyObjectiveEvaluationMetricsWeights(ModifyObjectiveEvaluationMetricsWeightsRequest req)
        {
            return InternalRequestAsync<ModifyObjectiveEvaluationMetricsWeightsResponse>(req, "ModifyObjectiveEvaluationMetricsWeights");
        }

        /// <summary>
        /// 修改评测整体指标权重
        /// </summary>
        /// <param name="req"><see cref="ModifyObjectiveEvaluationMetricsWeightsRequest"/></param>
        /// <returns><see cref="ModifyObjectiveEvaluationMetricsWeightsResponse"/></returns>
        public ModifyObjectiveEvaluationMetricsWeightsResponse ModifyObjectiveEvaluationMetricsWeightsSync(ModifyObjectiveEvaluationMetricsWeightsRequest req)
        {
            return InternalRequestAsync<ModifyObjectiveEvaluationMetricsWeightsResponse>(req, "ModifyObjectiveEvaluationMetricsWeights")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改客观评测名称
        /// </summary>
        /// <param name="req"><see cref="ModifyObjectiveEvaluationNameRequest"/></param>
        /// <returns><see cref="ModifyObjectiveEvaluationNameResponse"/></returns>
        public Task<ModifyObjectiveEvaluationNameResponse> ModifyObjectiveEvaluationName(ModifyObjectiveEvaluationNameRequest req)
        {
            return InternalRequestAsync<ModifyObjectiveEvaluationNameResponse>(req, "ModifyObjectiveEvaluationName");
        }

        /// <summary>
        /// 修改客观评测名称
        /// </summary>
        /// <param name="req"><see cref="ModifyObjectiveEvaluationNameRequest"/></param>
        /// <returns><see cref="ModifyObjectiveEvaluationNameResponse"/></returns>
        public ModifyObjectiveEvaluationNameResponse ModifyObjectiveEvaluationNameSync(ModifyObjectiveEvaluationNameRequest req)
        {
            return InternalRequestAsync<ModifyObjectiveEvaluationNameResponse>(req, "ModifyObjectiveEvaluationName")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改客观评测任务标签
        /// </summary>
        /// <param name="req"><see cref="ModifyObjevalTagsRequest"/></param>
        /// <returns><see cref="ModifyObjevalTagsResponse"/></returns>
        public Task<ModifyObjevalTagsResponse> ModifyObjevalTags(ModifyObjevalTagsRequest req)
        {
            return InternalRequestAsync<ModifyObjevalTagsResponse>(req, "ModifyObjevalTags");
        }

        /// <summary>
        /// 修改客观评测任务标签
        /// </summary>
        /// <param name="req"><see cref="ModifyObjevalTagsRequest"/></param>
        /// <returns><see cref="ModifyObjevalTagsResponse"/></returns>
        public ModifyObjevalTagsResponse ModifyObjevalTagsSync(ModifyObjevalTagsRequest req)
        {
            return InternalRequestAsync<ModifyObjevalTagsResponse>(req, "ModifyObjevalTags")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改性能评测接口
        /// </summary>
        /// <param name="req"><see cref="ModifyPerformanceEvaluationRequest"/></param>
        /// <returns><see cref="ModifyPerformanceEvaluationResponse"/></returns>
        public Task<ModifyPerformanceEvaluationResponse> ModifyPerformanceEvaluation(ModifyPerformanceEvaluationRequest req)
        {
            return InternalRequestAsync<ModifyPerformanceEvaluationResponse>(req, "ModifyPerformanceEvaluation");
        }

        /// <summary>
        /// 修改性能评测接口
        /// </summary>
        /// <param name="req"><see cref="ModifyPerformanceEvaluationRequest"/></param>
        /// <returns><see cref="ModifyPerformanceEvaluationResponse"/></returns>
        public ModifyPerformanceEvaluationResponse ModifyPerformanceEvaluationSync(ModifyPerformanceEvaluationRequest req)
        {
            return InternalRequestAsync<ModifyPerformanceEvaluationResponse>(req, "ModifyPerformanceEvaluation")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 编辑性能评测任务最终指标配置
        /// </summary>
        /// <param name="req"><see cref="ModifyPerformanceEvaluationConclusionConfigRequest"/></param>
        /// <returns><see cref="ModifyPerformanceEvaluationConclusionConfigResponse"/></returns>
        public Task<ModifyPerformanceEvaluationConclusionConfigResponse> ModifyPerformanceEvaluationConclusionConfig(ModifyPerformanceEvaluationConclusionConfigRequest req)
        {
            return InternalRequestAsync<ModifyPerformanceEvaluationConclusionConfigResponse>(req, "ModifyPerformanceEvaluationConclusionConfig");
        }

        /// <summary>
        /// 编辑性能评测任务最终指标配置
        /// </summary>
        /// <param name="req"><see cref="ModifyPerformanceEvaluationConclusionConfigRequest"/></param>
        /// <returns><see cref="ModifyPerformanceEvaluationConclusionConfigResponse"/></returns>
        public ModifyPerformanceEvaluationConclusionConfigResponse ModifyPerformanceEvaluationConclusionConfigSync(ModifyPerformanceEvaluationConclusionConfigRequest req)
        {
            return InternalRequestAsync<ModifyPerformanceEvaluationConclusionConfigResponse>(req, "ModifyPerformanceEvaluationConclusionConfig")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改自定义角色
        /// </summary>
        /// <param name="req"><see cref="ModifyRoleRequest"/></param>
        /// <returns><see cref="ModifyRoleResponse"/></returns>
        public Task<ModifyRoleResponse> ModifyRole(ModifyRoleRequest req)
        {
            return InternalRequestAsync<ModifyRoleResponse>(req, "ModifyRole");
        }

        /// <summary>
        /// 修改自定义角色
        /// </summary>
        /// <param name="req"><see cref="ModifyRoleRequest"/></param>
        /// <returns><see cref="ModifyRoleResponse"/></returns>
        public ModifyRoleResponse ModifyRoleSync(ModifyRoleRequest req)
        {
            return InternalRequestAsync<ModifyRoleResponse>(req, "ModifyRole")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改自定义角色的权限规则
        /// </summary>
        /// <param name="req"><see cref="ModifyRoleAccessRulesRequest"/></param>
        /// <returns><see cref="ModifyRoleAccessRulesResponse"/></returns>
        public Task<ModifyRoleAccessRulesResponse> ModifyRoleAccessRules(ModifyRoleAccessRulesRequest req)
        {
            return InternalRequestAsync<ModifyRoleAccessRulesResponse>(req, "ModifyRoleAccessRules");
        }

        /// <summary>
        /// 修改自定义角色的权限规则
        /// </summary>
        /// <param name="req"><see cref="ModifyRoleAccessRulesRequest"/></param>
        /// <returns><see cref="ModifyRoleAccessRulesResponse"/></returns>
        public ModifyRoleAccessRulesResponse ModifyRoleAccessRulesSync(ModifyRoleAccessRulesRequest req)
        {
            return InternalRequestAsync<ModifyRoleAccessRulesResponse>(req, "ModifyRoleAccessRules")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改角色下用户的授权状态
        /// </summary>
        /// <param name="req"><see cref="ModifyRoleUserGrantRequest"/></param>
        /// <returns><see cref="ModifyRoleUserGrantResponse"/></returns>
        public Task<ModifyRoleUserGrantResponse> ModifyRoleUserGrant(ModifyRoleUserGrantRequest req)
        {
            return InternalRequestAsync<ModifyRoleUserGrantResponse>(req, "ModifyRoleUserGrant");
        }

        /// <summary>
        /// 修改角色下用户的授权状态
        /// </summary>
        /// <param name="req"><see cref="ModifyRoleUserGrantRequest"/></param>
        /// <returns><see cref="ModifyRoleUserGrantResponse"/></returns>
        public ModifyRoleUserGrantResponse ModifyRoleUserGrantSync(ModifyRoleUserGrantRequest req)
        {
            return InternalRequestAsync<ModifyRoleUserGrantResponse>(req, "ModifyRoleUserGrant")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 更新推理服务组流量分配
        /// </summary>
        /// <param name="req"><see cref="ModifyServiceGroupWeightsRequest"/></param>
        /// <returns><see cref="ModifyServiceGroupWeightsResponse"/></returns>
        public Task<ModifyServiceGroupWeightsResponse> ModifyServiceGroupWeights(ModifyServiceGroupWeightsRequest req)
        {
            return InternalRequestAsync<ModifyServiceGroupWeightsResponse>(req, "ModifyServiceGroupWeights");
        }

        /// <summary>
        /// 更新推理服务组流量分配
        /// </summary>
        /// <param name="req"><see cref="ModifyServiceGroupWeightsRequest"/></param>
        /// <returns><see cref="ModifyServiceGroupWeightsResponse"/></returns>
        public ModifyServiceGroupWeightsResponse ModifyServiceGroupWeightsSync(ModifyServiceGroupWeightsRequest req)
        {
            return InternalRequestAsync<ModifyServiceGroupWeightsResponse>(req, "ModifyServiceGroupWeights")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改主观评测任务标签
        /// </summary>
        /// <param name="req"><see cref="ModifySubevalTagsRequest"/></param>
        /// <returns><see cref="ModifySubevalTagsResponse"/></returns>
        public Task<ModifySubevalTagsResponse> ModifySubevalTags(ModifySubevalTagsRequest req)
        {
            return InternalRequestAsync<ModifySubevalTagsResponse>(req, "ModifySubevalTags");
        }

        /// <summary>
        /// 修改主观评测任务标签
        /// </summary>
        /// <param name="req"><see cref="ModifySubevalTagsRequest"/></param>
        /// <returns><see cref="ModifySubevalTagsResponse"/></returns>
        public ModifySubevalTagsResponse ModifySubevalTagsSync(ModifySubevalTagsRequest req)
        {
            return InternalRequestAsync<ModifySubevalTagsResponse>(req, "ModifySubevalTags")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 编辑主观评测接口
        /// </summary>
        /// <param name="req"><see cref="ModifySubjectiveEvaluationRequest"/></param>
        /// <returns><see cref="ModifySubjectiveEvaluationResponse"/></returns>
        public Task<ModifySubjectiveEvaluationResponse> ModifySubjectiveEvaluation(ModifySubjectiveEvaluationRequest req)
        {
            return InternalRequestAsync<ModifySubjectiveEvaluationResponse>(req, "ModifySubjectiveEvaluation");
        }

        /// <summary>
        /// 编辑主观评测接口
        /// </summary>
        /// <param name="req"><see cref="ModifySubjectiveEvaluationRequest"/></param>
        /// <returns><see cref="ModifySubjectiveEvaluationResponse"/></returns>
        public ModifySubjectiveEvaluationResponse ModifySubjectiveEvaluationSync(ModifySubjectiveEvaluationRequest req)
        {
            return InternalRequestAsync<ModifySubjectiveEvaluationResponse>(req, "ModifySubjectiveEvaluation")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改主观评测名称
        /// </summary>
        /// <param name="req"><see cref="ModifySubjectiveEvaluationNameRequest"/></param>
        /// <returns><see cref="ModifySubjectiveEvaluationNameResponse"/></returns>
        public Task<ModifySubjectiveEvaluationNameResponse> ModifySubjectiveEvaluationName(ModifySubjectiveEvaluationNameRequest req)
        {
            return InternalRequestAsync<ModifySubjectiveEvaluationNameResponse>(req, "ModifySubjectiveEvaluationName");
        }

        /// <summary>
        /// 修改主观评测名称
        /// </summary>
        /// <param name="req"><see cref="ModifySubjectiveEvaluationNameRequest"/></param>
        /// <returns><see cref="ModifySubjectiveEvaluationNameResponse"/></returns>
        public ModifySubjectiveEvaluationNameResponse ModifySubjectiveEvaluationNameSync(ModifySubjectiveEvaluationNameRequest req)
        {
            return InternalRequestAsync<ModifySubjectiveEvaluationNameResponse>(req, "ModifySubjectiveEvaluationName")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 更新训练任务的调度策略
        /// </summary>
        /// <param name="req"><see cref="ModifyTrainingTaskSchedulingPolicyRequest"/></param>
        /// <returns><see cref="ModifyTrainingTaskSchedulingPolicyResponse"/></returns>
        public Task<ModifyTrainingTaskSchedulingPolicyResponse> ModifyTrainingTaskSchedulingPolicy(ModifyTrainingTaskSchedulingPolicyRequest req)
        {
            return InternalRequestAsync<ModifyTrainingTaskSchedulingPolicyResponse>(req, "ModifyTrainingTaskSchedulingPolicy");
        }

        /// <summary>
        /// 更新训练任务的调度策略
        /// </summary>
        /// <param name="req"><see cref="ModifyTrainingTaskSchedulingPolicyRequest"/></param>
        /// <returns><see cref="ModifyTrainingTaskSchedulingPolicyResponse"/></returns>
        public ModifyTrainingTaskSchedulingPolicyResponse ModifyTrainingTaskSchedulingPolicySync(ModifyTrainingTaskSchedulingPolicyRequest req)
        {
            return InternalRequestAsync<ModifyTrainingTaskSchedulingPolicyResponse>(req, "ModifyTrainingTaskSchedulingPolicy")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 更新用户授权
        /// </summary>
        /// <param name="req"><see cref="ModifyUserGrantRequest"/></param>
        /// <returns><see cref="ModifyUserGrantResponse"/></returns>
        public Task<ModifyUserGrantResponse> ModifyUserGrant(ModifyUserGrantRequest req)
        {
            return InternalRequestAsync<ModifyUserGrantResponse>(req, "ModifyUserGrant");
        }

        /// <summary>
        /// 更新用户授权
        /// </summary>
        /// <param name="req"><see cref="ModifyUserGrantRequest"/></param>
        /// <returns><see cref="ModifyUserGrantResponse"/></returns>
        public ModifyUserGrantResponse ModifyUserGrantSync(ModifyUserGrantRequest req)
        {
            return InternalRequestAsync<ModifyUserGrantResponse>(req, "ModifyUserGrant")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 更新空间用户列表
        /// </summary>
        /// <param name="req"><see cref="ModifyWorkspaceMembersRequest"/></param>
        /// <returns><see cref="ModifyWorkspaceMembersResponse"/></returns>
        public Task<ModifyWorkspaceMembersResponse> ModifyWorkspaceMembers(ModifyWorkspaceMembersRequest req)
        {
            return InternalRequestAsync<ModifyWorkspaceMembersResponse>(req, "ModifyWorkspaceMembers");
        }

        /// <summary>
        /// 更新空间用户列表
        /// </summary>
        /// <param name="req"><see cref="ModifyWorkspaceMembersRequest"/></param>
        /// <returns><see cref="ModifyWorkspaceMembersResponse"/></returns>
        public ModifyWorkspaceMembersResponse ModifyWorkspaceMembersSync(ModifyWorkspaceMembersRequest req)
        {
            return InternalRequestAsync<ModifyWorkspaceMembersResponse>(req, "ModifyWorkspaceMembers")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 上报训练自定义指标
        /// </summary>
        /// <param name="req"><see cref="PushTrainingMetricsRequest"/></param>
        /// <returns><see cref="PushTrainingMetricsResponse"/></returns>
        public Task<PushTrainingMetricsResponse> PushTrainingMetrics(PushTrainingMetricsRequest req)
        {
            return InternalRequestAsync<PushTrainingMetricsResponse>(req, "PushTrainingMetrics");
        }

        /// <summary>
        /// 上报训练自定义指标
        /// </summary>
        /// <param name="req"><see cref="PushTrainingMetricsRequest"/></param>
        /// <returns><see cref="PushTrainingMetricsResponse"/></returns>
        public PushTrainingMetricsResponse PushTrainingMetricsSync(PushTrainingMetricsRequest req)
        {
            return InternalRequestAsync<PushTrainingMetricsResponse>(req, "PushTrainingMetrics")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 释放按量计费的纳管节点
        /// </summary>
        /// <param name="req"><see cref="ReleaseBillingPostpaidSWInstancesRequest"/></param>
        /// <returns><see cref="ReleaseBillingPostpaidSWInstancesResponse"/></returns>
        public Task<ReleaseBillingPostpaidSWInstancesResponse> ReleaseBillingPostpaidSWInstances(ReleaseBillingPostpaidSWInstancesRequest req)
        {
            return InternalRequestAsync<ReleaseBillingPostpaidSWInstancesResponse>(req, "ReleaseBillingPostpaidSWInstances");
        }

        /// <summary>
        /// 释放按量计费的纳管节点
        /// </summary>
        /// <param name="req"><see cref="ReleaseBillingPostpaidSWInstancesRequest"/></param>
        /// <returns><see cref="ReleaseBillingPostpaidSWInstancesResponse"/></returns>
        public ReleaseBillingPostpaidSWInstancesResponse ReleaseBillingPostpaidSWInstancesSync(ReleaseBillingPostpaidSWInstancesRequest req)
        {
            return InternalRequestAsync<ReleaseBillingPostpaidSWInstancesResponse>(req, "ReleaseBillingPostpaidSWInstances")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 启动Notebook
        /// </summary>
        /// <param name="req"><see cref="StartNotebookRequest"/></param>
        /// <returns><see cref="StartNotebookResponse"/></returns>
        public Task<StartNotebookResponse> StartNotebook(StartNotebookRequest req)
        {
            return InternalRequestAsync<StartNotebookResponse>(req, "StartNotebook");
        }

        /// <summary>
        /// 启动Notebook
        /// </summary>
        /// <param name="req"><see cref="StartNotebookRequest"/></param>
        /// <returns><see cref="StartNotebookResponse"/></returns>
        public StartNotebookResponse StartNotebookSync(StartNotebookRequest req)
        {
            return InternalRequestAsync<StartNotebookResponse>(req, "StartNotebook")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 启动模型训练任务
        /// </summary>
        /// <param name="req"><see cref="StartTrainingTaskRequest"/></param>
        /// <returns><see cref="StartTrainingTaskResponse"/></returns>
        public Task<StartTrainingTaskResponse> StartTrainingTask(StartTrainingTaskRequest req)
        {
            return InternalRequestAsync<StartTrainingTaskResponse>(req, "StartTrainingTask");
        }

        /// <summary>
        /// 启动模型训练任务
        /// </summary>
        /// <param name="req"><see cref="StartTrainingTaskRequest"/></param>
        /// <returns><see cref="StartTrainingTaskResponse"/></returns>
        public StartTrainingTaskResponse StartTrainingTaskSync(StartTrainingTaskRequest req)
        {
            return InternalRequestAsync<StartTrainingTaskResponse>(req, "StartTrainingTask")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 停止模型加速任务
        /// </summary>
        /// <param name="req"><see cref="StopModelAccelerateTaskRequest"/></param>
        /// <returns><see cref="StopModelAccelerateTaskResponse"/></returns>
        public Task<StopModelAccelerateTaskResponse> StopModelAccelerateTask(StopModelAccelerateTaskRequest req)
        {
            return InternalRequestAsync<StopModelAccelerateTaskResponse>(req, "StopModelAccelerateTask");
        }

        /// <summary>
        /// 停止模型加速任务
        /// </summary>
        /// <param name="req"><see cref="StopModelAccelerateTaskRequest"/></param>
        /// <returns><see cref="StopModelAccelerateTaskResponse"/></returns>
        public StopModelAccelerateTaskResponse StopModelAccelerateTaskSync(StopModelAccelerateTaskRequest req)
        {
            return InternalRequestAsync<StopModelAccelerateTaskResponse>(req, "StopModelAccelerateTask")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 停止Notebook
        /// </summary>
        /// <param name="req"><see cref="StopNotebookRequest"/></param>
        /// <returns><see cref="StopNotebookResponse"/></returns>
        public Task<StopNotebookResponse> StopNotebook(StopNotebookRequest req)
        {
            return InternalRequestAsync<StopNotebookResponse>(req, "StopNotebook");
        }

        /// <summary>
        /// 停止Notebook
        /// </summary>
        /// <param name="req"><see cref="StopNotebookRequest"/></param>
        /// <returns><see cref="StopNotebookResponse"/></returns>
        public StopNotebookResponse StopNotebookSync(StopNotebookRequest req)
        {
            return InternalRequestAsync<StopNotebookResponse>(req, "StopNotebook")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 停止客观评测接口
        /// </summary>
        /// <param name="req"><see cref="StopObjectiveEvaluationRequest"/></param>
        /// <returns><see cref="StopObjectiveEvaluationResponse"/></returns>
        public Task<StopObjectiveEvaluationResponse> StopObjectiveEvaluation(StopObjectiveEvaluationRequest req)
        {
            return InternalRequestAsync<StopObjectiveEvaluationResponse>(req, "StopObjectiveEvaluation");
        }

        /// <summary>
        /// 停止客观评测接口
        /// </summary>
        /// <param name="req"><see cref="StopObjectiveEvaluationRequest"/></param>
        /// <returns><see cref="StopObjectiveEvaluationResponse"/></returns>
        public StopObjectiveEvaluationResponse StopObjectiveEvaluationSync(StopObjectiveEvaluationRequest req)
        {
            return InternalRequestAsync<StopObjectiveEvaluationResponse>(req, "StopObjectiveEvaluation")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 停止性能评测接口
        /// </summary>
        /// <param name="req"><see cref="StopPerformanceEvaluationRequest"/></param>
        /// <returns><see cref="StopPerformanceEvaluationResponse"/></returns>
        public Task<StopPerformanceEvaluationResponse> StopPerformanceEvaluation(StopPerformanceEvaluationRequest req)
        {
            return InternalRequestAsync<StopPerformanceEvaluationResponse>(req, "StopPerformanceEvaluation");
        }

        /// <summary>
        /// 停止性能评测接口
        /// </summary>
        /// <param name="req"><see cref="StopPerformanceEvaluationRequest"/></param>
        /// <returns><see cref="StopPerformanceEvaluationResponse"/></returns>
        public StopPerformanceEvaluationResponse StopPerformanceEvaluationSync(StopPerformanceEvaluationRequest req)
        {
            return InternalRequestAsync<StopPerformanceEvaluationResponse>(req, "StopPerformanceEvaluation")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 停止主观评测接口
        /// </summary>
        /// <param name="req"><see cref="StopSubjectiveEvaluationRequest"/></param>
        /// <returns><see cref="StopSubjectiveEvaluationResponse"/></returns>
        public Task<StopSubjectiveEvaluationResponse> StopSubjectiveEvaluation(StopSubjectiveEvaluationRequest req)
        {
            return InternalRequestAsync<StopSubjectiveEvaluationResponse>(req, "StopSubjectiveEvaluation");
        }

        /// <summary>
        /// 停止主观评测接口
        /// </summary>
        /// <param name="req"><see cref="StopSubjectiveEvaluationRequest"/></param>
        /// <returns><see cref="StopSubjectiveEvaluationResponse"/></returns>
        public StopSubjectiveEvaluationResponse StopSubjectiveEvaluationSync(StopSubjectiveEvaluationRequest req)
        {
            return InternalRequestAsync<StopSubjectiveEvaluationResponse>(req, "StopSubjectiveEvaluation")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 停止模型训练任务
        /// </summary>
        /// <param name="req"><see cref="StopTrainingTaskRequest"/></param>
        /// <returns><see cref="StopTrainingTaskResponse"/></returns>
        public Task<StopTrainingTaskResponse> StopTrainingTask(StopTrainingTaskRequest req)
        {
            return InternalRequestAsync<StopTrainingTaskResponse>(req, "StopTrainingTask");
        }

        /// <summary>
        /// 停止模型训练任务
        /// </summary>
        /// <param name="req"><see cref="StopTrainingTaskRequest"/></param>
        /// <returns><see cref="StopTrainingTaskResponse"/></returns>
        public StopTrainingTaskResponse StopTrainingTaskSync(StopTrainingTaskRequest req)
        {
            return InternalRequestAsync<StopTrainingTaskResponse>(req, "StopTrainingTask")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 对在线服务的回复进行打分
        /// </summary>
        /// <param name="req"><see cref="SubmitEvaluationScoreRequest"/></param>
        /// <returns><see cref="SubmitEvaluationScoreResponse"/></returns>
        public Task<SubmitEvaluationScoreResponse> SubmitEvaluationScore(SubmitEvaluationScoreRequest req)
        {
            return InternalRequestAsync<SubmitEvaluationScoreResponse>(req, "SubmitEvaluationScore");
        }

        /// <summary>
        /// 对在线服务的回复进行打分
        /// </summary>
        /// <param name="req"><see cref="SubmitEvaluationScoreRequest"/></param>
        /// <returns><see cref="SubmitEvaluationScoreResponse"/></returns>
        public SubmitEvaluationScoreResponse SubmitEvaluationScoreSync(SubmitEvaluationScoreRequest req)
        {
            return InternalRequestAsync<SubmitEvaluationScoreResponse>(req, "SubmitEvaluationScore")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 更新数据源
        /// </summary>
        /// <param name="req"><see cref="UpdateDataSourceRequest"/></param>
        /// <returns><see cref="UpdateDataSourceResponse"/></returns>
        public Task<UpdateDataSourceResponse> UpdateDataSource(UpdateDataSourceRequest req)
        {
            return InternalRequestAsync<UpdateDataSourceResponse>(req, "UpdateDataSource");
        }

        /// <summary>
        /// 更新数据源
        /// </summary>
        /// <param name="req"><see cref="UpdateDataSourceRequest"/></param>
        /// <returns><see cref="UpdateDataSourceResponse"/></returns>
        public UpdateDataSourceResponse UpdateDataSourceSync(UpdateDataSourceRequest req)
        {
            return InternalRequestAsync<UpdateDataSourceResponse>(req, "UpdateDataSource")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建挂载限制
        /// </summary>
        /// <param name="req"><see cref="UpdateMountLimitRequest"/></param>
        /// <returns><see cref="UpdateMountLimitResponse"/></returns>
        public Task<UpdateMountLimitResponse> UpdateMountLimit(UpdateMountLimitRequest req)
        {
            return InternalRequestAsync<UpdateMountLimitResponse>(req, "UpdateMountLimit");
        }

        /// <summary>
        /// 创建挂载限制
        /// </summary>
        /// <param name="req"><see cref="UpdateMountLimitRequest"/></param>
        /// <returns><see cref="UpdateMountLimitResponse"/></returns>
        public UpdateMountLimitResponse UpdateMountLimitSync(UpdateMountLimitRequest req)
        {
            return InternalRequestAsync<UpdateMountLimitResponse>(req, "UpdateMountLimit")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 更新子账号Linux用户信息
        /// </summary>
        /// <param name="req"><see cref="UpdateSubAccountLinuxUserInfoRequest"/></param>
        /// <returns><see cref="UpdateSubAccountLinuxUserInfoResponse"/></returns>
        public Task<UpdateSubAccountLinuxUserInfoResponse> UpdateSubAccountLinuxUserInfo(UpdateSubAccountLinuxUserInfoRequest req)
        {
            return InternalRequestAsync<UpdateSubAccountLinuxUserInfoResponse>(req, "UpdateSubAccountLinuxUserInfo");
        }

        /// <summary>
        /// 更新子账号Linux用户信息
        /// </summary>
        /// <param name="req"><see cref="UpdateSubAccountLinuxUserInfoRequest"/></param>
        /// <returns><see cref="UpdateSubAccountLinuxUserInfoResponse"/></returns>
        public UpdateSubAccountLinuxUserInfoResponse UpdateSubAccountLinuxUserInfoSync(UpdateSubAccountLinuxUserInfoRequest req)
        {
            return InternalRequestAsync<UpdateSubAccountLinuxUserInfoResponse>(req, "UpdateSubAccountLinuxUserInfo")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

    }
}
