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

namespace TencentCloud.Cls.V20201016
{

   using System.Threading.Tasks;
   using TencentCloud.Cls.V20201016.Models;

   public class ClsClient : TencentCloud.Common.AbstractClient{

       private const string endpoint = "cls.tencentcloudapi.com";
       private const string version = "2020-10-16";
       private const string sdkVersion = "SDK_NET_3.0.1551";

        /// <summary>
        /// Client constructor.
        /// </summary>
        /// <param name="credential">Credentials.</param>
        /// <param name="region">Region name, such as "ap-guangzhou".</param>
        public ClsClient(TencentCloud.Common.Credential credential, string region)
            : this(credential, region, new TencentCloud.Common.Profile.ClientProfile { Language = TencentCloud.Common.Profile.Language.ZH_CN })
        {

        }

        /// <summary>
        /// Client Constructor.
        /// </summary>
        /// <param name="credential">Credentials.</param>
        /// <param name="region">Region name, such as "ap-guangzhou".</param>
        /// <param name="profile">Client profiles.</param>
        public ClsClient(TencentCloud.Common.Credential credential, string region, TencentCloud.Common.Profile.ClientProfile profile)
            : base(endpoint, version, credential, region, profile)
        {
            SdkVersion = sdkVersion;
        }

        /// <summary>
        /// 用于添加机器组信息
        /// </summary>
        /// <param name="req"><see cref="AddMachineGroupInfoRequest"/></param>
        /// <returns><see cref="AddMachineGroupInfoResponse"/></returns>
        public Task<AddMachineGroupInfoResponse> AddMachineGroupInfo(AddMachineGroupInfoRequest req)
        {
            return InternalRequestAsync<AddMachineGroupInfoResponse>(req, "AddMachineGroupInfo");
        }

