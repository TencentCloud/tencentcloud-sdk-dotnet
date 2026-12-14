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

namespace TencentCloud.Hai.V20230812
{

   using System.Threading.Tasks;
   using TencentCloud.Hai.V20230812.Models;

   public class HaiClient : TencentCloud.Common.AbstractClient{

       private const string endpoint = "hai.tencentcloudapi.com";
       private const string version = "2023-08-12";
       private const string sdkVersion = "SDK_NET_3.0.1553";

        /// <summary>
        /// Client constructor.
        /// </summary>
        /// <param name="credential">Credentials.</param>
        /// <param name="region">Region name, such as "ap-guangzhou".</param>
        public HaiClient(TencentCloud.Common.Credential credential, string region)
            : this(credential, region, new TencentCloud.Common.Profile.ClientProfile { Language = TencentCloud.Common.Profile.Language.ZH_CN })
        {

        }

        /// <summary>
        /// Client Constructor.
        /// </summary>
        /// <param name="credential">Credentials.</param>
        /// <param name="region">Region name, such as "ap-guangzhou".</param>
        /// <param name="profile">Client profiles.</param>
        public HaiClient(TencentCloud.Common.Credential credential, string region, TencentCloud.Common.Profile.ClientProfile profile)
            : base(endpoint, version, credential, region, profile)
        {
            SdkVersion = sdkVersion;
        }

        /// <summary>
        /// 本接口（CreateApplication）用于对HAI实例制作自定义应用。
        /// </summary>
        /// <param name="req"><see cref="CreateApplicationRequest"/></param>
        /// <returns><see cref="CreateApplicationResponse"/></returns>
        public Task<CreateApplicationResponse> CreateApplication(CreateApplicationRequest req)
        {
            return InternalRequestAsync<CreateApplicationResponse>(req, "CreateApplication");
        }