        /// <summary>
        /// 用于添加机器组信息
        /// </summary>
        /// <param name="req"><see cref="AddMachineGroupInfoRequest"/></param>
        /// <returns><see cref="AddMachineGroupInfoResponse"/></returns>
        public AddMachineGroupInfoResponse AddMachineGroupInfoSync(AddMachineGroupInfoRequest req)
        {
            return InternalRequestAsync<AddMachineGroupInfoResponse>(req, "AddMachineGroupInfo")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 应用采集配置到指定机器组
        /// </summary>
        /// <param name="req"><see cref="ApplyConfigToMachineGroupRequest"/></param>
        /// <returns><see cref="ApplyConfigToMachineGroupResponse"/></returns>
        public Task<ApplyConfigToMachineGroupResponse> ApplyConfigToMachineGroup(ApplyConfigToMachineGroupRequest req)
        {
            return InternalRequestAsync<ApplyConfigToMachineGroupResponse>(req, "ApplyConfigToMachineGroup");
        }

        /// <summary>
        /// 应用采集配置到指定机器组
        /// </summary>
        /// <param name="req"><see cref="ApplyConfigToMachineGroupRequest"/></param>
        /// <returns><see cref="ApplyConfigToMachineGroupResponse"/></returns>
        public ApplyConfigToMachineGroupResponse ApplyConfigToMachineGroupSync(ApplyConfigToMachineGroupRequest req)
        {
            return InternalRequestAsync<ApplyConfigToMachineGroupResponse>(req, "ApplyConfigToMachineGroup")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 取消重建索引任务
        /// </summary>
        /// <param name="req"><see cref="CancelRebuildIndexTaskRequest"/></param>
        /// <returns><see cref="CancelRebuildIndexTaskResponse"/></returns>
        public Task<CancelRebuildIndexTaskResponse> CancelRebuildIndexTask(CancelRebuildIndexTaskRequest req)
        {
            return InternalRequestAsync<CancelRebuildIndexTaskResponse>(req, "CancelRebuildIndexTask");
        }

        /// <summary>
        /// 取消重建索引任务
        /// </summary>
        /// <param name="req"><see cref="CancelRebuildIndexTaskRequest"/></param>
        /// <returns><see cref="CancelRebuildIndexTaskResponse"/></returns>
        public CancelRebuildIndexTaskResponse CancelRebuildIndexTaskSync(CancelRebuildIndexTaskRequest req)
        {
            return InternalRequestAsync<CancelRebuildIndexTaskResponse>(req, "CancelRebuildIndexTask")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 调用接口，发起一次对话请求。
        /// 本接口支持智能生成检索分析语句等日志服务AI功能。
        /// ⚠️注意：通过SSE流式调用此接口时，请务必设置请求域名（Endpoint）为 cls.ai.tencentcloudapi.com (VPC内网环境可配置 cls.ai.internal.tencentcloudapi.com）。
        /// </summary>
        /// <param name="req"><see cref="ChatCompletionsRequest"/></param>
        /// <returns><see cref="ChatCompletionsResponse"/></returns>
        public Task<ChatCompletionsResponse> ChatCompletions(ChatCompletionsRequest req)
        {
            return InternalRequestAsync<ChatCompletionsResponse>(req, "ChatCompletions");
        }

        /// <summary>
        /// 调用接口，发起一次对话请求。
        /// 本接口支持智能生成检索分析语句等日志服务AI功能。
        /// ⚠️注意：通过SSE流式调用此接口时，请务必设置请求域名（Endpoint）为 cls.ai.tencentcloudapi.com (VPC内网环境可配置 cls.ai.internal.tencentcloudapi.com）。
        /// </summary>
        /// <param name="req"><see cref="ChatCompletionsRequest"/></param>
        /// <returns><see cref="ChatCompletionsResponse"/></returns>
        public ChatCompletionsResponse ChatCompletionsSync(ChatCompletionsRequest req)
        {
            return InternalRequestAsync<ChatCompletionsResponse>(req, "ChatCompletions")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口用于数据加工DSL函数的语法校验。
        /// </summary>
        /// <param name="req"><see cref="CheckFunctionRequest"/></param>
        /// <returns><see cref="CheckFunctionResponse"/></returns>
        public Task<CheckFunctionResponse> CheckFunction(CheckFunctionRequest req)
        {
            return InternalRequestAsync<CheckFunctionResponse>(req, "CheckFunction");
        }

        /// <summary>
        /// 本接口用于数据加工DSL函数的语法校验。
        /// </summary>
        /// <param name="req"><see cref="CheckFunctionRequest"/></param>
        /// <returns><see cref="CheckFunctionResponse"/></returns>
        public CheckFunctionResponse CheckFunctionSync(CheckFunctionRequest req)
        {
            return InternalRequestAsync<CheckFunctionResponse>(req, "CheckFunction")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口用于校验Kafka服务集群是否可以正常访问
        /// </summary>
        /// <param name="req"><see cref="CheckRechargeKafkaServerRequest"/></param>
        /// <returns><see cref="CheckRechargeKafkaServerResponse"/></returns>
        public Task<CheckRechargeKafkaServerResponse> CheckRechargeKafkaServer(CheckRechargeKafkaServerRequest req)
        {
            return InternalRequestAsync<CheckRechargeKafkaServerResponse>(req, "CheckRechargeKafkaServer");
        }

        /// <summary>
        /// 本接口用于校验Kafka服务集群是否可以正常访问
        /// </summary>
        /// <param name="req"><see cref="CheckRechargeKafkaServerRequest"/></param>
        /// <returns><see cref="CheckRechargeKafkaServerResponse"/></returns>
        public CheckRechargeKafkaServerResponse CheckRechargeKafkaServerSync(CheckRechargeKafkaServerRequest req)
        {
            return InternalRequestAsync<CheckRechargeKafkaServerResponse>(req, "CheckRechargeKafkaServer")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 关闭Kafka协议消费
        /// </summary>
        /// <param name="req"><see cref="CloseKafkaConsumerRequest"/></param>
        /// <returns><see cref="CloseKafkaConsumerResponse"/></returns>
        public Task<CloseKafkaConsumerResponse> CloseKafkaConsumer(CloseKafkaConsumerRequest req)
        {
            return InternalRequestAsync<CloseKafkaConsumerResponse>(req, "CloseKafkaConsumer");
        }

        /// <summary>
        /// 关闭Kafka协议消费
        /// </summary>
        /// <param name="req"><see cref="CloseKafkaConsumerRequest"/></param>
        /// <returns><see cref="CloseKafkaConsumerResponse"/></returns>
        public CloseKafkaConsumerResponse CloseKafkaConsumerSync(CloseKafkaConsumerRequest req)
        {
            return InternalRequestAsync<CloseKafkaConsumerResponse>(req, "CloseKafkaConsumer")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 提交消费点位
        /// </summary>
        /// <param name="req"><see cref="CommitConsumerOffsetsRequest"/></param>
        /// <returns><see cref="CommitConsumerOffsetsResponse"/></returns>
        public Task<CommitConsumerOffsetsResponse> CommitConsumerOffsets(CommitConsumerOffsetsRequest req)
        {
            return InternalRequestAsync<CommitConsumerOffsetsResponse>(req, "CommitConsumerOffsets");
        }

        /// <summary>
        /// 提交消费点位
        /// </summary>
        /// <param name="req"><see cref="CommitConsumerOffsetsRequest"/></param>
        /// <returns><see cref="CommitConsumerOffsetsResponse"/></returns>
        public CommitConsumerOffsetsResponse CommitConsumerOffsetsSync(CommitConsumerOffsetsRequest req)
        {
            return InternalRequestAsync<CommitConsumerOffsetsResponse>(req, "CommitConsumerOffsets")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口用于创建Agent应用
        /// </summary>
        /// <param name="req"><see cref="CreateAgentApplicationRequest"/></param>
        /// <returns><see cref="CreateAgentApplicationResponse"/></returns>
        public Task<CreateAgentApplicationResponse> CreateAgentApplication(CreateAgentApplicationRequest req)
        {
            return InternalRequestAsync<CreateAgentApplicationResponse>(req, "CreateAgentApplication");
        }

        /// <summary>
        /// 本接口用于创建Agent应用
        /// </summary>
        /// <param name="req"><see cref="CreateAgentApplicationRequest"/></param>
        /// <returns><see cref="CreateAgentApplicationResponse"/></returns>
        public CreateAgentApplicationResponse CreateAgentApplicationSync(CreateAgentApplicationRequest req)
        {
            return InternalRequestAsync<CreateAgentApplicationResponse>(req, "CreateAgentApplication")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口用于创建告警策略。
        /// </summary>
        /// <param name="req"><see cref="CreateAlarmRequest"/></param>
        /// <returns><see cref="CreateAlarmResponse"/></returns>
        public Task<CreateAlarmResponse> CreateAlarm(CreateAlarmRequest req)
        {
            return InternalRequestAsync<CreateAlarmResponse>(req, "CreateAlarm");
        }

        /// <summary>
        /// 本接口用于创建告警策略。
        /// </summary>
        /// <param name="req"><see cref="CreateAlarmRequest"/></param>
        /// <returns><see cref="CreateAlarmResponse"/></returns>
        public CreateAlarmResponse CreateAlarmSync(CreateAlarmRequest req)
        {
            return InternalRequestAsync<CreateAlarmResponse>(req, "CreateAlarm")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 该接口用于创建通知渠道组，提供两种配置模式，二选一：
        /// 1，简易模式，提供最基本的通知渠道功能。需填写如下参数：
        /// - Type
        /// - NoticeReceivers
        /// - WebCallbacks
        /// 
        /// 2，高级模式，在简易模式基础上，支持设定规则，为不同类型的告警分别设定通知渠道，并支持告警升级功能。需填写如下参数：
        /// - NoticeRules
        /// </summary>
        /// <param name="req"><see cref="CreateAlarmNoticeRequest"/></param>
        /// <returns><see cref="CreateAlarmNoticeResponse"/></returns>
        public Task<CreateAlarmNoticeResponse> CreateAlarmNotice(CreateAlarmNoticeRequest req)
        {
            return InternalRequestAsync<CreateAlarmNoticeResponse>(req, "CreateAlarmNotice");
        }

        /// <summary>
        /// 该接口用于创建通知渠道组，提供两种配置模式，二选一：
        /// 1，简易模式，提供最基本的通知渠道功能。需填写如下参数：
        /// - Type
        /// - NoticeReceivers
        /// - WebCallbacks
        /// 
        /// 2，高级模式，在简易模式基础上，支持设定规则，为不同类型的告警分别设定通知渠道，并支持告警升级功能。需填写如下参数：
        /// - NoticeRules
        /// </summary>
        /// <param name="req"><see cref="CreateAlarmNoticeRequest"/></param>
        /// <returns><see cref="CreateAlarmNoticeResponse"/></returns>
        public CreateAlarmNoticeResponse CreateAlarmNoticeSync(CreateAlarmNoticeRequest req)
        {
            return InternalRequestAsync<CreateAlarmNoticeResponse>(req, "CreateAlarmNotice")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 该接口用于创建告警屏蔽规则。
        /// </summary>
        /// <param name="req"><see cref="CreateAlarmShieldRequest"/></param>
        /// <returns><see cref="CreateAlarmShieldResponse"/></returns>
        public Task<CreateAlarmShieldResponse> CreateAlarmShield(CreateAlarmShieldRequest req)
        {
            return InternalRequestAsync<CreateAlarmShieldResponse>(req, "CreateAlarmShield");
        }

        /// <summary>
        /// 该接口用于创建告警屏蔽规则。
        /// </summary>
        /// <param name="req"><see cref="CreateAlarmShieldRequest"/></param>
        /// <returns><see cref="CreateAlarmShieldResponse"/></returns>
        public CreateAlarmShieldResponse CreateAlarmShieldSync(CreateAlarmShieldRequest req)
        {
            return InternalRequestAsync<CreateAlarmShieldResponse>(req, "CreateAlarmShield")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口用于创建API Key
        /// </summary>
        /// <param name="req"><see cref="CreateApiKeyRequest"/></param>
        /// <returns><see cref="CreateApiKeyResponse"/></returns>
        public Task<CreateApiKeyResponse> CreateApiKey(CreateApiKeyRequest req)
        {
            return InternalRequestAsync<CreateApiKeyResponse>(req, "CreateApiKey");
        }

        /// <summary>
        /// 本接口用于创建API Key
        /// </summary>
        /// <param name="req"><see cref="CreateApiKeyRequest"/></param>
        /// <returns><see cref="CreateApiKeyResponse"/></returns>
        public CreateApiKeyResponse CreateApiKeySync(CreateApiKeyRequest req)
        {
            return InternalRequestAsync<CreateApiKeyResponse>(req, "CreateApiKey")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 新建CLS投递任务
        /// </summary>
        /// <param name="req"><see cref="CreateCLSDeliverTaskRequest"/></param>
        /// <returns><see cref="CreateCLSDeliverTaskResponse"/></returns>
        public Task<CreateCLSDeliverTaskResponse> CreateCLSDeliverTask(CreateCLSDeliverTaskRequest req)
        {
            return InternalRequestAsync<CreateCLSDeliverTaskResponse>(req, "CreateCLSDeliverTask");
        }

        /// <summary>
        /// 新建CLS投递任务
        /// </summary>
        /// <param name="req"><see cref="CreateCLSDeliverTaskRequest"/></param>
        /// <returns><see cref="CreateCLSDeliverTaskResponse"/></returns>
        public CreateCLSDeliverTaskResponse CreateCLSDeliverTaskSync(CreateCLSDeliverTaskRequest req)
        {
            return InternalRequestAsync<CreateCLSDeliverTaskResponse>(req, "CreateCLSDeliverTask")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 内部云产品接入使用相关接口
        /// </summary>
        /// <param name="req"><see cref="CreateCloudProductLogCollectionRequest"/></param>
        /// <returns><see cref="CreateCloudProductLogCollectionResponse"/></returns>
        public Task<CreateCloudProductLogCollectionResponse> CreateCloudProductLogCollection(CreateCloudProductLogCollectionRequest req)
        {
            return InternalRequestAsync<CreateCloudProductLogCollectionResponse>(req, "CreateCloudProductLogCollection");
        }

        /// <summary>
        /// 内部云产品接入使用相关接口
        /// </summary>
        /// <param name="req"><see cref="CreateCloudProductLogCollectionRequest"/></param>
        /// <returns><see cref="CreateCloudProductLogCollectionResponse"/></returns>
        public CreateCloudProductLogCollectionResponse CreateCloudProductLogCollectionSync(CreateCloudProductLogCollectionRequest req)
        {
            return InternalRequestAsync<CreateCloudProductLogCollectionResponse>(req, "CreateCloudProductLogCollection")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建采集规则配置
        /// </summary>
        /// <param name="req"><see cref="CreateConfigRequest"/></param>
        /// <returns><see cref="CreateConfigResponse"/></returns>
        public Task<CreateConfigResponse> CreateConfig(CreateConfigRequest req)
        {
            return InternalRequestAsync<CreateConfigResponse>(req, "CreateConfig");
        }

        /// <summary>
        /// 创建采集规则配置
        /// </summary>
        /// <param name="req"><see cref="CreateConfigRequest"/></param>
        /// <returns><see cref="CreateConfigResponse"/></returns>
        public CreateConfigResponse CreateConfigSync(CreateConfigRequest req)
        {
            return InternalRequestAsync<CreateConfigResponse>(req, "CreateConfig")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口用于创建特殊采集配置任务，特殊采集配置应用于自建K8S环境的采集Agent
        /// </summary>
        /// <param name="req"><see cref="CreateConfigExtraRequest"/></param>
        /// <returns><see cref="CreateConfigExtraResponse"/></returns>
        public Task<CreateConfigExtraResponse> CreateConfigExtra(CreateConfigExtraRequest req)
        {
            return InternalRequestAsync<CreateConfigExtraResponse>(req, "CreateConfigExtra");
        }

        /// <summary>
        /// 本接口用于创建特殊采集配置任务，特殊采集配置应用于自建K8S环境的采集Agent
        /// </summary>
        /// <param name="req"><see cref="CreateConfigExtraRequest"/></param>
        /// <returns><see cref="CreateConfigExtraResponse"/></returns>
        public CreateConfigExtraResponse CreateConfigExtraSync(CreateConfigExtraRequest req)
        {
            return InternalRequestAsync<CreateConfigExtraResponse>(req, "CreateConfigExtra")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口用于创建DataSight控制台
        /// </summary>
        /// <param name="req"><see cref="CreateConsoleRequest"/></param>
        /// <returns><see cref="CreateConsoleResponse"/></returns>
        public Task<CreateConsoleResponse> CreateConsole(CreateConsoleRequest req)
        {
            return InternalRequestAsync<CreateConsoleResponse>(req, "CreateConsole");
        }

        /// <summary>
        /// 本接口用于创建DataSight控制台
        /// </summary>
        /// <param name="req"><see cref="CreateConsoleRequest"/></param>
        /// <returns><see cref="CreateConsoleResponse"/></returns>
        public CreateConsoleResponse CreateConsoleSync(CreateConsoleRequest req)
        {
            return InternalRequestAsync<CreateConsoleResponse>(req, "CreateConsole")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建控制台分享
        /// </summary>
        /// <param name="req"><see cref="CreateConsoleSharingRequest"/></param>
        /// <returns><see cref="CreateConsoleSharingResponse"/></returns>
        public Task<CreateConsoleSharingResponse> CreateConsoleSharing(CreateConsoleSharingRequest req)
        {
            return InternalRequestAsync<CreateConsoleSharingResponse>(req, "CreateConsoleSharing");
        }

        /// <summary>
        /// 创建控制台分享
        /// </summary>
        /// <param name="req"><see cref="CreateConsoleSharingRequest"/></param>
        /// <returns><see cref="CreateConsoleSharingResponse"/></returns>
        public CreateConsoleSharingResponse CreateConsoleSharingSync(CreateConsoleSharingRequest req)
        {
            return InternalRequestAsync<CreateConsoleSharingResponse>(req, "CreateConsoleSharing")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口用于创建投递CKafka任务
        /// </summary>
        /// <param name="req"><see cref="CreateConsumerRequest"/></param>
        /// <returns><see cref="CreateConsumerResponse"/></returns>
        public Task<CreateConsumerResponse> CreateConsumer(CreateConsumerRequest req)
        {
            return InternalRequestAsync<CreateConsumerResponse>(req, "CreateConsumer");
        }

        /// <summary>
        /// 本接口用于创建投递CKafka任务
        /// </summary>
        /// <param name="req"><see cref="CreateConsumerRequest"/></param>
        /// <returns><see cref="CreateConsumerResponse"/></returns>
        public CreateConsumerResponse CreateConsumerSync(CreateConsumerRequest req)
        {
            return InternalRequestAsync<CreateConsumerResponse>(req, "CreateConsumer")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 消费组心跳
        /// </summary>
        /// <param name="req"><see cref="CreateConsumerGroupRequest"/></param>
        /// <returns><see cref="CreateConsumerGroupResponse"/></returns>
        public Task<CreateConsumerGroupResponse> CreateConsumerGroup(CreateConsumerGroupRequest req)
        {
            return InternalRequestAsync<CreateConsumerGroupResponse>(req, "CreateConsumerGroup");
        }

        /// <summary>
        /// 消费组心跳
        /// </summary>
        /// <param name="req"><see cref="CreateConsumerGroupRequest"/></param>
        /// <returns><see cref="CreateConsumerGroupResponse"/></returns>
        public CreateConsumerGroupResponse CreateConsumerGroupSync(CreateConsumerGroupRequest req)
        {
            return InternalRequestAsync<CreateConsumerGroupResponse>(req, "CreateConsumerGroup")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口用于创建cos导入任务
        /// </summary>
        /// <param name="req"><see cref="CreateCosRechargeRequest"/></param>
        /// <returns><see cref="CreateCosRechargeResponse"/></returns>
        public Task<CreateCosRechargeResponse> CreateCosRecharge(CreateCosRechargeRequest req)
        {
            return InternalRequestAsync<CreateCosRechargeResponse>(req, "CreateCosRecharge");
        }

        /// <summary>
        /// 本接口用于创建cos导入任务
        /// </summary>
        /// <param name="req"><see cref="CreateCosRechargeRequest"/></param>
        /// <returns><see cref="CreateCosRechargeResponse"/></returns>
        public CreateCosRechargeResponse CreateCosRechargeSync(CreateCosRechargeRequest req)
        {
            return InternalRequestAsync<CreateCosRechargeResponse>(req, "CreateCosRecharge")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口用于创建仪表盘
        /// </summary>
        /// <param name="req"><see cref="CreateDashboardRequest"/></param>
        /// <returns><see cref="CreateDashboardResponse"/></returns>
        public Task<CreateDashboardResponse> CreateDashboard(CreateDashboardRequest req)
        {
            return InternalRequestAsync<CreateDashboardResponse>(req, "CreateDashboard");
        }

        /// <summary>
        /// 本接口用于创建仪表盘
        /// </summary>
        /// <param name="req"><see cref="CreateDashboardRequest"/></param>
        /// <returns><see cref="CreateDashboardResponse"/></returns>
        public CreateDashboardResponse CreateDashboardSync(CreateDashboardRequest req)
        {
            return InternalRequestAsync<CreateDashboardResponse>(req, "CreateDashboard")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 此接口用于创建仪表盘订阅
        /// </summary>
        /// <param name="req"><see cref="CreateDashboardSubscribeRequest"/></param>
        /// <returns><see cref="CreateDashboardSubscribeResponse"/></returns>
        public Task<CreateDashboardSubscribeResponse> CreateDashboardSubscribe(CreateDashboardSubscribeRequest req)
        {
            return InternalRequestAsync<CreateDashboardSubscribeResponse>(req, "CreateDashboardSubscribe");
        }

        /// <summary>
        /// 此接口用于创建仪表盘订阅
        /// </summary>
        /// <param name="req"><see cref="CreateDashboardSubscribeRequest"/></param>
        /// <returns><see cref="CreateDashboardSubscribeResponse"/></returns>
        public CreateDashboardSubscribeResponse CreateDashboardSubscribeSync(CreateDashboardSubscribeRequest req)
        {
            return InternalRequestAsync<CreateDashboardSubscribeResponse>(req, "CreateDashboardSubscribe")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口用于创建数据加工任务。
        /// </summary>
        /// <param name="req"><see cref="CreateDataTransformRequest"/></param>
        /// <returns><see cref="CreateDataTransformResponse"/></returns>
        public Task<CreateDataTransformResponse> CreateDataTransform(CreateDataTransformRequest req)
        {
            return InternalRequestAsync<CreateDataTransformResponse>(req, "CreateDataTransform");
        }

        /// <summary>
        /// 本接口用于创建数据加工任务。
        /// </summary>
        /// <param name="req"><see cref="CreateDataTransformRequest"/></param>
        /// <returns><see cref="CreateDataTransformResponse"/></returns>
        public CreateDataTransformResponse CreateDataTransformSync(CreateDataTransformRequest req)
        {
            return InternalRequestAsync<CreateDataTransformResponse>(req, "CreateDataTransform")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口用于创建投递SCF任务
        /// </summary>
        /// <param name="req"><see cref="CreateDeliverCloudFunctionRequest"/></param>
        /// <returns><see cref="CreateDeliverCloudFunctionResponse"/></returns>
        public Task<CreateDeliverCloudFunctionResponse> CreateDeliverCloudFunction(CreateDeliverCloudFunctionRequest req)
        {
            return InternalRequestAsync<CreateDeliverCloudFunctionResponse>(req, "CreateDeliverCloudFunction");
        }

        /// <summary>
        /// 本接口用于创建投递SCF任务
        /// </summary>
        /// <param name="req"><see cref="CreateDeliverCloudFunctionRequest"/></param>
        /// <returns><see cref="CreateDeliverCloudFunctionResponse"/></returns>
        public CreateDeliverCloudFunctionResponse CreateDeliverCloudFunctionSync(CreateDeliverCloudFunctionRequest req)
        {
            return InternalRequestAsync<CreateDeliverCloudFunctionResponse>(req, "CreateDeliverCloudFunction")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建DLC投递任务
        /// </summary>
        /// <param name="req"><see cref="CreateDlcDeliverRequest"/></param>
        /// <returns><see cref="CreateDlcDeliverResponse"/></returns>
        public Task<CreateDlcDeliverResponse> CreateDlcDeliver(CreateDlcDeliverRequest req)
        {
            return InternalRequestAsync<CreateDlcDeliverResponse>(req, "CreateDlcDeliver");
        }

        /// <summary>
        /// 创建DLC投递任务
        /// </summary>
        /// <param name="req"><see cref="CreateDlcDeliverRequest"/></param>
        /// <returns><see cref="CreateDlcDeliverResponse"/></returns>
        public CreateDlcDeliverResponse CreateDlcDeliverSync(CreateDlcDeliverRequest req)
        {
            return InternalRequestAsync<CreateDlcDeliverResponse>(req, "CreateDlcDeliver")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建es导入配置
        /// </summary>
        /// <param name="req"><see cref="CreateEsRechargeRequest"/></param>
        /// <returns><see cref="CreateEsRechargeResponse"/></returns>
        public Task<CreateEsRechargeResponse> CreateEsRecharge(CreateEsRechargeRequest req)
        {
            return InternalRequestAsync<CreateEsRechargeResponse>(req, "CreateEsRecharge");
        }

        /// <summary>
        /// 创建es导入配置
        /// </summary>
        /// <param name="req"><see cref="CreateEsRechargeRequest"/></param>
        /// <returns><see cref="CreateEsRechargeResponse"/></returns>
        public CreateEsRechargeResponse CreateEsRechargeSync(CreateEsRechargeRequest req)
        {
            return InternalRequestAsync<CreateEsRechargeResponse>(req, "CreateEsRecharge")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口仅创建下载任务。任务返回的下载地址，请用户调用[DescribeExports](https://cloud.tencent.com/document/product/614/56449)查看任务列表，其中有下载地址CosPath参数。
        /// </summary>
        /// <param name="req"><see cref="CreateExportRequest"/></param>
        /// <returns><see cref="CreateExportResponse"/></returns>
        public Task<CreateExportResponse> CreateExport(CreateExportRequest req)
        {
            return InternalRequestAsync<CreateExportResponse>(req, "CreateExport");
        }

        /// <summary>
        /// 本接口仅创建下载任务。任务返回的下载地址，请用户调用[DescribeExports](https://cloud.tencent.com/document/product/614/56449)查看任务列表，其中有下载地址CosPath参数。
        /// </summary>
        /// <param name="req"><see cref="CreateExportRequest"/></param>
        /// <returns><see cref="CreateExportResponse"/></returns>
        public CreateExportResponse CreateExportSync(CreateExportRequest req)
        {
            return InternalRequestAsync<CreateExportResponse>(req, "CreateExport")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建主机指标采集配置
        /// </summary>
        /// <param name="req"><see cref="CreateHostMetricConfigRequest"/></param>
        /// <returns><see cref="CreateHostMetricConfigResponse"/></returns>
        public Task<CreateHostMetricConfigResponse> CreateHostMetricConfig(CreateHostMetricConfigRequest req)
        {
            return InternalRequestAsync<CreateHostMetricConfigResponse>(req, "CreateHostMetricConfig");
        }

        /// <summary>
        /// 创建主机指标采集配置
        /// </summary>
        /// <param name="req"><see cref="CreateHostMetricConfigRequest"/></param>
        /// <returns><see cref="CreateHostMetricConfigResponse"/></returns>
        public CreateHostMetricConfigResponse CreateHostMetricConfigSync(CreateHostMetricConfigRequest req)
        {
            return InternalRequestAsync<CreateHostMetricConfigResponse>(req, "CreateHostMetricConfig")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口用于创建索引
        /// </summary>
        /// <param name="req"><see cref="CreateIndexRequest"/></param>
        /// <returns><see cref="CreateIndexResponse"/></returns>
        public Task<CreateIndexResponse> CreateIndex(CreateIndexRequest req)
        {
            return InternalRequestAsync<CreateIndexResponse>(req, "CreateIndex");
        }

        /// <summary>
        /// 本接口用于创建索引
        /// </summary>
        /// <param name="req"><see cref="CreateIndexRequest"/></param>
        /// <returns><see cref="CreateIndexResponse"/></returns>
        public CreateIndexResponse CreateIndexSync(CreateIndexRequest req)
        {
            return InternalRequestAsync<CreateIndexResponse>(req, "CreateIndex")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口用于创建Kafka数据订阅任务
        /// </summary>
        /// <param name="req"><see cref="CreateKafkaRechargeRequest"/></param>
        /// <returns><see cref="CreateKafkaRechargeResponse"/></returns>
        public Task<CreateKafkaRechargeResponse> CreateKafkaRecharge(CreateKafkaRechargeRequest req)
        {
            return InternalRequestAsync<CreateKafkaRechargeResponse>(req, "CreateKafkaRecharge");
        }

        /// <summary>
        /// 本接口用于创建Kafka数据订阅任务
        /// </summary>
        /// <param name="req"><see cref="CreateKafkaRechargeRequest"/></param>
        /// <returns><see cref="CreateKafkaRechargeResponse"/></returns>
        public CreateKafkaRechargeResponse CreateKafkaRechargeSync(CreateKafkaRechargeRequest req)
        {
            return InternalRequestAsync<CreateKafkaRechargeResponse>(req, "CreateKafkaRecharge")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口用于创建日志集，返回新创建的日志集的 ID。
        /// </summary>
        /// <param name="req"><see cref="CreateLogsetRequest"/></param>
        /// <returns><see cref="CreateLogsetResponse"/></returns>
        public Task<CreateLogsetResponse> CreateLogset(CreateLogsetRequest req)
        {
            return InternalRequestAsync<CreateLogsetResponse>(req, "CreateLogset");
        }

        /// <summary>
        /// 本接口用于创建日志集，返回新创建的日志集的 ID。
        /// </summary>
        /// <param name="req"><see cref="CreateLogsetRequest"/></param>
        /// <returns><see cref="CreateLogsetResponse"/></returns>
        public CreateLogsetResponse CreateLogsetSync(CreateLogsetRequest req)
        {
            return InternalRequestAsync<CreateLogsetResponse>(req, "CreateLogset")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建机器组
        /// </summary>
        /// <param name="req"><see cref="CreateMachineGroupRequest"/></param>
        /// <returns><see cref="CreateMachineGroupResponse"/></returns>
        public Task<CreateMachineGroupResponse> CreateMachineGroup(CreateMachineGroupRequest req)
        {
            return InternalRequestAsync<CreateMachineGroupResponse>(req, "CreateMachineGroup");
        }

        /// <summary>
        /// 创建机器组
        /// </summary>
        /// <param name="req"><see cref="CreateMachineGroupRequest"/></param>
        /// <returns><see cref="CreateMachineGroupResponse"/></returns>
        public CreateMachineGroupResponse CreateMachineGroupSync(CreateMachineGroupRequest req)
        {
            return InternalRequestAsync<CreateMachineGroupResponse>(req, "CreateMachineGroup")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建指标采集配置
        /// </summary>
        /// <param name="req"><see cref="CreateMetricConfigRequest"/></param>
        /// <returns><see cref="CreateMetricConfigResponse"/></returns>
        public Task<CreateMetricConfigResponse> CreateMetricConfig(CreateMetricConfigRequest req)
        {
            return InternalRequestAsync<CreateMetricConfigResponse>(req, "CreateMetricConfig");
        }

        /// <summary>
        /// 创建指标采集配置
        /// </summary>
        /// <param name="req"><see cref="CreateMetricConfigRequest"/></param>
        /// <returns><see cref="CreateMetricConfigResponse"/></returns>
        public CreateMetricConfigResponse CreateMetricConfigSync(CreateMetricConfigRequest req)
        {
            return InternalRequestAsync<CreateMetricConfigResponse>(req, "CreateMetricConfig")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建指标订阅配置
        /// </summary>
        /// <param name="req"><see cref="CreateMetricSubscribeRequest"/></param>
        /// <returns><see cref="CreateMetricSubscribeResponse"/></returns>
        public Task<CreateMetricSubscribeResponse> CreateMetricSubscribe(CreateMetricSubscribeRequest req)
        {
            return InternalRequestAsync<CreateMetricSubscribeResponse>(req, "CreateMetricSubscribe");
        }

        /// <summary>
        /// 创建指标订阅配置
        /// </summary>
        /// <param name="req"><see cref="CreateMetricSubscribeRequest"/></param>
        /// <returns><see cref="CreateMetricSubscribeResponse"/></returns>
        public CreateMetricSubscribeResponse CreateMetricSubscribeSync(CreateMetricSubscribeRequest req)
        {
            return InternalRequestAsync<CreateMetricSubscribeResponse>(req, "CreateMetricSubscribe")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建网络应用
        /// </summary>
        /// <param name="req"><see cref="CreateNetworkApplicationRequest"/></param>
        /// <returns><see cref="CreateNetworkApplicationResponse"/></returns>
        public Task<CreateNetworkApplicationResponse> CreateNetworkApplication(CreateNetworkApplicationRequest req)
        {
            return InternalRequestAsync<CreateNetworkApplicationResponse>(req, "CreateNetworkApplication");
        }

        /// <summary>
        /// 创建网络应用
        /// </summary>
        /// <param name="req"><see cref="CreateNetworkApplicationRequest"/></param>
        /// <returns><see cref="CreateNetworkApplicationResponse"/></returns>
        public CreateNetworkApplicationResponse CreateNetworkApplicationSync(CreateNetworkApplicationRequest req)
        {
            return InternalRequestAsync<CreateNetworkApplicationResponse>(req, "CreateNetworkApplication")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 该接口用于创建通知内容。
        /// </summary>
        /// <param name="req"><see cref="CreateNoticeContentRequest"/></param>
        /// <returns><see cref="CreateNoticeContentResponse"/></returns>
        public Task<CreateNoticeContentResponse> CreateNoticeContent(CreateNoticeContentRequest req)
        {
            return InternalRequestAsync<CreateNoticeContentResponse>(req, "CreateNoticeContent");
        }

        /// <summary>
        /// 该接口用于创建通知内容。
        /// </summary>
        /// <param name="req"><see cref="CreateNoticeContentRequest"/></param>
        /// <returns><see cref="CreateNoticeContentResponse"/></returns>
        public CreateNoticeContentResponse CreateNoticeContentSync(CreateNoticeContentRequest req)
        {
            return InternalRequestAsync<CreateNoticeContentResponse>(req, "CreateNoticeContent")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建重建索引任务
        /// 注意：
        /// - 单个日志主题同时仅允许运行一个重建索引任务，单个日志主题最多同时拥有10个重建索引任务记录，需删除不再需要的任务记录后才能新建索引任务。
        /// - 同一时间范围内的日志，仅允许重建一次索引，需删除之前的任务记录后才能再次重建。
        /// - 删除重建索引任务记录将恢复重建索引前的索引数据。
        /// - 所选时间范围对应日志写流量不能超出5TB。
        /// - 重建索引时间范围以日志时间为准，日志上传时间与重建索引时间范围有超过1小时的偏差时（例如16:00上传了一条02:00的日志到 CLS，重建00:00～12:00的日志索引）不会被重建且后续无法进行检索。新上报一条日志到已经被重建的日志时间范围时，也不会被重建且后续无法进行检索。
        /// </summary>
        /// <param name="req"><see cref="CreateRebuildIndexTaskRequest"/></param>
        /// <returns><see cref="CreateRebuildIndexTaskResponse"/></returns>
        public Task<CreateRebuildIndexTaskResponse> CreateRebuildIndexTask(CreateRebuildIndexTaskRequest req)
        {
            return InternalRequestAsync<CreateRebuildIndexTaskResponse>(req, "CreateRebuildIndexTask");
        }

        /// <summary>
        /// 创建重建索引任务
        /// 注意：
        /// - 单个日志主题同时仅允许运行一个重建索引任务，单个日志主题最多同时拥有10个重建索引任务记录，需删除不再需要的任务记录后才能新建索引任务。
        /// - 同一时间范围内的日志，仅允许重建一次索引，需删除之前的任务记录后才能再次重建。
        /// - 删除重建索引任务记录将恢复重建索引前的索引数据。
        /// - 所选时间范围对应日志写流量不能超出5TB。
        /// - 重建索引时间范围以日志时间为准，日志上传时间与重建索引时间范围有超过1小时的偏差时（例如16:00上传了一条02:00的日志到 CLS，重建00:00～12:00的日志索引）不会被重建且后续无法进行检索。新上报一条日志到已经被重建的日志时间范围时，也不会被重建且后续无法进行检索。
        /// </summary>
        /// <param name="req"><see cref="CreateRebuildIndexTaskRequest"/></param>
        /// <returns><see cref="CreateRebuildIndexTaskResponse"/></returns>
        public CreateRebuildIndexTaskResponse CreateRebuildIndexTaskSync(CreateRebuildIndexTaskRequest req)
        {
            return InternalRequestAsync<CreateRebuildIndexTaskResponse>(req, "CreateRebuildIndexTask")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建指标预聚合任务
        /// </summary>
        /// <param name="req"><see cref="CreateRecordingRuleTaskRequest"/></param>
        /// <returns><see cref="CreateRecordingRuleTaskResponse"/></returns>
        public Task<CreateRecordingRuleTaskResponse> CreateRecordingRuleTask(CreateRecordingRuleTaskRequest req)
        {
            return InternalRequestAsync<CreateRecordingRuleTaskResponse>(req, "CreateRecordingRuleTask");
        }

        /// <summary>
        /// 创建指标预聚合任务
        /// </summary>
        /// <param name="req"><see cref="CreateRecordingRuleTaskRequest"/></param>
        /// <returns><see cref="CreateRecordingRuleTaskResponse"/></returns>
        public CreateRecordingRuleTaskResponse CreateRecordingRuleTaskSync(CreateRecordingRuleTaskRequest req)
        {
            return InternalRequestAsync<CreateRecordingRuleTaskResponse>(req, "CreateRecordingRuleTask")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 通过yaml文件创建指标预聚合任务
        /// </summary>
        /// <param name="req"><see cref="CreateRecordingRuleYamlTaskRequest"/></param>
        /// <returns><see cref="CreateRecordingRuleYamlTaskResponse"/></returns>
        public Task<CreateRecordingRuleYamlTaskResponse> CreateRecordingRuleYamlTask(CreateRecordingRuleYamlTaskRequest req)
        {
            return InternalRequestAsync<CreateRecordingRuleYamlTaskResponse>(req, "CreateRecordingRuleYamlTask");
        }

        /// <summary>
        /// 通过yaml文件创建指标预聚合任务
        /// </summary>
        /// <param name="req"><see cref="CreateRecordingRuleYamlTaskRequest"/></param>
        /// <returns><see cref="CreateRecordingRuleYamlTaskResponse"/></returns>
        public CreateRecordingRuleYamlTaskResponse CreateRecordingRuleYamlTaskSync(CreateRecordingRuleYamlTaskRequest req)
        {
            return InternalRequestAsync<CreateRecordingRuleYamlTaskResponse>(req, "CreateRecordingRuleYamlTask")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建remote write投递任务
        /// </summary>
        /// <param name="req"><see cref="CreateRemoteWriteTaskRequest"/></param>
        /// <returns><see cref="CreateRemoteWriteTaskResponse"/></returns>
        public Task<CreateRemoteWriteTaskResponse> CreateRemoteWriteTask(CreateRemoteWriteTaskRequest req)
        {
            return InternalRequestAsync<CreateRemoteWriteTaskResponse>(req, "CreateRemoteWriteTask");
        }

        /// <summary>
        /// 创建remote write投递任务
        /// </summary>
        /// <param name="req"><see cref="CreateRemoteWriteTaskRequest"/></param>
        /// <returns><see cref="CreateRemoteWriteTaskResponse"/></returns>
        public CreateRemoteWriteTaskResponse CreateRemoteWriteTaskSync(CreateRemoteWriteTaskRequest req)
        {
            return InternalRequestAsync<CreateRemoteWriteTaskResponse>(req, "CreateRemoteWriteTask")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建工作区。
        /// </summary>
        /// <param name="req"><see cref="CreateResourceGraphRequest"/></param>
        /// <returns><see cref="CreateResourceGraphResponse"/></returns>
        public Task<CreateResourceGraphResponse> CreateResourceGraph(CreateResourceGraphRequest req)
        {
            return InternalRequestAsync<CreateResourceGraphResponse>(req, "CreateResourceGraph");
        }

        /// <summary>
        /// 创建工作区。
        /// </summary>
        /// <param name="req"><see cref="CreateResourceGraphRequest"/></param>
        /// <returns><see cref="CreateResourceGraphResponse"/></returns>
        public CreateResourceGraphResponse CreateResourceGraphSync(CreateResourceGraphRequest req)
        {
            return InternalRequestAsync<CreateResourceGraphResponse>(req, "CreateResourceGraph")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 接入指定云产品。EBPF 类产品需提供 EBPFCollectRule，API 类产品仅需 Product。
        /// </summary>
        /// <param name="req"><see cref="CreateResourceGraphProductIngestTaskRequest"/></param>
        /// <returns><see cref="CreateResourceGraphProductIngestTaskResponse"/></returns>
        public Task<CreateResourceGraphProductIngestTaskResponse> CreateResourceGraphProductIngestTask(CreateResourceGraphProductIngestTaskRequest req)
        {
            return InternalRequestAsync<CreateResourceGraphProductIngestTaskResponse>(req, "CreateResourceGraphProductIngestTask");
        }

        /// <summary>
        /// 接入指定云产品。EBPF 类产品需提供 EBPFCollectRule，API 类产品仅需 Product。
        /// </summary>
        /// <param name="req"><see cref="CreateResourceGraphProductIngestTaskRequest"/></param>
        /// <returns><see cref="CreateResourceGraphProductIngestTaskResponse"/></returns>
        public CreateResourceGraphProductIngestTaskResponse CreateResourceGraphProductIngestTaskSync(CreateResourceGraphProductIngestTaskRequest req)
        {
            return InternalRequestAsync<CreateResourceGraphProductIngestTaskResponse>(req, "CreateResourceGraphProductIngestTask")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口用于创建aws导入任务
        /// </summary>
        /// <param name="req"><see cref="CreateS3RechargeRequest"/></param>
        /// <returns><see cref="CreateS3RechargeResponse"/></returns>
        public Task<CreateS3RechargeResponse> CreateS3Recharge(CreateS3RechargeRequest req)
        {
            return InternalRequestAsync<CreateS3RechargeResponse>(req, "CreateS3Recharge");
        }

        /// <summary>
        /// 本接口用于创建aws导入任务
        /// </summary>
        /// <param name="req"><see cref="CreateS3RechargeRequest"/></param>
        /// <returns><see cref="CreateS3RechargeResponse"/></returns>
        public CreateS3RechargeResponse CreateS3RechargeSync(CreateS3RechargeRequest req)
        {
            return InternalRequestAsync<CreateS3RechargeResponse>(req, "CreateS3Recharge")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口用于创建定时SQL分析任务
        /// </summary>
        /// <param name="req"><see cref="CreateScheduledSqlRequest"/></param>
        /// <returns><see cref="CreateScheduledSqlResponse"/></returns>
        public Task<CreateScheduledSqlResponse> CreateScheduledSql(CreateScheduledSqlRequest req)
        {
            return InternalRequestAsync<CreateScheduledSqlResponse>(req, "CreateScheduledSql");
        }

        /// <summary>
        /// 本接口用于创建定时SQL分析任务
        /// </summary>
        /// <param name="req"><see cref="CreateScheduledSqlRequest"/></param>
        /// <returns><see cref="CreateScheduledSqlResponse"/></returns>
        public CreateScheduledSqlResponse CreateScheduledSqlSync(CreateScheduledSqlRequest req)
        {
            return InternalRequestAsync<CreateScheduledSqlResponse>(req, "CreateScheduledSql")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 新建查询视图
        /// </summary>
        /// <param name="req"><see cref="CreateSearchViewRequest"/></param>
        /// <returns><see cref="CreateSearchViewResponse"/></returns>
        public Task<CreateSearchViewResponse> CreateSearchView(CreateSearchViewRequest req)
        {
            return InternalRequestAsync<CreateSearchViewResponse>(req, "CreateSearchView");
        }

        /// <summary>
        /// 新建查询视图
        /// </summary>
        /// <param name="req"><see cref="CreateSearchViewRequest"/></param>
        /// <returns><see cref="CreateSearchViewResponse"/></returns>
        public CreateSearchViewResponse CreateSearchViewSync(CreateSearchViewRequest req)
        {
            return InternalRequestAsync<CreateSearchViewResponse>(req, "CreateSearchView")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 新建投递到COS的任务，【！！！注意】使用此接口，需要检查是否配置了投递COS的角色和权限。如果没有配置，请参考文档投递权限查看和配置https://cloud.tencent.com/document/product/614/71623。
        /// </summary>
        /// <param name="req"><see cref="CreateShipperRequest"/></param>
        /// <returns><see cref="CreateShipperResponse"/></returns>
        public Task<CreateShipperResponse> CreateShipper(CreateShipperRequest req)
        {
            return InternalRequestAsync<CreateShipperResponse>(req, "CreateShipper");
        }

        /// <summary>
        /// 新建投递到COS的任务，【！！！注意】使用此接口，需要检查是否配置了投递COS的角色和权限。如果没有配置，请参考文档投递权限查看和配置https://cloud.tencent.com/document/product/614/71623。
        /// </summary>
        /// <param name="req"><see cref="CreateShipperRequest"/></param>
        /// <returns><see cref="CreateShipperResponse"/></returns>
        public CreateShipperResponse CreateShipperSync(CreateShipperRequest req)
        {
            return InternalRequestAsync<CreateShipperResponse>(req, "CreateShipper")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建Splunk投递任务
        /// </summary>
        /// <param name="req"><see cref="CreateSplunkDeliverRequest"/></param>
        /// <returns><see cref="CreateSplunkDeliverResponse"/></returns>
        public Task<CreateSplunkDeliverResponse> CreateSplunkDeliver(CreateSplunkDeliverRequest req)
        {
            return InternalRequestAsync<CreateSplunkDeliverResponse>(req, "CreateSplunkDeliver");
        }

        /// <summary>
        /// 创建Splunk投递任务
        /// </summary>
        /// <param name="req"><see cref="CreateSplunkDeliverRequest"/></param>
        /// <returns><see cref="CreateSplunkDeliverResponse"/></returns>
        public CreateSplunkDeliverResponse CreateSplunkDeliverSync(CreateSplunkDeliverRequest req)
        {
            return InternalRequestAsync<CreateSplunkDeliverResponse>(req, "CreateSplunkDeliver")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口用于创建日志或指标主题。
        /// </summary>
        /// <param name="req"><see cref="CreateTopicRequest"/></param>
        /// <returns><see cref="CreateTopicResponse"/></returns>
        public Task<CreateTopicResponse> CreateTopic(CreateTopicRequest req)
        {
            return InternalRequestAsync<CreateTopicResponse>(req, "CreateTopic");
        }

        /// <summary>
        /// 本接口用于创建日志或指标主题。
        /// </summary>
        /// <param name="req"><see cref="CreateTopicRequest"/></param>
        /// <returns><see cref="CreateTopicResponse"/></returns>
        public CreateTopicResponse CreateTopicSync(CreateTopicRequest req)
        {
            return InternalRequestAsync<CreateTopicResponse>(req, "CreateTopic")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 该接口用于创建告警渠道回调配置。
        /// </summary>
        /// <param name="req"><see cref="CreateWebCallbackRequest"/></param>
        /// <returns><see cref="CreateWebCallbackResponse"/></returns>
        public Task<CreateWebCallbackResponse> CreateWebCallback(CreateWebCallbackRequest req)
        {
            return InternalRequestAsync<CreateWebCallbackResponse>(req, "CreateWebCallback");
        }

        /// <summary>
        /// 该接口用于创建告警渠道回调配置。
        /// </summary>
        /// <param name="req"><see cref="CreateWebCallbackRequest"/></param>
        /// <returns><see cref="CreateWebCallbackResponse"/></returns>
        public CreateWebCallbackResponse CreateWebCallbackSync(CreateWebCallbackRequest req)
        {
            return InternalRequestAsync<CreateWebCallbackResponse>(req, "CreateWebCallback")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口用于删除Agent应用
        /// </summary>
        /// <param name="req"><see cref="DeleteAgentApplicationRequest"/></param>
        /// <returns><see cref="DeleteAgentApplicationResponse"/></returns>
        public Task<DeleteAgentApplicationResponse> DeleteAgentApplication(DeleteAgentApplicationRequest req)
        {
            return InternalRequestAsync<DeleteAgentApplicationResponse>(req, "DeleteAgentApplication");
        }

        /// <summary>
        /// 本接口用于删除Agent应用
        /// </summary>
        /// <param name="req"><see cref="DeleteAgentApplicationRequest"/></param>
        /// <returns><see cref="DeleteAgentApplicationResponse"/></returns>
        public DeleteAgentApplicationResponse DeleteAgentApplicationSync(DeleteAgentApplicationRequest req)
        {
            return InternalRequestAsync<DeleteAgentApplicationResponse>(req, "DeleteAgentApplication")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口用于删除告警策略。
        /// </summary>
        /// <param name="req"><see cref="DeleteAlarmRequest"/></param>
        /// <returns><see cref="DeleteAlarmResponse"/></returns>
        public Task<DeleteAlarmResponse> DeleteAlarm(DeleteAlarmRequest req)
        {
            return InternalRequestAsync<DeleteAlarmResponse>(req, "DeleteAlarm");
        }

        /// <summary>
        /// 本接口用于删除告警策略。
        /// </summary>
        /// <param name="req"><see cref="DeleteAlarmRequest"/></param>
        /// <returns><see cref="DeleteAlarmResponse"/></returns>
        public DeleteAlarmResponse DeleteAlarmSync(DeleteAlarmRequest req)
        {
            return InternalRequestAsync<DeleteAlarmResponse>(req, "DeleteAlarm")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 该接口用于删除通知渠道组
        /// </summary>
        /// <param name="req"><see cref="DeleteAlarmNoticeRequest"/></param>
        /// <returns><see cref="DeleteAlarmNoticeResponse"/></returns>
        public Task<DeleteAlarmNoticeResponse> DeleteAlarmNotice(DeleteAlarmNoticeRequest req)
        {
            return InternalRequestAsync<DeleteAlarmNoticeResponse>(req, "DeleteAlarmNotice");
        }

        /// <summary>
        /// 该接口用于删除通知渠道组
        /// </summary>
        /// <param name="req"><see cref="DeleteAlarmNoticeRequest"/></param>
        /// <returns><see cref="DeleteAlarmNoticeResponse"/></returns>
        public DeleteAlarmNoticeResponse DeleteAlarmNoticeSync(DeleteAlarmNoticeRequest req)
        {
            return InternalRequestAsync<DeleteAlarmNoticeResponse>(req, "DeleteAlarmNotice")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 该接口用于删除告警屏蔽规则。当告警屏蔽规则在生效中或者是在失效中，无法被删除
        /// </summary>
        /// <param name="req"><see cref="DeleteAlarmShieldRequest"/></param>
        /// <returns><see cref="DeleteAlarmShieldResponse"/></returns>
        public Task<DeleteAlarmShieldResponse> DeleteAlarmShield(DeleteAlarmShieldRequest req)
        {
            return InternalRequestAsync<DeleteAlarmShieldResponse>(req, "DeleteAlarmShield");
        }

        /// <summary>
        /// 该接口用于删除告警屏蔽规则。当告警屏蔽规则在生效中或者是在失效中，无法被删除
        /// </summary>
        /// <param name="req"><see cref="DeleteAlarmShieldRequest"/></param>
        /// <returns><see cref="DeleteAlarmShieldResponse"/></returns>
        public DeleteAlarmShieldResponse DeleteAlarmShieldSync(DeleteAlarmShieldRequest req)
        {
            return InternalRequestAsync<DeleteAlarmShieldResponse>(req, "DeleteAlarmShield")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口用于删除API Key
        /// </summary>
        /// <param name="req"><see cref="DeleteApiKeyRequest"/></param>
        /// <returns><see cref="DeleteApiKeyResponse"/></returns>
        public Task<DeleteApiKeyResponse> DeleteApiKey(DeleteApiKeyRequest req)
        {
            return InternalRequestAsync<DeleteApiKeyResponse>(req, "DeleteApiKey");
        }

        /// <summary>
        /// 本接口用于删除API Key
        /// </summary>
        /// <param name="req"><see cref="DeleteApiKeyRequest"/></param>
        /// <returns><see cref="DeleteApiKeyResponse"/></returns>
        public DeleteApiKeyResponse DeleteApiKeySync(DeleteApiKeyRequest req)
        {
            return InternalRequestAsync<DeleteApiKeyResponse>(req, "DeleteApiKey")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除CLS投递任务
        /// </summary>
        /// <param name="req"><see cref="DeleteCLSDeliverTaskRequest"/></param>
        /// <returns><see cref="DeleteCLSDeliverTaskResponse"/></returns>
        public Task<DeleteCLSDeliverTaskResponse> DeleteCLSDeliverTask(DeleteCLSDeliverTaskRequest req)
        {
            return InternalRequestAsync<DeleteCLSDeliverTaskResponse>(req, "DeleteCLSDeliverTask");
        }

        /// <summary>
        /// 删除CLS投递任务
        /// </summary>
        /// <param name="req"><see cref="DeleteCLSDeliverTaskRequest"/></param>
        /// <returns><see cref="DeleteCLSDeliverTaskResponse"/></returns>
        public DeleteCLSDeliverTaskResponse DeleteCLSDeliverTaskSync(DeleteCLSDeliverTaskRequest req)
        {
            return InternalRequestAsync<DeleteCLSDeliverTaskResponse>(req, "DeleteCLSDeliverTask")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 内部云产品接入使用相关接口
        /// </summary>
        /// <param name="req"><see cref="DeleteCloudProductLogCollectionRequest"/></param>
        /// <returns><see cref="DeleteCloudProductLogCollectionResponse"/></returns>
        public Task<DeleteCloudProductLogCollectionResponse> DeleteCloudProductLogCollection(DeleteCloudProductLogCollectionRequest req)
        {
            return InternalRequestAsync<DeleteCloudProductLogCollectionResponse>(req, "DeleteCloudProductLogCollection");
        }

        /// <summary>
        /// 内部云产品接入使用相关接口
        /// </summary>
        /// <param name="req"><see cref="DeleteCloudProductLogCollectionRequest"/></param>
        /// <returns><see cref="DeleteCloudProductLogCollectionResponse"/></returns>
        public DeleteCloudProductLogCollectionResponse DeleteCloudProductLogCollectionSync(DeleteCloudProductLogCollectionRequest req)
        {
            return InternalRequestAsync<DeleteCloudProductLogCollectionResponse>(req, "DeleteCloudProductLogCollection")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除采集规则配置
        /// </summary>
        /// <param name="req"><see cref="DeleteConfigRequest"/></param>
        /// <returns><see cref="DeleteConfigResponse"/></returns>
        public Task<DeleteConfigResponse> DeleteConfig(DeleteConfigRequest req)
        {
            return InternalRequestAsync<DeleteConfigResponse>(req, "DeleteConfig");
        }

        /// <summary>
        /// 删除采集规则配置
        /// </summary>
        /// <param name="req"><see cref="DeleteConfigRequest"/></param>
        /// <returns><see cref="DeleteConfigResponse"/></returns>
        public DeleteConfigResponse DeleteConfigSync(DeleteConfigRequest req)
        {
            return InternalRequestAsync<DeleteConfigResponse>(req, "DeleteConfig")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口用于删除特殊采集规则配置，特殊采集配置应用于自建K8S环境的采集Agent
        /// </summary>
        /// <param name="req"><see cref="DeleteConfigExtraRequest"/></param>
        /// <returns><see cref="DeleteConfigExtraResponse"/></returns>
        public Task<DeleteConfigExtraResponse> DeleteConfigExtra(DeleteConfigExtraRequest req)
        {
            return InternalRequestAsync<DeleteConfigExtraResponse>(req, "DeleteConfigExtra");
        }

        /// <summary>
        /// 本接口用于删除特殊采集规则配置，特殊采集配置应用于自建K8S环境的采集Agent
        /// </summary>
        /// <param name="req"><see cref="DeleteConfigExtraRequest"/></param>
        /// <returns><see cref="DeleteConfigExtraResponse"/></returns>
        public DeleteConfigExtraResponse DeleteConfigExtraSync(DeleteConfigExtraRequest req)
        {
            return InternalRequestAsync<DeleteConfigExtraResponse>(req, "DeleteConfigExtra")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除应用到机器组的采集配置
        /// </summary>
        /// <param name="req"><see cref="DeleteConfigFromMachineGroupRequest"/></param>
        /// <returns><see cref="DeleteConfigFromMachineGroupResponse"/></returns>
        public Task<DeleteConfigFromMachineGroupResponse> DeleteConfigFromMachineGroup(DeleteConfigFromMachineGroupRequest req)
        {
            return InternalRequestAsync<DeleteConfigFromMachineGroupResponse>(req, "DeleteConfigFromMachineGroup");
        }

        /// <summary>
        /// 删除应用到机器组的采集配置
        /// </summary>
        /// <param name="req"><see cref="DeleteConfigFromMachineGroupRequest"/></param>
        /// <returns><see cref="DeleteConfigFromMachineGroupResponse"/></returns>
        public DeleteConfigFromMachineGroupResponse DeleteConfigFromMachineGroupSync(DeleteConfigFromMachineGroupRequest req)
        {
            return InternalRequestAsync<DeleteConfigFromMachineGroupResponse>(req, "DeleteConfigFromMachineGroup")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口用于删除DataSight控制台
        /// </summary>
        /// <param name="req"><see cref="DeleteConsoleRequest"/></param>
        /// <returns><see cref="DeleteConsoleResponse"/></returns>
        public Task<DeleteConsoleResponse> DeleteConsole(DeleteConsoleRequest req)
        {
            return InternalRequestAsync<DeleteConsoleResponse>(req, "DeleteConsole");
        }

        /// <summary>
        /// 本接口用于删除DataSight控制台
        /// </summary>
        /// <param name="req"><see cref="DeleteConsoleRequest"/></param>
        /// <returns><see cref="DeleteConsoleResponse"/></returns>
        public DeleteConsoleResponse DeleteConsoleSync(DeleteConsoleRequest req)
        {
            return InternalRequestAsync<DeleteConsoleResponse>(req, "DeleteConsole")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除控制台分享
        /// </summary>
        /// <param name="req"><see cref="DeleteConsoleSharingRequest"/></param>
        /// <returns><see cref="DeleteConsoleSharingResponse"/></returns>
        public Task<DeleteConsoleSharingResponse> DeleteConsoleSharing(DeleteConsoleSharingRequest req)
        {
            return InternalRequestAsync<DeleteConsoleSharingResponse>(req, "DeleteConsoleSharing");
        }

        /// <summary>
        /// 删除控制台分享
        /// </summary>
        /// <param name="req"><see cref="DeleteConsoleSharingRequest"/></param>
        /// <returns><see cref="DeleteConsoleSharingResponse"/></returns>
        public DeleteConsoleSharingResponse DeleteConsoleSharingSync(DeleteConsoleSharingRequest req)
        {
            return InternalRequestAsync<DeleteConsoleSharingResponse>(req, "DeleteConsoleSharing")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除投递Ckafka任务
        /// </summary>
        /// <param name="req"><see cref="DeleteConsumerRequest"/></param>
        /// <returns><see cref="DeleteConsumerResponse"/></returns>
        public Task<DeleteConsumerResponse> DeleteConsumer(DeleteConsumerRequest req)
        {
            return InternalRequestAsync<DeleteConsumerResponse>(req, "DeleteConsumer");
        }

        /// <summary>
        /// 删除投递Ckafka任务
        /// </summary>
        /// <param name="req"><see cref="DeleteConsumerRequest"/></param>
        /// <returns><see cref="DeleteConsumerResponse"/></returns>
        public DeleteConsumerResponse DeleteConsumerSync(DeleteConsumerRequest req)
        {
            return InternalRequestAsync<DeleteConsumerResponse>(req, "DeleteConsumer")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除消费组
        /// </summary>
        /// <param name="req"><see cref="DeleteConsumerGroupRequest"/></param>
        /// <returns><see cref="DeleteConsumerGroupResponse"/></returns>
        public Task<DeleteConsumerGroupResponse> DeleteConsumerGroup(DeleteConsumerGroupRequest req)
        {
            return InternalRequestAsync<DeleteConsumerGroupResponse>(req, "DeleteConsumerGroup");
        }

        /// <summary>
        /// 删除消费组
        /// </summary>
        /// <param name="req"><see cref="DeleteConsumerGroupRequest"/></param>
        /// <returns><see cref="DeleteConsumerGroupResponse"/></returns>
        public DeleteConsumerGroupResponse DeleteConsumerGroupSync(DeleteConsumerGroupRequest req)
        {
            return InternalRequestAsync<DeleteConsumerGroupResponse>(req, "DeleteConsumerGroup")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口用于删除cos导入任务
        /// </summary>
        /// <param name="req"><see cref="DeleteCosRechargeRequest"/></param>
        /// <returns><see cref="DeleteCosRechargeResponse"/></returns>
        public Task<DeleteCosRechargeResponse> DeleteCosRecharge(DeleteCosRechargeRequest req)
        {
            return InternalRequestAsync<DeleteCosRechargeResponse>(req, "DeleteCosRecharge");
        }

        /// <summary>
        /// 本接口用于删除cos导入任务
        /// </summary>
        /// <param name="req"><see cref="DeleteCosRechargeRequest"/></param>
        /// <returns><see cref="DeleteCosRechargeResponse"/></returns>
        public DeleteCosRechargeResponse DeleteCosRechargeSync(DeleteCosRechargeRequest req)
        {
            return InternalRequestAsync<DeleteCosRechargeResponse>(req, "DeleteCosRecharge")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口用于删除仪表盘
        /// </summary>
        /// <param name="req"><see cref="DeleteDashboardRequest"/></param>
        /// <returns><see cref="DeleteDashboardResponse"/></returns>
        public Task<DeleteDashboardResponse> DeleteDashboard(DeleteDashboardRequest req)
        {
            return InternalRequestAsync<DeleteDashboardResponse>(req, "DeleteDashboard");
        }

        /// <summary>
        /// 本接口用于删除仪表盘
        /// </summary>
        /// <param name="req"><see cref="DeleteDashboardRequest"/></param>
        /// <returns><see cref="DeleteDashboardResponse"/></returns>
        public DeleteDashboardResponse DeleteDashboardSync(DeleteDashboardRequest req)
        {
            return InternalRequestAsync<DeleteDashboardResponse>(req, "DeleteDashboard")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 此接口用于删除仪表盘订阅
        /// </summary>
        /// <param name="req"><see cref="DeleteDashboardSubscribeRequest"/></param>
        /// <returns><see cref="DeleteDashboardSubscribeResponse"/></returns>
        public Task<DeleteDashboardSubscribeResponse> DeleteDashboardSubscribe(DeleteDashboardSubscribeRequest req)
        {
            return InternalRequestAsync<DeleteDashboardSubscribeResponse>(req, "DeleteDashboardSubscribe");
        }

        /// <summary>
        /// 此接口用于删除仪表盘订阅
        /// </summary>
        /// <param name="req"><see cref="DeleteDashboardSubscribeRequest"/></param>
        /// <returns><see cref="DeleteDashboardSubscribeResponse"/></returns>
        public DeleteDashboardSubscribeResponse DeleteDashboardSubscribeSync(DeleteDashboardSubscribeRequest req)
        {
            return InternalRequestAsync<DeleteDashboardSubscribeResponse>(req, "DeleteDashboardSubscribe")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口用于删除数据加工任务
        /// </summary>
        /// <param name="req"><see cref="DeleteDataTransformRequest"/></param>
        /// <returns><see cref="DeleteDataTransformResponse"/></returns>
        public Task<DeleteDataTransformResponse> DeleteDataTransform(DeleteDataTransformRequest req)
        {
            return InternalRequestAsync<DeleteDataTransformResponse>(req, "DeleteDataTransform");
        }

        /// <summary>
        /// 本接口用于删除数据加工任务
        /// </summary>
        /// <param name="req"><see cref="DeleteDataTransformRequest"/></param>
        /// <returns><see cref="DeleteDataTransformResponse"/></returns>
        public DeleteDataTransformResponse DeleteDataTransformSync(DeleteDataTransformRequest req)
        {
            return InternalRequestAsync<DeleteDataTransformResponse>(req, "DeleteDataTransform")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除DLC投递任务
        /// </summary>
        /// <param name="req"><see cref="DeleteDlcDeliverRequest"/></param>
        /// <returns><see cref="DeleteDlcDeliverResponse"/></returns>
        public Task<DeleteDlcDeliverResponse> DeleteDlcDeliver(DeleteDlcDeliverRequest req)
        {
            return InternalRequestAsync<DeleteDlcDeliverResponse>(req, "DeleteDlcDeliver");
        }

        /// <summary>
        /// 删除DLC投递任务
        /// </summary>
        /// <param name="req"><see cref="DeleteDlcDeliverRequest"/></param>
        /// <returns><see cref="DeleteDlcDeliverResponse"/></returns>
        public DeleteDlcDeliverResponse DeleteDlcDeliverSync(DeleteDlcDeliverRequest req)
        {
            return InternalRequestAsync<DeleteDlcDeliverResponse>(req, "DeleteDlcDeliver")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除es导入配置
        /// </summary>
        /// <param name="req"><see cref="DeleteEsRechargeRequest"/></param>
        /// <returns><see cref="DeleteEsRechargeResponse"/></returns>
        public Task<DeleteEsRechargeResponse> DeleteEsRecharge(DeleteEsRechargeRequest req)
        {
            return InternalRequestAsync<DeleteEsRechargeResponse>(req, "DeleteEsRecharge");
        }

        /// <summary>
        /// 删除es导入配置
        /// </summary>
        /// <param name="req"><see cref="DeleteEsRechargeRequest"/></param>
        /// <returns><see cref="DeleteEsRechargeResponse"/></returns>
        public DeleteEsRechargeResponse DeleteEsRechargeSync(DeleteEsRechargeRequest req)
        {
            return InternalRequestAsync<DeleteEsRechargeResponse>(req, "DeleteEsRecharge")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口用于删除日志下载任务
        /// </summary>
        /// <param name="req"><see cref="DeleteExportRequest"/></param>
        /// <returns><see cref="DeleteExportResponse"/></returns>
        public Task<DeleteExportResponse> DeleteExport(DeleteExportRequest req)
        {
            return InternalRequestAsync<DeleteExportResponse>(req, "DeleteExport");
        }

        /// <summary>
        /// 本接口用于删除日志下载任务
        /// </summary>
        /// <param name="req"><see cref="DeleteExportRequest"/></param>
        /// <returns><see cref="DeleteExportResponse"/></returns>
        public DeleteExportResponse DeleteExportSync(DeleteExportRequest req)
        {
            return InternalRequestAsync<DeleteExportResponse>(req, "DeleteExport")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除主机指标采集配置
        /// </summary>
        /// <param name="req"><see cref="DeleteHostMetricConfigRequest"/></param>
        /// <returns><see cref="DeleteHostMetricConfigResponse"/></returns>
        public Task<DeleteHostMetricConfigResponse> DeleteHostMetricConfig(DeleteHostMetricConfigRequest req)
        {
            return InternalRequestAsync<DeleteHostMetricConfigResponse>(req, "DeleteHostMetricConfig");
        }

        /// <summary>
        /// 删除主机指标采集配置
        /// </summary>
        /// <param name="req"><see cref="DeleteHostMetricConfigRequest"/></param>
        /// <returns><see cref="DeleteHostMetricConfigResponse"/></returns>
        public DeleteHostMetricConfigResponse DeleteHostMetricConfigSync(DeleteHostMetricConfigRequest req)
        {
            return InternalRequestAsync<DeleteHostMetricConfigResponse>(req, "DeleteHostMetricConfig")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口用于删除日志主题的索引配置，删除索引配置后将无法检索和查询采集到的日志。
        /// </summary>
        /// <param name="req"><see cref="DeleteIndexRequest"/></param>
        /// <returns><see cref="DeleteIndexResponse"/></returns>
        public Task<DeleteIndexResponse> DeleteIndex(DeleteIndexRequest req)
        {
            return InternalRequestAsync<DeleteIndexResponse>(req, "DeleteIndex");
        }

        /// <summary>
        /// 本接口用于删除日志主题的索引配置，删除索引配置后将无法检索和查询采集到的日志。
        /// </summary>
        /// <param name="req"><see cref="DeleteIndexRequest"/></param>
        /// <returns><see cref="DeleteIndexResponse"/></returns>
        public DeleteIndexResponse DeleteIndexSync(DeleteIndexRequest req)
        {
            return InternalRequestAsync<DeleteIndexResponse>(req, "DeleteIndex")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口用于删除Kafka数据订阅任务
        /// </summary>
        /// <param name="req"><see cref="DeleteKafkaRechargeRequest"/></param>
        /// <returns><see cref="DeleteKafkaRechargeResponse"/></returns>
        public Task<DeleteKafkaRechargeResponse> DeleteKafkaRecharge(DeleteKafkaRechargeRequest req)
        {
            return InternalRequestAsync<DeleteKafkaRechargeResponse>(req, "DeleteKafkaRecharge");
        }

        /// <summary>
        /// 本接口用于删除Kafka数据订阅任务
        /// </summary>
        /// <param name="req"><see cref="DeleteKafkaRechargeRequest"/></param>
        /// <returns><see cref="DeleteKafkaRechargeResponse"/></returns>
        public DeleteKafkaRechargeResponse DeleteKafkaRechargeSync(DeleteKafkaRechargeRequest req)
        {
            return InternalRequestAsync<DeleteKafkaRechargeResponse>(req, "DeleteKafkaRecharge")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改日志信息
        /// </summary>
        /// <param name="req"><see cref="DeleteLogRequest"/></param>
        /// <returns><see cref="DeleteLogResponse"/></returns>
        public Task<DeleteLogResponse> DeleteLog(DeleteLogRequest req)
        {
            return InternalRequestAsync<DeleteLogResponse>(req, "DeleteLog");
        }

        /// <summary>
        /// 修改日志信息
        /// </summary>
        /// <param name="req"><see cref="DeleteLogRequest"/></param>
        /// <returns><see cref="DeleteLogResponse"/></returns>
        public DeleteLogResponse DeleteLogSync(DeleteLogRequest req)
        {
            return InternalRequestAsync<DeleteLogResponse>(req, "DeleteLog")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口用于删除日志集。
        /// </summary>
        /// <param name="req"><see cref="DeleteLogsetRequest"/></param>
        /// <returns><see cref="DeleteLogsetResponse"/></returns>
        public Task<DeleteLogsetResponse> DeleteLogset(DeleteLogsetRequest req)
        {
            return InternalRequestAsync<DeleteLogsetResponse>(req, "DeleteLogset");
        }

        /// <summary>
        /// 本接口用于删除日志集。
        /// </summary>
        /// <param name="req"><see cref="DeleteLogsetRequest"/></param>
        /// <returns><see cref="DeleteLogsetResponse"/></returns>
        public DeleteLogsetResponse DeleteLogsetSync(DeleteLogsetRequest req)
        {
            return InternalRequestAsync<DeleteLogsetResponse>(req, "DeleteLogset")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除机器组
        /// </summary>
        /// <param name="req"><see cref="DeleteMachineGroupRequest"/></param>
        /// <returns><see cref="DeleteMachineGroupResponse"/></returns>
        public Task<DeleteMachineGroupResponse> DeleteMachineGroup(DeleteMachineGroupRequest req)
        {
            return InternalRequestAsync<DeleteMachineGroupResponse>(req, "DeleteMachineGroup");
        }

        /// <summary>
        /// 删除机器组
        /// </summary>
        /// <param name="req"><see cref="DeleteMachineGroupRequest"/></param>
        /// <returns><see cref="DeleteMachineGroupResponse"/></returns>
        public DeleteMachineGroupResponse DeleteMachineGroupSync(DeleteMachineGroupRequest req)
        {
            return InternalRequestAsync<DeleteMachineGroupResponse>(req, "DeleteMachineGroup")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 用于删除机器组信息
        /// </summary>
        /// <param name="req"><see cref="DeleteMachineGroupInfoRequest"/></param>
        /// <returns><see cref="DeleteMachineGroupInfoResponse"/></returns>
        public Task<DeleteMachineGroupInfoResponse> DeleteMachineGroupInfo(DeleteMachineGroupInfoRequest req)
        {
            return InternalRequestAsync<DeleteMachineGroupInfoResponse>(req, "DeleteMachineGroupInfo");
        }

        /// <summary>
        /// 用于删除机器组信息
        /// </summary>
        /// <param name="req"><see cref="DeleteMachineGroupInfoRequest"/></param>
        /// <returns><see cref="DeleteMachineGroupInfoResponse"/></returns>
        public DeleteMachineGroupInfoResponse DeleteMachineGroupInfoSync(DeleteMachineGroupInfoRequest req)
        {
            return InternalRequestAsync<DeleteMachineGroupInfoResponse>(req, "DeleteMachineGroupInfo")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除指标采集配置
        /// </summary>
        /// <param name="req"><see cref="DeleteMetricConfigRequest"/></param>
        /// <returns><see cref="DeleteMetricConfigResponse"/></returns>
        public Task<DeleteMetricConfigResponse> DeleteMetricConfig(DeleteMetricConfigRequest req)
        {
            return InternalRequestAsync<DeleteMetricConfigResponse>(req, "DeleteMetricConfig");
        }

        /// <summary>
        /// 删除指标采集配置
        /// </summary>
        /// <param name="req"><see cref="DeleteMetricConfigRequest"/></param>
        /// <returns><see cref="DeleteMetricConfigResponse"/></returns>
        public DeleteMetricConfigResponse DeleteMetricConfigSync(DeleteMetricConfigRequest req)
        {
            return InternalRequestAsync<DeleteMetricConfigResponse>(req, "DeleteMetricConfig")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除指标订阅配置
        /// </summary>
        /// <param name="req"><see cref="DeleteMetricSubscribeRequest"/></param>
        /// <returns><see cref="DeleteMetricSubscribeResponse"/></returns>
        public Task<DeleteMetricSubscribeResponse> DeleteMetricSubscribe(DeleteMetricSubscribeRequest req)
        {
            return InternalRequestAsync<DeleteMetricSubscribeResponse>(req, "DeleteMetricSubscribe");
        }

        /// <summary>
        /// 删除指标订阅配置
        /// </summary>
        /// <param name="req"><see cref="DeleteMetricSubscribeRequest"/></param>
        /// <returns><see cref="DeleteMetricSubscribeResponse"/></returns>
        public DeleteMetricSubscribeResponse DeleteMetricSubscribeSync(DeleteMetricSubscribeRequest req)
        {
            return InternalRequestAsync<DeleteMetricSubscribeResponse>(req, "DeleteMetricSubscribe")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除网络应用
        /// </summary>
        /// <param name="req"><see cref="DeleteNetworkApplicationRequest"/></param>
        /// <returns><see cref="DeleteNetworkApplicationResponse"/></returns>
        public Task<DeleteNetworkApplicationResponse> DeleteNetworkApplication(DeleteNetworkApplicationRequest req)
        {
            return InternalRequestAsync<DeleteNetworkApplicationResponse>(req, "DeleteNetworkApplication");
        }

        /// <summary>
        /// 删除网络应用
        /// </summary>
        /// <param name="req"><see cref="DeleteNetworkApplicationRequest"/></param>
        /// <returns><see cref="DeleteNetworkApplicationResponse"/></returns>
        public DeleteNetworkApplicationResponse DeleteNetworkApplicationSync(DeleteNetworkApplicationRequest req)
        {
            return InternalRequestAsync<DeleteNetworkApplicationResponse>(req, "DeleteNetworkApplication")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 该接口用于删除通知内容配置
        /// </summary>
        /// <param name="req"><see cref="DeleteNoticeContentRequest"/></param>
        /// <returns><see cref="DeleteNoticeContentResponse"/></returns>
        public Task<DeleteNoticeContentResponse> DeleteNoticeContent(DeleteNoticeContentRequest req)
        {
            return InternalRequestAsync<DeleteNoticeContentResponse>(req, "DeleteNoticeContent");
        }

        /// <summary>
        /// 该接口用于删除通知内容配置
        /// </summary>
        /// <param name="req"><see cref="DeleteNoticeContentRequest"/></param>
        /// <returns><see cref="DeleteNoticeContentResponse"/></returns>
        public DeleteNoticeContentResponse DeleteNoticeContentSync(DeleteNoticeContentRequest req)
        {
            return InternalRequestAsync<DeleteNoticeContentResponse>(req, "DeleteNoticeContent")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口用于删除预聚合分析任务
        /// </summary>
        /// <param name="req"><see cref="DeleteRecordingRuleTaskRequest"/></param>
        /// <returns><see cref="DeleteRecordingRuleTaskResponse"/></returns>
        public Task<DeleteRecordingRuleTaskResponse> DeleteRecordingRuleTask(DeleteRecordingRuleTaskRequest req)
        {
            return InternalRequestAsync<DeleteRecordingRuleTaskResponse>(req, "DeleteRecordingRuleTask");
        }

        /// <summary>
        /// 本接口用于删除预聚合分析任务
        /// </summary>
        /// <param name="req"><see cref="DeleteRecordingRuleTaskRequest"/></param>
        /// <returns><see cref="DeleteRecordingRuleTaskResponse"/></returns>
        public DeleteRecordingRuleTaskResponse DeleteRecordingRuleTaskSync(DeleteRecordingRuleTaskRequest req)
        {
            return InternalRequestAsync<DeleteRecordingRuleTaskResponse>(req, "DeleteRecordingRuleTask")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口用于删除yaml预聚合任务
        /// </summary>
        /// <param name="req"><see cref="DeleteRecordingRuleYamlTaskRequest"/></param>
        /// <returns><see cref="DeleteRecordingRuleYamlTaskResponse"/></returns>
        public Task<DeleteRecordingRuleYamlTaskResponse> DeleteRecordingRuleYamlTask(DeleteRecordingRuleYamlTaskRequest req)
        {
            return InternalRequestAsync<DeleteRecordingRuleYamlTaskResponse>(req, "DeleteRecordingRuleYamlTask");
        }

        /// <summary>
        /// 本接口用于删除yaml预聚合任务
        /// </summary>
        /// <param name="req"><see cref="DeleteRecordingRuleYamlTaskRequest"/></param>
        /// <returns><see cref="DeleteRecordingRuleYamlTaskResponse"/></returns>
        public DeleteRecordingRuleYamlTaskResponse DeleteRecordingRuleYamlTaskSync(DeleteRecordingRuleYamlTaskRequest req)
        {
            return InternalRequestAsync<DeleteRecordingRuleYamlTaskResponse>(req, "DeleteRecordingRuleYamlTask")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除RemoteWrite任务
        /// </summary>
        /// <param name="req"><see cref="DeleteRemoteWriteTaskRequest"/></param>
        /// <returns><see cref="DeleteRemoteWriteTaskResponse"/></returns>
        public Task<DeleteRemoteWriteTaskResponse> DeleteRemoteWriteTask(DeleteRemoteWriteTaskRequest req)
        {
            return InternalRequestAsync<DeleteRemoteWriteTaskResponse>(req, "DeleteRemoteWriteTask");
        }

        /// <summary>
        /// 删除RemoteWrite任务
        /// </summary>
        /// <param name="req"><see cref="DeleteRemoteWriteTaskRequest"/></param>
        /// <returns><see cref="DeleteRemoteWriteTaskResponse"/></returns>
        public DeleteRemoteWriteTaskResponse DeleteRemoteWriteTaskSync(DeleteRemoteWriteTaskRequest req)
        {
            return InternalRequestAsync<DeleteRemoteWriteTaskResponse>(req, "DeleteRemoteWriteTask")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除工作区。删除前需确认是否级联清理已接入的云产品（待产品确认）。
        /// </summary>
        /// <param name="req"><see cref="DeleteResourceGraphRequest"/></param>
        /// <returns><see cref="DeleteResourceGraphResponse"/></returns>
        public Task<DeleteResourceGraphResponse> DeleteResourceGraph(DeleteResourceGraphRequest req)
        {
            return InternalRequestAsync<DeleteResourceGraphResponse>(req, "DeleteResourceGraph");
        }

        /// <summary>
        /// 删除工作区。删除前需确认是否级联清理已接入的云产品（待产品确认）。
        /// </summary>
        /// <param name="req"><see cref="DeleteResourceGraphRequest"/></param>
        /// <returns><see cref="DeleteResourceGraphResponse"/></returns>
        public DeleteResourceGraphResponse DeleteResourceGraphSync(DeleteResourceGraphRequest req)
        {
            return InternalRequestAsync<DeleteResourceGraphResponse>(req, "DeleteResourceGraph")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除产品接入任务
        /// </summary>
        /// <param name="req"><see cref="DeleteResourceGraphProductIngestTaskRequest"/></param>
        /// <returns><see cref="DeleteResourceGraphProductIngestTaskResponse"/></returns>
        public Task<DeleteResourceGraphProductIngestTaskResponse> DeleteResourceGraphProductIngestTask(DeleteResourceGraphProductIngestTaskRequest req)
        {
            return InternalRequestAsync<DeleteResourceGraphProductIngestTaskResponse>(req, "DeleteResourceGraphProductIngestTask");
        }

        /// <summary>
        /// 删除产品接入任务
        /// </summary>
        /// <param name="req"><see cref="DeleteResourceGraphProductIngestTaskRequest"/></param>
        /// <returns><see cref="DeleteResourceGraphProductIngestTaskResponse"/></returns>
        public DeleteResourceGraphProductIngestTaskResponse DeleteResourceGraphProductIngestTaskSync(DeleteResourceGraphProductIngestTaskRequest req)
        {
            return InternalRequestAsync<DeleteResourceGraphProductIngestTaskResponse>(req, "DeleteResourceGraphProductIngestTask")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口用于删除aws导入任务
        /// </summary>
        /// <param name="req"><see cref="DeleteS3RechargeRequest"/></param>
        /// <returns><see cref="DeleteS3RechargeResponse"/></returns>
        public Task<DeleteS3RechargeResponse> DeleteS3Recharge(DeleteS3RechargeRequest req)
        {
            return InternalRequestAsync<DeleteS3RechargeResponse>(req, "DeleteS3Recharge");
        }

        /// <summary>
        /// 本接口用于删除aws导入任务
        /// </summary>
        /// <param name="req"><see cref="DeleteS3RechargeRequest"/></param>
        /// <returns><see cref="DeleteS3RechargeResponse"/></returns>
        public DeleteS3RechargeResponse DeleteS3RechargeSync(DeleteS3RechargeRequest req)
        {
            return InternalRequestAsync<DeleteS3RechargeResponse>(req, "DeleteS3Recharge")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口用于删除定时SQL分析任务
        /// </summary>
        /// <param name="req"><see cref="DeleteScheduledSqlRequest"/></param>
        /// <returns><see cref="DeleteScheduledSqlResponse"/></returns>
        public Task<DeleteScheduledSqlResponse> DeleteScheduledSql(DeleteScheduledSqlRequest req)
        {
            return InternalRequestAsync<DeleteScheduledSqlResponse>(req, "DeleteScheduledSql");
        }

        /// <summary>
        /// 本接口用于删除定时SQL分析任务
        /// </summary>
        /// <param name="req"><see cref="DeleteScheduledSqlRequest"/></param>
        /// <returns><see cref="DeleteScheduledSqlResponse"/></returns>
        public DeleteScheduledSqlResponse DeleteScheduledSqlSync(DeleteScheduledSqlRequest req)
        {
            return InternalRequestAsync<DeleteScheduledSqlResponse>(req, "DeleteScheduledSql")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除查询视图
        /// </summary>
        /// <param name="req"><see cref="DeleteSearchViewRequest"/></param>
        /// <returns><see cref="DeleteSearchViewResponse"/></returns>
        public Task<DeleteSearchViewResponse> DeleteSearchView(DeleteSearchViewRequest req)
        {
            return InternalRequestAsync<DeleteSearchViewResponse>(req, "DeleteSearchView");
        }

        /// <summary>
        /// 删除查询视图
        /// </summary>
        /// <param name="req"><see cref="DeleteSearchViewRequest"/></param>
        /// <returns><see cref="DeleteSearchViewResponse"/></returns>
        public DeleteSearchViewResponse DeleteSearchViewSync(DeleteSearchViewRequest req)
        {
            return InternalRequestAsync<DeleteSearchViewResponse>(req, "DeleteSearchView")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除投递COS任务
        /// </summary>
        /// <param name="req"><see cref="DeleteShipperRequest"/></param>
        /// <returns><see cref="DeleteShipperResponse"/></returns>
        public Task<DeleteShipperResponse> DeleteShipper(DeleteShipperRequest req)
        {
            return InternalRequestAsync<DeleteShipperResponse>(req, "DeleteShipper");
        }

        /// <summary>
        /// 删除投递COS任务
        /// </summary>
        /// <param name="req"><see cref="DeleteShipperRequest"/></param>
        /// <returns><see cref="DeleteShipperResponse"/></returns>
        public DeleteShipperResponse DeleteShipperSync(DeleteShipperRequest req)
        {
            return InternalRequestAsync<DeleteShipperResponse>(req, "DeleteShipper")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除Splunk投递任务
        /// </summary>
        /// <param name="req"><see cref="DeleteSplunkDeliverRequest"/></param>
        /// <returns><see cref="DeleteSplunkDeliverResponse"/></returns>
        public Task<DeleteSplunkDeliverResponse> DeleteSplunkDeliver(DeleteSplunkDeliverRequest req)
        {
            return InternalRequestAsync<DeleteSplunkDeliverResponse>(req, "DeleteSplunkDeliver");
        }

        /// <summary>
        /// 删除Splunk投递任务
        /// </summary>
        /// <param name="req"><see cref="DeleteSplunkDeliverRequest"/></param>
        /// <returns><see cref="DeleteSplunkDeliverResponse"/></returns>
        public DeleteSplunkDeliverResponse DeleteSplunkDeliverSync(DeleteSplunkDeliverRequest req)
        {
            return InternalRequestAsync<DeleteSplunkDeliverResponse>(req, "DeleteSplunkDeliver")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口用于删除日志或指标主题。
        /// </summary>
        /// <param name="req"><see cref="DeleteTopicRequest"/></param>
        /// <returns><see cref="DeleteTopicResponse"/></returns>
        public Task<DeleteTopicResponse> DeleteTopic(DeleteTopicRequest req)
        {
            return InternalRequestAsync<DeleteTopicResponse>(req, "DeleteTopic");
        }

        /// <summary>
        /// 本接口用于删除日志或指标主题。
        /// </summary>
        /// <param name="req"><see cref="DeleteTopicRequest"/></param>
        /// <returns><see cref="DeleteTopicResponse"/></returns>
        public DeleteTopicResponse DeleteTopicSync(DeleteTopicRequest req)
        {
            return InternalRequestAsync<DeleteTopicResponse>(req, "DeleteTopic")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 该接口用于删除告警渠道回调配置。
        /// </summary>
        /// <param name="req"><see cref="DeleteWebCallbackRequest"/></param>
        /// <returns><see cref="DeleteWebCallbackResponse"/></returns>
        public Task<DeleteWebCallbackResponse> DeleteWebCallback(DeleteWebCallbackRequest req)
        {
            return InternalRequestAsync<DeleteWebCallbackResponse>(req, "DeleteWebCallback");
        }

        /// <summary>
        /// 该接口用于删除告警渠道回调配置。
        /// </summary>
        /// <param name="req"><see cref="DeleteWebCallbackRequest"/></param>
        /// <returns><see cref="DeleteWebCallbackResponse"/></returns>
        public DeleteWebCallbackResponse DeleteWebCallbackSync(DeleteWebCallbackRequest req)
        {
            return InternalRequestAsync<DeleteWebCallbackResponse>(req, "DeleteWebCallback")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取Agent应用列表
        /// </summary>
        /// <param name="req"><see cref="DescribeAgentApplicationsRequest"/></param>
        /// <returns><see cref="DescribeAgentApplicationsResponse"/></returns>
        public Task<DescribeAgentApplicationsResponse> DescribeAgentApplications(DescribeAgentApplicationsRequest req)
        {
            return InternalRequestAsync<DescribeAgentApplicationsResponse>(req, "DescribeAgentApplications");
        }

        /// <summary>
        /// 获取Agent应用列表
        /// </summary>
        /// <param name="req"><see cref="DescribeAgentApplicationsRequest"/></param>
        /// <returns><see cref="DescribeAgentApplicationsResponse"/></returns>
        public DescribeAgentApplicationsResponse DescribeAgentApplicationsSync(DescribeAgentApplicationsRequest req)
        {
            return InternalRequestAsync<DescribeAgentApplicationsResponse>(req, "DescribeAgentApplications")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取agent对应的采集配置
        /// </summary>
        /// <param name="req"><see cref="DescribeAgentConfigsRequest"/></param>
        /// <returns><see cref="DescribeAgentConfigsResponse"/></returns>
        public Task<DescribeAgentConfigsResponse> DescribeAgentConfigs(DescribeAgentConfigsRequest req)
        {
            return InternalRequestAsync<DescribeAgentConfigsResponse>(req, "DescribeAgentConfigs");
        }

        /// <summary>
        /// 获取agent对应的采集配置
        /// </summary>
        /// <param name="req"><see cref="DescribeAgentConfigsRequest"/></param>
        /// <returns><see cref="DescribeAgentConfigsResponse"/></returns>
        public DescribeAgentConfigsResponse DescribeAgentConfigsSync(DescribeAgentConfigsRequest req)
        {
            return InternalRequestAsync<DescribeAgentConfigsResponse>(req, "DescribeAgentConfigs")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 该接口用于获取通知渠道组列表
        /// </summary>
        /// <param name="req"><see cref="DescribeAlarmNoticesRequest"/></param>
        /// <returns><see cref="DescribeAlarmNoticesResponse"/></returns>
        public Task<DescribeAlarmNoticesResponse> DescribeAlarmNotices(DescribeAlarmNoticesRequest req)
        {
            return InternalRequestAsync<DescribeAlarmNoticesResponse>(req, "DescribeAlarmNotices");
        }

        /// <summary>
        /// 该接口用于获取通知渠道组列表
        /// </summary>
        /// <param name="req"><see cref="DescribeAlarmNoticesRequest"/></param>
        /// <returns><see cref="DescribeAlarmNoticesResponse"/></returns>
        public DescribeAlarmNoticesResponse DescribeAlarmNoticesSync(DescribeAlarmNoticesRequest req)
        {
            return InternalRequestAsync<DescribeAlarmNoticesResponse>(req, "DescribeAlarmNotices")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取告警屏蔽配置规则
        /// </summary>
        /// <param name="req"><see cref="DescribeAlarmShieldsRequest"/></param>
        /// <returns><see cref="DescribeAlarmShieldsResponse"/></returns>
        public Task<DescribeAlarmShieldsResponse> DescribeAlarmShields(DescribeAlarmShieldsRequest req)
        {
            return InternalRequestAsync<DescribeAlarmShieldsResponse>(req, "DescribeAlarmShields");
        }

        /// <summary>
        /// 获取告警屏蔽配置规则
        /// </summary>
        /// <param name="req"><see cref="DescribeAlarmShieldsRequest"/></param>
        /// <returns><see cref="DescribeAlarmShieldsResponse"/></returns>
        public DescribeAlarmShieldsResponse DescribeAlarmShieldsSync(DescribeAlarmShieldsRequest req)
        {
            return InternalRequestAsync<DescribeAlarmShieldsResponse>(req, "DescribeAlarmShields")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口用于获取告警策略列表。
        /// </summary>
        /// <param name="req"><see cref="DescribeAlarmsRequest"/></param>
        /// <returns><see cref="DescribeAlarmsResponse"/></returns>
        public Task<DescribeAlarmsResponse> DescribeAlarms(DescribeAlarmsRequest req)
        {
            return InternalRequestAsync<DescribeAlarmsResponse>(req, "DescribeAlarms");
        }

        /// <summary>
        /// 本接口用于获取告警策略列表。
        /// </summary>
        /// <param name="req"><see cref="DescribeAlarmsRequest"/></param>
        /// <returns><see cref="DescribeAlarmsResponse"/></returns>
        public DescribeAlarmsResponse DescribeAlarmsSync(DescribeAlarmsRequest req)
        {
            return InternalRequestAsync<DescribeAlarmsResponse>(req, "DescribeAlarms")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取告警历史，例如今天未恢复的告警
        /// </summary>
        /// <param name="req"><see cref="DescribeAlertRecordHistoryRequest"/></param>
        /// <returns><see cref="DescribeAlertRecordHistoryResponse"/></returns>
        public Task<DescribeAlertRecordHistoryResponse> DescribeAlertRecordHistory(DescribeAlertRecordHistoryRequest req)
        {
            return InternalRequestAsync<DescribeAlertRecordHistoryResponse>(req, "DescribeAlertRecordHistory");
        }

        /// <summary>
        /// 获取告警历史，例如今天未恢复的告警
        /// </summary>
        /// <param name="req"><see cref="DescribeAlertRecordHistoryRequest"/></param>
        /// <returns><see cref="DescribeAlertRecordHistoryResponse"/></returns>
        public DescribeAlertRecordHistoryResponse DescribeAlertRecordHistorySync(DescribeAlertRecordHistoryRequest req)
        {
            return InternalRequestAsync<DescribeAlertRecordHistoryResponse>(req, "DescribeAlertRecordHistory")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口用于查询API Key信息
        /// </summary>
        /// <param name="req"><see cref="DescribeApiKeyRequest"/></param>
        /// <returns><see cref="DescribeApiKeyResponse"/></returns>
        public Task<DescribeApiKeyResponse> DescribeApiKey(DescribeApiKeyRequest req)
        {
            return InternalRequestAsync<DescribeApiKeyResponse>(req, "DescribeApiKey");
        }

        /// <summary>
        /// 本接口用于查询API Key信息
        /// </summary>
        /// <param name="req"><see cref="DescribeApiKeyRequest"/></param>
        /// <returns><see cref="DescribeApiKeyResponse"/></returns>
        public DescribeApiKeyResponse DescribeApiKeySync(DescribeApiKeyRequest req)
        {
            return InternalRequestAsync<DescribeApiKeyResponse>(req, "DescribeApiKey")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口用于查询API Key信息列表
        /// </summary>
        /// <param name="req"><see cref="DescribeApiKeysRequest"/></param>
        /// <returns><see cref="DescribeApiKeysResponse"/></returns>
        public Task<DescribeApiKeysResponse> DescribeApiKeys(DescribeApiKeysRequest req)
        {
            return InternalRequestAsync<DescribeApiKeysResponse>(req, "DescribeApiKeys");
        }

        /// <summary>
        /// 本接口用于查询API Key信息列表
        /// </summary>
        /// <param name="req"><see cref="DescribeApiKeysRequest"/></param>
        /// <returns><see cref="DescribeApiKeysResponse"/></returns>
        public DescribeApiKeysResponse DescribeApiKeysSync(DescribeApiKeysRequest req)
        {
            return InternalRequestAsync<DescribeApiKeysResponse>(req, "DescribeApiKeys")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取CLS投递任务列表
        /// </summary>
        /// <param name="req"><see cref="DescribeCLSDeliverTasksRequest"/></param>
        /// <returns><see cref="DescribeCLSDeliverTasksResponse"/></returns>
        public Task<DescribeCLSDeliverTasksResponse> DescribeCLSDeliverTasks(DescribeCLSDeliverTasksRequest req)
        {
            return InternalRequestAsync<DescribeCLSDeliverTasksResponse>(req, "DescribeCLSDeliverTasks");
        }

        /// <summary>
        /// 获取CLS投递任务列表
        /// </summary>
        /// <param name="req"><see cref="DescribeCLSDeliverTasksRequest"/></param>
        /// <returns><see cref="DescribeCLSDeliverTasksResponse"/></returns>
        public DescribeCLSDeliverTasksResponse DescribeCLSDeliverTasksSync(DescribeCLSDeliverTasksRequest req)
        {
            return InternalRequestAsync<DescribeCLSDeliverTasksResponse>(req, "DescribeCLSDeliverTasks")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 云产品接入使用相关接口
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudProductLogTasksRequest"/></param>
        /// <returns><see cref="DescribeCloudProductLogTasksResponse"/></returns>
        public Task<DescribeCloudProductLogTasksResponse> DescribeCloudProductLogTasks(DescribeCloudProductLogTasksRequest req)
        {
            return InternalRequestAsync<DescribeCloudProductLogTasksResponse>(req, "DescribeCloudProductLogTasks");
        }

        /// <summary>
        /// 云产品接入使用相关接口
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudProductLogTasksRequest"/></param>
        /// <returns><see cref="DescribeCloudProductLogTasksResponse"/></returns>
        public DescribeCloudProductLogTasksResponse DescribeCloudProductLogTasksSync(DescribeCloudProductLogTasksRequest req)
        {
            return InternalRequestAsync<DescribeCloudProductLogTasksResponse>(req, "DescribeCloudProductLogTasks")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取指标订阅配置
        /// </summary>
        /// <param name="req"><see cref="DescribeClusterBaseMetricConfigsRequest"/></param>
        /// <returns><see cref="DescribeClusterBaseMetricConfigsResponse"/></returns>
        public Task<DescribeClusterBaseMetricConfigsResponse> DescribeClusterBaseMetricConfigs(DescribeClusterBaseMetricConfigsRequest req)
        {
            return InternalRequestAsync<DescribeClusterBaseMetricConfigsResponse>(req, "DescribeClusterBaseMetricConfigs");
        }

        /// <summary>
        /// 获取指标订阅配置
        /// </summary>
        /// <param name="req"><see cref="DescribeClusterBaseMetricConfigsRequest"/></param>
        /// <returns><see cref="DescribeClusterBaseMetricConfigsResponse"/></returns>
        public DescribeClusterBaseMetricConfigsResponse DescribeClusterBaseMetricConfigsSync(DescribeClusterBaseMetricConfigsRequest req)
        {
            return InternalRequestAsync<DescribeClusterBaseMetricConfigsResponse>(req, "DescribeClusterBaseMetricConfigs")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取指标订阅配置
        /// </summary>
        /// <param name="req"><see cref="DescribeClusterMetricConfigsRequest"/></param>
        /// <returns><see cref="DescribeClusterMetricConfigsResponse"/></returns>
        public Task<DescribeClusterMetricConfigsResponse> DescribeClusterMetricConfigs(DescribeClusterMetricConfigsRequest req)
        {
            return InternalRequestAsync<DescribeClusterMetricConfigsResponse>(req, "DescribeClusterMetricConfigs");
        }

        /// <summary>
        /// 获取指标订阅配置
        /// </summary>
        /// <param name="req"><see cref="DescribeClusterMetricConfigsRequest"/></param>
        /// <returns><see cref="DescribeClusterMetricConfigsResponse"/></returns>
        public DescribeClusterMetricConfigsResponse DescribeClusterMetricConfigsSync(DescribeClusterMetricConfigsRequest req)
        {
            return InternalRequestAsync<DescribeClusterMetricConfigsResponse>(req, "DescribeClusterMetricConfigs")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口用于获取特殊采集配置，特殊采集配置应用于自建K8S环境的采集Agent
        /// </summary>
        /// <param name="req"><see cref="DescribeConfigExtrasRequest"/></param>
        /// <returns><see cref="DescribeConfigExtrasResponse"/></returns>
        public Task<DescribeConfigExtrasResponse> DescribeConfigExtras(DescribeConfigExtrasRequest req)
        {
            return InternalRequestAsync<DescribeConfigExtrasResponse>(req, "DescribeConfigExtras");
        }

        /// <summary>
        /// 本接口用于获取特殊采集配置，特殊采集配置应用于自建K8S环境的采集Agent
        /// </summary>
        /// <param name="req"><see cref="DescribeConfigExtrasRequest"/></param>
        /// <returns><see cref="DescribeConfigExtrasResponse"/></returns>
        public DescribeConfigExtrasResponse DescribeConfigExtrasSync(DescribeConfigExtrasRequest req)
        {
            return InternalRequestAsync<DescribeConfigExtrasResponse>(req, "DescribeConfigExtras")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取采集规则配置所绑定的机器组
        /// </summary>
        /// <param name="req"><see cref="DescribeConfigMachineGroupsRequest"/></param>
        /// <returns><see cref="DescribeConfigMachineGroupsResponse"/></returns>
        public Task<DescribeConfigMachineGroupsResponse> DescribeConfigMachineGroups(DescribeConfigMachineGroupsRequest req)
        {
            return InternalRequestAsync<DescribeConfigMachineGroupsResponse>(req, "DescribeConfigMachineGroups");
        }

        /// <summary>
        /// 获取采集规则配置所绑定的机器组
        /// </summary>
        /// <param name="req"><see cref="DescribeConfigMachineGroupsRequest"/></param>
        /// <returns><see cref="DescribeConfigMachineGroupsResponse"/></returns>
        public DescribeConfigMachineGroupsResponse DescribeConfigMachineGroupsSync(DescribeConfigMachineGroupsRequest req)
        {
            return InternalRequestAsync<DescribeConfigMachineGroupsResponse>(req, "DescribeConfigMachineGroups")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取采集规则配置
        /// </summary>
        /// <param name="req"><see cref="DescribeConfigsRequest"/></param>
        /// <returns><see cref="DescribeConfigsResponse"/></returns>
        public Task<DescribeConfigsResponse> DescribeConfigs(DescribeConfigsRequest req)
        {
            return InternalRequestAsync<DescribeConfigsResponse>(req, "DescribeConfigs");
        }

        /// <summary>
        /// 获取采集规则配置
        /// </summary>
        /// <param name="req"><see cref="DescribeConfigsRequest"/></param>
        /// <returns><see cref="DescribeConfigsResponse"/></returns>
        public DescribeConfigsResponse DescribeConfigsSync(DescribeConfigsRequest req)
        {
            return InternalRequestAsync<DescribeConfigsResponse>(req, "DescribeConfigs")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 批量查询控制台分享列表
        /// </summary>
        /// <param name="req"><see cref="DescribeConsoleSharingListRequest"/></param>
        /// <returns><see cref="DescribeConsoleSharingListResponse"/></returns>
        public Task<DescribeConsoleSharingListResponse> DescribeConsoleSharingList(DescribeConsoleSharingListRequest req)
        {
            return InternalRequestAsync<DescribeConsoleSharingListResponse>(req, "DescribeConsoleSharingList");
        }

        /// <summary>
        /// 批量查询控制台分享列表
        /// </summary>
        /// <param name="req"><see cref="DescribeConsoleSharingListRequest"/></param>
        /// <returns><see cref="DescribeConsoleSharingListResponse"/></returns>
        public DescribeConsoleSharingListResponse DescribeConsoleSharingListSync(DescribeConsoleSharingListRequest req)
        {
            return InternalRequestAsync<DescribeConsoleSharingListResponse>(req, "DescribeConsoleSharingList")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询DataSight控制台实例列表
        /// </summary>
        /// <param name="req"><see cref="DescribeConsolesRequest"/></param>
        /// <returns><see cref="DescribeConsolesResponse"/></returns>
        public Task<DescribeConsolesResponse> DescribeConsoles(DescribeConsolesRequest req)
        {
            return InternalRequestAsync<DescribeConsolesResponse>(req, "DescribeConsoles");
        }

        /// <summary>
        /// 查询DataSight控制台实例列表
        /// </summary>
        /// <param name="req"><see cref="DescribeConsolesRequest"/></param>
        /// <returns><see cref="DescribeConsolesResponse"/></returns>
        public DescribeConsolesResponse DescribeConsolesSync(DescribeConsolesRequest req)
        {
            return InternalRequestAsync<DescribeConsolesResponse>(req, "DescribeConsoles")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口用于获取投递配置
        /// </summary>
        /// <param name="req"><see cref="DescribeConsumerRequest"/></param>
        /// <returns><see cref="DescribeConsumerResponse"/></returns>
        public Task<DescribeConsumerResponse> DescribeConsumer(DescribeConsumerRequest req)
        {
            return InternalRequestAsync<DescribeConsumerResponse>(req, "DescribeConsumer");
        }

        /// <summary>
        /// 本接口用于获取投递配置
        /// </summary>
        /// <param name="req"><see cref="DescribeConsumerRequest"/></param>
        /// <returns><see cref="DescribeConsumerResponse"/></returns>
        public DescribeConsumerResponse DescribeConsumerSync(DescribeConsumerRequest req)
        {
            return InternalRequestAsync<DescribeConsumerResponse>(req, "DescribeConsumer")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取消费组列表
        /// </summary>
        /// <param name="req"><see cref="DescribeConsumerGroupsRequest"/></param>
        /// <returns><see cref="DescribeConsumerGroupsResponse"/></returns>
        public Task<DescribeConsumerGroupsResponse> DescribeConsumerGroups(DescribeConsumerGroupsRequest req)
        {
            return InternalRequestAsync<DescribeConsumerGroupsResponse>(req, "DescribeConsumerGroups");
        }

        /// <summary>
        /// 获取消费组列表
        /// </summary>
        /// <param name="req"><see cref="DescribeConsumerGroupsRequest"/></param>
        /// <returns><see cref="DescribeConsumerGroupsResponse"/></returns>
        public DescribeConsumerGroupsResponse DescribeConsumerGroupsSync(DescribeConsumerGroupsRequest req)
        {
            return InternalRequestAsync<DescribeConsumerGroupsResponse>(req, "DescribeConsumerGroups")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取消费组点位信息
        /// </summary>
        /// <param name="req"><see cref="DescribeConsumerOffsetsRequest"/></param>
        /// <returns><see cref="DescribeConsumerOffsetsResponse"/></returns>
        public Task<DescribeConsumerOffsetsResponse> DescribeConsumerOffsets(DescribeConsumerOffsetsRequest req)
        {
            return InternalRequestAsync<DescribeConsumerOffsetsResponse>(req, "DescribeConsumerOffsets");
        }

        /// <summary>
        /// 获取消费组点位信息
        /// </summary>
        /// <param name="req"><see cref="DescribeConsumerOffsetsRequest"/></param>
        /// <returns><see cref="DescribeConsumerOffsetsResponse"/></returns>
        public DescribeConsumerOffsetsResponse DescribeConsumerOffsetsSync(DescribeConsumerOffsetsRequest req)
        {
            return InternalRequestAsync<DescribeConsumerOffsetsResponse>(req, "DescribeConsumerOffsets")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口用于kafka投递数据预览
        /// </summary>
        /// <param name="req"><see cref="DescribeConsumerPreviewRequest"/></param>
        /// <returns><see cref="DescribeConsumerPreviewResponse"/></returns>
        public Task<DescribeConsumerPreviewResponse> DescribeConsumerPreview(DescribeConsumerPreviewRequest req)
        {
            return InternalRequestAsync<DescribeConsumerPreviewResponse>(req, "DescribeConsumerPreview");
        }

        /// <summary>
        /// 本接口用于kafka投递数据预览
        /// </summary>
        /// <param name="req"><see cref="DescribeConsumerPreviewRequest"/></param>
        /// <returns><see cref="DescribeConsumerPreviewResponse"/></returns>
        public DescribeConsumerPreviewResponse DescribeConsumerPreviewSync(DescribeConsumerPreviewRequest req)
        {
            return InternalRequestAsync<DescribeConsumerPreviewResponse>(req, "DescribeConsumerPreview")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取投递规则信息列表
        /// </summary>
        /// <param name="req"><see cref="DescribeConsumersRequest"/></param>
        /// <returns><see cref="DescribeConsumersResponse"/></returns>
        public Task<DescribeConsumersResponse> DescribeConsumers(DescribeConsumersRequest req)
        {
            return InternalRequestAsync<DescribeConsumersResponse>(req, "DescribeConsumers");
        }

        /// <summary>
        /// 获取投递规则信息列表
        /// </summary>
        /// <param name="req"><see cref="DescribeConsumersRequest"/></param>
        /// <returns><see cref="DescribeConsumersResponse"/></returns>
        public DescribeConsumersResponse DescribeConsumersSync(DescribeConsumersRequest req)
        {
            return InternalRequestAsync<DescribeConsumersResponse>(req, "DescribeConsumers")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口用于获取cos导入配置
        /// </summary>
        /// <param name="req"><see cref="DescribeCosRechargesRequest"/></param>
        /// <returns><see cref="DescribeCosRechargesResponse"/></returns>
        public Task<DescribeCosRechargesResponse> DescribeCosRecharges(DescribeCosRechargesRequest req)
        {
            return InternalRequestAsync<DescribeCosRechargesResponse>(req, "DescribeCosRecharges");
        }

        /// <summary>
        /// 本接口用于获取cos导入配置
        /// </summary>
        /// <param name="req"><see cref="DescribeCosRechargesRequest"/></param>
        /// <returns><see cref="DescribeCosRechargesResponse"/></returns>
        public DescribeCosRechargesResponse DescribeCosRechargesSync(DescribeCosRechargesRequest req)
        {
            return InternalRequestAsync<DescribeCosRechargesResponse>(req, "DescribeCosRecharges")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口用于获取仪表盘订阅列表，支持分页
        /// </summary>
        /// <param name="req"><see cref="DescribeDashboardSubscribesRequest"/></param>
        /// <returns><see cref="DescribeDashboardSubscribesResponse"/></returns>
        public Task<DescribeDashboardSubscribesResponse> DescribeDashboardSubscribes(DescribeDashboardSubscribesRequest req)
        {
            return InternalRequestAsync<DescribeDashboardSubscribesResponse>(req, "DescribeDashboardSubscribes");
        }

        /// <summary>
        /// 本接口用于获取仪表盘订阅列表，支持分页
        /// </summary>
        /// <param name="req"><see cref="DescribeDashboardSubscribesRequest"/></param>
        /// <returns><see cref="DescribeDashboardSubscribesResponse"/></returns>
        public DescribeDashboardSubscribesResponse DescribeDashboardSubscribesSync(DescribeDashboardSubscribesRequest req)
        {
            return InternalRequestAsync<DescribeDashboardSubscribesResponse>(req, "DescribeDashboardSubscribes")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口用于获取仪表盘
        /// </summary>
        /// <param name="req"><see cref="DescribeDashboardsRequest"/></param>
        /// <returns><see cref="DescribeDashboardsResponse"/></returns>
        public Task<DescribeDashboardsResponse> DescribeDashboards(DescribeDashboardsRequest req)
        {
            return InternalRequestAsync<DescribeDashboardsResponse>(req, "DescribeDashboards");
        }

        /// <summary>
        /// 本接口用于获取仪表盘
        /// </summary>
        /// <param name="req"><see cref="DescribeDashboardsRequest"/></param>
        /// <returns><see cref="DescribeDashboardsResponse"/></returns>
        public DescribeDashboardsResponse DescribeDashboardsSync(DescribeDashboardsRequest req)
        {
            return InternalRequestAsync<DescribeDashboardsResponse>(req, "DescribeDashboards")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口用于获取数据加工任务列表基本信息
        /// </summary>
        /// <param name="req"><see cref="DescribeDataTransformInfoRequest"/></param>
        /// <returns><see cref="DescribeDataTransformInfoResponse"/></returns>
        public Task<DescribeDataTransformInfoResponse> DescribeDataTransformInfo(DescribeDataTransformInfoRequest req)
        {
            return InternalRequestAsync<DescribeDataTransformInfoResponse>(req, "DescribeDataTransformInfo");
        }

        /// <summary>
        /// 本接口用于获取数据加工任务列表基本信息
        /// </summary>
        /// <param name="req"><see cref="DescribeDataTransformInfoRequest"/></param>
        /// <returns><see cref="DescribeDataTransformInfoResponse"/></returns>
        public DescribeDataTransformInfoResponse DescribeDataTransformInfoSync(DescribeDataTransformInfoRequest req)
        {
            return InternalRequestAsync<DescribeDataTransformInfoResponse>(req, "DescribeDataTransformInfo")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取告警渠道回调配置列表。
        /// </summary>
        /// <param name="req"><see cref="DescribeDlcDeliversRequest"/></param>
        /// <returns><see cref="DescribeDlcDeliversResponse"/></returns>
        public Task<DescribeDlcDeliversResponse> DescribeDlcDelivers(DescribeDlcDeliversRequest req)
        {
            return InternalRequestAsync<DescribeDlcDeliversResponse>(req, "DescribeDlcDelivers");
        }

        /// <summary>
        /// 获取告警渠道回调配置列表。
        /// </summary>
        /// <param name="req"><see cref="DescribeDlcDeliversRequest"/></param>
        /// <returns><see cref="DescribeDlcDeliversResponse"/></returns>
        public DescribeDlcDeliversResponse DescribeDlcDeliversSync(DescribeDlcDeliversRequest req)
        {
            return InternalRequestAsync<DescribeDlcDeliversResponse>(req, "DescribeDlcDelivers")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// es导入预览
        /// </summary>
        /// <param name="req"><see cref="DescribeEsRechargePreviewRequest"/></param>
        /// <returns><see cref="DescribeEsRechargePreviewResponse"/></returns>
        public Task<DescribeEsRechargePreviewResponse> DescribeEsRechargePreview(DescribeEsRechargePreviewRequest req)
        {
            return InternalRequestAsync<DescribeEsRechargePreviewResponse>(req, "DescribeEsRechargePreview");
        }

        /// <summary>
        /// es导入预览
        /// </summary>
        /// <param name="req"><see cref="DescribeEsRechargePreviewRequest"/></param>
        /// <returns><see cref="DescribeEsRechargePreviewResponse"/></returns>
        public DescribeEsRechargePreviewResponse DescribeEsRechargePreviewSync(DescribeEsRechargePreviewRequest req)
        {
            return InternalRequestAsync<DescribeEsRechargePreviewResponse>(req, "DescribeEsRechargePreview")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取es导入配置
        /// </summary>
        /// <param name="req"><see cref="DescribeEsRechargesRequest"/></param>
        /// <returns><see cref="DescribeEsRechargesResponse"/></returns>
        public Task<DescribeEsRechargesResponse> DescribeEsRecharges(DescribeEsRechargesRequest req)
        {
            return InternalRequestAsync<DescribeEsRechargesResponse>(req, "DescribeEsRecharges");
        }

        /// <summary>
        /// 获取es导入配置
        /// </summary>
        /// <param name="req"><see cref="DescribeEsRechargesRequest"/></param>
        /// <returns><see cref="DescribeEsRechargesResponse"/></returns>
        public DescribeEsRechargesResponse DescribeEsRechargesSync(DescribeEsRechargesRequest req)
        {
            return InternalRequestAsync<DescribeEsRechargesResponse>(req, "DescribeEsRecharges")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口用于获取日志下载任务列表
        /// </summary>
        /// <param name="req"><see cref="DescribeExportsRequest"/></param>
        /// <returns><see cref="DescribeExportsResponse"/></returns>
        public Task<DescribeExportsResponse> DescribeExports(DescribeExportsRequest req)
        {
            return InternalRequestAsync<DescribeExportsResponse>(req, "DescribeExports");
        }

        /// <summary>
        /// 本接口用于获取日志下载任务列表
        /// </summary>
        /// <param name="req"><see cref="DescribeExportsRequest"/></param>
        /// <returns><see cref="DescribeExportsResponse"/></returns>
        public DescribeExportsResponse DescribeExportsSync(DescribeExportsRequest req)
        {
            return InternalRequestAsync<DescribeExportsResponse>(req, "DescribeExports")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取指标订阅配置
        /// </summary>
        /// <param name="req"><see cref="DescribeHostMetricConfigsRequest"/></param>
        /// <returns><see cref="DescribeHostMetricConfigsResponse"/></returns>
        public Task<DescribeHostMetricConfigsResponse> DescribeHostMetricConfigs(DescribeHostMetricConfigsRequest req)
        {
            return InternalRequestAsync<DescribeHostMetricConfigsResponse>(req, "DescribeHostMetricConfigs");
        }

        /// <summary>
        /// 获取指标订阅配置
        /// </summary>
        /// <param name="req"><see cref="DescribeHostMetricConfigsRequest"/></param>
        /// <returns><see cref="DescribeHostMetricConfigsResponse"/></returns>
        public DescribeHostMetricConfigsResponse DescribeHostMetricConfigsSync(DescribeHostMetricConfigsRequest req)
        {
            return InternalRequestAsync<DescribeHostMetricConfigsResponse>(req, "DescribeHostMetricConfigs")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口用于获取索引配置信息
        /// </summary>
        /// <param name="req"><see cref="DescribeIndexRequest"/></param>
        /// <returns><see cref="DescribeIndexResponse"/></returns>
        public Task<DescribeIndexResponse> DescribeIndex(DescribeIndexRequest req)
        {
            return InternalRequestAsync<DescribeIndexResponse>(req, "DescribeIndex");
        }

        /// <summary>
        /// 本接口用于获取索引配置信息
        /// </summary>
        /// <param name="req"><see cref="DescribeIndexRequest"/></param>
        /// <returns><see cref="DescribeIndexResponse"/></returns>
        public DescribeIndexResponse DescribeIndexSync(DescribeIndexRequest req)
        {
            return InternalRequestAsync<DescribeIndexResponse>(req, "DescribeIndex")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取Kafka协议消费信息
        /// </summary>
        /// <param name="req"><see cref="DescribeKafkaConsumerRequest"/></param>
        /// <returns><see cref="DescribeKafkaConsumerResponse"/></returns>
        public Task<DescribeKafkaConsumerResponse> DescribeKafkaConsumer(DescribeKafkaConsumerRequest req)
        {
            return InternalRequestAsync<DescribeKafkaConsumerResponse>(req, "DescribeKafkaConsumer");
        }

        /// <summary>
        /// 获取Kafka协议消费信息
        /// </summary>
        /// <param name="req"><see cref="DescribeKafkaConsumerRequest"/></param>
        /// <returns><see cref="DescribeKafkaConsumerResponse"/></returns>
        public DescribeKafkaConsumerResponse DescribeKafkaConsumerSync(DescribeKafkaConsumerRequest req)
        {
            return InternalRequestAsync<DescribeKafkaConsumerResponse>(req, "DescribeKafkaConsumer")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取Kafka协议消费组详情
        /// </summary>
        /// <param name="req"><see cref="DescribeKafkaConsumerGroupDetailRequest"/></param>
        /// <returns><see cref="DescribeKafkaConsumerGroupDetailResponse"/></returns>
        public Task<DescribeKafkaConsumerGroupDetailResponse> DescribeKafkaConsumerGroupDetail(DescribeKafkaConsumerGroupDetailRequest req)
        {
            return InternalRequestAsync<DescribeKafkaConsumerGroupDetailResponse>(req, "DescribeKafkaConsumerGroupDetail");
        }

        /// <summary>
        /// 获取Kafka协议消费组详情
        /// </summary>
        /// <param name="req"><see cref="DescribeKafkaConsumerGroupDetailRequest"/></param>
        /// <returns><see cref="DescribeKafkaConsumerGroupDetailResponse"/></returns>
        public DescribeKafkaConsumerGroupDetailResponse DescribeKafkaConsumerGroupDetailSync(DescribeKafkaConsumerGroupDetailRequest req)
        {
            return InternalRequestAsync<DescribeKafkaConsumerGroupDetailResponse>(req, "DescribeKafkaConsumerGroupDetail")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取Kafka协议消费组信息列表
        /// </summary>
        /// <param name="req"><see cref="DescribeKafkaConsumerGroupListRequest"/></param>
        /// <returns><see cref="DescribeKafkaConsumerGroupListResponse"/></returns>
        public Task<DescribeKafkaConsumerGroupListResponse> DescribeKafkaConsumerGroupList(DescribeKafkaConsumerGroupListRequest req)
        {
            return InternalRequestAsync<DescribeKafkaConsumerGroupListResponse>(req, "DescribeKafkaConsumerGroupList");
        }

        /// <summary>
        /// 获取Kafka协议消费组信息列表
        /// </summary>
        /// <param name="req"><see cref="DescribeKafkaConsumerGroupListRequest"/></param>
        /// <returns><see cref="DescribeKafkaConsumerGroupListResponse"/></returns>
        public DescribeKafkaConsumerGroupListResponse DescribeKafkaConsumerGroupListSync(DescribeKafkaConsumerGroupListRequest req)
        {
            return InternalRequestAsync<DescribeKafkaConsumerGroupListResponse>(req, "DescribeKafkaConsumerGroupList")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// kafka协议消费预览接口
        /// </summary>
        /// <param name="req"><see cref="DescribeKafkaConsumerPreviewRequest"/></param>
        /// <returns><see cref="DescribeKafkaConsumerPreviewResponse"/></returns>
        public Task<DescribeKafkaConsumerPreviewResponse> DescribeKafkaConsumerPreview(DescribeKafkaConsumerPreviewRequest req)
        {
            return InternalRequestAsync<DescribeKafkaConsumerPreviewResponse>(req, "DescribeKafkaConsumerPreview");
        }

        /// <summary>
        /// kafka协议消费预览接口
        /// </summary>
        /// <param name="req"><see cref="DescribeKafkaConsumerPreviewRequest"/></param>
        /// <returns><see cref="DescribeKafkaConsumerPreviewResponse"/></returns>
        public DescribeKafkaConsumerPreviewResponse DescribeKafkaConsumerPreviewSync(DescribeKafkaConsumerPreviewRequest req)
        {
            return InternalRequestAsync<DescribeKafkaConsumerPreviewResponse>(req, "DescribeKafkaConsumerPreview")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口用于获取kafka协议消费主题信息列表
        /// </summary>
        /// <param name="req"><see cref="DescribeKafkaConsumerTopicsRequest"/></param>
        /// <returns><see cref="DescribeKafkaConsumerTopicsResponse"/></returns>
        public Task<DescribeKafkaConsumerTopicsResponse> DescribeKafkaConsumerTopics(DescribeKafkaConsumerTopicsRequest req)
        {
            return InternalRequestAsync<DescribeKafkaConsumerTopicsResponse>(req, "DescribeKafkaConsumerTopics");
        }

        /// <summary>
        /// 本接口用于获取kafka协议消费主题信息列表
        /// </summary>
        /// <param name="req"><see cref="DescribeKafkaConsumerTopicsRequest"/></param>
        /// <returns><see cref="DescribeKafkaConsumerTopicsResponse"/></returns>
        public DescribeKafkaConsumerTopicsResponse DescribeKafkaConsumerTopicsSync(DescribeKafkaConsumerTopicsRequest req)
        {
            return InternalRequestAsync<DescribeKafkaConsumerTopicsResponse>(req, "DescribeKafkaConsumerTopics")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口用于获取Kafka数据订阅任务
        /// </summary>
        /// <param name="req"><see cref="DescribeKafkaRechargesRequest"/></param>
        /// <returns><see cref="DescribeKafkaRechargesResponse"/></returns>
        public Task<DescribeKafkaRechargesResponse> DescribeKafkaRecharges(DescribeKafkaRechargesRequest req)
        {
            return InternalRequestAsync<DescribeKafkaRechargesResponse>(req, "DescribeKafkaRecharges");
        }

        /// <summary>
        /// 本接口用于获取Kafka数据订阅任务
        /// </summary>
        /// <param name="req"><see cref="DescribeKafkaRechargesRequest"/></param>
        /// <returns><see cref="DescribeKafkaRechargesResponse"/></returns>
        public DescribeKafkaRechargesResponse DescribeKafkaRechargesSync(DescribeKafkaRechargesRequest req)
        {
            return InternalRequestAsync<DescribeKafkaRechargesResponse>(req, "DescribeKafkaRecharges")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口用于搜索日志上下文附近的内容，部分日志采集方式不支持本接口，详情参考[上下文检索](https://cloud.tencent.com/document/product/614/53248)。
        /// **注意事项**：
        /// 1. API返回数据包最大49MB，返回数据量大时，建议启用 gzip 压缩（HTTP Request Header Accept-Encoding:gzip）。
        /// 2. 本接口存在频率限制，不适合批量读取海量日志，如需下载或实时读取日志，建议使用[日志下载](https://cloud.tencent.com/document/product/614/52901)或[投递与消费](https://cloud.tencent.com/document/product/614/37908)功能。
        /// </summary>
        /// <param name="req"><see cref="DescribeLogContextRequest"/></param>
        /// <returns><see cref="DescribeLogContextResponse"/></returns>
        public Task<DescribeLogContextResponse> DescribeLogContext(DescribeLogContextRequest req)
        {
            return InternalRequestAsync<DescribeLogContextResponse>(req, "DescribeLogContext");
        }

        /// <summary>
        /// 本接口用于搜索日志上下文附近的内容，部分日志采集方式不支持本接口，详情参考[上下文检索](https://cloud.tencent.com/document/product/614/53248)。
        /// **注意事项**：
        /// 1. API返回数据包最大49MB，返回数据量大时，建议启用 gzip 压缩（HTTP Request Header Accept-Encoding:gzip）。
        /// 2. 本接口存在频率限制，不适合批量读取海量日志，如需下载或实时读取日志，建议使用[日志下载](https://cloud.tencent.com/document/product/614/52901)或[投递与消费](https://cloud.tencent.com/document/product/614/37908)功能。
        /// </summary>
        /// <param name="req"><see cref="DescribeLogContextRequest"/></param>
        /// <returns><see cref="DescribeLogContextResponse"/></returns>
        public DescribeLogContextResponse DescribeLogContextSync(DescribeLogContextRequest req)
        {
            return InternalRequestAsync<DescribeLogContextResponse>(req, "DescribeLogContext")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口用于构建日志数量直方图
        /// </summary>
        /// <param name="req"><see cref="DescribeLogHistogramRequest"/></param>
        /// <returns><see cref="DescribeLogHistogramResponse"/></returns>
        public Task<DescribeLogHistogramResponse> DescribeLogHistogram(DescribeLogHistogramRequest req)
        {
            return InternalRequestAsync<DescribeLogHistogramResponse>(req, "DescribeLogHistogram");
        }

        /// <summary>
        /// 本接口用于构建日志数量直方图
        /// </summary>
        /// <param name="req"><see cref="DescribeLogHistogramRequest"/></param>
        /// <returns><see cref="DescribeLogHistogramResponse"/></returns>
        public DescribeLogHistogramResponse DescribeLogHistogramSync(DescribeLogHistogramRequest req)
        {
            return InternalRequestAsync<DescribeLogHistogramResponse>(req, "DescribeLogHistogram")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口用于获取日志集信息列表。
        /// </summary>
        /// <param name="req"><see cref="DescribeLogsetsRequest"/></param>
        /// <returns><see cref="DescribeLogsetsResponse"/></returns>
        public Task<DescribeLogsetsResponse> DescribeLogsets(DescribeLogsetsRequest req)
        {
            return InternalRequestAsync<DescribeLogsetsResponse>(req, "DescribeLogsets");
        }

        /// <summary>
        /// 本接口用于获取日志集信息列表。
        /// </summary>
        /// <param name="req"><see cref="DescribeLogsetsRequest"/></param>
        /// <returns><see cref="DescribeLogsetsResponse"/></returns>
        public DescribeLogsetsResponse DescribeLogsetsSync(DescribeLogsetsRequest req)
        {
            return InternalRequestAsync<DescribeLogsetsResponse>(req, "DescribeLogsets")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取机器组绑定的采集规则配置
        /// </summary>
        /// <param name="req"><see cref="DescribeMachineGroupConfigsRequest"/></param>
        /// <returns><see cref="DescribeMachineGroupConfigsResponse"/></returns>
        public Task<DescribeMachineGroupConfigsResponse> DescribeMachineGroupConfigs(DescribeMachineGroupConfigsRequest req)
        {
            return InternalRequestAsync<DescribeMachineGroupConfigsResponse>(req, "DescribeMachineGroupConfigs");
        }

        /// <summary>
        /// 获取机器组绑定的采集规则配置
        /// </summary>
        /// <param name="req"><see cref="DescribeMachineGroupConfigsRequest"/></param>
        /// <returns><see cref="DescribeMachineGroupConfigsResponse"/></returns>
        public DescribeMachineGroupConfigsResponse DescribeMachineGroupConfigsSync(DescribeMachineGroupConfigsRequest req)
        {
            return InternalRequestAsync<DescribeMachineGroupConfigsResponse>(req, "DescribeMachineGroupConfigs")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取机器组信息列表
        /// </summary>
        /// <param name="req"><see cref="DescribeMachineGroupsRequest"/></param>
        /// <returns><see cref="DescribeMachineGroupsResponse"/></returns>
        public Task<DescribeMachineGroupsResponse> DescribeMachineGroups(DescribeMachineGroupsRequest req)
        {
            return InternalRequestAsync<DescribeMachineGroupsResponse>(req, "DescribeMachineGroups");
        }

        /// <summary>
        /// 获取机器组信息列表
        /// </summary>
        /// <param name="req"><see cref="DescribeMachineGroupsRequest"/></param>
        /// <returns><see cref="DescribeMachineGroupsResponse"/></returns>
        public DescribeMachineGroupsResponse DescribeMachineGroupsSync(DescribeMachineGroupsRequest req)
        {
            return InternalRequestAsync<DescribeMachineGroupsResponse>(req, "DescribeMachineGroups")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取指定机器组下的机器状态
        /// </summary>
        /// <param name="req"><see cref="DescribeMachinesRequest"/></param>
        /// <returns><see cref="DescribeMachinesResponse"/></returns>
        public Task<DescribeMachinesResponse> DescribeMachines(DescribeMachinesRequest req)
        {
            return InternalRequestAsync<DescribeMachinesResponse>(req, "DescribeMachines");
        }

        /// <summary>
        /// 获取指定机器组下的机器状态
        /// </summary>
        /// <param name="req"><see cref="DescribeMachinesRequest"/></param>
        /// <returns><see cref="DescribeMachinesResponse"/></returns>
        public DescribeMachinesResponse DescribeMachinesSync(DescribeMachinesRequest req)
        {
            return InternalRequestAsync<DescribeMachinesResponse>(req, "DescribeMachines")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取指标订阅配置
        /// </summary>
        /// <param name="req"><see cref="DescribeMetricCorrectDimensionRequest"/></param>
        /// <returns><see cref="DescribeMetricCorrectDimensionResponse"/></returns>
        public Task<DescribeMetricCorrectDimensionResponse> DescribeMetricCorrectDimension(DescribeMetricCorrectDimensionRequest req)
        {
            return InternalRequestAsync<DescribeMetricCorrectDimensionResponse>(req, "DescribeMetricCorrectDimension");
        }

        /// <summary>
        /// 获取指标订阅配置
        /// </summary>
        /// <param name="req"><see cref="DescribeMetricCorrectDimensionRequest"/></param>
        /// <returns><see cref="DescribeMetricCorrectDimensionResponse"/></returns>
        public DescribeMetricCorrectDimensionResponse DescribeMetricCorrectDimensionSync(DescribeMetricCorrectDimensionRequest req)
        {
            return InternalRequestAsync<DescribeMetricCorrectDimensionResponse>(req, "DescribeMetricCorrectDimension")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建指标订阅配置
        /// </summary>
        /// <param name="req"><see cref="DescribeMetricSubscribePreviewRequest"/></param>
        /// <returns><see cref="DescribeMetricSubscribePreviewResponse"/></returns>
        public Task<DescribeMetricSubscribePreviewResponse> DescribeMetricSubscribePreview(DescribeMetricSubscribePreviewRequest req)
        {
            return InternalRequestAsync<DescribeMetricSubscribePreviewResponse>(req, "DescribeMetricSubscribePreview");
        }

        /// <summary>
        /// 创建指标订阅配置
        /// </summary>
        /// <param name="req"><see cref="DescribeMetricSubscribePreviewRequest"/></param>
        /// <returns><see cref="DescribeMetricSubscribePreviewResponse"/></returns>
        public DescribeMetricSubscribePreviewResponse DescribeMetricSubscribePreviewSync(DescribeMetricSubscribePreviewRequest req)
        {
            return InternalRequestAsync<DescribeMetricSubscribePreviewResponse>(req, "DescribeMetricSubscribePreview")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取指标订阅配置
        /// </summary>
        /// <param name="req"><see cref="DescribeMetricSubscribesRequest"/></param>
        /// <returns><see cref="DescribeMetricSubscribesResponse"/></returns>
        public Task<DescribeMetricSubscribesResponse> DescribeMetricSubscribes(DescribeMetricSubscribesRequest req)
        {
            return InternalRequestAsync<DescribeMetricSubscribesResponse>(req, "DescribeMetricSubscribes");
        }

        /// <summary>
        /// 获取指标订阅配置
        /// </summary>
        /// <param name="req"><see cref="DescribeMetricSubscribesRequest"/></param>
        /// <returns><see cref="DescribeMetricSubscribesResponse"/></returns>
        public DescribeMetricSubscribesResponse DescribeMetricSubscribesSync(DescribeMetricSubscribesRequest req)
        {
            return InternalRequestAsync<DescribeMetricSubscribesResponse>(req, "DescribeMetricSubscribes")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取网络应用详情
        /// </summary>
        /// <param name="req"><see cref="DescribeNetworkApplicationDetailRequest"/></param>
        /// <returns><see cref="DescribeNetworkApplicationDetailResponse"/></returns>
        public Task<DescribeNetworkApplicationDetailResponse> DescribeNetworkApplicationDetail(DescribeNetworkApplicationDetailRequest req)
        {
            return InternalRequestAsync<DescribeNetworkApplicationDetailResponse>(req, "DescribeNetworkApplicationDetail");
        }

        /// <summary>
        /// 获取网络应用详情
        /// </summary>
        /// <param name="req"><see cref="DescribeNetworkApplicationDetailRequest"/></param>
        /// <returns><see cref="DescribeNetworkApplicationDetailResponse"/></returns>
        public DescribeNetworkApplicationDetailResponse DescribeNetworkApplicationDetailSync(DescribeNetworkApplicationDetailRequest req)
        {
            return InternalRequestAsync<DescribeNetworkApplicationDetailResponse>(req, "DescribeNetworkApplicationDetail")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取网络应用列表
        /// </summary>
        /// <param name="req"><see cref="DescribeNetworkApplicationsRequest"/></param>
        /// <returns><see cref="DescribeNetworkApplicationsResponse"/></returns>
        public Task<DescribeNetworkApplicationsResponse> DescribeNetworkApplications(DescribeNetworkApplicationsRequest req)
        {
            return InternalRequestAsync<DescribeNetworkApplicationsResponse>(req, "DescribeNetworkApplications");
        }

        /// <summary>
        /// 获取网络应用列表
        /// </summary>
        /// <param name="req"><see cref="DescribeNetworkApplicationsRequest"/></param>
        /// <returns><see cref="DescribeNetworkApplicationsResponse"/></returns>
        public DescribeNetworkApplicationsResponse DescribeNetworkApplicationsSync(DescribeNetworkApplicationsRequest req)
        {
            return InternalRequestAsync<DescribeNetworkApplicationsResponse>(req, "DescribeNetworkApplications")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取通知内容列表
        /// </summary>
        /// <param name="req"><see cref="DescribeNoticeContentsRequest"/></param>
        /// <returns><see cref="DescribeNoticeContentsResponse"/></returns>
        public Task<DescribeNoticeContentsResponse> DescribeNoticeContents(DescribeNoticeContentsRequest req)
        {
            return InternalRequestAsync<DescribeNoticeContentsResponse>(req, "DescribeNoticeContents");
        }

        /// <summary>
        /// 获取通知内容列表
        /// </summary>
        /// <param name="req"><see cref="DescribeNoticeContentsRequest"/></param>
        /// <returns><see cref="DescribeNoticeContentsResponse"/></returns>
        public DescribeNoticeContentsResponse DescribeNoticeContentsSync(DescribeNoticeContentsRequest req)
        {
            return InternalRequestAsync<DescribeNoticeContentsResponse>(req, "DescribeNoticeContents")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 该接口已废弃，如需获取分区数量，请使用DescribeTopics接口。
        /// </summary>
        /// <param name="req"><see cref="DescribePartitionsRequest"/></param>
        /// <returns><see cref="DescribePartitionsResponse"/></returns>
        public Task<DescribePartitionsResponse> DescribePartitions(DescribePartitionsRequest req)
        {
            return InternalRequestAsync<DescribePartitionsResponse>(req, "DescribePartitions");
        }

        /// <summary>
        /// 该接口已废弃，如需获取分区数量，请使用DescribeTopics接口。
        /// </summary>
        /// <param name="req"><see cref="DescribePartitionsRequest"/></param>
        /// <returns><see cref="DescribePartitionsResponse"/></returns>
        public DescribePartitionsResponse DescribePartitionsSync(DescribePartitionsRequest req)
        {
            return InternalRequestAsync<DescribePartitionsResponse>(req, "DescribePartitions")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取重建索引任务列表
        /// </summary>
        /// <param name="req"><see cref="DescribeRebuildIndexTasksRequest"/></param>
        /// <returns><see cref="DescribeRebuildIndexTasksResponse"/></returns>
        public Task<DescribeRebuildIndexTasksResponse> DescribeRebuildIndexTasks(DescribeRebuildIndexTasksRequest req)
        {
            return InternalRequestAsync<DescribeRebuildIndexTasksResponse>(req, "DescribeRebuildIndexTasks");
        }

        /// <summary>
        /// 获取重建索引任务列表
        /// </summary>
        /// <param name="req"><see cref="DescribeRebuildIndexTasksRequest"/></param>
        /// <returns><see cref="DescribeRebuildIndexTasksResponse"/></returns>
        public DescribeRebuildIndexTasksResponse DescribeRebuildIndexTasksSync(DescribeRebuildIndexTasksRequest req)
        {
            return InternalRequestAsync<DescribeRebuildIndexTasksResponse>(req, "DescribeRebuildIndexTasks")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口用于获取预聚合任务列表
        /// </summary>
        /// <param name="req"><see cref="DescribeRecordingRuleTaskRequest"/></param>
        /// <returns><see cref="DescribeRecordingRuleTaskResponse"/></returns>
        public Task<DescribeRecordingRuleTaskResponse> DescribeRecordingRuleTask(DescribeRecordingRuleTaskRequest req)
        {
            return InternalRequestAsync<DescribeRecordingRuleTaskResponse>(req, "DescribeRecordingRuleTask");
        }

        /// <summary>
        /// 本接口用于获取预聚合任务列表
        /// </summary>
        /// <param name="req"><see cref="DescribeRecordingRuleTaskRequest"/></param>
        /// <returns><see cref="DescribeRecordingRuleTaskResponse"/></returns>
        public DescribeRecordingRuleTaskResponse DescribeRecordingRuleTaskSync(DescribeRecordingRuleTaskRequest req)
        {
            return InternalRequestAsync<DescribeRecordingRuleTaskResponse>(req, "DescribeRecordingRuleTask")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口用于获取yaml预聚合任务列表
        /// </summary>
        /// <param name="req"><see cref="DescribeRecordingRuleYamlTaskRequest"/></param>
        /// <returns><see cref="DescribeRecordingRuleYamlTaskResponse"/></returns>
        public Task<DescribeRecordingRuleYamlTaskResponse> DescribeRecordingRuleYamlTask(DescribeRecordingRuleYamlTaskRequest req)
        {
            return InternalRequestAsync<DescribeRecordingRuleYamlTaskResponse>(req, "DescribeRecordingRuleYamlTask");
        }

        /// <summary>
        /// 本接口用于获取yaml预聚合任务列表
        /// </summary>
        /// <param name="req"><see cref="DescribeRecordingRuleYamlTaskRequest"/></param>
        /// <returns><see cref="DescribeRecordingRuleYamlTaskResponse"/></returns>
        public DescribeRecordingRuleYamlTaskResponse DescribeRecordingRuleYamlTaskSync(DescribeRecordingRuleYamlTaskRequest req)
        {
            return InternalRequestAsync<DescribeRecordingRuleYamlTaskResponse>(req, "DescribeRecordingRuleYamlTask")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口获取RemoteWrite投递任务列表
        /// </summary>
        /// <param name="req"><see cref="DescribeRemoteWriteTasksRequest"/></param>
        /// <returns><see cref="DescribeRemoteWriteTasksResponse"/></returns>
        public Task<DescribeRemoteWriteTasksResponse> DescribeRemoteWriteTasks(DescribeRemoteWriteTasksRequest req)
        {
            return InternalRequestAsync<DescribeRemoteWriteTasksResponse>(req, "DescribeRemoteWriteTasks");
        }

        /// <summary>
        /// 本接口获取RemoteWrite投递任务列表
        /// </summary>
        /// <param name="req"><see cref="DescribeRemoteWriteTasksRequest"/></param>
        /// <returns><see cref="DescribeRemoteWriteTasksResponse"/></returns>
        public DescribeRemoteWriteTasksResponse DescribeRemoteWriteTasksSync(DescribeRemoteWriteTasksRequest req)
        {
            return InternalRequestAsync<DescribeRemoteWriteTasksResponse>(req, "DescribeRemoteWriteTasks")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询单个云产品接入的详情，包含基本信息、实例选择、eBPF 采集规则和关联的日志主题。
        /// </summary>
        /// <param name="req"><see cref="DescribeResourceGraphDetailRequest"/></param>
        /// <returns><see cref="DescribeResourceGraphDetailResponse"/></returns>
        public Task<DescribeResourceGraphDetailResponse> DescribeResourceGraphDetail(DescribeResourceGraphDetailRequest req)
        {
            return InternalRequestAsync<DescribeResourceGraphDetailResponse>(req, "DescribeResourceGraphDetail");
        }

        /// <summary>
        /// 查询单个云产品接入的详情，包含基本信息、实例选择、eBPF 采集规则和关联的日志主题。
        /// </summary>
        /// <param name="req"><see cref="DescribeResourceGraphDetailRequest"/></param>
        /// <returns><see cref="DescribeResourceGraphDetailResponse"/></returns>
        public DescribeResourceGraphDetailResponse DescribeResourceGraphDetailSync(DescribeResourceGraphDetailRequest req)
        {
            return InternalRequestAsync<DescribeResourceGraphDetailResponse>(req, "DescribeResourceGraphDetail")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 分页查询资源图谱实体列表。Filters 支持  Product / EntityClassName / Keyword 过滤；TagFilter 由于结构特殊（key 单选 + values 多选）独立成字段。
        /// </summary>
        /// <param name="req"><see cref="DescribeResourceGraphEntitiesRequest"/></param>
        /// <returns><see cref="DescribeResourceGraphEntitiesResponse"/></returns>
        public Task<DescribeResourceGraphEntitiesResponse> DescribeResourceGraphEntities(DescribeResourceGraphEntitiesRequest req)
        {
            return InternalRequestAsync<DescribeResourceGraphEntitiesResponse>(req, "DescribeResourceGraphEntities");
        }

        /// <summary>
        /// 分页查询资源图谱实体列表。Filters 支持  Product / EntityClassName / Keyword 过滤；TagFilter 由于结构特殊（key 单选 + values 多选）独立成字段。
        /// </summary>
        /// <param name="req"><see cref="DescribeResourceGraphEntitiesRequest"/></param>
        /// <returns><see cref="DescribeResourceGraphEntitiesResponse"/></returns>
        public DescribeResourceGraphEntitiesResponse DescribeResourceGraphEntitiesSync(DescribeResourceGraphEntitiesRequest req)
        {
            return InternalRequestAsync<DescribeResourceGraphEntitiesResponse>(req, "DescribeResourceGraphEntities")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 以指定实体为中心，按 Direction（上/下游/全部）+ Hop（跳数）查询依赖拓扑，同时返回拓扑图（节点+边）、4 张卡片汇总、列表区数据、产品 tag 汇总。
        /// </summary>
        /// <param name="req"><see cref="DescribeResourceGraphEntityDependencyRequest"/></param>
        /// <returns><see cref="DescribeResourceGraphEntityDependencyResponse"/></returns>
        public Task<DescribeResourceGraphEntityDependencyResponse> DescribeResourceGraphEntityDependency(DescribeResourceGraphEntityDependencyRequest req)
        {
            return InternalRequestAsync<DescribeResourceGraphEntityDependencyResponse>(req, "DescribeResourceGraphEntityDependency");
        }

        /// <summary>
        /// 以指定实体为中心，按 Direction（上/下游/全部）+ Hop（跳数）查询依赖拓扑，同时返回拓扑图（节点+边）、4 张卡片汇总、列表区数据、产品 tag 汇总。
        /// </summary>
        /// <param name="req"><see cref="DescribeResourceGraphEntityDependencyRequest"/></param>
        /// <returns><see cref="DescribeResourceGraphEntityDependencyResponse"/></returns>
        public DescribeResourceGraphEntityDependencyResponse DescribeResourceGraphEntityDependencySync(DescribeResourceGraphEntityDependencyRequest req)
        {
            return InternalRequestAsync<DescribeResourceGraphEntityDependencyResponse>(req, "DescribeResourceGraphEntityDependency")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询单个实体的完整详情，包含基本信息、动态属性、标签、关联主题。
        /// </summary>
        /// <param name="req"><see cref="DescribeResourceGraphEntityDetailRequest"/></param>
        /// <returns><see cref="DescribeResourceGraphEntityDetailResponse"/></returns>
        public Task<DescribeResourceGraphEntityDetailResponse> DescribeResourceGraphEntityDetail(DescribeResourceGraphEntityDetailRequest req)
        {
            return InternalRequestAsync<DescribeResourceGraphEntityDetailResponse>(req, "DescribeResourceGraphEntityDetail");
        }

        /// <summary>
        /// 查询单个实体的完整详情，包含基本信息、动态属性、标签、关联主题。
        /// </summary>
        /// <param name="req"><see cref="DescribeResourceGraphEntityDetailRequest"/></param>
        /// <returns><see cref="DescribeResourceGraphEntityDetailResponse"/></returns>
        public DescribeResourceGraphEntityDetailResponse DescribeResourceGraphEntityDetailSync(DescribeResourceGraphEntityDetailRequest req)
        {
            return InternalRequestAsync<DescribeResourceGraphEntityDetailResponse>(req, "DescribeResourceGraphEntityDetail")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询资源图谱失败详情
        /// </summary>
        /// <param name="req"><see cref="DescribeResourceGraphFailureDetailRequest"/></param>
        /// <returns><see cref="DescribeResourceGraphFailureDetailResponse"/></returns>
        public Task<DescribeResourceGraphFailureDetailResponse> DescribeResourceGraphFailureDetail(DescribeResourceGraphFailureDetailRequest req)
        {
            return InternalRequestAsync<DescribeResourceGraphFailureDetailResponse>(req, "DescribeResourceGraphFailureDetail");
        }

        /// <summary>
        /// 查询资源图谱失败详情
        /// </summary>
        /// <param name="req"><see cref="DescribeResourceGraphFailureDetailRequest"/></param>
        /// <returns><see cref="DescribeResourceGraphFailureDetailResponse"/></returns>
        public DescribeResourceGraphFailureDetailResponse DescribeResourceGraphFailureDetailSync(DescribeResourceGraphFailureDetailRequest req)
        {
            return InternalRequestAsync<DescribeResourceGraphFailureDetailResponse>(req, "DescribeResourceGraphFailureDetail")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询资源图谱失败详情
        /// </summary>
        /// <param name="req"><see cref="DescribeResourceGraphIngestTaskFailureDetailRequest"/></param>
        /// <returns><see cref="DescribeResourceGraphIngestTaskFailureDetailResponse"/></returns>
        public Task<DescribeResourceGraphIngestTaskFailureDetailResponse> DescribeResourceGraphIngestTaskFailureDetail(DescribeResourceGraphIngestTaskFailureDetailRequest req)
        {
            return InternalRequestAsync<DescribeResourceGraphIngestTaskFailureDetailResponse>(req, "DescribeResourceGraphIngestTaskFailureDetail");
        }

        /// <summary>
        /// 查询资源图谱失败详情
        /// </summary>
        /// <param name="req"><see cref="DescribeResourceGraphIngestTaskFailureDetailRequest"/></param>
        /// <returns><see cref="DescribeResourceGraphIngestTaskFailureDetailResponse"/></returns>
        public DescribeResourceGraphIngestTaskFailureDetailResponse DescribeResourceGraphIngestTaskFailureDetailSync(DescribeResourceGraphIngestTaskFailureDetailRequest req)
        {
            return InternalRequestAsync<DescribeResourceGraphIngestTaskFailureDetailResponse>(req, "DescribeResourceGraphIngestTaskFailureDetail")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询单个云产品接入的详情，包含基本信息、实例选择、eBPF 采集规则和关联的日志主题。
        /// </summary>
        /// <param name="req"><see cref="DescribeResourceGraphProductIngestTaskDetailRequest"/></param>
        /// <returns><see cref="DescribeResourceGraphProductIngestTaskDetailResponse"/></returns>
        public Task<DescribeResourceGraphProductIngestTaskDetailResponse> DescribeResourceGraphProductIngestTaskDetail(DescribeResourceGraphProductIngestTaskDetailRequest req)
        {
            return InternalRequestAsync<DescribeResourceGraphProductIngestTaskDetailResponse>(req, "DescribeResourceGraphProductIngestTaskDetail");
        }

        /// <summary>
        /// 查询单个云产品接入的详情，包含基本信息、实例选择、eBPF 采集规则和关联的日志主题。
        /// </summary>
        /// <param name="req"><see cref="DescribeResourceGraphProductIngestTaskDetailRequest"/></param>
        /// <returns><see cref="DescribeResourceGraphProductIngestTaskDetailResponse"/></returns>
        public DescribeResourceGraphProductIngestTaskDetailResponse DescribeResourceGraphProductIngestTaskDetailSync(DescribeResourceGraphProductIngestTaskDetailRequest req)
        {
            return InternalRequestAsync<DescribeResourceGraphProductIngestTaskDetailResponse>(req, "DescribeResourceGraphProductIngestTaskDetail")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 分页查询云产品接入列表，返回顶部 4 张卡片汇总 + 列表行。支持按 Status / CollectMethod / Product / Name 过滤。
        /// </summary>
        /// <param name="req"><see cref="DescribeResourceGraphProductIngestTaskListRequest"/></param>
        /// <returns><see cref="DescribeResourceGraphProductIngestTaskListResponse"/></returns>
        public Task<DescribeResourceGraphProductIngestTaskListResponse> DescribeResourceGraphProductIngestTaskList(DescribeResourceGraphProductIngestTaskListRequest req)
        {
            return InternalRequestAsync<DescribeResourceGraphProductIngestTaskListResponse>(req, "DescribeResourceGraphProductIngestTaskList");
        }

        /// <summary>
        /// 分页查询云产品接入列表，返回顶部 4 张卡片汇总 + 列表行。支持按 Status / CollectMethod / Product / Name 过滤。
        /// </summary>
        /// <param name="req"><see cref="DescribeResourceGraphProductIngestTaskListRequest"/></param>
        /// <returns><see cref="DescribeResourceGraphProductIngestTaskListResponse"/></returns>
        public DescribeResourceGraphProductIngestTaskListResponse DescribeResourceGraphProductIngestTaskListSync(DescribeResourceGraphProductIngestTaskListRequest req)
        {
            return InternalRequestAsync<DescribeResourceGraphProductIngestTaskListResponse>(req, "DescribeResourceGraphProductIngestTaskList")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 资源图谱tke集群接入状态
        /// </summary>
        /// <param name="req"><see cref="DescribeResourceGraphTkeClusterStatusRequest"/></param>
        /// <returns><see cref="DescribeResourceGraphTkeClusterStatusResponse"/></returns>
        public Task<DescribeResourceGraphTkeClusterStatusResponse> DescribeResourceGraphTkeClusterStatus(DescribeResourceGraphTkeClusterStatusRequest req)
        {
            return InternalRequestAsync<DescribeResourceGraphTkeClusterStatusResponse>(req, "DescribeResourceGraphTkeClusterStatus");
        }

        /// <summary>
        /// 资源图谱tke集群接入状态
        /// </summary>
        /// <param name="req"><see cref="DescribeResourceGraphTkeClusterStatusRequest"/></param>
        /// <returns><see cref="DescribeResourceGraphTkeClusterStatusResponse"/></returns>
        public DescribeResourceGraphTkeClusterStatusResponse DescribeResourceGraphTkeClusterStatusSync(DescribeResourceGraphTkeClusterStatusRequest req)
        {
            return InternalRequestAsync<DescribeResourceGraphTkeClusterStatusResponse>(req, "DescribeResourceGraphTkeClusterStatus")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 分页查询工作区列表，支持按 WorkAreaId / Name / Region 过滤。
        /// </summary>
        /// <param name="req"><see cref="DescribeResourceGraphsRequest"/></param>
        /// <returns><see cref="DescribeResourceGraphsResponse"/></returns>
        public Task<DescribeResourceGraphsResponse> DescribeResourceGraphs(DescribeResourceGraphsRequest req)
        {
            return InternalRequestAsync<DescribeResourceGraphsResponse>(req, "DescribeResourceGraphs");
        }

        /// <summary>
        /// 分页查询工作区列表，支持按 WorkAreaId / Name / Region 过滤。
        /// </summary>
        /// <param name="req"><see cref="DescribeResourceGraphsRequest"/></param>
        /// <returns><see cref="DescribeResourceGraphsResponse"/></returns>
        public DescribeResourceGraphsResponse DescribeResourceGraphsSync(DescribeResourceGraphsRequest req)
        {
            return InternalRequestAsync<DescribeResourceGraphsResponse>(req, "DescribeResourceGraphs")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口用于获取cos导入配置
        /// </summary>
        /// <param name="req"><see cref="DescribeS3RechargesRequest"/></param>
        /// <returns><see cref="DescribeS3RechargesResponse"/></returns>
        public Task<DescribeS3RechargesResponse> DescribeS3Recharges(DescribeS3RechargesRequest req)
        {
            return InternalRequestAsync<DescribeS3RechargesResponse>(req, "DescribeS3Recharges");
        }

        /// <summary>
        /// 本接口用于获取cos导入配置
        /// </summary>
        /// <param name="req"><see cref="DescribeS3RechargesRequest"/></param>
        /// <returns><see cref="DescribeS3RechargesResponse"/></returns>
        public DescribeS3RechargesResponse DescribeS3RechargesSync(DescribeS3RechargesRequest req)
        {
            return InternalRequestAsync<DescribeS3RechargesResponse>(req, "DescribeS3Recharges")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口用于获取定时SQL分析任务列表
        /// </summary>
        /// <param name="req"><see cref="DescribeScheduledSqlInfoRequest"/></param>
        /// <returns><see cref="DescribeScheduledSqlInfoResponse"/></returns>
        public Task<DescribeScheduledSqlInfoResponse> DescribeScheduledSqlInfo(DescribeScheduledSqlInfoRequest req)
        {
            return InternalRequestAsync<DescribeScheduledSqlInfoResponse>(req, "DescribeScheduledSqlInfo");
        }

        /// <summary>
        /// 本接口用于获取定时SQL分析任务列表
        /// </summary>
        /// <param name="req"><see cref="DescribeScheduledSqlInfoRequest"/></param>
        /// <returns><see cref="DescribeScheduledSqlInfoResponse"/></returns>
        public DescribeScheduledSqlInfoResponse DescribeScheduledSqlInfoSync(DescribeScheduledSqlInfoRequest req)
        {
            return InternalRequestAsync<DescribeScheduledSqlInfoResponse>(req, "DescribeScheduledSqlInfo")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取查询视图列表
        /// </summary>
        /// <param name="req"><see cref="DescribeSearchViewsRequest"/></param>
        /// <returns><see cref="DescribeSearchViewsResponse"/></returns>
        public Task<DescribeSearchViewsResponse> DescribeSearchViews(DescribeSearchViewsRequest req)
        {
            return InternalRequestAsync<DescribeSearchViewsResponse>(req, "DescribeSearchViews");
        }

        /// <summary>
        /// 获取查询视图列表
        /// </summary>
        /// <param name="req"><see cref="DescribeSearchViewsRequest"/></param>
        /// <returns><see cref="DescribeSearchViewsResponse"/></returns>
        public DescribeSearchViewsResponse DescribeSearchViewsSync(DescribeSearchViewsRequest req)
        {
            return InternalRequestAsync<DescribeSearchViewsResponse>(req, "DescribeSearchViews")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取投递任务列表
        /// </summary>
        /// <param name="req"><see cref="DescribeShipperTasksRequest"/></param>
        /// <returns><see cref="DescribeShipperTasksResponse"/></returns>
        public Task<DescribeShipperTasksResponse> DescribeShipperTasks(DescribeShipperTasksRequest req)
        {
            return InternalRequestAsync<DescribeShipperTasksResponse>(req, "DescribeShipperTasks");
        }

        /// <summary>
        /// 获取投递任务列表
        /// </summary>
        /// <param name="req"><see cref="DescribeShipperTasksRequest"/></param>
        /// <returns><see cref="DescribeShipperTasksResponse"/></returns>
        public DescribeShipperTasksResponse DescribeShipperTasksSync(DescribeShipperTasksRequest req)
        {
            return InternalRequestAsync<DescribeShipperTasksResponse>(req, "DescribeShipperTasks")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取投递到COS的任务配置信息
        /// </summary>
        /// <param name="req"><see cref="DescribeShippersRequest"/></param>
        /// <returns><see cref="DescribeShippersResponse"/></returns>
        public Task<DescribeShippersResponse> DescribeShippers(DescribeShippersRequest req)
        {
            return InternalRequestAsync<DescribeShippersResponse>(req, "DescribeShippers");
        }

        /// <summary>
        /// 获取投递到COS的任务配置信息
        /// </summary>
        /// <param name="req"><see cref="DescribeShippersRequest"/></param>
        /// <returns><see cref="DescribeShippersResponse"/></returns>
        public DescribeShippersResponse DescribeShippersSync(DescribeShippersRequest req)
        {
            return InternalRequestAsync<DescribeShippersResponse>(req, "DescribeShippers")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取Splunk投递任务列表
        /// </summary>
        /// <param name="req"><see cref="DescribeSplunkDeliversRequest"/></param>
        /// <returns><see cref="DescribeSplunkDeliversResponse"/></returns>
        public Task<DescribeSplunkDeliversResponse> DescribeSplunkDelivers(DescribeSplunkDeliversRequest req)
        {
            return InternalRequestAsync<DescribeSplunkDeliversResponse>(req, "DescribeSplunkDelivers");
        }

        /// <summary>
        /// 获取Splunk投递任务列表
        /// </summary>
        /// <param name="req"><see cref="DescribeSplunkDeliversRequest"/></param>
        /// <returns><see cref="DescribeSplunkDeliversResponse"/></returns>
        public DescribeSplunkDeliversResponse DescribeSplunkDeliversSync(DescribeSplunkDeliversRequest req)
        {
            return InternalRequestAsync<DescribeSplunkDeliversResponse>(req, "DescribeSplunkDelivers")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// splunk投递任务预览
        /// </summary>
        /// <param name="req"><see cref="DescribeSplunkPreviewRequest"/></param>
        /// <returns><see cref="DescribeSplunkPreviewResponse"/></returns>
        public Task<DescribeSplunkPreviewResponse> DescribeSplunkPreview(DescribeSplunkPreviewRequest req)
        {
            return InternalRequestAsync<DescribeSplunkPreviewResponse>(req, "DescribeSplunkPreview");
        }

        /// <summary>
        /// splunk投递任务预览
        /// </summary>
        /// <param name="req"><see cref="DescribeSplunkPreviewRequest"/></param>
        /// <returns><see cref="DescribeSplunkPreviewResponse"/></returns>
        public DescribeSplunkPreviewResponse DescribeSplunkPreviewSync(DescribeSplunkPreviewRequest req)
        {
            return InternalRequestAsync<DescribeSplunkPreviewResponse>(req, "DescribeSplunkPreview")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取指标订阅配置
        /// </summary>
        /// <param name="req"><see cref="DescribeTopicBaseMetricConfigsRequest"/></param>
        /// <returns><see cref="DescribeTopicBaseMetricConfigsResponse"/></returns>
        public Task<DescribeTopicBaseMetricConfigsResponse> DescribeTopicBaseMetricConfigs(DescribeTopicBaseMetricConfigsRequest req)
        {
            return InternalRequestAsync<DescribeTopicBaseMetricConfigsResponse>(req, "DescribeTopicBaseMetricConfigs");
        }

        /// <summary>
        /// 获取指标订阅配置
        /// </summary>
        /// <param name="req"><see cref="DescribeTopicBaseMetricConfigsRequest"/></param>
        /// <returns><see cref="DescribeTopicBaseMetricConfigsResponse"/></returns>
        public DescribeTopicBaseMetricConfigsResponse DescribeTopicBaseMetricConfigsSync(DescribeTopicBaseMetricConfigsRequest req)
        {
            return InternalRequestAsync<DescribeTopicBaseMetricConfigsResponse>(req, "DescribeTopicBaseMetricConfigs")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取指标订阅配置
        /// </summary>
        /// <param name="req"><see cref="DescribeTopicMetricConfigsRequest"/></param>
        /// <returns><see cref="DescribeTopicMetricConfigsResponse"/></returns>
        public Task<DescribeTopicMetricConfigsResponse> DescribeTopicMetricConfigs(DescribeTopicMetricConfigsRequest req)
        {
            return InternalRequestAsync<DescribeTopicMetricConfigsResponse>(req, "DescribeTopicMetricConfigs");
        }

        /// <summary>
        /// 获取指标订阅配置
        /// </summary>
        /// <param name="req"><see cref="DescribeTopicMetricConfigsRequest"/></param>
        /// <returns><see cref="DescribeTopicMetricConfigsResponse"/></returns>
        public DescribeTopicMetricConfigsResponse DescribeTopicMetricConfigsSync(DescribeTopicMetricConfigsRequest req)
        {
            return InternalRequestAsync<DescribeTopicMetricConfigsResponse>(req, "DescribeTopicMetricConfigs")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口用于获取日志或指标主题列表，支持分页
        /// </summary>
        /// <param name="req"><see cref="DescribeTopicsRequest"/></param>
        /// <returns><see cref="DescribeTopicsResponse"/></returns>
        public Task<DescribeTopicsResponse> DescribeTopics(DescribeTopicsRequest req)
        {
            return InternalRequestAsync<DescribeTopicsResponse>(req, "DescribeTopics");
        }

        /// <summary>
        /// 本接口用于获取日志或指标主题列表，支持分页
        /// </summary>
        /// <param name="req"><see cref="DescribeTopicsRequest"/></param>
        /// <returns><see cref="DescribeTopicsResponse"/></returns>
        public DescribeTopicsResponse DescribeTopicsSync(DescribeTopicsRequest req)
        {
            return InternalRequestAsync<DescribeTopicsResponse>(req, "DescribeTopics")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取告警渠道回调配置列表。
        /// </summary>
        /// <param name="req"><see cref="DescribeWebCallbacksRequest"/></param>
        /// <returns><see cref="DescribeWebCallbacksResponse"/></returns>
        public Task<DescribeWebCallbacksResponse> DescribeWebCallbacks(DescribeWebCallbacksRequest req)
        {
            return InternalRequestAsync<DescribeWebCallbacksResponse>(req, "DescribeWebCallbacks");
        }

        /// <summary>
        /// 获取告警渠道回调配置列表。
        /// </summary>
        /// <param name="req"><see cref="DescribeWebCallbacksRequest"/></param>
        /// <returns><see cref="DescribeWebCallbacksResponse"/></returns>
        public DescribeWebCallbacksResponse DescribeWebCallbacksSync(DescribeWebCallbacksRequest req)
        {
            return InternalRequestAsync<DescribeWebCallbacksResponse>(req, "DescribeWebCallbacks")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 预估重建索引任务
        /// </summary>
        /// <param name="req"><see cref="EstimateRebuildIndexTaskRequest"/></param>
        /// <returns><see cref="EstimateRebuildIndexTaskResponse"/></returns>
        public Task<EstimateRebuildIndexTaskResponse> EstimateRebuildIndexTask(EstimateRebuildIndexTaskRequest req)
        {
            return InternalRequestAsync<EstimateRebuildIndexTaskResponse>(req, "EstimateRebuildIndexTask");
        }

        /// <summary>
        /// 预估重建索引任务
        /// </summary>
        /// <param name="req"><see cref="EstimateRebuildIndexTaskRequest"/></param>
        /// <returns><see cref="EstimateRebuildIndexTaskResponse"/></returns>
        public EstimateRebuildIndexTaskResponse EstimateRebuildIndexTaskSync(EstimateRebuildIndexTaskRequest req)
        {
            return InternalRequestAsync<EstimateRebuildIndexTaskResponse>(req, "EstimateRebuildIndexTask")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口用于获取告警策略执行详情
        /// </summary>
        /// <param name="req"><see cref="GetAlarmLogRequest"/></param>
        /// <returns><see cref="GetAlarmLogResponse"/></returns>
        public Task<GetAlarmLogResponse> GetAlarmLog(GetAlarmLogRequest req)
        {
            return InternalRequestAsync<GetAlarmLogResponse>(req, "GetAlarmLog");
        }

        /// <summary>
        /// 本接口用于获取告警策略执行详情
        /// </summary>
        /// <param name="req"><see cref="GetAlarmLogRequest"/></param>
        /// <returns><see cref="GetAlarmLogResponse"/></returns>
        public GetAlarmLogResponse GetAlarmLogSync(GetAlarmLogRequest req)
        {
            return InternalRequestAsync<GetAlarmLogResponse>(req, "GetAlarmLog")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询日志服务是否开通
        /// API 中 Region 填写任意一个地域均可，建议使用广州(ap-guangzhou)
        /// </summary>
        /// <param name="req"><see cref="GetClsServiceRequest"/></param>
        /// <returns><see cref="GetClsServiceResponse"/></returns>
        public Task<GetClsServiceResponse> GetClsService(GetClsServiceRequest req)
        {
            return InternalRequestAsync<GetClsServiceResponse>(req, "GetClsService");
        }

        /// <summary>
        /// 查询日志服务是否开通
        /// API 中 Region 填写任意一个地域均可，建议使用广州(ap-guangzhou)
        /// </summary>
        /// <param name="req"><see cref="GetClsServiceRequest"/></param>
        /// <returns><see cref="GetClsServiceResponse"/></returns>
        public GetClsServiceResponse GetClsServiceSync(GetClsServiceRequest req)
        {
            return InternalRequestAsync<GetClsServiceResponse>(req, "GetClsService")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取时序label values列表
        /// </summary>
        /// <param name="req"><see cref="GetMetricLabelValuesRequest"/></param>
        /// <returns><see cref="GetMetricLabelValuesResponse"/></returns>
        public Task<GetMetricLabelValuesResponse> GetMetricLabelValues(GetMetricLabelValuesRequest req)
        {
            return InternalRequestAsync<GetMetricLabelValuesResponse>(req, "GetMetricLabelValues");
        }

        /// <summary>
        /// 获取时序label values列表
        /// </summary>
        /// <param name="req"><see cref="GetMetricLabelValuesRequest"/></param>
        /// <returns><see cref="GetMetricLabelValuesResponse"/></returns>
        public GetMetricLabelValuesResponse GetMetricLabelValuesSync(GetMetricLabelValuesRequest req)
        {
            return InternalRequestAsync<GetMetricLabelValuesResponse>(req, "GetMetricLabelValues")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 该接口已废弃，如需修改分区数量，请使用ModifyTopic接口。
        /// </summary>
        /// <param name="req"><see cref="MergePartitionRequest"/></param>
        /// <returns><see cref="MergePartitionResponse"/></returns>
        public Task<MergePartitionResponse> MergePartition(MergePartitionRequest req)
        {
            return InternalRequestAsync<MergePartitionResponse>(req, "MergePartition");
        }

        /// <summary>
        /// 该接口已废弃，如需修改分区数量，请使用ModifyTopic接口。
        /// </summary>
        /// <param name="req"><see cref="MergePartitionRequest"/></param>
        /// <returns><see cref="MergePartitionResponse"/></returns>
        public MergePartitionResponse MergePartitionSync(MergePartitionRequest req)
        {
            return InternalRequestAsync<MergePartitionResponse>(req, "MergePartition")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口用于修改Agent应用
        /// </summary>
        /// <param name="req"><see cref="ModifyAgentApplicationRequest"/></param>
        /// <returns><see cref="ModifyAgentApplicationResponse"/></returns>
        public Task<ModifyAgentApplicationResponse> ModifyAgentApplication(ModifyAgentApplicationRequest req)
        {
            return InternalRequestAsync<ModifyAgentApplicationResponse>(req, "ModifyAgentApplication");
        }

        /// <summary>
        /// 本接口用于修改Agent应用
        /// </summary>
        /// <param name="req"><see cref="ModifyAgentApplicationRequest"/></param>
        /// <returns><see cref="ModifyAgentApplicationResponse"/></returns>
        public ModifyAgentApplicationResponse ModifyAgentApplicationSync(ModifyAgentApplicationRequest req)
        {
            return InternalRequestAsync<ModifyAgentApplicationResponse>(req, "ModifyAgentApplication")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口用于修改告警策略。需要至少修改一项有效内容。
        /// </summary>
        /// <param name="req"><see cref="ModifyAlarmRequest"/></param>
        /// <returns><see cref="ModifyAlarmResponse"/></returns>
        public Task<ModifyAlarmResponse> ModifyAlarm(ModifyAlarmRequest req)
        {
            return InternalRequestAsync<ModifyAlarmResponse>(req, "ModifyAlarm");
        }

        /// <summary>
        /// 本接口用于修改告警策略。需要至少修改一项有效内容。
        /// </summary>
        /// <param name="req"><see cref="ModifyAlarmRequest"/></param>
        /// <returns><see cref="ModifyAlarmResponse"/></returns>
        public ModifyAlarmResponse ModifyAlarmSync(ModifyAlarmRequest req)
        {
            return InternalRequestAsync<ModifyAlarmResponse>(req, "ModifyAlarm")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 该接口用于修改通知渠道组
        /// </summary>
        /// <param name="req"><see cref="ModifyAlarmNoticeRequest"/></param>
        /// <returns><see cref="ModifyAlarmNoticeResponse"/></returns>
        public Task<ModifyAlarmNoticeResponse> ModifyAlarmNotice(ModifyAlarmNoticeRequest req)
        {
            return InternalRequestAsync<ModifyAlarmNoticeResponse>(req, "ModifyAlarmNotice");
        }

        /// <summary>
        /// 该接口用于修改通知渠道组
        /// </summary>
        /// <param name="req"><see cref="ModifyAlarmNoticeRequest"/></param>
        /// <returns><see cref="ModifyAlarmNoticeResponse"/></returns>
        public ModifyAlarmNoticeResponse ModifyAlarmNoticeSync(ModifyAlarmNoticeRequest req)
        {
            return InternalRequestAsync<ModifyAlarmNoticeResponse>(req, "ModifyAlarmNotice")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 该接口用于修改告警屏蔽规则。当告警屏蔽规则为失效中时，无法对其进行修改
        /// </summary>
        /// <param name="req"><see cref="ModifyAlarmShieldRequest"/></param>
        /// <returns><see cref="ModifyAlarmShieldResponse"/></returns>
        public Task<ModifyAlarmShieldResponse> ModifyAlarmShield(ModifyAlarmShieldRequest req)
        {
            return InternalRequestAsync<ModifyAlarmShieldResponse>(req, "ModifyAlarmShield");
        }

        /// <summary>
        /// 该接口用于修改告警屏蔽规则。当告警屏蔽规则为失效中时，无法对其进行修改
        /// </summary>
        /// <param name="req"><see cref="ModifyAlarmShieldRequest"/></param>
        /// <returns><see cref="ModifyAlarmShieldResponse"/></returns>
        public ModifyAlarmShieldResponse ModifyAlarmShieldSync(ModifyAlarmShieldRequest req)
        {
            return InternalRequestAsync<ModifyAlarmShieldResponse>(req, "ModifyAlarmShield")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口用于修改API Key状态
        /// </summary>
        /// <param name="req"><see cref="ModifyApiKeyStatusRequest"/></param>
        /// <returns><see cref="ModifyApiKeyStatusResponse"/></returns>
        public Task<ModifyApiKeyStatusResponse> ModifyApiKeyStatus(ModifyApiKeyStatusRequest req)
        {
            return InternalRequestAsync<ModifyApiKeyStatusResponse>(req, "ModifyApiKeyStatus");
        }

        /// <summary>
        /// 本接口用于修改API Key状态
        /// </summary>
        /// <param name="req"><see cref="ModifyApiKeyStatusRequest"/></param>
        /// <returns><see cref="ModifyApiKeyStatusResponse"/></returns>
        public ModifyApiKeyStatusResponse ModifyApiKeyStatusSync(ModifyApiKeyStatusRequest req)
        {
            return InternalRequestAsync<ModifyApiKeyStatusResponse>(req, "ModifyApiKeyStatus")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改CLS投递任务
        /// </summary>
        /// <param name="req"><see cref="ModifyCLSDeliverTaskRequest"/></param>
        /// <returns><see cref="ModifyCLSDeliverTaskResponse"/></returns>
        public Task<ModifyCLSDeliverTaskResponse> ModifyCLSDeliverTask(ModifyCLSDeliverTaskRequest req)
        {
            return InternalRequestAsync<ModifyCLSDeliverTaskResponse>(req, "ModifyCLSDeliverTask");
        }

        /// <summary>
        /// 修改CLS投递任务
        /// </summary>
        /// <param name="req"><see cref="ModifyCLSDeliverTaskRequest"/></param>
        /// <returns><see cref="ModifyCLSDeliverTaskResponse"/></returns>
        public ModifyCLSDeliverTaskResponse ModifyCLSDeliverTaskSync(ModifyCLSDeliverTaskRequest req)
        {
            return InternalRequestAsync<ModifyCLSDeliverTaskResponse>(req, "ModifyCLSDeliverTask")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 内部云产品接入使用相关接口
        /// </summary>
        /// <param name="req"><see cref="ModifyCloudProductLogCollectionRequest"/></param>
        /// <returns><see cref="ModifyCloudProductLogCollectionResponse"/></returns>
        public Task<ModifyCloudProductLogCollectionResponse> ModifyCloudProductLogCollection(ModifyCloudProductLogCollectionRequest req)
        {
            return InternalRequestAsync<ModifyCloudProductLogCollectionResponse>(req, "ModifyCloudProductLogCollection");
        }

        /// <summary>
        /// 内部云产品接入使用相关接口
        /// </summary>
        /// <param name="req"><see cref="ModifyCloudProductLogCollectionRequest"/></param>
        /// <returns><see cref="ModifyCloudProductLogCollectionResponse"/></returns>
        public ModifyCloudProductLogCollectionResponse ModifyCloudProductLogCollectionSync(ModifyCloudProductLogCollectionRequest req)
        {
            return InternalRequestAsync<ModifyCloudProductLogCollectionResponse>(req, "ModifyCloudProductLogCollection")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改采集规则配置
        /// </summary>
        /// <param name="req"><see cref="ModifyConfigRequest"/></param>
        /// <returns><see cref="ModifyConfigResponse"/></returns>
        public Task<ModifyConfigResponse> ModifyConfig(ModifyConfigRequest req)
        {
            return InternalRequestAsync<ModifyConfigResponse>(req, "ModifyConfig");
        }

        /// <summary>
        /// 修改采集规则配置
        /// </summary>
        /// <param name="req"><see cref="ModifyConfigRequest"/></param>
        /// <returns><see cref="ModifyConfigResponse"/></returns>
        public ModifyConfigResponse ModifyConfigSync(ModifyConfigRequest req)
        {
            return InternalRequestAsync<ModifyConfigResponse>(req, "ModifyConfig")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口用于修改特殊采集配置任务，特殊采集配置应用于自建K8S环境的采集Agent
        /// </summary>
        /// <param name="req"><see cref="ModifyConfigExtraRequest"/></param>
        /// <returns><see cref="ModifyConfigExtraResponse"/></returns>
        public Task<ModifyConfigExtraResponse> ModifyConfigExtra(ModifyConfigExtraRequest req)
        {
            return InternalRequestAsync<ModifyConfigExtraResponse>(req, "ModifyConfigExtra");
        }

        /// <summary>
        /// 本接口用于修改特殊采集配置任务，特殊采集配置应用于自建K8S环境的采集Agent
        /// </summary>
        /// <param name="req"><see cref="ModifyConfigExtraRequest"/></param>
        /// <returns><see cref="ModifyConfigExtraResponse"/></returns>
        public ModifyConfigExtraResponse ModifyConfigExtraSync(ModifyConfigExtraRequest req)
        {
            return InternalRequestAsync<ModifyConfigExtraResponse>(req, "ModifyConfigExtra")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口用于编辑DataSight控制台
        /// </summary>
        /// <param name="req"><see cref="ModifyConsoleRequest"/></param>
        /// <returns><see cref="ModifyConsoleResponse"/></returns>
        public Task<ModifyConsoleResponse> ModifyConsole(ModifyConsoleRequest req)
        {
            return InternalRequestAsync<ModifyConsoleResponse>(req, "ModifyConsole");
        }

        /// <summary>
        /// 本接口用于编辑DataSight控制台
        /// </summary>
        /// <param name="req"><see cref="ModifyConsoleRequest"/></param>
        /// <returns><see cref="ModifyConsoleResponse"/></returns>
        public ModifyConsoleResponse ModifyConsoleSync(ModifyConsoleRequest req)
        {
            return InternalRequestAsync<ModifyConsoleResponse>(req, "ModifyConsole")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改控制台分享，目前仅允许修改有效期
        /// </summary>
        /// <param name="req"><see cref="ModifyConsoleSharingRequest"/></param>
        /// <returns><see cref="ModifyConsoleSharingResponse"/></returns>
        public Task<ModifyConsoleSharingResponse> ModifyConsoleSharing(ModifyConsoleSharingRequest req)
        {
            return InternalRequestAsync<ModifyConsoleSharingResponse>(req, "ModifyConsoleSharing");
        }

        /// <summary>
        /// 修改控制台分享，目前仅允许修改有效期
        /// </summary>
        /// <param name="req"><see cref="ModifyConsoleSharingRequest"/></param>
        /// <returns><see cref="ModifyConsoleSharingResponse"/></returns>
        public ModifyConsoleSharingResponse ModifyConsoleSharingSync(ModifyConsoleSharingRequest req)
        {
            return InternalRequestAsync<ModifyConsoleSharingResponse>(req, "ModifyConsoleSharing")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口用于修改投递Ckafka任务
        /// </summary>
        /// <param name="req"><see cref="ModifyConsumerRequest"/></param>
        /// <returns><see cref="ModifyConsumerResponse"/></returns>
        public Task<ModifyConsumerResponse> ModifyConsumer(ModifyConsumerRequest req)
        {
            return InternalRequestAsync<ModifyConsumerResponse>(req, "ModifyConsumer");
        }

        /// <summary>
        /// 本接口用于修改投递Ckafka任务
        /// </summary>
        /// <param name="req"><see cref="ModifyConsumerRequest"/></param>
        /// <returns><see cref="ModifyConsumerResponse"/></returns>
        public ModifyConsumerResponse ModifyConsumerSync(ModifyConsumerRequest req)
        {
            return InternalRequestAsync<ModifyConsumerResponse>(req, "ModifyConsumer")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 更新消费组信息
        /// </summary>
        /// <param name="req"><see cref="ModifyConsumerGroupRequest"/></param>
        /// <returns><see cref="ModifyConsumerGroupResponse"/></returns>
        public Task<ModifyConsumerGroupResponse> ModifyConsumerGroup(ModifyConsumerGroupRequest req)
        {
            return InternalRequestAsync<ModifyConsumerGroupResponse>(req, "ModifyConsumerGroup");
        }

        /// <summary>
        /// 更新消费组信息
        /// </summary>
        /// <param name="req"><see cref="ModifyConsumerGroupRequest"/></param>
        /// <returns><see cref="ModifyConsumerGroupResponse"/></returns>
        public ModifyConsumerGroupResponse ModifyConsumerGroupSync(ModifyConsumerGroupRequest req)
        {
            return InternalRequestAsync<ModifyConsumerGroupResponse>(req, "ModifyConsumerGroup")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口用于修改cos导入任务
        /// </summary>
        /// <param name="req"><see cref="ModifyCosRechargeRequest"/></param>
        /// <returns><see cref="ModifyCosRechargeResponse"/></returns>
        public Task<ModifyCosRechargeResponse> ModifyCosRecharge(ModifyCosRechargeRequest req)
        {
            return InternalRequestAsync<ModifyCosRechargeResponse>(req, "ModifyCosRecharge");
        }

        /// <summary>
        /// 本接口用于修改cos导入任务
        /// </summary>
        /// <param name="req"><see cref="ModifyCosRechargeRequest"/></param>
        /// <returns><see cref="ModifyCosRechargeResponse"/></returns>
        public ModifyCosRechargeResponse ModifyCosRechargeSync(ModifyCosRechargeRequest req)
        {
            return InternalRequestAsync<ModifyCosRechargeResponse>(req, "ModifyCosRecharge")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口用于修改仪表盘
        /// </summary>
        /// <param name="req"><see cref="ModifyDashboardRequest"/></param>
        /// <returns><see cref="ModifyDashboardResponse"/></returns>
        public Task<ModifyDashboardResponse> ModifyDashboard(ModifyDashboardRequest req)
        {
            return InternalRequestAsync<ModifyDashboardResponse>(req, "ModifyDashboard");
        }

        /// <summary>
        /// 本接口用于修改仪表盘
        /// </summary>
        /// <param name="req"><see cref="ModifyDashboardRequest"/></param>
        /// <returns><see cref="ModifyDashboardResponse"/></returns>
        public ModifyDashboardResponse ModifyDashboardSync(ModifyDashboardRequest req)
        {
            return InternalRequestAsync<ModifyDashboardResponse>(req, "ModifyDashboard")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 此接口用于修改仪表盘订阅
        /// </summary>
        /// <param name="req"><see cref="ModifyDashboardSubscribeRequest"/></param>
        /// <returns><see cref="ModifyDashboardSubscribeResponse"/></returns>
        public Task<ModifyDashboardSubscribeResponse> ModifyDashboardSubscribe(ModifyDashboardSubscribeRequest req)
        {
            return InternalRequestAsync<ModifyDashboardSubscribeResponse>(req, "ModifyDashboardSubscribe");
        }

        /// <summary>
        /// 此接口用于修改仪表盘订阅
        /// </summary>
        /// <param name="req"><see cref="ModifyDashboardSubscribeRequest"/></param>
        /// <returns><see cref="ModifyDashboardSubscribeResponse"/></returns>
        public ModifyDashboardSubscribeResponse ModifyDashboardSubscribeSync(ModifyDashboardSubscribeRequest req)
        {
            return InternalRequestAsync<ModifyDashboardSubscribeResponse>(req, "ModifyDashboardSubscribe")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口用于修改数据加工任务
        /// </summary>
        /// <param name="req"><see cref="ModifyDataTransformRequest"/></param>
        /// <returns><see cref="ModifyDataTransformResponse"/></returns>
        public Task<ModifyDataTransformResponse> ModifyDataTransform(ModifyDataTransformRequest req)
        {
            return InternalRequestAsync<ModifyDataTransformResponse>(req, "ModifyDataTransform");
        }

        /// <summary>
        /// 本接口用于修改数据加工任务
        /// </summary>
        /// <param name="req"><see cref="ModifyDataTransformRequest"/></param>
        /// <returns><see cref="ModifyDataTransformResponse"/></returns>
        public ModifyDataTransformResponse ModifyDataTransformSync(ModifyDataTransformRequest req)
        {
            return InternalRequestAsync<ModifyDataTransformResponse>(req, "ModifyDataTransform")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改DLC投递任务
        /// </summary>
        /// <param name="req"><see cref="ModifyDlcDeliverRequest"/></param>
        /// <returns><see cref="ModifyDlcDeliverResponse"/></returns>
        public Task<ModifyDlcDeliverResponse> ModifyDlcDeliver(ModifyDlcDeliverRequest req)
        {
            return InternalRequestAsync<ModifyDlcDeliverResponse>(req, "ModifyDlcDeliver");
        }

        /// <summary>
        /// 修改DLC投递任务
        /// </summary>
        /// <param name="req"><see cref="ModifyDlcDeliverRequest"/></param>
        /// <returns><see cref="ModifyDlcDeliverResponse"/></returns>
        public ModifyDlcDeliverResponse ModifyDlcDeliverSync(ModifyDlcDeliverRequest req)
        {
            return InternalRequestAsync<ModifyDlcDeliverResponse>(req, "ModifyDlcDeliver")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改es导入配置
        /// </summary>
        /// <param name="req"><see cref="ModifyEsRechargeRequest"/></param>
        /// <returns><see cref="ModifyEsRechargeResponse"/></returns>
        public Task<ModifyEsRechargeResponse> ModifyEsRecharge(ModifyEsRechargeRequest req)
        {
            return InternalRequestAsync<ModifyEsRechargeResponse>(req, "ModifyEsRecharge");
        }

        /// <summary>
        /// 修改es导入配置
        /// </summary>
        /// <param name="req"><see cref="ModifyEsRechargeRequest"/></param>
        /// <returns><see cref="ModifyEsRechargeResponse"/></returns>
        public ModifyEsRechargeResponse ModifyEsRechargeSync(ModifyEsRechargeRequest req)
        {
            return InternalRequestAsync<ModifyEsRechargeResponse>(req, "ModifyEsRecharge")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改主机指标采集配置
        /// </summary>
        /// <param name="req"><see cref="ModifyHostMetricConfigRequest"/></param>
        /// <returns><see cref="ModifyHostMetricConfigResponse"/></returns>
        public Task<ModifyHostMetricConfigResponse> ModifyHostMetricConfig(ModifyHostMetricConfigRequest req)
        {
            return InternalRequestAsync<ModifyHostMetricConfigResponse>(req, "ModifyHostMetricConfig");
        }

        /// <summary>
        /// 修改主机指标采集配置
        /// </summary>
        /// <param name="req"><see cref="ModifyHostMetricConfigRequest"/></param>
        /// <returns><see cref="ModifyHostMetricConfigResponse"/></returns>
        public ModifyHostMetricConfigResponse ModifyHostMetricConfigSync(ModifyHostMetricConfigRequest req)
        {
            return InternalRequestAsync<ModifyHostMetricConfigResponse>(req, "ModifyHostMetricConfig")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口用于修改索引配置，该接口除受默认接口请求频率限制外，针对单个日志主题，并发数不能超过1，即同一时间同一个日志主题只能有一个正在执行的索引配置修改操作。
        /// </summary>
        /// <param name="req"><see cref="ModifyIndexRequest"/></param>
        /// <returns><see cref="ModifyIndexResponse"/></returns>
        public Task<ModifyIndexResponse> ModifyIndex(ModifyIndexRequest req)
        {
            return InternalRequestAsync<ModifyIndexResponse>(req, "ModifyIndex");
        }

        /// <summary>
        /// 本接口用于修改索引配置，该接口除受默认接口请求频率限制外，针对单个日志主题，并发数不能超过1，即同一时间同一个日志主题只能有一个正在执行的索引配置修改操作。
        /// </summary>
        /// <param name="req"><see cref="ModifyIndexRequest"/></param>
        /// <returns><see cref="ModifyIndexResponse"/></returns>
        public ModifyIndexResponse ModifyIndexSync(ModifyIndexRequest req)
        {
            return InternalRequestAsync<ModifyIndexResponse>(req, "ModifyIndex")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改Kafka协议消费信息
        /// </summary>
        /// <param name="req"><see cref="ModifyKafkaConsumerRequest"/></param>
        /// <returns><see cref="ModifyKafkaConsumerResponse"/></returns>
        public Task<ModifyKafkaConsumerResponse> ModifyKafkaConsumer(ModifyKafkaConsumerRequest req)
        {
            return InternalRequestAsync<ModifyKafkaConsumerResponse>(req, "ModifyKafkaConsumer");
        }

        /// <summary>
        /// 修改Kafka协议消费信息
        /// </summary>
        /// <param name="req"><see cref="ModifyKafkaConsumerRequest"/></param>
        /// <returns><see cref="ModifyKafkaConsumerResponse"/></returns>
        public ModifyKafkaConsumerResponse ModifyKafkaConsumerSync(ModifyKafkaConsumerRequest req)
        {
            return InternalRequestAsync<ModifyKafkaConsumerResponse>(req, "ModifyKafkaConsumer")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改Kafka协议消费组点位
        /// </summary>
        /// <param name="req"><see cref="ModifyKafkaConsumerGroupOffsetRequest"/></param>
        /// <returns><see cref="ModifyKafkaConsumerGroupOffsetResponse"/></returns>
        public Task<ModifyKafkaConsumerGroupOffsetResponse> ModifyKafkaConsumerGroupOffset(ModifyKafkaConsumerGroupOffsetRequest req)
        {
            return InternalRequestAsync<ModifyKafkaConsumerGroupOffsetResponse>(req, "ModifyKafkaConsumerGroupOffset");
        }

        /// <summary>
        /// 修改Kafka协议消费组点位
        /// </summary>
        /// <param name="req"><see cref="ModifyKafkaConsumerGroupOffsetRequest"/></param>
        /// <returns><see cref="ModifyKafkaConsumerGroupOffsetResponse"/></returns>
        public ModifyKafkaConsumerGroupOffsetResponse ModifyKafkaConsumerGroupOffsetSync(ModifyKafkaConsumerGroupOffsetRequest req)
        {
            return InternalRequestAsync<ModifyKafkaConsumerGroupOffsetResponse>(req, "ModifyKafkaConsumerGroupOffset")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口用于修改Kafka数据订阅任务
        /// </summary>
        /// <param name="req"><see cref="ModifyKafkaRechargeRequest"/></param>
        /// <returns><see cref="ModifyKafkaRechargeResponse"/></returns>
        public Task<ModifyKafkaRechargeResponse> ModifyKafkaRecharge(ModifyKafkaRechargeRequest req)
        {
            return InternalRequestAsync<ModifyKafkaRechargeResponse>(req, "ModifyKafkaRecharge");
        }

        /// <summary>
        /// 本接口用于修改Kafka数据订阅任务
        /// </summary>
        /// <param name="req"><see cref="ModifyKafkaRechargeRequest"/></param>
        /// <returns><see cref="ModifyKafkaRechargeResponse"/></returns>
        public ModifyKafkaRechargeResponse ModifyKafkaRechargeSync(ModifyKafkaRechargeRequest req)
        {
            return InternalRequestAsync<ModifyKafkaRechargeResponse>(req, "ModifyKafkaRecharge")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改日志信息
        /// </summary>
        /// <param name="req"><see cref="ModifyLogRequest"/></param>
        /// <returns><see cref="ModifyLogResponse"/></returns>
        public Task<ModifyLogResponse> ModifyLog(ModifyLogRequest req)
        {
            return InternalRequestAsync<ModifyLogResponse>(req, "ModifyLog");
        }

        /// <summary>
        /// 修改日志信息
        /// </summary>
        /// <param name="req"><see cref="ModifyLogRequest"/></param>
        /// <returns><see cref="ModifyLogResponse"/></returns>
        public ModifyLogResponse ModifyLogSync(ModifyLogRequest req)
        {
            return InternalRequestAsync<ModifyLogResponse>(req, "ModifyLog")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口用于修改日志集信息
        /// </summary>
        /// <param name="req"><see cref="ModifyLogsetRequest"/></param>
        /// <returns><see cref="ModifyLogsetResponse"/></returns>
        public Task<ModifyLogsetResponse> ModifyLogset(ModifyLogsetRequest req)
        {
            return InternalRequestAsync<ModifyLogsetResponse>(req, "ModifyLogset");
        }

        /// <summary>
        /// 本接口用于修改日志集信息
        /// </summary>
        /// <param name="req"><see cref="ModifyLogsetRequest"/></param>
        /// <returns><see cref="ModifyLogsetResponse"/></returns>
        public ModifyLogsetResponse ModifyLogsetSync(ModifyLogsetRequest req)
        {
            return InternalRequestAsync<ModifyLogsetResponse>(req, "ModifyLogset")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改机器组。
        /// 注意：修改接口直接覆盖历史数据，改为本次合法入参数据，请谨慎调用此接口。
        /// </summary>
        /// <param name="req"><see cref="ModifyMachineGroupRequest"/></param>
        /// <returns><see cref="ModifyMachineGroupResponse"/></returns>
        public Task<ModifyMachineGroupResponse> ModifyMachineGroup(ModifyMachineGroupRequest req)
        {
            return InternalRequestAsync<ModifyMachineGroupResponse>(req, "ModifyMachineGroup");
        }

        /// <summary>
        /// 修改机器组。
        /// 注意：修改接口直接覆盖历史数据，改为本次合法入参数据，请谨慎调用此接口。
        /// </summary>
        /// <param name="req"><see cref="ModifyMachineGroupRequest"/></param>
        /// <returns><see cref="ModifyMachineGroupResponse"/></returns>
        public ModifyMachineGroupResponse ModifyMachineGroupSync(ModifyMachineGroupRequest req)
        {
            return InternalRequestAsync<ModifyMachineGroupResponse>(req, "ModifyMachineGroup")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建指标采集配置
        /// </summary>
        /// <param name="req"><see cref="ModifyMetricConfigRequest"/></param>
        /// <returns><see cref="ModifyMetricConfigResponse"/></returns>
        public Task<ModifyMetricConfigResponse> ModifyMetricConfig(ModifyMetricConfigRequest req)
        {
            return InternalRequestAsync<ModifyMetricConfigResponse>(req, "ModifyMetricConfig");
        }

        /// <summary>
        /// 创建指标采集配置
        /// </summary>
        /// <param name="req"><see cref="ModifyMetricConfigRequest"/></param>
        /// <returns><see cref="ModifyMetricConfigResponse"/></returns>
        public ModifyMetricConfigResponse ModifyMetricConfigSync(ModifyMetricConfigRequest req)
        {
            return InternalRequestAsync<ModifyMetricConfigResponse>(req, "ModifyMetricConfig")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改指标订阅配置
        /// </summary>
        /// <param name="req"><see cref="ModifyMetricSubscribeRequest"/></param>
        /// <returns><see cref="ModifyMetricSubscribeResponse"/></returns>
        public Task<ModifyMetricSubscribeResponse> ModifyMetricSubscribe(ModifyMetricSubscribeRequest req)
        {
            return InternalRequestAsync<ModifyMetricSubscribeResponse>(req, "ModifyMetricSubscribe");
        }

        /// <summary>
        /// 修改指标订阅配置
        /// </summary>
        /// <param name="req"><see cref="ModifyMetricSubscribeRequest"/></param>
        /// <returns><see cref="ModifyMetricSubscribeResponse"/></returns>
        public ModifyMetricSubscribeResponse ModifyMetricSubscribeSync(ModifyMetricSubscribeRequest req)
        {
            return InternalRequestAsync<ModifyMetricSubscribeResponse>(req, "ModifyMetricSubscribe")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改网络应用
        /// </summary>
        /// <param name="req"><see cref="ModifyNetworkApplicationRequest"/></param>
        /// <returns><see cref="ModifyNetworkApplicationResponse"/></returns>
        public Task<ModifyNetworkApplicationResponse> ModifyNetworkApplication(ModifyNetworkApplicationRequest req)
        {
            return InternalRequestAsync<ModifyNetworkApplicationResponse>(req, "ModifyNetworkApplication");
        }

        /// <summary>
        /// 修改网络应用
        /// </summary>
        /// <param name="req"><see cref="ModifyNetworkApplicationRequest"/></param>
        /// <returns><see cref="ModifyNetworkApplicationResponse"/></returns>
        public ModifyNetworkApplicationResponse ModifyNetworkApplicationSync(ModifyNetworkApplicationRequest req)
        {
            return InternalRequestAsync<ModifyNetworkApplicationResponse>(req, "ModifyNetworkApplication")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 该接口用于修改通知内容配置
        /// </summary>
        /// <param name="req"><see cref="ModifyNoticeContentRequest"/></param>
        /// <returns><see cref="ModifyNoticeContentResponse"/></returns>
        public Task<ModifyNoticeContentResponse> ModifyNoticeContent(ModifyNoticeContentRequest req)
        {
            return InternalRequestAsync<ModifyNoticeContentResponse>(req, "ModifyNoticeContent");
        }

        /// <summary>
        /// 该接口用于修改通知内容配置
        /// </summary>
        /// <param name="req"><see cref="ModifyNoticeContentRequest"/></param>
        /// <returns><see cref="ModifyNoticeContentResponse"/></returns>
        public ModifyNoticeContentResponse ModifyNoticeContentSync(ModifyNoticeContentRequest req)
        {
            return InternalRequestAsync<ModifyNoticeContentResponse>(req, "ModifyNoticeContent")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口用于修改定时预聚合任务
        /// </summary>
        /// <param name="req"><see cref="ModifyRecordingRuleTaskRequest"/></param>
        /// <returns><see cref="ModifyRecordingRuleTaskResponse"/></returns>
        public Task<ModifyRecordingRuleTaskResponse> ModifyRecordingRuleTask(ModifyRecordingRuleTaskRequest req)
        {
            return InternalRequestAsync<ModifyRecordingRuleTaskResponse>(req, "ModifyRecordingRuleTask");
        }

        /// <summary>
        /// 本接口用于修改定时预聚合任务
        /// </summary>
        /// <param name="req"><see cref="ModifyRecordingRuleTaskRequest"/></param>
        /// <returns><see cref="ModifyRecordingRuleTaskResponse"/></returns>
        public ModifyRecordingRuleTaskResponse ModifyRecordingRuleTaskSync(ModifyRecordingRuleTaskRequest req)
        {
            return InternalRequestAsync<ModifyRecordingRuleTaskResponse>(req, "ModifyRecordingRuleTask")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 通过yaml文件修改指标预聚合任务
        /// </summary>
        /// <param name="req"><see cref="ModifyRecordingRuleYamlTaskRequest"/></param>
        /// <returns><see cref="ModifyRecordingRuleYamlTaskResponse"/></returns>
        public Task<ModifyRecordingRuleYamlTaskResponse> ModifyRecordingRuleYamlTask(ModifyRecordingRuleYamlTaskRequest req)
        {
            return InternalRequestAsync<ModifyRecordingRuleYamlTaskResponse>(req, "ModifyRecordingRuleYamlTask");
        }

        /// <summary>
        /// 通过yaml文件修改指标预聚合任务
        /// </summary>
        /// <param name="req"><see cref="ModifyRecordingRuleYamlTaskRequest"/></param>
        /// <returns><see cref="ModifyRecordingRuleYamlTaskResponse"/></returns>
        public ModifyRecordingRuleYamlTaskResponse ModifyRecordingRuleYamlTaskSync(ModifyRecordingRuleYamlTaskRequest req)
        {
            return InternalRequestAsync<ModifyRecordingRuleYamlTaskResponse>(req, "ModifyRecordingRuleYamlTask")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改RemoteWrite任务
        /// </summary>
        /// <param name="req"><see cref="ModifyRemoteWriteTaskRequest"/></param>
        /// <returns><see cref="ModifyRemoteWriteTaskResponse"/></returns>
        public Task<ModifyRemoteWriteTaskResponse> ModifyRemoteWriteTask(ModifyRemoteWriteTaskRequest req)
        {
            return InternalRequestAsync<ModifyRemoteWriteTaskResponse>(req, "ModifyRemoteWriteTask");
        }

        /// <summary>
        /// 修改RemoteWrite任务
        /// </summary>
        /// <param name="req"><see cref="ModifyRemoteWriteTaskRequest"/></param>
        /// <returns><see cref="ModifyRemoteWriteTaskResponse"/></returns>
        public ModifyRemoteWriteTaskResponse ModifyRemoteWriteTaskSync(ModifyRemoteWriteTaskRequest req)
        {
            return InternalRequestAsync<ModifyRemoteWriteTaskResponse>(req, "ModifyRemoteWriteTask")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 编辑工作区基本信息。支持改名（仍需保持租户内唯一）和修改描述，主题地域 Region 不可修改。
        /// </summary>
        /// <param name="req"><see cref="ModifyResourceGraphRequest"/></param>
        /// <returns><see cref="ModifyResourceGraphResponse"/></returns>
        public Task<ModifyResourceGraphResponse> ModifyResourceGraph(ModifyResourceGraphRequest req)
        {
            return InternalRequestAsync<ModifyResourceGraphResponse>(req, "ModifyResourceGraph");
        }

        /// <summary>
        /// 编辑工作区基本信息。支持改名（仍需保持租户内唯一）和修改描述，主题地域 Region 不可修改。
        /// </summary>
        /// <param name="req"><see cref="ModifyResourceGraphRequest"/></param>
        /// <returns><see cref="ModifyResourceGraphResponse"/></returns>
        public ModifyResourceGraphResponse ModifyResourceGraphSync(ModifyResourceGraphRequest req)
        {
            return InternalRequestAsync<ModifyResourceGraphResponse>(req, "ModifyResourceGraph")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改资源图谱实体与日志主题关系
        /// </summary>
        /// <param name="req"><see cref="ModifyResourceGraphEntityTopicsRelationRequest"/></param>
        /// <returns><see cref="ModifyResourceGraphEntityTopicsRelationResponse"/></returns>
        public Task<ModifyResourceGraphEntityTopicsRelationResponse> ModifyResourceGraphEntityTopicsRelation(ModifyResourceGraphEntityTopicsRelationRequest req)
        {
            return InternalRequestAsync<ModifyResourceGraphEntityTopicsRelationResponse>(req, "ModifyResourceGraphEntityTopicsRelation");
        }

        /// <summary>
        /// 修改资源图谱实体与日志主题关系
        /// </summary>
        /// <param name="req"><see cref="ModifyResourceGraphEntityTopicsRelationRequest"/></param>
        /// <returns><see cref="ModifyResourceGraphEntityTopicsRelationResponse"/></returns>
        public ModifyResourceGraphEntityTopicsRelationResponse ModifyResourceGraphEntityTopicsRelationSync(ModifyResourceGraphEntityTopicsRelationRequest req)
        {
            return InternalRequestAsync<ModifyResourceGraphEntityTopicsRelationResponse>(req, "ModifyResourceGraphEntityTopicsRelation")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 编辑已接入云产品的实例选择、eBPF 规则、日志主题配置。
        /// </summary>
        /// <param name="req"><see cref="ModifyResourceGraphProductIngestTaskRequest"/></param>
        /// <returns><see cref="ModifyResourceGraphProductIngestTaskResponse"/></returns>
        public Task<ModifyResourceGraphProductIngestTaskResponse> ModifyResourceGraphProductIngestTask(ModifyResourceGraphProductIngestTaskRequest req)
        {
            return InternalRequestAsync<ModifyResourceGraphProductIngestTaskResponse>(req, "ModifyResourceGraphProductIngestTask");
        }

        /// <summary>
        /// 编辑已接入云产品的实例选择、eBPF 规则、日志主题配置。
        /// </summary>
        /// <param name="req"><see cref="ModifyResourceGraphProductIngestTaskRequest"/></param>
        /// <returns><see cref="ModifyResourceGraphProductIngestTaskResponse"/></returns>
        public ModifyResourceGraphProductIngestTaskResponse ModifyResourceGraphProductIngestTaskSync(ModifyResourceGraphProductIngestTaskRequest req)
        {
            return InternalRequestAsync<ModifyResourceGraphProductIngestTaskResponse>(req, "ModifyResourceGraphProductIngestTask")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口用于修改aws导入任务
        /// </summary>
        /// <param name="req"><see cref="ModifyS3RechargeRequest"/></param>
        /// <returns><see cref="ModifyS3RechargeResponse"/></returns>
        public Task<ModifyS3RechargeResponse> ModifyS3Recharge(ModifyS3RechargeRequest req)
        {
            return InternalRequestAsync<ModifyS3RechargeResponse>(req, "ModifyS3Recharge");
        }

        /// <summary>
        /// 本接口用于修改aws导入任务
        /// </summary>
        /// <param name="req"><see cref="ModifyS3RechargeRequest"/></param>
        /// <returns><see cref="ModifyS3RechargeResponse"/></returns>
        public ModifyS3RechargeResponse ModifyS3RechargeSync(ModifyS3RechargeRequest req)
        {
            return InternalRequestAsync<ModifyS3RechargeResponse>(req, "ModifyS3Recharge")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口用于修改定时SQL分析任务
        /// </summary>
        /// <param name="req"><see cref="ModifyScheduledSqlRequest"/></param>
        /// <returns><see cref="ModifyScheduledSqlResponse"/></returns>
        public Task<ModifyScheduledSqlResponse> ModifyScheduledSql(ModifyScheduledSqlRequest req)
        {
            return InternalRequestAsync<ModifyScheduledSqlResponse>(req, "ModifyScheduledSql");
        }

        /// <summary>
        /// 本接口用于修改定时SQL分析任务
        /// </summary>
        /// <param name="req"><see cref="ModifyScheduledSqlRequest"/></param>
        /// <returns><see cref="ModifyScheduledSqlResponse"/></returns>
        public ModifyScheduledSqlResponse ModifyScheduledSqlSync(ModifyScheduledSqlRequest req)
        {
            return InternalRequestAsync<ModifyScheduledSqlResponse>(req, "ModifyScheduledSql")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改查询视图
        /// </summary>
        /// <param name="req"><see cref="ModifySearchViewRequest"/></param>
        /// <returns><see cref="ModifySearchViewResponse"/></returns>
        public Task<ModifySearchViewResponse> ModifySearchView(ModifySearchViewRequest req)
        {
            return InternalRequestAsync<ModifySearchViewResponse>(req, "ModifySearchView");
        }

        /// <summary>
        /// 修改查询视图
        /// </summary>
        /// <param name="req"><see cref="ModifySearchViewRequest"/></param>
        /// <returns><see cref="ModifySearchViewResponse"/></returns>
        public ModifySearchViewResponse ModifySearchViewSync(ModifySearchViewRequest req)
        {
            return InternalRequestAsync<ModifySearchViewResponse>(req, "ModifySearchView")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改现有的投递规则，客户如果使用此接口，需要自行处理CLS对指定bucket的写权限。
        /// </summary>
        /// <param name="req"><see cref="ModifyShipperRequest"/></param>
        /// <returns><see cref="ModifyShipperResponse"/></returns>
        public Task<ModifyShipperResponse> ModifyShipper(ModifyShipperRequest req)
        {
            return InternalRequestAsync<ModifyShipperResponse>(req, "ModifyShipper");
        }

        /// <summary>
        /// 修改现有的投递规则，客户如果使用此接口，需要自行处理CLS对指定bucket的写权限。
        /// </summary>
        /// <param name="req"><see cref="ModifyShipperRequest"/></param>
        /// <returns><see cref="ModifyShipperResponse"/></returns>
        public ModifyShipperResponse ModifyShipperSync(ModifyShipperRequest req)
        {
            return InternalRequestAsync<ModifyShipperResponse>(req, "ModifyShipper")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改splunk投递任务相关信息
        /// </summary>
        /// <param name="req"><see cref="ModifySplunkDeliverRequest"/></param>
        /// <returns><see cref="ModifySplunkDeliverResponse"/></returns>
        public Task<ModifySplunkDeliverResponse> ModifySplunkDeliver(ModifySplunkDeliverRequest req)
        {
            return InternalRequestAsync<ModifySplunkDeliverResponse>(req, "ModifySplunkDeliver");
        }

        /// <summary>
        /// 修改splunk投递任务相关信息
        /// </summary>
        /// <param name="req"><see cref="ModifySplunkDeliverRequest"/></param>
        /// <returns><see cref="ModifySplunkDeliverResponse"/></returns>
        public ModifySplunkDeliverResponse ModifySplunkDeliverSync(ModifySplunkDeliverRequest req)
        {
            return InternalRequestAsync<ModifySplunkDeliverResponse>(req, "ModifySplunkDeliver")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口用于修改日志或指标主题。
        /// </summary>
        /// <param name="req"><see cref="ModifyTopicRequest"/></param>
        /// <returns><see cref="ModifyTopicResponse"/></returns>
        public Task<ModifyTopicResponse> ModifyTopic(ModifyTopicRequest req)
        {
            return InternalRequestAsync<ModifyTopicResponse>(req, "ModifyTopic");
        }

        /// <summary>
        /// 本接口用于修改日志或指标主题。
        /// </summary>
        /// <param name="req"><see cref="ModifyTopicRequest"/></param>
        /// <returns><see cref="ModifyTopicResponse"/></returns>
        public ModifyTopicResponse ModifyTopicSync(ModifyTopicRequest req)
        {
            return InternalRequestAsync<ModifyTopicResponse>(req, "ModifyTopic")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 该接口用于修改告警渠道回调配置。
        /// </summary>
        /// <param name="req"><see cref="ModifyWebCallbackRequest"/></param>
        /// <returns><see cref="ModifyWebCallbackResponse"/></returns>
        public Task<ModifyWebCallbackResponse> ModifyWebCallback(ModifyWebCallbackRequest req)
        {
            return InternalRequestAsync<ModifyWebCallbackResponse>(req, "ModifyWebCallback");
        }

        /// <summary>
        /// 该接口用于修改告警渠道回调配置。
        /// </summary>
        /// <param name="req"><see cref="ModifyWebCallbackRequest"/></param>
        /// <returns><see cref="ModifyWebCallbackResponse"/></returns>
        public ModifyWebCallbackResponse ModifyWebCallbackSync(ModifyWebCallbackRequest req)
        {
            return InternalRequestAsync<ModifyWebCallbackResponse>(req, "ModifyWebCallback")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口用于创建OpenClaw依赖的资源与索引
        /// </summary>
        /// <param name="req"><see cref="OpenClawServiceRequest"/></param>
        /// <returns><see cref="OpenClawServiceResponse"/></returns>
        public Task<OpenClawServiceResponse> OpenClawService(OpenClawServiceRequest req)
        {
            return InternalRequestAsync<OpenClawServiceResponse>(req, "OpenClawService");
        }

        /// <summary>
        /// 本接口用于创建OpenClaw依赖的资源与索引
        /// </summary>
        /// <param name="req"><see cref="OpenClawServiceRequest"/></param>
        /// <returns><see cref="OpenClawServiceResponse"/></returns>
        public OpenClawServiceResponse OpenClawServiceSync(OpenClawServiceRequest req)
        {
            return InternalRequestAsync<OpenClawServiceResponse>(req, "OpenClawService")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 开通日志服务
        /// API 中 Region 填写任意一个地域均可开通所有地域的 CLS，建议使用广州(ap-guangzhou)
        /// </summary>
        /// <param name="req"><see cref="OpenClsServiceRequest"/></param>
        /// <returns><see cref="OpenClsServiceResponse"/></returns>
        public Task<OpenClsServiceResponse> OpenClsService(OpenClsServiceRequest req)
        {
            return InternalRequestAsync<OpenClsServiceResponse>(req, "OpenClsService");
        }

        /// <summary>
        /// 开通日志服务
        /// API 中 Region 填写任意一个地域均可开通所有地域的 CLS，建议使用广州(ap-guangzhou)
        /// </summary>
        /// <param name="req"><see cref="OpenClsServiceRequest"/></param>
        /// <returns><see cref="OpenClsServiceResponse"/></returns>
        public OpenClsServiceResponse OpenClsServiceSync(OpenClsServiceRequest req)
        {
            return InternalRequestAsync<OpenClsServiceResponse>(req, "OpenClsService")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 打开Kafka协议消费功能
        /// </summary>
        /// <param name="req"><see cref="OpenKafkaConsumerRequest"/></param>
        /// <returns><see cref="OpenKafkaConsumerResponse"/></returns>
        public Task<OpenKafkaConsumerResponse> OpenKafkaConsumer(OpenKafkaConsumerRequest req)
        {
            return InternalRequestAsync<OpenKafkaConsumerResponse>(req, "OpenKafkaConsumer");
        }

        /// <summary>
        /// 打开Kafka协议消费功能
        /// </summary>
        /// <param name="req"><see cref="OpenKafkaConsumerRequest"/></param>
        /// <returns><see cref="OpenKafkaConsumerResponse"/></returns>
        public OpenKafkaConsumerResponse OpenKafkaConsumerSync(OpenKafkaConsumerRequest req)
        {
            return InternalRequestAsync<OpenKafkaConsumerResponse>(req, "OpenKafkaConsumer")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口用于预览Kafka数据订阅任务客户日志信息
        /// </summary>
        /// <param name="req"><see cref="PreviewKafkaRechargeRequest"/></param>
        /// <returns><see cref="PreviewKafkaRechargeResponse"/></returns>
        public Task<PreviewKafkaRechargeResponse> PreviewKafkaRecharge(PreviewKafkaRechargeRequest req)
        {
            return InternalRequestAsync<PreviewKafkaRechargeResponse>(req, "PreviewKafkaRecharge");
        }

        /// <summary>
        /// 本接口用于预览Kafka数据订阅任务客户日志信息
        /// </summary>
        /// <param name="req"><see cref="PreviewKafkaRechargeRequest"/></param>
        /// <returns><see cref="PreviewKafkaRechargeResponse"/></returns>
        public PreviewKafkaRechargeResponse PreviewKafkaRechargeSync(PreviewKafkaRechargeRequest req)
        {
            return InternalRequestAsync<PreviewKafkaRechargeResponse>(req, "PreviewKafkaRecharge")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询指定时刻指标的最新值。
        /// 如果该时刻向前推5分钟内均无指标数据，则无相应的查询结果。
        /// </summary>
        /// <param name="req"><see cref="QueryMetricRequest"/></param>
        /// <returns><see cref="QueryMetricResponse"/></returns>
        public Task<QueryMetricResponse> QueryMetric(QueryMetricRequest req)
        {
            return InternalRequestAsync<QueryMetricResponse>(req, "QueryMetric");
        }

        /// <summary>
        /// 查询指定时刻指标的最新值。
        /// 如果该时刻向前推5分钟内均无指标数据，则无相应的查询结果。
        /// </summary>
        /// <param name="req"><see cref="QueryMetricRequest"/></param>
        /// <returns><see cref="QueryMetricResponse"/></returns>
        public QueryMetricResponse QueryMetricSync(QueryMetricRequest req)
        {
            return InternalRequestAsync<QueryMetricResponse>(req, "QueryMetric")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询指定时间范围内指标的变化趋势
        /// </summary>
        /// <param name="req"><see cref="QueryRangeMetricRequest"/></param>
        /// <returns><see cref="QueryRangeMetricResponse"/></returns>
        public Task<QueryRangeMetricResponse> QueryRangeMetric(QueryRangeMetricRequest req)
        {
            return InternalRequestAsync<QueryRangeMetricResponse>(req, "QueryRangeMetric");
        }

        /// <summary>
        /// 查询指定时间范围内指标的变化趋势
        /// </summary>
        /// <param name="req"><see cref="QueryRangeMetricRequest"/></param>
        /// <returns><see cref="QueryRangeMetricResponse"/></returns>
        public QueryRangeMetricResponse QueryRangeMetricSync(QueryRangeMetricRequest req)
        {
            return InternalRequestAsync<QueryRangeMetricResponse>(req, "QueryRangeMetric")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 重试资源图谱
        /// </summary>
        /// <param name="req"><see cref="RetryResourceGraphRequest"/></param>
        /// <returns><see cref="RetryResourceGraphResponse"/></returns>
        public Task<RetryResourceGraphResponse> RetryResourceGraph(RetryResourceGraphRequest req)
        {
            return InternalRequestAsync<RetryResourceGraphResponse>(req, "RetryResourceGraph");
        }

        /// <summary>
        /// 重试资源图谱
        /// </summary>
        /// <param name="req"><see cref="RetryResourceGraphRequest"/></param>
        /// <returns><see cref="RetryResourceGraphResponse"/></returns>
        public RetryResourceGraphResponse RetryResourceGraphSync(RetryResourceGraphRequest req)
        {
            return InternalRequestAsync<RetryResourceGraphResponse>(req, "RetryResourceGraph")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 重试初始化资源图谱工作区
        /// </summary>
        /// <param name="req"><see cref="RetryResourceGraphProductIngestTaskRequest"/></param>
        /// <returns><see cref="RetryResourceGraphProductIngestTaskResponse"/></returns>
        public Task<RetryResourceGraphProductIngestTaskResponse> RetryResourceGraphProductIngestTask(RetryResourceGraphProductIngestTaskRequest req)
        {
            return InternalRequestAsync<RetryResourceGraphProductIngestTaskResponse>(req, "RetryResourceGraphProductIngestTask");
        }

        /// <summary>
        /// 重试初始化资源图谱工作区
        /// </summary>
        /// <param name="req"><see cref="RetryResourceGraphProductIngestTaskRequest"/></param>
        /// <returns><see cref="RetryResourceGraphProductIngestTaskResponse"/></returns>
        public RetryResourceGraphProductIngestTaskResponse RetryResourceGraphProductIngestTaskSync(RetryResourceGraphProductIngestTaskRequest req)
        {
            return InternalRequestAsync<RetryResourceGraphProductIngestTaskResponse>(req, "RetryResourceGraphProductIngestTask")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 重试失败的投递任务
        /// </summary>
        /// <param name="req"><see cref="RetryShipperTaskRequest"/></param>
        /// <returns><see cref="RetryShipperTaskResponse"/></returns>
        public Task<RetryShipperTaskResponse> RetryShipperTask(RetryShipperTaskRequest req)
        {
            return InternalRequestAsync<RetryShipperTaskResponse>(req, "RetryShipperTask");
        }

        /// <summary>
        /// 重试失败的投递任务
        /// </summary>
        /// <param name="req"><see cref="RetryShipperTaskRequest"/></param>
        /// <returns><see cref="RetryShipperTaskResponse"/></returns>
        public RetryShipperTaskResponse RetryShipperTaskSync(RetryShipperTaskRequest req)
        {
            return InternalRequestAsync<RetryShipperTaskResponse>(req, "RetryShipperTask")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口用于预览cos导入信息
        /// </summary>
        /// <param name="req"><see cref="SearchCosRechargeInfoRequest"/></param>
        /// <returns><see cref="SearchCosRechargeInfoResponse"/></returns>
        public Task<SearchCosRechargeInfoResponse> SearchCosRechargeInfo(SearchCosRechargeInfoRequest req)
        {
            return InternalRequestAsync<SearchCosRechargeInfoResponse>(req, "SearchCosRechargeInfo");
        }

        /// <summary>
        /// 本接口用于预览cos导入信息
        /// </summary>
        /// <param name="req"><see cref="SearchCosRechargeInfoRequest"/></param>
        /// <returns><see cref="SearchCosRechargeInfoResponse"/></returns>
        public SearchCosRechargeInfoResponse SearchCosRechargeInfoSync(SearchCosRechargeInfoRequest req)
        {
            return InternalRequestAsync<SearchCosRechargeInfoResponse>(req, "SearchCosRechargeInfo")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 此接口用于预览仪表盘订阅
        /// </summary>
        /// <param name="req"><see cref="SearchDashboardSubscribeRequest"/></param>
        /// <returns><see cref="SearchDashboardSubscribeResponse"/></returns>
        public Task<SearchDashboardSubscribeResponse> SearchDashboardSubscribe(SearchDashboardSubscribeRequest req)
        {
            return InternalRequestAsync<SearchDashboardSubscribeResponse>(req, "SearchDashboardSubscribe");
        }

        /// <summary>
        /// 此接口用于预览仪表盘订阅
        /// </summary>
        /// <param name="req"><see cref="SearchDashboardSubscribeRequest"/></param>
        /// <returns><see cref="SearchDashboardSubscribeResponse"/></returns>
        public SearchDashboardSubscribeResponse SearchDashboardSubscribeSync(SearchDashboardSubscribeRequest req)
        {
            return InternalRequestAsync<SearchDashboardSubscribeResponse>(req, "SearchDashboardSubscribe")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口用于检索分析日志，使用该接口时请注意如下事项：
        /// 1. 该接口除受默认接口请求频率限制外，针对单个日志主题，查询并发数不能超过15。
        /// 2. API返回数据包最大49MB，建议启用 gzip 压缩（HTTP Request Header Accept-Encoding:gzip）。
        /// </summary>
        /// <param name="req"><see cref="SearchLogRequest"/></param>
        /// <returns><see cref="SearchLogResponse"/></returns>
        public Task<SearchLogResponse> SearchLog(SearchLogRequest req)
        {
            return InternalRequestAsync<SearchLogResponse>(req, "SearchLog");
        }

        /// <summary>
        /// 本接口用于检索分析日志，使用该接口时请注意如下事项：
        /// 1. 该接口除受默认接口请求频率限制外，针对单个日志主题，查询并发数不能超过15。
        /// 2. API返回数据包最大49MB，建议启用 gzip 压缩（HTTP Request Header Accept-Encoding:gzip）。
        /// </summary>
        /// <param name="req"><see cref="SearchLogRequest"/></param>
        /// <returns><see cref="SearchLogResponse"/></returns>
        public SearchLogResponse SearchLogSync(SearchLogRequest req)
        {
            return InternalRequestAsync<SearchLogResponse>(req, "SearchLog")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口用于预览aws导入信息
        /// </summary>
        /// <param name="req"><see cref="SearchS3RechargeInfoRequest"/></param>
        /// <returns><see cref="SearchS3RechargeInfoResponse"/></returns>
        public Task<SearchS3RechargeInfoResponse> SearchS3RechargeInfo(SearchS3RechargeInfoRequest req)
        {
            return InternalRequestAsync<SearchS3RechargeInfoResponse>(req, "SearchS3RechargeInfo");
        }

        /// <summary>
        /// 本接口用于预览aws导入信息
        /// </summary>
        /// <param name="req"><see cref="SearchS3RechargeInfoRequest"/></param>
        /// <returns><see cref="SearchS3RechargeInfoResponse"/></returns>
        public SearchS3RechargeInfoResponse SearchS3RechargeInfoSync(SearchS3RechargeInfoRequest req)
        {
            return InternalRequestAsync<SearchS3RechargeInfoResponse>(req, "SearchS3RechargeInfo")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 消费组心跳
        /// </summary>
        /// <param name="req"><see cref="SendConsumerHeartbeatRequest"/></param>
        /// <returns><see cref="SendConsumerHeartbeatResponse"/></returns>
        public Task<SendConsumerHeartbeatResponse> SendConsumerHeartbeat(SendConsumerHeartbeatRequest req)
        {
            return InternalRequestAsync<SendConsumerHeartbeatResponse>(req, "SendConsumerHeartbeat");
        }

        /// <summary>
        /// 消费组心跳
        /// </summary>
        /// <param name="req"><see cref="SendConsumerHeartbeatRequest"/></param>
        /// <returns><see cref="SendConsumerHeartbeatResponse"/></returns>
        public SendConsumerHeartbeatResponse SendConsumerHeartbeatSync(SendConsumerHeartbeatRequest req)
        {
            return InternalRequestAsync<SendConsumerHeartbeatResponse>(req, "SendConsumerHeartbeat")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 该接口已废弃，如需修改分区数量，请使用ModifyTopic接口。
        /// </summary>
        /// <param name="req"><see cref="SplitPartitionRequest"/></param>
        /// <returns><see cref="SplitPartitionResponse"/></returns>
        public Task<SplitPartitionResponse> SplitPartition(SplitPartitionRequest req)
        {
            return InternalRequestAsync<SplitPartitionResponse>(req, "SplitPartition");
        }

        /// <summary>
        /// 该接口已废弃，如需修改分区数量，请使用ModifyTopic接口。
        /// </summary>
        /// <param name="req"><see cref="SplitPartitionRequest"/></param>
        /// <returns><see cref="SplitPartitionResponse"/></returns>
        public SplitPartitionResponse SplitPartitionSync(SplitPartitionRequest req)
        {
            return InternalRequestAsync<SplitPartitionResponse>(req, "SplitPartition")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// ## 提示
        /// 为了保障您日志数据的可靠性以及更高效地使用日志服务，建议您使用CLS优化后的接口[上传结构化日志](https://cloud.tencent.com/document/product/614/16873)。
        /// 
        /// 同时我们给此接口专门优化定制了多个语言版本的SDK供您选择，SDK提供统一的异步发送、资源控制、自动重试、优雅关闭、感知上报等功能，使上报日志功能更完善，详情请参考[SDK采集](https://cloud.tencent.com/document/product/614/67157)。
        /// 
        /// 同时云API上传日志接口也支持同步上传日志数据，如果您选择继续使用此接口请参考下文。
        /// 
        /// ## 功能描述
        /// 
        /// 本接口用于将日志写入到指定的日志主题。
        /// 
        /// #### 输入参数(pb二进制流，位于body中)
        /// 
        /// | 字段名       | 类型    | 位置 | 必须 | 含义                                                         |
        /// | ------------ | ------- | ---- | ---- | ------------------------------------------------------------ |
        /// | logGroupList | message | pb   | 是   | logGroup 列表，封装好的日志组列表内容，建议 logGroup 数量不要超过5个 |
        /// 
        /// LogGroup 说明：
        /// 
        /// | 字段名      | 是否必选 | 含义                                                         |
        /// | ----------- | -------- | ------------------------------------------------------------ |
        /// | logs        | 是       | 日志数组，表示有多个 Log 组成的集合，一个 Log 表示一条日志，一个 LogGroup 中 Log 个数不能超过10000 |
        /// | contextFlow | 否       | LogGroup 的唯一ID，需要使用上下文功能时传入。格式："{上下文ID}-{LogGroupID}"。<br>上下文ID：唯一标识一个上下文（连续滚动的一系列日志文件，或者是需要保序的一系列日志），16进制64位整型字符串。<br>LogGroupID：连续递增的一串整型，16进制64位整型字符串。样例："102700A66102516A-59F59"。                        |
        /// | filename    | 否       | 日志文件名                                                   |
        /// | source      | 否       | 日志来源，一般使用机器 IP 作为标识                           |
        /// | logTags     | 否       | 日志的标签列表                                               |
        /// 
        /// Log 说明：
        /// 
        /// | 字段名   | 是否必选 | 含义                                                         |
        /// | -------- | -------- | ------------------------------------------------------------ |
        /// | time     | 是       | 日志时间（Unix 格式时间戳），支持秒、毫秒、微秒，建议采用毫秒      |
        /// | contents | 否       | key-value 格式的日志内容，表示一条日志里的多个 key-value 组合 |
        /// 
        /// Content 说明：
        /// 
        /// | 字段名 | 是否必选 | 含义                                                         |
        /// | ------ | -------- | ------------------------------------------------------------ |
        /// | key    | 是       | 单条日志里某个字段组的 key 值，不能以`_`开头                 |
        /// | value  | 是       | 单条日志某个字段组的 value 值，单条日志 value 不能超过1MB，LogGroup 中所有 value 总和不能超过5MB |
        /// 
        /// LogTag 说明：
        /// 
        /// | 字段名 | 是否必选 | 含义                             |
        /// | ------ | -------- | -------------------------------- |
        /// | key    | 是       | 自定义的标签 key                 |
        /// | value  | 是       | 自定义的标签 key 对应的 value 值 |
        /// 
        /// ## PB 编译示例
        /// 
        /// 本示例将说明如何使用官方 protoc 编译工具将 PB 描述文件 编译生成为 C++ 语言可调用的上传日志接口。
        /// 
        /// > ?目前 protoc 官方支持 Java、C++、Python 等语言的编译，详情请参见 [protoc](https://github.com/protocolbuffers/protobuf)。
        /// 
        /// #### 1. 安装 Protocol Buffer
        /// 
        /// 下载 [Protocol Buffer](https://main.qcloudimg.com/raw/d7810aaf8b3073fbbc9d4049c21532aa/protobuf-2.6.1.tar.gz) ，解压并安装。示例版本为 protobuf 2.6.1，环境为 Centos 7.3 系统。 解压`protobuf-2.6.1.tar.gz`压缩包至`/usr/local`目录并进入该目录，执行命令如下：
        /// 
        /// ```
        /// tar -zxvf protobuf-2.6.1.tar.gz -C /usr/local/ && cd /usr/local/protobuf-2.6.1
        /// ```
        /// 
        /// 开始编译和安装，配置环境变量，执行命令如下：
        /// 
        /// ```
        /// [root@VM_0_8_centos protobuf-2.6.1]# ./configure 
        /// [root@VM_0_8_centos protobuf-2.6.1]# make && make install
        /// [root@VM_0_8_centos protobuf-2.6.1]# export PATH=$PATH:/usr/local/protobuf-2.6.1/bin
        /// ```
        /// 
        /// 编译成功后，您可以使用以下命令查看版本：
        /// 
        /// ```
        /// [root@VM_0_8_centos protobuf-2.6.1]# protoc --version
        /// liprotoc 2.6.1
        /// ```
        /// 
        /// #### 2. 创建 PB 描述文件
        /// 
        /// PB 描述文件是通信双方约定的数据交换格式，上传日志时须将规定的协议格式编译成对应语言版本的调用接口，然后添加到工程代码里，详情请参见 [protoc](https://github.com/protocolbuffers/protobuf) 。
        /// 
        /// 以日志服务所规定的 PB 数据格式内容为准， 在本地创建 PB 消息描述文件 cls.proto。
        /// 
        /// > !PB 描述文件内容不可更改，且文件名须以`.proto`结尾。
        /// 
        /// cls.proto 内容（PB 描述文件）如下：
        /// 
        /// ```
        /// package cls;
        /// 
        /// message Log
        /// {
        ///     message Content
        ///     {
        ///         required string key   = 1; // 每组字段的 key
        ///         required string value = 2; // 每组字段的 value
        ///     }
        ///     required int64   time     = 1; // 时间戳，UNIX时间格式
        ///     repeated Content contents = 2; // 一条日志里的多个kv组合
        /// }
        /// 
        /// message LogTag
        /// {
        ///     required string key       = 1;
        ///     required string value     = 2;
        /// }
        /// 
        /// message LogGroup
        /// {
        ///     repeated Log    logs        = 1; // 多条日志合成的日志数组
        ///     optional string contextFlow = 2; // 目前暂无效用
        ///     optional string filename    = 3; // 日志文件名
        ///     optional string source      = 4; // 日志来源，一般使用机器IP
        ///     repeated LogTag logTags     = 5;
        /// }
        /// 
        /// message LogGroupList
        /// {
        ///     repeated LogGroup logGroupList = 1; // 日志组列表
        /// }
        /// ```
        /// 
        /// #### 3. 编译生成
        /// 
        /// 此例中，使用 proto 编译器生成 C++ 语言的文件，在 cls.proto 文件的同一目录下，执行如下编译命令：
        /// 
        /// ```
        /// protoc --cpp_out=./ ./cls.proto 
        /// ```
        /// 
        /// > ?`--cpp_out=./`表示编译成 cpp 格式并输出当前目录下，`./cls.proto`表示位于当前目录下的 cls.proto 描述文件。
        /// 
        /// 编译成功后，会输出对应语言的代码文件。此例会生成 cls.pb.h 头文件和 [cls.pb.cc](http://cls.pb.cc) 代码实现文件，如下所示：
        /// 
        /// ```
        /// [root@VM_0_8_centos protobuf-2.6.1]# protoc --cpp_out=./ ./cls.proto
        /// [root@VM_0_8_centos protobuf-2.6.1]# ls
        /// cls.pb.cc cls.pb.h cls.proto
        /// ```
        /// 
        /// #### 4. 调用
        /// 
        /// 将生成的 cls.pb.h 头文件引入代码中，调用接口进行数据格式封装。
        /// </summary>
        /// <param name="req"><see cref="UploadLogRequest"/></param>
        /// <returns><see cref="UploadLogResponse"/></returns>
        public Task<UploadLogResponse> UploadLog(UploadLogRequest req)
        {
            return InternalRequestAsync<UploadLogResponse>(req, "UploadLog");
        }

        /// <summary>
        /// ## 提示
        /// 为了保障您日志数据的可靠性以及更高效地使用日志服务，建议您使用CLS优化后的接口[上传结构化日志](https://cloud.tencent.com/document/product/614/16873)。
        /// 
        /// 同时我们给此接口专门优化定制了多个语言版本的SDK供您选择，SDK提供统一的异步发送、资源控制、自动重试、优雅关闭、感知上报等功能，使上报日志功能更完善，详情请参考[SDK采集](https://cloud.tencent.com/document/product/614/67157)。
        /// 
        /// 同时云API上传日志接口也支持同步上传日志数据，如果您选择继续使用此接口请参考下文。
        /// 
        /// ## 功能描述
        /// 
        /// 本接口用于将日志写入到指定的日志主题。
        /// 
        /// #### 输入参数(pb二进制流，位于body中)
        /// 
        /// | 字段名       | 类型    | 位置 | 必须 | 含义                                                         |
        /// | ------------ | ------- | ---- | ---- | ------------------------------------------------------------ |
        /// | logGroupList | message | pb   | 是   | logGroup 列表，封装好的日志组列表内容，建议 logGroup 数量不要超过5个 |
        /// 
        /// LogGroup 说明：
        /// 
        /// | 字段名      | 是否必选 | 含义                                                         |
        /// | ----------- | -------- | ------------------------------------------------------------ |
        /// | logs        | 是       | 日志数组，表示有多个 Log 组成的集合，一个 Log 表示一条日志，一个 LogGroup 中 Log 个数不能超过10000 |
        /// | contextFlow | 否       | LogGroup 的唯一ID，需要使用上下文功能时传入。格式："{上下文ID}-{LogGroupID}"。<br>上下文ID：唯一标识一个上下文（连续滚动的一系列日志文件，或者是需要保序的一系列日志），16进制64位整型字符串。<br>LogGroupID：连续递增的一串整型，16进制64位整型字符串。样例："102700A66102516A-59F59"。                        |
        /// | filename    | 否       | 日志文件名                                                   |
        /// | source      | 否       | 日志来源，一般使用机器 IP 作为标识                           |
        /// | logTags     | 否       | 日志的标签列表                                               |
        /// 
        /// Log 说明：
        /// 
        /// | 字段名   | 是否必选 | 含义                                                         |
        /// | -------- | -------- | ------------------------------------------------------------ |
        /// | time     | 是       | 日志时间（Unix 格式时间戳），支持秒、毫秒、微秒，建议采用毫秒      |
        /// | contents | 否       | key-value 格式的日志内容，表示一条日志里的多个 key-value 组合 |
        /// 
        /// Content 说明：
        /// 
        /// | 字段名 | 是否必选 | 含义                                                         |
        /// | ------ | -------- | ------------------------------------------------------------ |
        /// | key    | 是       | 单条日志里某个字段组的 key 值，不能以`_`开头                 |
        /// | value  | 是       | 单条日志某个字段组的 value 值，单条日志 value 不能超过1MB，LogGroup 中所有 value 总和不能超过5MB |
        /// 
        /// LogTag 说明：
        /// 
        /// | 字段名 | 是否必选 | 含义                             |
        /// | ------ | -------- | -------------------------------- |
        /// | key    | 是       | 自定义的标签 key                 |
        /// | value  | 是       | 自定义的标签 key 对应的 value 值 |
        /// 
        /// ## PB 编译示例
        /// 
        /// 本示例将说明如何使用官方 protoc 编译工具将 PB 描述文件 编译生成为 C++ 语言可调用的上传日志接口。
        /// 
        /// > ?目前 protoc 官方支持 Java、C++、Python 等语言的编译，详情请参见 [protoc](https://github.com/protocolbuffers/protobuf)。
        /// 
        /// #### 1. 安装 Protocol Buffer
        /// 
        /// 下载 [Protocol Buffer](https://main.qcloudimg.com/raw/d7810aaf8b3073fbbc9d4049c21532aa/protobuf-2.6.1.tar.gz) ，解压并安装。示例版本为 protobuf 2.6.1，环境为 Centos 7.3 系统。 解压`protobuf-2.6.1.tar.gz`压缩包至`/usr/local`目录并进入该目录，执行命令如下：
        /// 
        /// ```
        /// tar -zxvf protobuf-2.6.1.tar.gz -C /usr/local/ && cd /usr/local/protobuf-2.6.1
        /// ```
        /// 
        /// 开始编译和安装，配置环境变量，执行命令如下：
        /// 
        /// ```
        /// [root@VM_0_8_centos protobuf-2.6.1]# ./configure 
        /// [root@VM_0_8_centos protobuf-2.6.1]# make && make install
        /// [root@VM_0_8_centos protobuf-2.6.1]# export PATH=$PATH:/usr/local/protobuf-2.6.1/bin
        /// ```
        /// 
        /// 编译成功后，您可以使用以下命令查看版本：
        /// 
        /// ```
        /// [root@VM_0_8_centos protobuf-2.6.1]# protoc --version
        /// liprotoc 2.6.1
        /// ```
        /// 
        /// #### 2. 创建 PB 描述文件
        /// 
        /// PB 描述文件是通信双方约定的数据交换格式，上传日志时须将规定的协议格式编译成对应语言版本的调用接口，然后添加到工程代码里，详情请参见 [protoc](https://github.com/protocolbuffers/protobuf) 。
        /// 
        /// 以日志服务所规定的 PB 数据格式内容为准， 在本地创建 PB 消息描述文件 cls.proto。
        /// 
        /// > !PB 描述文件内容不可更改，且文件名须以`.proto`结尾。
        /// 
        /// cls.proto 内容（PB 描述文件）如下：
        /// 
        /// ```
        /// package cls;
        /// 
        /// message Log
        /// {
        ///     message Content
        ///     {
        ///         required string key   = 1; // 每组字段的 key
        ///         required string value = 2; // 每组字段的 value
        ///     }
        ///     required int64   time     = 1; // 时间戳，UNIX时间格式
        ///     repeated Content contents = 2; // 一条日志里的多个kv组合
        /// }
        /// 
        /// message LogTag
        /// {
        ///     required string key       = 1;
        ///     required string value     = 2;
        /// }
        /// 
        /// message LogGroup
        /// {
        ///     repeated Log    logs        = 1; // 多条日志合成的日志数组
        ///     optional string contextFlow = 2; // 目前暂无效用
        ///     optional string filename    = 3; // 日志文件名
        ///     optional string source      = 4; // 日志来源，一般使用机器IP
        ///     repeated LogTag logTags     = 5;
        /// }
        /// 
        /// message LogGroupList
        /// {
        ///     repeated LogGroup logGroupList = 1; // 日志组列表
        /// }
        /// ```
        /// 
        /// #### 3. 编译生成
        /// 
        /// 此例中，使用 proto 编译器生成 C++ 语言的文件，在 cls.proto 文件的同一目录下，执行如下编译命令：
        /// 
        /// ```
        /// protoc --cpp_out=./ ./cls.proto 
        /// ```
        /// 
        /// > ?`--cpp_out=./`表示编译成 cpp 格式并输出当前目录下，`./cls.proto`表示位于当前目录下的 cls.proto 描述文件。
        /// 
        /// 编译成功后，会输出对应语言的代码文件。此例会生成 cls.pb.h 头文件和 [cls.pb.cc](http://cls.pb.cc) 代码实现文件，如下所示：
        /// 
        /// ```
        /// [root@VM_0_8_centos protobuf-2.6.1]# protoc --cpp_out=./ ./cls.proto
        /// [root@VM_0_8_centos protobuf-2.6.1]# ls
        /// cls.pb.cc cls.pb.h cls.proto
        /// ```
        /// 
        /// #### 4. 调用
        /// 
        /// 将生成的 cls.pb.h 头文件引入代码中，调用接口进行数据格式封装。
        /// </summary>
        /// <param name="req"><see cref="UploadLogRequest"/></param>
        /// <returns><see cref="UploadLogResponse"/></returns>
        public UploadLogResponse UploadLogSync(UploadLogRequest req)
        {
            return InternalRequestAsync<UploadLogResponse>(req, "UploadLog")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

    }
}