        /// <summary>
        /// 本接口（CreateApplication）用于对HAI实例制作自定义应用。
        /// </summary>
        /// <param name="req"><see cref="CreateApplicationRequest"/></param>
        /// <returns><see cref="CreateApplicationResponse"/></returns>
        public CreateApplicationResponse CreateApplicationSync(CreateApplicationRequest req)
        {
            return InternalRequestAsync<CreateApplicationResponse>(req, "CreateApplication")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口(CreateInferServiceByTemplate)用于根据模板创建服务
        /// </summary>
        /// <param name="req"><see cref="CreateInferServiceByTemplateRequest"/></param>
        /// <returns><see cref="CreateInferServiceByTemplateResponse"/></returns>
        public Task<CreateInferServiceByTemplateResponse> CreateInferServiceByTemplate(CreateInferServiceByTemplateRequest req)
        {
            return InternalRequestAsync<CreateInferServiceByTemplateResponse>(req, "CreateInferServiceByTemplate");
        }

        /// <summary>
        /// 本接口(CreateInferServiceByTemplate)用于根据模板创建服务
        /// </summary>
        /// <param name="req"><see cref="CreateInferServiceByTemplateRequest"/></param>
        /// <returns><see cref="CreateInferServiceByTemplateResponse"/></returns>
        public CreateInferServiceByTemplateResponse CreateInferServiceByTemplateSync(CreateInferServiceByTemplateRequest req)
        {
            return InternalRequestAsync<CreateInferServiceByTemplateResponse>(req, "CreateInferServiceByTemplate")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建musk prompt 任务
        /// </summary>
        /// <param name="req"><see cref="CreateMuskPromptRequest"/></param>
        /// <returns><see cref="CreateMuskPromptResponse"/></returns>
        public Task<CreateMuskPromptResponse> CreateMuskPrompt(CreateMuskPromptRequest req)
        {
            return InternalRequestAsync<CreateMuskPromptResponse>(req, "CreateMuskPrompt");
        }

        /// <summary>
        /// 创建musk prompt 任务
        /// </summary>
        /// <param name="req"><see cref="CreateMuskPromptRequest"/></param>
        /// <returns><see cref="CreateMuskPromptResponse"/></returns>
        public CreateMuskPromptResponse CreateMuskPromptSync(CreateMuskPromptRequest req)
        {
            return InternalRequestAsync<CreateMuskPromptResponse>(req, "CreateMuskPrompt")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口 (DeleteService) 用于删除一个指定配置的实例。
        /// </summary>
        /// <param name="req"><see cref="DeleteServiceRequest"/></param>
        /// <returns><see cref="DeleteServiceResponse"/></returns>
        public Task<DeleteServiceResponse> DeleteService(DeleteServiceRequest req)
        {
            return InternalRequestAsync<DeleteServiceResponse>(req, "DeleteService");
        }

        /// <summary>
        /// 本接口 (DeleteService) 用于删除一个指定配置的实例。
        /// </summary>
        /// <param name="req"><see cref="DeleteServiceRequest"/></param>
        /// <returns><see cref="DeleteServiceResponse"/></returns>
        public DeleteServiceResponse DeleteServiceSync(DeleteServiceRequest req)
        {
            return InternalRequestAsync<DeleteServiceResponse>(req, "DeleteService")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口(DeployInferService)用于部署推理服务
        /// </summary>
        /// <param name="req"><see cref="DeployInferServiceRequest"/></param>
        /// <returns><see cref="DeployInferServiceResponse"/></returns>
        public Task<DeployInferServiceResponse> DeployInferService(DeployInferServiceRequest req)
        {
            return InternalRequestAsync<DeployInferServiceResponse>(req, "DeployInferService");
        }

        /// <summary>
        /// 本接口(DeployInferService)用于部署推理服务
        /// </summary>
        /// <param name="req"><see cref="DeployInferServiceRequest"/></param>
        /// <returns><see cref="DeployInferServiceResponse"/></returns>
        public DeployInferServiceResponse DeployInferServiceSync(DeployInferServiceRequest req)
        {
            return InternalRequestAsync<DeployInferServiceResponse>(req, "DeployInferService")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（DescribeApplications）用于查询应用
        /// </summary>
        /// <param name="req"><see cref="DescribeApplicationsRequest"/></param>
        /// <returns><see cref="DescribeApplicationsResponse"/></returns>
        public Task<DescribeApplicationsResponse> DescribeApplications(DescribeApplicationsRequest req)
        {
            return InternalRequestAsync<DescribeApplicationsResponse>(req, "DescribeApplications");
        }

        /// <summary>
        /// 本接口（DescribeApplications）用于查询应用
        /// </summary>
        /// <param name="req"><see cref="DescribeApplicationsRequest"/></param>
        /// <returns><see cref="DescribeApplicationsResponse"/></returns>
        public DescribeApplicationsResponse DescribeApplicationsSync(DescribeApplicationsRequest req)
        {
            return InternalRequestAsync<DescribeApplicationsResponse>(req, "DescribeApplications")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口(DescribeDeployTemplates)用于查询模型支持的部署模板。传入 ServiceId 时按当前服务占用过滤重装候选模板。
        /// </summary>
        /// <param name="req"><see cref="DescribeDeployTemplatesRequest"/></param>
        /// <returns><see cref="DescribeDeployTemplatesResponse"/></returns>
        public Task<DescribeDeployTemplatesResponse> DescribeDeployTemplates(DescribeDeployTemplatesRequest req)
        {
            return InternalRequestAsync<DescribeDeployTemplatesResponse>(req, "DescribeDeployTemplates");
        }

        /// <summary>
        /// 本接口(DescribeDeployTemplates)用于查询模型支持的部署模板。传入 ServiceId 时按当前服务占用过滤重装候选模板。
        /// </summary>
        /// <param name="req"><see cref="DescribeDeployTemplatesRequest"/></param>
        /// <returns><see cref="DescribeDeployTemplatesResponse"/></returns>
        public DescribeDeployTemplatesResponse DescribeDeployTemplatesSync(DescribeDeployTemplatesRequest req)
        {
            return InternalRequestAsync<DescribeDeployTemplatesResponse>(req, "DescribeDeployTemplates")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（DescribeInstanceNetworkStatus）用于查询实例的网络配置及消耗情况
        /// </summary>
        /// <param name="req"><see cref="DescribeInstanceNetworkStatusRequest"/></param>
        /// <returns><see cref="DescribeInstanceNetworkStatusResponse"/></returns>
        public Task<DescribeInstanceNetworkStatusResponse> DescribeInstanceNetworkStatus(DescribeInstanceNetworkStatusRequest req)
        {
            return InternalRequestAsync<DescribeInstanceNetworkStatusResponse>(req, "DescribeInstanceNetworkStatus");
        }

        /// <summary>
        /// 本接口（DescribeInstanceNetworkStatus）用于查询实例的网络配置及消耗情况
        /// </summary>
        /// <param name="req"><see cref="DescribeInstanceNetworkStatusRequest"/></param>
        /// <returns><see cref="DescribeInstanceNetworkStatusResponse"/></returns>
        public DescribeInstanceNetworkStatusResponse DescribeInstanceNetworkStatusSync(DescribeInstanceNetworkStatusRequest req)
        {
            return InternalRequestAsync<DescribeInstanceNetworkStatusResponse>(req, "DescribeInstanceNetworkStatus")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（DescribeInstances）用户查询实例
        /// </summary>
        /// <param name="req"><see cref="DescribeInstancesRequest"/></param>
        /// <returns><see cref="DescribeInstancesResponse"/></returns>
        public Task<DescribeInstancesResponse> DescribeInstances(DescribeInstancesRequest req)
        {
            return InternalRequestAsync<DescribeInstancesResponse>(req, "DescribeInstances");
        }

        /// <summary>
        /// 本接口（DescribeInstances）用户查询实例
        /// </summary>
        /// <param name="req"><see cref="DescribeInstancesRequest"/></param>
        /// <returns><see cref="DescribeInstancesResponse"/></returns>
        public DescribeInstancesResponse DescribeInstancesSync(DescribeInstancesRequest req)
        {
            return InternalRequestAsync<DescribeInstancesResponse>(req, "DescribeInstances")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口(DescribeModels)用于查询模型。传入 ServiceId 时按当前服务占用过滤重装候选模型。
        /// </summary>
        /// <param name="req"><see cref="DescribeModelsRequest"/></param>
        /// <returns><see cref="DescribeModelsResponse"/></returns>
        public Task<DescribeModelsResponse> DescribeModels(DescribeModelsRequest req)
        {
            return InternalRequestAsync<DescribeModelsResponse>(req, "DescribeModels");
        }

        /// <summary>
        /// 本接口(DescribeModels)用于查询模型。传入 ServiceId 时按当前服务占用过滤重装候选模型。
        /// </summary>
        /// <param name="req"><see cref="DescribeModelsRequest"/></param>
        /// <returns><see cref="DescribeModelsResponse"/></returns>
        public DescribeModelsResponse DescribeModelsSync(DescribeModelsRequest req)
        {
            return InternalRequestAsync<DescribeModelsResponse>(req, "DescribeModels")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取prompt任务列表
        /// </summary>
        /// <param name="req"><see cref="DescribeMuskPromptsRequest"/></param>
        /// <returns><see cref="DescribeMuskPromptsResponse"/></returns>
        public Task<DescribeMuskPromptsResponse> DescribeMuskPrompts(DescribeMuskPromptsRequest req)
        {
            return InternalRequestAsync<DescribeMuskPromptsResponse>(req, "DescribeMuskPrompts");
        }

        /// <summary>
        /// 获取prompt任务列表
        /// </summary>
        /// <param name="req"><see cref="DescribeMuskPromptsRequest"/></param>
        /// <returns><see cref="DescribeMuskPromptsResponse"/></returns>
        public DescribeMuskPromptsResponse DescribeMuskPromptsSync(DescribeMuskPromptsRequest req)
        {
            return InternalRequestAsync<DescribeMuskPromptsResponse>(req, "DescribeMuskPrompts")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（DescribeRegions）用于查询地域列表
        /// </summary>
        /// <param name="req"><see cref="DescribeRegionsRequest"/></param>
        /// <returns><see cref="DescribeRegionsResponse"/></returns>
        public Task<DescribeRegionsResponse> DescribeRegions(DescribeRegionsRequest req)
        {
            return InternalRequestAsync<DescribeRegionsResponse>(req, "DescribeRegions");
        }

        /// <summary>
        /// 本接口（DescribeRegions）用于查询地域列表
        /// </summary>
        /// <param name="req"><see cref="DescribeRegionsRequest"/></param>
        /// <returns><see cref="DescribeRegionsResponse"/></returns>
        public DescribeRegionsResponse DescribeRegionsSync(DescribeRegionsRequest req)
        {
            return InternalRequestAsync<DescribeRegionsResponse>(req, "DescribeRegions")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（DescribeScenes）用于查询场景
        /// </summary>
        /// <param name="req"><see cref="DescribeScenesRequest"/></param>
        /// <returns><see cref="DescribeScenesResponse"/></returns>
        public Task<DescribeScenesResponse> DescribeScenes(DescribeScenesRequest req)
        {
            return InternalRequestAsync<DescribeScenesResponse>(req, "DescribeScenes");
        }

        /// <summary>
        /// 本接口（DescribeScenes）用于查询场景
        /// </summary>
        /// <param name="req"><see cref="DescribeScenesRequest"/></param>
        /// <returns><see cref="DescribeScenesResponse"/></returns>
        public DescribeScenesResponse DescribeScenesSync(DescribeScenesRequest req)
        {
            return InternalRequestAsync<DescribeScenesResponse>(req, "DescribeScenes")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（DescribeServiceLoginSettings）用于查询服务登录配置
        /// </summary>
        /// <param name="req"><see cref="DescribeServiceLoginSettingsRequest"/></param>
        /// <returns><see cref="DescribeServiceLoginSettingsResponse"/></returns>
        public Task<DescribeServiceLoginSettingsResponse> DescribeServiceLoginSettings(DescribeServiceLoginSettingsRequest req)
        {
            return InternalRequestAsync<DescribeServiceLoginSettingsResponse>(req, "DescribeServiceLoginSettings");
        }

        /// <summary>
        /// 本接口（DescribeServiceLoginSettings）用于查询服务登录配置
        /// </summary>
        /// <param name="req"><see cref="DescribeServiceLoginSettingsRequest"/></param>
        /// <returns><see cref="DescribeServiceLoginSettingsResponse"/></returns>
        public DescribeServiceLoginSettingsResponse DescribeServiceLoginSettingsSync(DescribeServiceLoginSettingsRequest req)
        {
            return InternalRequestAsync<DescribeServiceLoginSettingsResponse>(req, "DescribeServiceLoginSettings")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口 (DescribeServices) 用于查询一个或多个服务
        /// </summary>
        /// <param name="req"><see cref="DescribeServicesRequest"/></param>
        /// <returns><see cref="DescribeServicesResponse"/></returns>
        public Task<DescribeServicesResponse> DescribeServices(DescribeServicesRequest req)
        {
            return InternalRequestAsync<DescribeServicesResponse>(req, "DescribeServices");
        }

        /// <summary>
        /// 本接口 (DescribeServices) 用于查询一个或多个服务
        /// </summary>
        /// <param name="req"><see cref="DescribeServicesRequest"/></param>
        /// <returns><see cref="DescribeServicesResponse"/></returns>
        public DescribeServicesResponse DescribeServicesSync(DescribeServicesRequest req)
        {
            return InternalRequestAsync<DescribeServicesResponse>(req, "DescribeServices")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口 (DescribeServciesCallInfo) 用于查询服务调用信息。
        /// </summary>
        /// <param name="req"><see cref="DescribeServicesCallInfoRequest"/></param>
        /// <returns><see cref="DescribeServicesCallInfoResponse"/></returns>
        public Task<DescribeServicesCallInfoResponse> DescribeServicesCallInfo(DescribeServicesCallInfoRequest req)
        {
            return InternalRequestAsync<DescribeServicesCallInfoResponse>(req, "DescribeServicesCallInfo");
        }

        /// <summary>
        /// 本接口 (DescribeServciesCallInfo) 用于查询服务调用信息。
        /// </summary>
        /// <param name="req"><see cref="DescribeServicesCallInfoRequest"/></param>
        /// <returns><see cref="DescribeServicesCallInfoResponse"/></returns>
        public DescribeServicesCallInfoResponse DescribeServicesCallInfoSync(DescribeServicesCallInfoRequest req)
        {
            return InternalRequestAsync<DescribeServicesCallInfoResponse>(req, "DescribeServicesCallInfo")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口(GetServicePodLogs)用于查询推理服务Pod日志
        /// </summary>
        /// <param name="req"><see cref="GetServicePodLogsRequest"/></param>
        /// <returns><see cref="GetServicePodLogsResponse"/></returns>
        public Task<GetServicePodLogsResponse> GetServicePodLogs(GetServicePodLogsRequest req)
        {
            return InternalRequestAsync<GetServicePodLogsResponse>(req, "GetServicePodLogs");
        }

        /// <summary>
        /// 本接口(GetServicePodLogs)用于查询推理服务Pod日志
        /// </summary>
        /// <param name="req"><see cref="GetServicePodLogsRequest"/></param>
        /// <returns><see cref="GetServicePodLogsResponse"/></returns>
        public GetServicePodLogsResponse GetServicePodLogsSync(GetServicePodLogsRequest req)
        {
            return InternalRequestAsync<GetServicePodLogsResponse>(req, "GetServicePodLogs")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 销毁包年包月推理服务-退款询价。POSTPAID服务不支持询价，返回UnsupportedOperation.NotSupportInquirePrice；PREPAID已隔离/欠费服务退款为0。
        /// </summary>
        /// <param name="req"><see cref="InquirePriceDeleteServiceRequest"/></param>
        /// <returns><see cref="InquirePriceDeleteServiceResponse"/></returns>
        public Task<InquirePriceDeleteServiceResponse> InquirePriceDeleteService(InquirePriceDeleteServiceRequest req)
        {
            return InternalRequestAsync<InquirePriceDeleteServiceResponse>(req, "InquirePriceDeleteService");
        }

        /// <summary>
        /// 销毁包年包月推理服务-退款询价。POSTPAID服务不支持询价，返回UnsupportedOperation.NotSupportInquirePrice；PREPAID已隔离/欠费服务退款为0。
        /// </summary>
        /// <param name="req"><see cref="InquirePriceDeleteServiceRequest"/></param>
        /// <returns><see cref="InquirePriceDeleteServiceResponse"/></returns>
        public InquirePriceDeleteServiceResponse InquirePriceDeleteServiceSync(InquirePriceDeleteServiceRequest req)
        {
            return InternalRequestAsync<InquirePriceDeleteServiceResponse>(req, "InquirePriceDeleteService")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口 (InquirePriceRunInstances) 用于实例询价。
        /// </summary>
        /// <param name="req"><see cref="InquirePriceRunInstancesRequest"/></param>
        /// <returns><see cref="InquirePriceRunInstancesResponse"/></returns>
        public Task<InquirePriceRunInstancesResponse> InquirePriceRunInstances(InquirePriceRunInstancesRequest req)
        {
            return InternalRequestAsync<InquirePriceRunInstancesResponse>(req, "InquirePriceRunInstances");
        }

        /// <summary>
        /// 本接口 (InquirePriceRunInstances) 用于实例询价。
        /// </summary>
        /// <param name="req"><see cref="InquirePriceRunInstancesRequest"/></param>
        /// <returns><see cref="InquirePriceRunInstancesResponse"/></returns>
        public InquirePriceRunInstancesResponse InquirePriceRunInstancesSync(InquirePriceRunInstancesRequest req)
        {
            return InternalRequestAsync<InquirePriceRunInstancesResponse>(req, "InquirePriceRunInstances")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口(InquirePriceUpdateServiceConfigs)用于更新服务配置询价
        /// </summary>
        /// <param name="req"><see cref="InquirePriceUpdateServiceConfigsRequest"/></param>
        /// <returns><see cref="InquirePriceUpdateServiceConfigsResponse"/></returns>
        public Task<InquirePriceUpdateServiceConfigsResponse> InquirePriceUpdateServiceConfigs(InquirePriceUpdateServiceConfigsRequest req)
        {
            return InternalRequestAsync<InquirePriceUpdateServiceConfigsResponse>(req, "InquirePriceUpdateServiceConfigs");
        }

        /// <summary>
        /// 本接口(InquirePriceUpdateServiceConfigs)用于更新服务配置询价
        /// </summary>
        /// <param name="req"><see cref="InquirePriceUpdateServiceConfigsRequest"/></param>
        /// <returns><see cref="InquirePriceUpdateServiceConfigsResponse"/></returns>
        public InquirePriceUpdateServiceConfigsResponse InquirePriceUpdateServiceConfigsSync(InquirePriceUpdateServiceConfigsRequest req)
        {
            return InternalRequestAsync<InquirePriceUpdateServiceConfigsResponse>(req, "InquirePriceUpdateServiceConfigs")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 续费包年包月推理服务(PREPAID 专用)。POSTPAID 服务调用返回 PostpaidByHourNotSupportRenew。
        /// </summary>
        /// <param name="req"><see cref="RenewInferServiceRequest"/></param>
        /// <returns><see cref="RenewInferServiceResponse"/></returns>
        public Task<RenewInferServiceResponse> RenewInferService(RenewInferServiceRequest req)
        {
            return InternalRequestAsync<RenewInferServiceResponse>(req, "RenewInferService");
        }

        /// <summary>
        /// 续费包年包月推理服务(PREPAID 专用)。POSTPAID 服务调用返回 PostpaidByHourNotSupportRenew。
        /// </summary>
        /// <param name="req"><see cref="RenewInferServiceRequest"/></param>
        /// <returns><see cref="RenewInferServiceResponse"/></returns>
        public RenewInferServiceResponse RenewInferServiceSync(RenewInferServiceRequest req)
        {
            return InternalRequestAsync<RenewInferServiceResponse>(req, "RenewInferService")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口 (ResetInstancesPassword) 用于重置实例的用户密码。
        /// </summary>
        /// <param name="req"><see cref="ResetInstancesPasswordRequest"/></param>
        /// <returns><see cref="ResetInstancesPasswordResponse"/></returns>
        public Task<ResetInstancesPasswordResponse> ResetInstancesPassword(ResetInstancesPasswordRequest req)
        {
            return InternalRequestAsync<ResetInstancesPasswordResponse>(req, "ResetInstancesPassword");
        }

        /// <summary>
        /// 本接口 (ResetInstancesPassword) 用于重置实例的用户密码。
        /// </summary>
        /// <param name="req"><see cref="ResetInstancesPasswordRequest"/></param>
        /// <returns><see cref="ResetInstancesPasswordResponse"/></returns>
        public ResetInstancesPasswordResponse ResetInstancesPasswordSync(ResetInstancesPasswordRequest req)
        {
            return InternalRequestAsync<ResetInstancesPasswordResponse>(req, "ResetInstancesPassword")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（ResizeInstanceDisk）用于对指定HAI实例进行扩容云硬盘操作。
        /// </summary>
        /// <param name="req"><see cref="ResizeInstanceDiskRequest"/></param>
        /// <returns><see cref="ResizeInstanceDiskResponse"/></returns>
        public Task<ResizeInstanceDiskResponse> ResizeInstanceDisk(ResizeInstanceDiskRequest req)
        {
            return InternalRequestAsync<ResizeInstanceDiskResponse>(req, "ResizeInstanceDisk");
        }

        /// <summary>
        /// 本接口（ResizeInstanceDisk）用于对指定HAI实例进行扩容云硬盘操作。
        /// </summary>
        /// <param name="req"><see cref="ResizeInstanceDiskRequest"/></param>
        /// <returns><see cref="ResizeInstanceDiskResponse"/></returns>
        public ResizeInstanceDiskResponse ResizeInstanceDiskSync(ResizeInstanceDiskRequest req)
        {
            return InternalRequestAsync<ResizeInstanceDiskResponse>(req, "ResizeInstanceDisk")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口 (RunInstances) 用于创建一个或多个指定配置的实例。
        /// </summary>
        /// <param name="req"><see cref="RunInstancesRequest"/></param>
        /// <returns><see cref="RunInstancesResponse"/></returns>
        public Task<RunInstancesResponse> RunInstances(RunInstancesRequest req)
        {
            return InternalRequestAsync<RunInstancesResponse>(req, "RunInstances");
        }

        /// <summary>
        /// 本接口 (RunInstances) 用于创建一个或多个指定配置的实例。
        /// </summary>
        /// <param name="req"><see cref="RunInstancesRequest"/></param>
        /// <returns><see cref="RunInstancesResponse"/></returns>
        public RunInstancesResponse RunInstancesSync(RunInstancesRequest req)
        {
            return InternalRequestAsync<RunInstancesResponse>(req, "RunInstances")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口 (StartInstance) 用于主动启动实例。
        /// ‘运行中’、‘预付费’的实例不支持启动实例
        /// </summary>
        /// <param name="req"><see cref="StartInstanceRequest"/></param>
        /// <returns><see cref="StartInstanceResponse"/></returns>
        public Task<StartInstanceResponse> StartInstance(StartInstanceRequest req)
        {
            return InternalRequestAsync<StartInstanceResponse>(req, "StartInstance");
        }

        /// <summary>
        /// 本接口 (StartInstance) 用于主动启动实例。
        /// ‘运行中’、‘预付费’的实例不支持启动实例
        /// </summary>
        /// <param name="req"><see cref="StartInstanceRequest"/></param>
        /// <returns><see cref="StartInstanceResponse"/></returns>
        public StartInstanceResponse StartInstanceSync(StartInstanceRequest req)
        {
            return InternalRequestAsync<StartInstanceResponse>(req, "StartInstance")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口 (StopInstance) 用于主动关闭实例。
        /// ‘已关机’、‘预付费’的实例不支持关机
        /// </summary>
        /// <param name="req"><see cref="StopInstanceRequest"/></param>
        /// <returns><see cref="StopInstanceResponse"/></returns>
        public Task<StopInstanceResponse> StopInstance(StopInstanceRequest req)
        {
            return InternalRequestAsync<StopInstanceResponse>(req, "StopInstance");
        }

        /// <summary>
        /// 本接口 (StopInstance) 用于主动关闭实例。
        /// ‘已关机’、‘预付费’的实例不支持关机
        /// </summary>
        /// <param name="req"><see cref="StopInstanceRequest"/></param>
        /// <returns><see cref="StopInstanceResponse"/></returns>
        public StopInstanceResponse StopInstanceSync(StopInstanceRequest req)
        {
            return InternalRequestAsync<StopInstanceResponse>(req, "StopInstance")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口 (TerminateInstances) 用于主动退还实例。
        /// </summary>
        /// <param name="req"><see cref="TerminateInstancesRequest"/></param>
        /// <returns><see cref="TerminateInstancesResponse"/></returns>
        public Task<TerminateInstancesResponse> TerminateInstances(TerminateInstancesRequest req)
        {
            return InternalRequestAsync<TerminateInstancesResponse>(req, "TerminateInstances");
        }

        /// <summary>
        /// 本接口 (TerminateInstances) 用于主动退还实例。
        /// </summary>
        /// <param name="req"><see cref="TerminateInstancesRequest"/></param>
        /// <returns><see cref="TerminateInstancesResponse"/></returns>
        public TerminateInstancesResponse TerminateInstancesSync(TerminateInstancesRequest req)
        {
            return InternalRequestAsync<TerminateInstancesResponse>(req, "TerminateInstances")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改包年包月推理服务自动续费开关。POSTPAID 服务返回 ServiceNotPrepaid。
        /// </summary>
        /// <param name="req"><see cref="UpdateInferServiceRenewFlagRequest"/></param>
        /// <returns><see cref="UpdateInferServiceRenewFlagResponse"/></returns>
        public Task<UpdateInferServiceRenewFlagResponse> UpdateInferServiceRenewFlag(UpdateInferServiceRenewFlagRequest req)
        {
            return InternalRequestAsync<UpdateInferServiceRenewFlagResponse>(req, "UpdateInferServiceRenewFlag");
        }

        /// <summary>
        /// 修改包年包月推理服务自动续费开关。POSTPAID 服务返回 ServiceNotPrepaid。
        /// </summary>
        /// <param name="req"><see cref="UpdateInferServiceRenewFlagRequest"/></param>
        /// <returns><see cref="UpdateInferServiceRenewFlagResponse"/></returns>
        public UpdateInferServiceRenewFlagResponse UpdateInferServiceRenewFlagSync(UpdateInferServiceRenewFlagRequest req)
        {
            return InternalRequestAsync<UpdateInferServiceRenewFlagResponse>(req, "UpdateInferServiceRenewFlag")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口(UpdateServiceConfigs)用于更新服务配置。
        /// </summary>
        /// <param name="req"><see cref="UpdateServiceConfigsRequest"/></param>
        /// <returns><see cref="UpdateServiceConfigsResponse"/></returns>
        public Task<UpdateServiceConfigsResponse> UpdateServiceConfigs(UpdateServiceConfigsRequest req)
        {
            return InternalRequestAsync<UpdateServiceConfigsResponse>(req, "UpdateServiceConfigs");
        }

        /// <summary>
        /// 本接口(UpdateServiceConfigs)用于更新服务配置。
        /// </summary>
        /// <param name="req"><see cref="UpdateServiceConfigsRequest"/></param>
        /// <returns><see cref="UpdateServiceConfigsResponse"/></returns>
        public UpdateServiceConfigsResponse UpdateServiceConfigsSync(UpdateServiceConfigsRequest req)
        {
            return InternalRequestAsync<UpdateServiceConfigsResponse>(req, "UpdateServiceConfigs")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

    }
}
