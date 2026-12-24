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

namespace TencentCloud.Ioa.V20220601
{

   using System.Threading.Tasks;
   using TencentCloud.Ioa.V20220601.Models;

   public class IoaClient : TencentCloud.Common.AbstractClient{

       private const string endpoint = "ioa.tencentcloudapi.com";
       private const string version = "2022-06-01";
       private const string sdkVersion = "SDK_NET_3.0.1558";

        /// <summary>
        /// Client constructor.
        /// </summary>
        /// <param name="credential">Credentials.</param>
        /// <param name="region">Region name, such as "ap-guangzhou".</param>
        public IoaClient(TencentCloud.Common.Credential credential, string region)
            : this(credential, region, new TencentCloud.Common.Profile.ClientProfile { Language = TencentCloud.Common.Profile.Language.ZH_CN })
        {

        }

        /// <summary>
        /// Client Constructor.
        /// </summary>
        /// <param name="credential">Credentials.</param>
        /// <param name="region">Region name, such as "ap-guangzhou".</param>
        /// <param name="profile">Client profiles.</param>
        public IoaClient(TencentCloud.Common.Credential credential, string region, TencentCloud.Common.Profile.ClientProfile profile)
            : base(endpoint, version, credential, region, profile)
        {
            SdkVersion = sdkVersion;
        }

        /// <summary>
        /// saas版本，创建/修改业务资源后，调用绑定连接器接口，私有化调用path为：capi/GatewayResource/BindBusinessResourceConnectorGroup
        /// </summary>
        /// <param name="req"><see cref="BindBusinessResourceConnectorGroupRequest"/></param>
        /// <returns><see cref="BindBusinessResourceConnectorGroupResponse"/></returns>
        public Task<BindBusinessResourceConnectorGroupResponse> BindBusinessResourceConnectorGroup(BindBusinessResourceConnectorGroupRequest req)
        {
            return InternalRequestAsync<BindBusinessResourceConnectorGroupResponse>(req, "BindBusinessResourceConnectorGroup");
        }

        /// <summary>
        /// saas版本，创建/修改业务资源后，调用绑定连接器接口，私有化调用path为：capi/GatewayResource/BindBusinessResourceConnectorGroup
        /// </summary>
        /// <param name="req"><see cref="BindBusinessResourceConnectorGroupRequest"/></param>
        /// <returns><see cref="BindBusinessResourceConnectorGroupResponse"/></returns>
        public BindBusinessResourceConnectorGroupResponse BindBusinessResourceConnectorGroupSync(BindBusinessResourceConnectorGroupRequest req)
        {
            return InternalRequestAsync<BindBusinessResourceConnectorGroupResponse>(req, "BindBusinessResourceConnectorGroup")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 关联账户到虚拟组上，支持批量，私有化调用path为：capi/Assets/BindVirtualAccount，从7.x版本开始支持
        /// </summary>
        /// <param name="req"><see cref="BindVirtualAccountsRequest"/></param>
        /// <returns><see cref="BindVirtualAccountsResponse"/></returns>
        public Task<BindVirtualAccountsResponse> BindVirtualAccounts(BindVirtualAccountsRequest req)
        {
            return InternalRequestAsync<BindVirtualAccountsResponse>(req, "BindVirtualAccounts");
        }

        /// <summary>
        /// 关联账户到虚拟组上，支持批量，私有化调用path为：capi/Assets/BindVirtualAccount，从7.x版本开始支持
        /// </summary>
        /// <param name="req"><see cref="BindVirtualAccountsRequest"/></param>
        /// <returns><see cref="BindVirtualAccountsResponse"/></returns>
        public BindVirtualAccountsResponse BindVirtualAccountsSync(BindVirtualAccountsRequest req)
        {
            return InternalRequestAsync<BindVirtualAccountsResponse>(req, "BindVirtualAccounts")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建业务资源，会对一些必填参数进行校验和参数合法性校验，创建业务资源时，先调用下校验相同业务资源接口，看资源是不是有冲突。创建时也会做校验，但没有返回对应的异常信息
        /// </summary>
        /// <param name="req"><see cref="CreateBusinessResourceRequest"/></param>
        /// <returns><see cref="CreateBusinessResourceResponse"/></returns>
        public Task<CreateBusinessResourceResponse> CreateBusinessResource(CreateBusinessResourceRequest req)
        {
            return InternalRequestAsync<CreateBusinessResourceResponse>(req, "CreateBusinessResource");
        }

        /// <summary>
        /// 创建业务资源，会对一些必填参数进行校验和参数合法性校验，创建业务资源时，先调用下校验相同业务资源接口，看资源是不是有冲突。创建时也会做校验，但没有返回对应的异常信息
        /// </summary>
        /// <param name="req"><see cref="CreateBusinessResourceRequest"/></param>
        /// <returns><see cref="CreateBusinessResourceResponse"/></returns>
        public CreateBusinessResourceResponse CreateBusinessResourceSync(CreateBusinessResourceRequest req)
        {
            return InternalRequestAsync<CreateBusinessResourceResponse>(req, "CreateBusinessResource")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建企业目录配置
        /// </summary>
        /// <param name="req"><see cref="CreateCompanyDirectoryConfigRequest"/></param>
        /// <returns><see cref="CreateCompanyDirectoryConfigResponse"/></returns>
        public Task<CreateCompanyDirectoryConfigResponse> CreateCompanyDirectoryConfig(CreateCompanyDirectoryConfigRequest req)
        {
            return InternalRequestAsync<CreateCompanyDirectoryConfigResponse>(req, "CreateCompanyDirectoryConfig");
        }

        /// <summary>
        /// 创建企业目录配置
        /// </summary>
        /// <param name="req"><see cref="CreateCompanyDirectoryConfigRequest"/></param>
        /// <returns><see cref="CreateCompanyDirectoryConfigResponse"/></returns>
        public CreateCompanyDirectoryConfigResponse CreateCompanyDirectoryConfigSync(CreateCompanyDirectoryConfigRequest req)
        {
            return InternalRequestAsync<CreateCompanyDirectoryConfigResponse>(req, "CreateCompanyDirectoryConfig")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建文件鉴定任务，私有化调用path为：capi/DlpOpenApi/CreateDLPFileDetectTask
        /// </summary>
        /// <param name="req"><see cref="CreateDLPFileDetectTaskRequest"/></param>
        /// <returns><see cref="CreateDLPFileDetectTaskResponse"/></returns>
        public Task<CreateDLPFileDetectTaskResponse> CreateDLPFileDetectTask(CreateDLPFileDetectTaskRequest req)
        {
            return InternalRequestAsync<CreateDLPFileDetectTaskResponse>(req, "CreateDLPFileDetectTask");
        }

        /// <summary>
        /// 创建文件鉴定任务，私有化调用path为：capi/DlpOpenApi/CreateDLPFileDetectTask
        /// </summary>
        /// <param name="req"><see cref="CreateDLPFileDetectTaskRequest"/></param>
        /// <returns><see cref="CreateDLPFileDetectTaskResponse"/></returns>
        public CreateDLPFileDetectTaskResponse CreateDLPFileDetectTaskSync(CreateDLPFileDetectTaskRequest req)
        {
            return InternalRequestAsync<CreateDLPFileDetectTaskResponse>(req, "CreateDLPFileDetectTask")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 提交送检任务
        /// </summary>
        /// <param name="req"><see cref="CreateDLPFileDetectionTaskRequest"/></param>
        /// <returns><see cref="CreateDLPFileDetectionTaskResponse"/></returns>
        public Task<CreateDLPFileDetectionTaskResponse> CreateDLPFileDetectionTask(CreateDLPFileDetectionTaskRequest req)
        {
            return InternalRequestAsync<CreateDLPFileDetectionTaskResponse>(req, "CreateDLPFileDetectionTask");
        }

        /// <summary>
        /// 提交送检任务
        /// </summary>
        /// <param name="req"><see cref="CreateDLPFileDetectionTaskRequest"/></param>
        /// <returns><see cref="CreateDLPFileDetectionTaskResponse"/></returns>
        public CreateDLPFileDetectionTaskResponse CreateDLPFileDetectionTaskSync(CreateDLPFileDetectionTaskRequest req)
        {
            return InternalRequestAsync<CreateDLPFileDetectionTaskResponse>(req, "CreateDLPFileDetectionTask")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建获取终端进程网络服务信息任务，私有化调用path为：capi/Assets/Device/DescribeDeviceInfo
        /// </summary>
        /// <param name="req"><see cref="CreateDeviceTaskRequest"/></param>
        /// <returns><see cref="CreateDeviceTaskResponse"/></returns>
        public Task<CreateDeviceTaskResponse> CreateDeviceTask(CreateDeviceTaskRequest req)
        {
            return InternalRequestAsync<CreateDeviceTaskResponse>(req, "CreateDeviceTask");
        }

        /// <summary>
        /// 创建获取终端进程网络服务信息任务，私有化调用path为：capi/Assets/Device/DescribeDeviceInfo
        /// </summary>
        /// <param name="req"><see cref="CreateDeviceTaskRequest"/></param>
        /// <returns><see cref="CreateDeviceTaskResponse"/></returns>
        public CreateDeviceTaskResponse CreateDeviceTaskSync(CreateDeviceTaskRequest req)
        {
            return InternalRequestAsync<CreateDeviceTaskResponse>(req, "CreateDeviceTask")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建终端自定义分组，私有化调用path为：/capi/Assets/Device/CreateDeviceVirtualGroup
        /// </summary>
        /// <param name="req"><see cref="CreateDeviceVirtualGroupRequest"/></param>
        /// <returns><see cref="CreateDeviceVirtualGroupResponse"/></returns>
        public Task<CreateDeviceVirtualGroupResponse> CreateDeviceVirtualGroup(CreateDeviceVirtualGroupRequest req)
        {
            return InternalRequestAsync<CreateDeviceVirtualGroupResponse>(req, "CreateDeviceVirtualGroup");
        }

        /// <summary>
        /// 创建终端自定义分组，私有化调用path为：/capi/Assets/Device/CreateDeviceVirtualGroup
        /// </summary>
        /// <param name="req"><see cref="CreateDeviceVirtualGroupRequest"/></param>
        /// <returns><see cref="CreateDeviceVirtualGroupResponse"/></returns>
        public CreateDeviceVirtualGroupResponse CreateDeviceVirtualGroupSync(CreateDeviceVirtualGroupRequest req)
        {
            return InternalRequestAsync<CreateDeviceVirtualGroupResponse>(req, "CreateDeviceVirtualGroup")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建网络设备
        /// </summary>
        /// <param name="req"><see cref="CreateINacNetDevRequest"/></param>
        /// <returns><see cref="CreateINacNetDevResponse"/></returns>
        public Task<CreateINacNetDevResponse> CreateINacNetDev(CreateINacNetDevRequest req)
        {
            return InternalRequestAsync<CreateINacNetDevResponse>(req, "CreateINacNetDev");
        }

        /// <summary>
        /// 创建网络设备
        /// </summary>
        /// <param name="req"><see cref="CreateINacNetDevRequest"/></param>
        /// <returns><see cref="CreateINacNetDevResponse"/></returns>
        public CreateINacNetDevResponse CreateINacNetDevSync(CreateINacNetDevRequest req)
        {
            return InternalRequestAsync<CreateINacNetDevResponse>(req, "CreateINacNetDev")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 生成特权码，私有化调用path为：capi/Assets/Device/CreatePrivilegeCode，生成的特权码、卸载码，仅对该设备当天有效
        /// </summary>
        /// <param name="req"><see cref="CreatePrivilegeCodeRequest"/></param>
        /// <returns><see cref="CreatePrivilegeCodeResponse"/></returns>
        public Task<CreatePrivilegeCodeResponse> CreatePrivilegeCode(CreatePrivilegeCodeRequest req)
        {
            return InternalRequestAsync<CreatePrivilegeCodeResponse>(req, "CreatePrivilegeCode");
        }

        /// <summary>
        /// 生成特权码，私有化调用path为：capi/Assets/Device/CreatePrivilegeCode，生成的特权码、卸载码，仅对该设备当天有效
        /// </summary>
        /// <param name="req"><see cref="CreatePrivilegeCodeRequest"/></param>
        /// <returns><see cref="CreatePrivilegeCodeResponse"/></returns>
        public CreatePrivilegeCodeResponse CreatePrivilegeCodeSync(CreatePrivilegeCodeRequest req)
        {
            return InternalRequestAsync<CreatePrivilegeCodeResponse>(req, "CreatePrivilegeCode")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 管理员在目录管理页面删除一个分组，私有化调用path为：capi/Assets/DeleteAccountGroup
        /// </summary>
        /// <param name="req"><see cref="DeleteAccountGroupRequest"/></param>
        /// <returns><see cref="DeleteAccountGroupResponse"/></returns>
        public Task<DeleteAccountGroupResponse> DeleteAccountGroup(DeleteAccountGroupRequest req)
        {
            return InternalRequestAsync<DeleteAccountGroupResponse>(req, "DeleteAccountGroup");
        }

        /// <summary>
        /// 管理员在目录管理页面删除一个分组，私有化调用path为：capi/Assets/DeleteAccountGroup
        /// </summary>
        /// <param name="req"><see cref="DeleteAccountGroupRequest"/></param>
        /// <returns><see cref="DeleteAccountGroupResponse"/></returns>
        public DeleteAccountGroupResponse DeleteAccountGroupSync(DeleteAccountGroupRequest req)
        {
            return InternalRequestAsync<DeleteAccountGroupResponse>(req, "DeleteAccountGroup")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除账户组资源授权，私有化调用path为：capi/NGN/DeleteAccountGroupResources
        /// </summary>
        /// <param name="req"><see cref="DeleteAccountGroupResourcesRequest"/></param>
        /// <returns><see cref="DeleteAccountGroupResourcesResponse"/></returns>
        public Task<DeleteAccountGroupResourcesResponse> DeleteAccountGroupResources(DeleteAccountGroupResourcesRequest req)
        {
            return InternalRequestAsync<DeleteAccountGroupResourcesResponse>(req, "DeleteAccountGroupResources");
        }

        /// <summary>
        /// 删除账户组资源授权，私有化调用path为：capi/NGN/DeleteAccountGroupResources
        /// </summary>
        /// <param name="req"><see cref="DeleteAccountGroupResourcesRequest"/></param>
        /// <returns><see cref="DeleteAccountGroupResourcesResponse"/></returns>
        public DeleteAccountGroupResourcesResponse DeleteAccountGroupResourcesSync(DeleteAccountGroupResourcesRequest req)
        {
            return InternalRequestAsync<DeleteAccountGroupResourcesResponse>(req, "DeleteAccountGroupResources")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除对应的业务资源，会进行权限校验,私有化调用path为：capi/GatewayResource/DeleteBusinessResource
        /// </summary>
        /// <param name="req"><see cref="DeleteBusinessResourceRequest"/></param>
        /// <returns><see cref="DeleteBusinessResourceResponse"/></returns>
        public Task<DeleteBusinessResourceResponse> DeleteBusinessResource(DeleteBusinessResourceRequest req)
        {
            return InternalRequestAsync<DeleteBusinessResourceResponse>(req, "DeleteBusinessResource");
        }

        /// <summary>
        /// 删除对应的业务资源，会进行权限校验,私有化调用path为：capi/GatewayResource/DeleteBusinessResource
        /// </summary>
        /// <param name="req"><see cref="DeleteBusinessResourceRequest"/></param>
        /// <returns><see cref="DeleteBusinessResourceResponse"/></returns>
        public DeleteBusinessResourceResponse DeleteBusinessResourceSync(DeleteBusinessResourceRequest req)
        {
            return InternalRequestAsync<DeleteBusinessResourceResponse>(req, "DeleteBusinessResource")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除转发服务器，私有化调用path为：capi/LogCenter/DeliveryLog/DeleteDeliveryServer
        /// </summary>
        /// <param name="req"><see cref="DeleteDeliveryServerRequest"/></param>
        /// <returns><see cref="DeleteDeliveryServerResponse"/></returns>
        public Task<DeleteDeliveryServerResponse> DeleteDeliveryServer(DeleteDeliveryServerRequest req)
        {
            return InternalRequestAsync<DeleteDeliveryServerResponse>(req, "DeleteDeliveryServer");
        }

        /// <summary>
        /// 删除转发服务器，私有化调用path为：capi/LogCenter/DeliveryLog/DeleteDeliveryServer
        /// </summary>
        /// <param name="req"><see cref="DeleteDeliveryServerRequest"/></param>
        /// <returns><see cref="DeleteDeliveryServerResponse"/></returns>
        public DeleteDeliveryServerResponse DeleteDeliveryServerSync(DeleteDeliveryServerRequest req)
        {
            return InternalRequestAsync<DeleteDeliveryServerResponse>(req, "DeleteDeliveryServer")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除转发策略，私有化调用path为：capi/LogCenter/DeliveryLog/DeleteDeliveryStrategy
        /// </summary>
        /// <param name="req"><see cref="DeleteDeliveryStrategyRequest"/></param>
        /// <returns><see cref="DeleteDeliveryStrategyResponse"/></returns>
        public Task<DeleteDeliveryStrategyResponse> DeleteDeliveryStrategy(DeleteDeliveryStrategyRequest req)
        {
            return InternalRequestAsync<DeleteDeliveryStrategyResponse>(req, "DeleteDeliveryStrategy");
        }

        /// <summary>
        /// 删除转发策略，私有化调用path为：capi/LogCenter/DeliveryLog/DeleteDeliveryStrategy
        /// </summary>
        /// <param name="req"><see cref="DeleteDeliveryStrategyRequest"/></param>
        /// <returns><see cref="DeleteDeliveryStrategyResponse"/></returns>
        public DeleteDeliveryStrategyResponse DeleteDeliveryStrategySync(DeleteDeliveryStrategyRequest req)
        {
            return InternalRequestAsync<DeleteDeliveryStrategyResponse>(req, "DeleteDeliveryStrategy")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除终端自定义分组，私有化调用path为：/capi/Assets/Device/DeleteDeviceVirtualGroup
        /// </summary>
        /// <param name="req"><see cref="DeleteDeviceVirtualGroupRequest"/></param>
        /// <returns><see cref="DeleteDeviceVirtualGroupResponse"/></returns>
        public Task<DeleteDeviceVirtualGroupResponse> DeleteDeviceVirtualGroup(DeleteDeviceVirtualGroupRequest req)
        {
            return InternalRequestAsync<DeleteDeviceVirtualGroupResponse>(req, "DeleteDeviceVirtualGroup");
        }

        /// <summary>
        /// 删除终端自定义分组，私有化调用path为：/capi/Assets/Device/DeleteDeviceVirtualGroup
        /// </summary>
        /// <param name="req"><see cref="DeleteDeviceVirtualGroupRequest"/></param>
        /// <returns><see cref="DeleteDeviceVirtualGroupResponse"/></returns>
        public DeleteDeviceVirtualGroupResponse DeleteDeviceVirtualGroupSync(DeleteDeviceVirtualGroupRequest req)
        {
            return InternalRequestAsync<DeleteDeviceVirtualGroupResponse>(req, "DeleteDeviceVirtualGroup")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除网络设备
        /// </summary>
        /// <param name="req"><see cref="DeleteINacNetDevRequest"/></param>
        /// <returns><see cref="DeleteINacNetDevResponse"/></returns>
        public Task<DeleteINacNetDevResponse> DeleteINacNetDev(DeleteINacNetDevRequest req)
        {
            return InternalRequestAsync<DeleteINacNetDevResponse>(req, "DeleteINacNetDev");
        }

        /// <summary>
        /// 删除网络设备
        /// </summary>
        /// <param name="req"><see cref="DeleteINacNetDevRequest"/></param>
        /// <returns><see cref="DeleteINacNetDevResponse"/></returns>
        public DeleteINacNetDevResponse DeleteINacNetDevSync(DeleteINacNetDevRequest req)
        {
            return InternalRequestAsync<DeleteINacNetDevResponse>(req, "DeleteINacNetDev")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 以分页的方式查询账号分组列表
        /// </summary>
        /// <param name="req"><see cref="DescribeAccountGroupsRequest"/></param>
        /// <returns><see cref="DescribeAccountGroupsResponse"/></returns>
        public Task<DescribeAccountGroupsResponse> DescribeAccountGroups(DescribeAccountGroupsRequest req)
        {
            return InternalRequestAsync<DescribeAccountGroupsResponse>(req, "DescribeAccountGroups");
        }

        /// <summary>
        /// 以分页的方式查询账号分组列表
        /// </summary>
        /// <param name="req"><see cref="DescribeAccountGroupsRequest"/></param>
        /// <returns><see cref="DescribeAccountGroupsResponse"/></returns>
        public DescribeAccountGroupsResponse DescribeAccountGroupsSync(DescribeAccountGroupsRequest req)
        {
            return InternalRequestAsync<DescribeAccountGroupsResponse>(req, "DescribeAccountGroups")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 列表账户虚拟组，支持分页，名称搜索，私有化调用path为：capi/Assets/DescribeAccountVirtualGroups，从7.x版本开始支持
        /// </summary>
        /// <param name="req"><see cref="DescribeAccountVirtualGroupsRequest"/></param>
        /// <returns><see cref="DescribeAccountVirtualGroupsResponse"/></returns>
        public Task<DescribeAccountVirtualGroupsResponse> DescribeAccountVirtualGroups(DescribeAccountVirtualGroupsRequest req)
        {
            return InternalRequestAsync<DescribeAccountVirtualGroupsResponse>(req, "DescribeAccountVirtualGroups");
        }

        /// <summary>
        /// 列表账户虚拟组，支持分页，名称搜索，私有化调用path为：capi/Assets/DescribeAccountVirtualGroups，从7.x版本开始支持
        /// </summary>
        /// <param name="req"><see cref="DescribeAccountVirtualGroupsRequest"/></param>
        /// <returns><see cref="DescribeAccountVirtualGroupsResponse"/></returns>
        public DescribeAccountVirtualGroupsResponse DescribeAccountVirtualGroupsSync(DescribeAccountVirtualGroupsRequest req)
        {
            return InternalRequestAsync<DescribeAccountVirtualGroupsResponse>(req, "DescribeAccountVirtualGroups")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 聚合的分类软件列表
        /// </summary>
        /// <param name="req"><see cref="DescribeAggrSoftCategorySoftListRequest"/></param>
        /// <returns><see cref="DescribeAggrSoftCategorySoftListResponse"/></returns>
        public Task<DescribeAggrSoftCategorySoftListResponse> DescribeAggrSoftCategorySoftList(DescribeAggrSoftCategorySoftListRequest req)
        {
            return InternalRequestAsync<DescribeAggrSoftCategorySoftListResponse>(req, "DescribeAggrSoftCategorySoftList");
        }

        /// <summary>
        /// 聚合的分类软件列表
        /// </summary>
        /// <param name="req"><see cref="DescribeAggrSoftCategorySoftListRequest"/></param>
        /// <returns><see cref="DescribeAggrSoftCategorySoftListResponse"/></returns>
        public DescribeAggrSoftCategorySoftListResponse DescribeAggrSoftCategorySoftListSync(DescribeAggrSoftCategorySoftListRequest req)
        {
            return InternalRequestAsync<DescribeAggrSoftCategorySoftListResponse>(req, "DescribeAggrSoftCategorySoftList")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 聚合的软件详情
        /// </summary>
        /// <param name="req"><see cref="DescribeAggrSoftDetailRequest"/></param>
        /// <returns><see cref="DescribeAggrSoftDetailResponse"/></returns>
        public Task<DescribeAggrSoftDetailResponse> DescribeAggrSoftDetail(DescribeAggrSoftDetailRequest req)
        {
            return InternalRequestAsync<DescribeAggrSoftDetailResponse>(req, "DescribeAggrSoftDetail");
        }

        /// <summary>
        /// 聚合的软件详情
        /// </summary>
        /// <param name="req"><see cref="DescribeAggrSoftDetailRequest"/></param>
        /// <returns><see cref="DescribeAggrSoftDetailResponse"/></returns>
        public DescribeAggrSoftDetailResponse DescribeAggrSoftDetailSync(DescribeAggrSoftDetailRequest req)
        {
            return InternalRequestAsync<DescribeAggrSoftDetailResponse>(req, "DescribeAggrSoftDetail")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 聚合软件的已安装终端列表
        /// </summary>
        /// <param name="req"><see cref="DescribeAggrSoftDeviceListRequest"/></param>
        /// <returns><see cref="DescribeAggrSoftDeviceListResponse"/></returns>
        public Task<DescribeAggrSoftDeviceListResponse> DescribeAggrSoftDeviceList(DescribeAggrSoftDeviceListRequest req)
        {
            return InternalRequestAsync<DescribeAggrSoftDeviceListResponse>(req, "DescribeAggrSoftDeviceList");
        }

        /// <summary>
        /// 聚合软件的已安装终端列表
        /// </summary>
        /// <param name="req"><see cref="DescribeAggrSoftDeviceListRequest"/></param>
        /// <returns><see cref="DescribeAggrSoftDeviceListResponse"/></returns>
        public DescribeAggrSoftDeviceListResponse DescribeAggrSoftDeviceListSync(DescribeAggrSoftDeviceListRequest req)
        {
            return InternalRequestAsync<DescribeAggrSoftDeviceListResponse>(req, "DescribeAggrSoftDeviceList")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取业务资源列表
        /// </summary>
        /// <param name="req"><see cref="DescribeBusinessResourcesRequest"/></param>
        /// <returns><see cref="DescribeBusinessResourcesResponse"/></returns>
        public Task<DescribeBusinessResourcesResponse> DescribeBusinessResources(DescribeBusinessResourcesRequest req)
        {
            return InternalRequestAsync<DescribeBusinessResourcesResponse>(req, "DescribeBusinessResources");
        }

        /// <summary>
        /// 获取业务资源列表
        /// </summary>
        /// <param name="req"><see cref="DescribeBusinessResourcesRequest"/></param>
        /// <returns><see cref="DescribeBusinessResourcesResponse"/></returns>
        public DescribeBusinessResourcesResponse DescribeBusinessResourcesSync(DescribeBusinessResourcesRequest req)
        {
            return InternalRequestAsync<DescribeBusinessResourcesResponse>(req, "DescribeBusinessResources")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取企业目录配置
        /// </summary>
        /// <param name="req"><see cref="DescribeCompanyDirectoryConfigRequest"/></param>
        /// <returns><see cref="DescribeCompanyDirectoryConfigResponse"/></returns>
        public Task<DescribeCompanyDirectoryConfigResponse> DescribeCompanyDirectoryConfig(DescribeCompanyDirectoryConfigRequest req)
        {
            return InternalRequestAsync<DescribeCompanyDirectoryConfigResponse>(req, "DescribeCompanyDirectoryConfig");
        }

        /// <summary>
        /// 获取企业目录配置
        /// </summary>
        /// <param name="req"><see cref="DescribeCompanyDirectoryConfigRequest"/></param>
        /// <returns><see cref="DescribeCompanyDirectoryConfigResponse"/></returns>
        public DescribeCompanyDirectoryConfigResponse DescribeCompanyDirectoryConfigSync(DescribeCompanyDirectoryConfigRequest req)
        {
            return InternalRequestAsync<DescribeCompanyDirectoryConfigResponse>(req, "DescribeCompanyDirectoryConfig")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询边缘节点分组，私有化调用path为：capi/Connectors/DescribeDLPEdgeNodeGroups
        /// </summary>
        /// <param name="req"><see cref="DescribeDLPEdgeNodeGroupsRequest"/></param>
        /// <returns><see cref="DescribeDLPEdgeNodeGroupsResponse"/></returns>
        public Task<DescribeDLPEdgeNodeGroupsResponse> DescribeDLPEdgeNodeGroups(DescribeDLPEdgeNodeGroupsRequest req)
        {
            return InternalRequestAsync<DescribeDLPEdgeNodeGroupsResponse>(req, "DescribeDLPEdgeNodeGroups");
        }

        /// <summary>
        /// 查询边缘节点分组，私有化调用path为：capi/Connectors/DescribeDLPEdgeNodeGroups
        /// </summary>
        /// <param name="req"><see cref="DescribeDLPEdgeNodeGroupsRequest"/></param>
        /// <returns><see cref="DescribeDLPEdgeNodeGroupsResponse"/></returns>
        public DescribeDLPEdgeNodeGroupsResponse DescribeDLPEdgeNodeGroupsSync(DescribeDLPEdgeNodeGroupsRequest req)
        {
            return InternalRequestAsync<DescribeDLPEdgeNodeGroupsResponse>(req, "DescribeDLPEdgeNodeGroups")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询边缘节点列表，私有化调用path为：capi/DlpOpenApi/DescribeDLPEdgeNodes
        /// </summary>
        /// <param name="req"><see cref="DescribeDLPEdgeNodesRequest"/></param>
        /// <returns><see cref="DescribeDLPEdgeNodesResponse"/></returns>
        public Task<DescribeDLPEdgeNodesResponse> DescribeDLPEdgeNodes(DescribeDLPEdgeNodesRequest req)
        {
            return InternalRequestAsync<DescribeDLPEdgeNodesResponse>(req, "DescribeDLPEdgeNodes");
        }

        /// <summary>
        /// 查询边缘节点列表，私有化调用path为：capi/DlpOpenApi/DescribeDLPEdgeNodes
        /// </summary>
        /// <param name="req"><see cref="DescribeDLPEdgeNodesRequest"/></param>
        /// <returns><see cref="DescribeDLPEdgeNodesResponse"/></returns>
        public DescribeDLPEdgeNodesResponse DescribeDLPEdgeNodesSync(DescribeDLPEdgeNodesRequest req)
        {
            return InternalRequestAsync<DescribeDLPEdgeNodesResponse>(req, "DescribeDLPEdgeNodes")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// webservice查询文件检测结果
        /// </summary>
        /// <param name="req"><see cref="DescribeDLPFileDetectResultRequest"/></param>
        /// <returns><see cref="DescribeDLPFileDetectResultResponse"/></returns>
        public Task<DescribeDLPFileDetectResultResponse> DescribeDLPFileDetectResult(DescribeDLPFileDetectResultRequest req)
        {
            return InternalRequestAsync<DescribeDLPFileDetectResultResponse>(req, "DescribeDLPFileDetectResult");
        }

        /// <summary>
        /// webservice查询文件检测结果
        /// </summary>
        /// <param name="req"><see cref="DescribeDLPFileDetectResultRequest"/></param>
        /// <returns><see cref="DescribeDLPFileDetectResultResponse"/></returns>
        public DescribeDLPFileDetectResultResponse DescribeDLPFileDetectResultSync(DescribeDLPFileDetectResultRequest req)
        {
            return InternalRequestAsync<DescribeDLPFileDetectResultResponse>(req, "DescribeDLPFileDetectResult")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询文件鉴定任务结果
        /// </summary>
        /// <param name="req"><see cref="DescribeDLPFileDetectTaskResultRequest"/></param>
        /// <returns><see cref="DescribeDLPFileDetectTaskResultResponse"/></returns>
        public Task<DescribeDLPFileDetectTaskResultResponse> DescribeDLPFileDetectTaskResult(DescribeDLPFileDetectTaskResultRequest req)
        {
            return InternalRequestAsync<DescribeDLPFileDetectTaskResultResponse>(req, "DescribeDLPFileDetectTaskResult");
        }

        /// <summary>
        /// 查询文件鉴定任务结果
        /// </summary>
        /// <param name="req"><see cref="DescribeDLPFileDetectTaskResultRequest"/></param>
        /// <returns><see cref="DescribeDLPFileDetectTaskResultResponse"/></returns>
        public DescribeDLPFileDetectTaskResultResponse DescribeDLPFileDetectTaskResultSync(DescribeDLPFileDetectTaskResultRequest req)
        {
            return InternalRequestAsync<DescribeDLPFileDetectTaskResultResponse>(req, "DescribeDLPFileDetectTaskResult")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 转发服务器详情，私有化调用path为：capi/LogCenter/DescribeDeliveryServer
        /// </summary>
        /// <param name="req"><see cref="DescribeDeliveryServerRequest"/></param>
        /// <returns><see cref="DescribeDeliveryServerResponse"/></returns>
        public Task<DescribeDeliveryServerResponse> DescribeDeliveryServer(DescribeDeliveryServerRequest req)
        {
            return InternalRequestAsync<DescribeDeliveryServerResponse>(req, "DescribeDeliveryServer");
        }

        /// <summary>
        /// 转发服务器详情，私有化调用path为：capi/LogCenter/DescribeDeliveryServer
        /// </summary>
        /// <param name="req"><see cref="DescribeDeliveryServerRequest"/></param>
        /// <returns><see cref="DescribeDeliveryServerResponse"/></returns>
        public DescribeDeliveryServerResponse DescribeDeliveryServerSync(DescribeDeliveryServerRequest req)
        {
            return InternalRequestAsync<DescribeDeliveryServerResponse>(req, "DescribeDeliveryServer")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 转发策略详情，私有化调用path为：capi/LogCenter/DeliveryLog/DescribeDeliveryStrategy
        /// </summary>
        /// <param name="req"><see cref="DescribeDeliveryStrategyRequest"/></param>
        /// <returns><see cref="DescribeDeliveryStrategyResponse"/></returns>
        public Task<DescribeDeliveryStrategyResponse> DescribeDeliveryStrategy(DescribeDeliveryStrategyRequest req)
        {
            return InternalRequestAsync<DescribeDeliveryStrategyResponse>(req, "DescribeDeliveryStrategy");
        }

        /// <summary>
        /// 转发策略详情，私有化调用path为：capi/LogCenter/DeliveryLog/DescribeDeliveryStrategy
        /// </summary>
        /// <param name="req"><see cref="DescribeDeliveryStrategyRequest"/></param>
        /// <returns><see cref="DescribeDeliveryStrategyResponse"/></returns>
        public DescribeDeliveryStrategyResponse DescribeDeliveryStrategySync(DescribeDeliveryStrategyRequest req)
        {
            return InternalRequestAsync<DescribeDeliveryStrategyResponse>(req, "DescribeDeliveryStrategy")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询设备组子分组详情，私有化调用path为：capi/Assets/Device/DescribeDeviceChildGroups
        /// </summary>
        /// <param name="req"><see cref="DescribeDeviceChildGroupsRequest"/></param>
        /// <returns><see cref="DescribeDeviceChildGroupsResponse"/></returns>
        public Task<DescribeDeviceChildGroupsResponse> DescribeDeviceChildGroups(DescribeDeviceChildGroupsRequest req)
        {
            return InternalRequestAsync<DescribeDeviceChildGroupsResponse>(req, "DescribeDeviceChildGroups");
        }

        /// <summary>
        /// 查询设备组子分组详情，私有化调用path为：capi/Assets/Device/DescribeDeviceChildGroups
        /// </summary>
        /// <param name="req"><see cref="DescribeDeviceChildGroupsRequest"/></param>
        /// <returns><see cref="DescribeDeviceChildGroupsResponse"/></returns>
        public DescribeDeviceChildGroupsResponse DescribeDeviceChildGroupsSync(DescribeDeviceChildGroupsRequest req)
        {
            return InternalRequestAsync<DescribeDeviceChildGroupsResponse>(req, "DescribeDeviceChildGroups")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 不使用了
        /// 
        /// 基于软件查看终端详情列表,私有化调用path为：capi/Software/DescribeDeviceDetailList
        /// </summary>
        /// <param name="req"><see cref="DescribeDeviceDetailListRequest"/></param>
        /// <returns><see cref="DescribeDeviceDetailListResponse"/></returns>
        public Task<DescribeDeviceDetailListResponse> DescribeDeviceDetailList(DescribeDeviceDetailListRequest req)
        {
            return InternalRequestAsync<DescribeDeviceDetailListResponse>(req, "DescribeDeviceDetailList");
        }

        /// <summary>
        /// 不使用了
        /// 
        /// 基于软件查看终端详情列表,私有化调用path为：capi/Software/DescribeDeviceDetailList
        /// </summary>
        /// <param name="req"><see cref="DescribeDeviceDetailListRequest"/></param>
        /// <returns><see cref="DescribeDeviceDetailListResponse"/></returns>
        public DescribeDeviceDetailListResponse DescribeDeviceDetailListSync(DescribeDeviceDetailListRequest req)
        {
            return InternalRequestAsync<DescribeDeviceDetailListResponse>(req, "DescribeDeviceDetailList")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询满足条件的查询终端硬件信息列表，私有化调用path为：/capi/Assets/Device/DescribeDeviceHardwareInfoList
        /// </summary>
        /// <param name="req"><see cref="DescribeDeviceHardwareInfoListRequest"/></param>
        /// <returns><see cref="DescribeDeviceHardwareInfoListResponse"/></returns>
        public Task<DescribeDeviceHardwareInfoListResponse> DescribeDeviceHardwareInfoList(DescribeDeviceHardwareInfoListRequest req)
        {
            return InternalRequestAsync<DescribeDeviceHardwareInfoListResponse>(req, "DescribeDeviceHardwareInfoList");
        }

        /// <summary>
        /// 查询满足条件的查询终端硬件信息列表，私有化调用path为：/capi/Assets/Device/DescribeDeviceHardwareInfoList
        /// </summary>
        /// <param name="req"><see cref="DescribeDeviceHardwareInfoListRequest"/></param>
        /// <returns><see cref="DescribeDeviceHardwareInfoListResponse"/></returns>
        public DescribeDeviceHardwareInfoListResponse DescribeDeviceHardwareInfoListSync(DescribeDeviceHardwareInfoListRequest req)
        {
            return InternalRequestAsync<DescribeDeviceHardwareInfoListResponse>(req, "DescribeDeviceHardwareInfoList")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取终端进程网络服务信息，私有化调用path为：capi/Assets/Device/DescribeDeviceInfo
        /// </summary>
        /// <param name="req"><see cref="DescribeDeviceInfoRequest"/></param>
        /// <returns><see cref="DescribeDeviceInfoResponse"/></returns>
        public Task<DescribeDeviceInfoResponse> DescribeDeviceInfo(DescribeDeviceInfoRequest req)
        {
            return InternalRequestAsync<DescribeDeviceInfoResponse>(req, "DescribeDeviceInfo");
        }

        /// <summary>
        /// 获取终端进程网络服务信息，私有化调用path为：capi/Assets/Device/DescribeDeviceInfo
        /// </summary>
        /// <param name="req"><see cref="DescribeDeviceInfoRequest"/></param>
        /// <returns><see cref="DescribeDeviceInfoResponse"/></returns>
        public DescribeDeviceInfoResponse DescribeDeviceInfoSync(DescribeDeviceInfoRequest req)
        {
            return InternalRequestAsync<DescribeDeviceInfoResponse>(req, "DescribeDeviceInfo")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询指定终端的病毒库版本、漏洞库版本、系统修复引擎版本、防火墙状态和实时防护状态
        /// </summary>
        /// <param name="req"><see cref="DescribeDeviceSecurityInfoRequest"/></param>
        /// <returns><see cref="DescribeDeviceSecurityInfoResponse"/></returns>
        public Task<DescribeDeviceSecurityInfoResponse> DescribeDeviceSecurityInfo(DescribeDeviceSecurityInfoRequest req)
        {
            return InternalRequestAsync<DescribeDeviceSecurityInfoResponse>(req, "DescribeDeviceSecurityInfo");
        }

        /// <summary>
        /// 查询指定终端的病毒库版本、漏洞库版本、系统修复引擎版本、防火墙状态和实时防护状态
        /// </summary>
        /// <param name="req"><see cref="DescribeDeviceSecurityInfoRequest"/></param>
        /// <returns><see cref="DescribeDeviceSecurityInfoResponse"/></returns>
        public DescribeDeviceSecurityInfoResponse DescribeDeviceSecurityInfoSync(DescribeDeviceSecurityInfoRequest req)
        {
            return InternalRequestAsync<DescribeDeviceSecurityInfoResponse>(req, "DescribeDeviceSecurityInfo")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询终端自定义分组列表，私有化调用path为：/capi/Assets/Device/DescribeDeviceVirtualGroups
        /// </summary>
        /// <param name="req"><see cref="DescribeDeviceVirtualGroupsRequest"/></param>
        /// <returns><see cref="DescribeDeviceVirtualGroupsResponse"/></returns>
        public Task<DescribeDeviceVirtualGroupsResponse> DescribeDeviceVirtualGroups(DescribeDeviceVirtualGroupsRequest req)
        {
            return InternalRequestAsync<DescribeDeviceVirtualGroupsResponse>(req, "DescribeDeviceVirtualGroups");
        }

        /// <summary>
        /// 查询终端自定义分组列表，私有化调用path为：/capi/Assets/Device/DescribeDeviceVirtualGroups
        /// </summary>
        /// <param name="req"><see cref="DescribeDeviceVirtualGroupsRequest"/></param>
        /// <returns><see cref="DescribeDeviceVirtualGroupsResponse"/></returns>
        public DescribeDeviceVirtualGroupsResponse DescribeDeviceVirtualGroupsSync(DescribeDeviceVirtualGroupsRequest req)
        {
            return InternalRequestAsync<DescribeDeviceVirtualGroupsResponse>(req, "DescribeDeviceVirtualGroups")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询满足条件的终端数据详情，私有化调用path为：/capi/Assets/Device/DescribeDevices
        /// </summary>
        /// <param name="req"><see cref="DescribeDevicesRequest"/></param>
        /// <returns><see cref="DescribeDevicesResponse"/></returns>
        public Task<DescribeDevicesResponse> DescribeDevices(DescribeDevicesRequest req)
        {
            return InternalRequestAsync<DescribeDevicesResponse>(req, "DescribeDevices");
        }

        /// <summary>
        /// 查询满足条件的终端数据详情，私有化调用path为：/capi/Assets/Device/DescribeDevices
        /// </summary>
        /// <param name="req"><see cref="DescribeDevicesRequest"/></param>
        /// <returns><see cref="DescribeDevicesResponse"/></returns>
        public DescribeDevicesResponse DescribeDevicesSync(DescribeDevicesRequest req)
        {
            return InternalRequestAsync<DescribeDevicesResponse>(req, "DescribeDevices")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 列表账户组直接关联的资源，私有化调用path为：capi/NGN/DescribeDirectAccountGroupResources
        /// </summary>
        /// <param name="req"><see cref="DescribeDirectAccountGroupResourcesRequest"/></param>
        /// <returns><see cref="DescribeDirectAccountGroupResourcesResponse"/></returns>
        public Task<DescribeDirectAccountGroupResourcesResponse> DescribeDirectAccountGroupResources(DescribeDirectAccountGroupResourcesRequest req)
        {
            return InternalRequestAsync<DescribeDirectAccountGroupResourcesResponse>(req, "DescribeDirectAccountGroupResources");
        }

        /// <summary>
        /// 列表账户组直接关联的资源，私有化调用path为：capi/NGN/DescribeDirectAccountGroupResources
        /// </summary>
        /// <param name="req"><see cref="DescribeDirectAccountGroupResourcesRequest"/></param>
        /// <returns><see cref="DescribeDirectAccountGroupResourcesResponse"/></returns>
        public DescribeDirectAccountGroupResourcesResponse DescribeDirectAccountGroupResourcesSync(DescribeDirectAccountGroupResourcesRequest req)
        {
            return InternalRequestAsync<DescribeDirectAccountGroupResourcesResponse>(req, "DescribeDirectAccountGroupResources")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取网络设备列表
        /// </summary>
        /// <param name="req"><see cref="DescribeINacNetDeviceListRequest"/></param>
        /// <returns><see cref="DescribeINacNetDeviceListResponse"/></returns>
        public Task<DescribeINacNetDeviceListResponse> DescribeINacNetDeviceList(DescribeINacNetDeviceListRequest req)
        {
            return InternalRequestAsync<DescribeINacNetDeviceListResponse>(req, "DescribeINacNetDeviceList");
        }

        /// <summary>
        /// 获取网络设备列表
        /// </summary>
        /// <param name="req"><see cref="DescribeINacNetDeviceListRequest"/></param>
        /// <returns><see cref="DescribeINacNetDeviceListResponse"/></returns>
        public DescribeINacNetDeviceListResponse DescribeINacNetDeviceListSync(DescribeINacNetDeviceListRequest req)
        {
            return InternalRequestAsync<DescribeINacNetDeviceListResponse>(req, "DescribeINacNetDeviceList")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取账号列表，支持分页，模糊搜索，私有化调用path为：/capi/Assets/Account/DescribeLocalAccounts
        /// </summary>
        /// <param name="req"><see cref="DescribeLocalAccountsRequest"/></param>
        /// <returns><see cref="DescribeLocalAccountsResponse"/></returns>
        public Task<DescribeLocalAccountsResponse> DescribeLocalAccounts(DescribeLocalAccountsRequest req)
        {
            return InternalRequestAsync<DescribeLocalAccountsResponse>(req, "DescribeLocalAccounts");
        }

        /// <summary>
        /// 获取账号列表，支持分页，模糊搜索，私有化调用path为：/capi/Assets/Account/DescribeLocalAccounts
        /// </summary>
        /// <param name="req"><see cref="DescribeLocalAccountsRequest"/></param>
        /// <returns><see cref="DescribeLocalAccountsResponse"/></returns>
        public DescribeLocalAccountsResponse DescribeLocalAccountsSync(DescribeLocalAccountsRequest req)
        {
            return InternalRequestAsync<DescribeLocalAccountsResponse>(req, "DescribeLocalAccounts")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询终端描述字段数据,私有化调用path为：capi/Assets/Device/DescribeProfileFieldsMenu
        /// </summary>
        /// <param name="req"><see cref="DescribeProfileFieldsMenuRequest"/></param>
        /// <returns><see cref="DescribeProfileFieldsMenuResponse"/></returns>
        public Task<DescribeProfileFieldsMenuResponse> DescribeProfileFieldsMenu(DescribeProfileFieldsMenuRequest req)
        {
            return InternalRequestAsync<DescribeProfileFieldsMenuResponse>(req, "DescribeProfileFieldsMenu");
        }

        /// <summary>
        /// 查询终端描述字段数据,私有化调用path为：capi/Assets/Device/DescribeProfileFieldsMenu
        /// </summary>
        /// <param name="req"><see cref="DescribeProfileFieldsMenuRequest"/></param>
        /// <returns><see cref="DescribeProfileFieldsMenuResponse"/></returns>
        public DescribeProfileFieldsMenuResponse DescribeProfileFieldsMenuSync(DescribeProfileFieldsMenuRequest req)
        {
            return InternalRequestAsync<DescribeProfileFieldsMenuResponse>(req, "DescribeProfileFieldsMenu")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取用于RSA加密的公钥，对敏感数据进行加密传输。
        /// </summary>
        /// <param name="req"><see cref="DescribePublicEncryptKeyRequest"/></param>
        /// <returns><see cref="DescribePublicEncryptKeyResponse"/></returns>
        public Task<DescribePublicEncryptKeyResponse> DescribePublicEncryptKey(DescribePublicEncryptKeyRequest req)
        {
            return InternalRequestAsync<DescribePublicEncryptKeyResponse>(req, "DescribePublicEncryptKey");
        }

        /// <summary>
        /// 获取用于RSA加密的公钥，对敏感数据进行加密传输。
        /// </summary>
        /// <param name="req"><see cref="DescribePublicEncryptKeyRequest"/></param>
        /// <returns><see cref="DescribePublicEncryptKeyResponse"/></returns>
        public DescribePublicEncryptKeyResponse DescribePublicEncryptKeySync(DescribePublicEncryptKeyRequest req)
        {
            return InternalRequestAsync<DescribePublicEncryptKeyResponse>(req, "DescribePublicEncryptKey")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 列表账户组直接关联的资源，私有化调用path为：capi/NGN/DescribeResourceGrantedAccounts
        /// </summary>
        /// <param name="req"><see cref="DescribeResourceGrantedAccountGroupsRequest"/></param>
        /// <returns><see cref="DescribeResourceGrantedAccountGroupsResponse"/></returns>
        public Task<DescribeResourceGrantedAccountGroupsResponse> DescribeResourceGrantedAccountGroups(DescribeResourceGrantedAccountGroupsRequest req)
        {
            return InternalRequestAsync<DescribeResourceGrantedAccountGroupsResponse>(req, "DescribeResourceGrantedAccountGroups");
        }

        /// <summary>
        /// 列表账户组直接关联的资源，私有化调用path为：capi/NGN/DescribeResourceGrantedAccounts
        /// </summary>
        /// <param name="req"><see cref="DescribeResourceGrantedAccountGroupsRequest"/></param>
        /// <returns><see cref="DescribeResourceGrantedAccountGroupsResponse"/></returns>
        public DescribeResourceGrantedAccountGroupsResponse DescribeResourceGrantedAccountGroupsSync(DescribeResourceGrantedAccountGroupsRequest req)
        {
            return InternalRequestAsync<DescribeResourceGrantedAccountGroupsResponse>(req, "DescribeResourceGrantedAccountGroups")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 列表账户组直接关联的资源，私有化调用path为：capi/NGN/DescribeResourceGrantedAccounts
        /// </summary>
        /// <param name="req"><see cref="DescribeResourceGrantedAccountsRequest"/></param>
        /// <returns><see cref="DescribeResourceGrantedAccountsResponse"/></returns>
        public Task<DescribeResourceGrantedAccountsResponse> DescribeResourceGrantedAccounts(DescribeResourceGrantedAccountsRequest req)
        {
            return InternalRequestAsync<DescribeResourceGrantedAccountsResponse>(req, "DescribeResourceGrantedAccounts");
        }

        /// <summary>
        /// 列表账户组直接关联的资源，私有化调用path为：capi/NGN/DescribeResourceGrantedAccounts
        /// </summary>
        /// <param name="req"><see cref="DescribeResourceGrantedAccountsRequest"/></param>
        /// <returns><see cref="DescribeResourceGrantedAccountsResponse"/></returns>
        public DescribeResourceGrantedAccountsResponse DescribeResourceGrantedAccountsSync(DescribeResourceGrantedAccountsRequest req)
        {
            return InternalRequestAsync<DescribeResourceGrantedAccountsResponse>(req, "DescribeResourceGrantedAccounts")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 列表账户组直接关联的资源，私有化调用path为：capi/NGN/DescribeResourceGrantedVirtualGroups
        /// </summary>
        /// <param name="req"><see cref="DescribeResourceGrantedVirtualGroupsRequest"/></param>
        /// <returns><see cref="DescribeResourceGrantedVirtualGroupsResponse"/></returns>
        public Task<DescribeResourceGrantedVirtualGroupsResponse> DescribeResourceGrantedVirtualGroups(DescribeResourceGrantedVirtualGroupsRequest req)
        {
            return InternalRequestAsync<DescribeResourceGrantedVirtualGroupsResponse>(req, "DescribeResourceGrantedVirtualGroups");
        }

        /// <summary>
        /// 列表账户组直接关联的资源，私有化调用path为：capi/NGN/DescribeResourceGrantedVirtualGroups
        /// </summary>
        /// <param name="req"><see cref="DescribeResourceGrantedVirtualGroupsRequest"/></param>
        /// <returns><see cref="DescribeResourceGrantedVirtualGroupsResponse"/></returns>
        public DescribeResourceGrantedVirtualGroupsResponse DescribeResourceGrantedVirtualGroupsSync(DescribeResourceGrantedVirtualGroupsRequest req)
        {
            return InternalRequestAsync<DescribeResourceGrantedVirtualGroupsResponse>(req, "DescribeResourceGrantedVirtualGroups")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询账号根分组详情。对应“用户与授权管理”里内置不可见的全网根账号组，所有新建的目录，都挂在该全网根账号组下。
        /// </summary>
        /// <param name="req"><see cref="DescribeRootAccountGroupRequest"/></param>
        /// <returns><see cref="DescribeRootAccountGroupResponse"/></returns>
        public Task<DescribeRootAccountGroupResponse> DescribeRootAccountGroup(DescribeRootAccountGroupRequest req)
        {
            return InternalRequestAsync<DescribeRootAccountGroupResponse>(req, "DescribeRootAccountGroup");
        }

        /// <summary>
        /// 查询账号根分组详情。对应“用户与授权管理”里内置不可见的全网根账号组，所有新建的目录，都挂在该全网根账号组下。
        /// </summary>
        /// <param name="req"><see cref="DescribeRootAccountGroupRequest"/></param>
        /// <returns><see cref="DescribeRootAccountGroupResponse"/></returns>
        public DescribeRootAccountGroupResponse DescribeRootAccountGroupSync(DescribeRootAccountGroupRequest req)
        {
            return InternalRequestAsync<DescribeRootAccountGroupResponse>(req, "DescribeRootAccountGroup")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查看终端树下的软件列表,私有化调用path为：capi/Software/DescribeSoftCensusListByDevice
        /// </summary>
        /// <param name="req"><see cref="DescribeSoftCensusListByDeviceRequest"/></param>
        /// <returns><see cref="DescribeSoftCensusListByDeviceResponse"/></returns>
        public Task<DescribeSoftCensusListByDeviceResponse> DescribeSoftCensusListByDevice(DescribeSoftCensusListByDeviceRequest req)
        {
            return InternalRequestAsync<DescribeSoftCensusListByDeviceResponse>(req, "DescribeSoftCensusListByDevice");
        }

        /// <summary>
        /// 查看终端树下的软件列表,私有化调用path为：capi/Software/DescribeSoftCensusListByDevice
        /// </summary>
        /// <param name="req"><see cref="DescribeSoftCensusListByDeviceRequest"/></param>
        /// <returns><see cref="DescribeSoftCensusListByDeviceResponse"/></returns>
        public DescribeSoftCensusListByDeviceResponse DescribeSoftCensusListByDeviceSync(DescribeSoftCensusListByDeviceRequest req)
        {
            return InternalRequestAsync<DescribeSoftCensusListByDeviceResponse>(req, "DescribeSoftCensusListByDevice")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查看指定终端的软件详情列表,私有化调用path为：capi/Software/DescribeSoftwareInformation
        /// </summary>
        /// <param name="req"><see cref="DescribeSoftwareInformationRequest"/></param>
        /// <returns><see cref="DescribeSoftwareInformationResponse"/></returns>
        public Task<DescribeSoftwareInformationResponse> DescribeSoftwareInformation(DescribeSoftwareInformationRequest req)
        {
            return InternalRequestAsync<DescribeSoftwareInformationResponse>(req, "DescribeSoftwareInformation");
        }

        /// <summary>
        /// 查看指定终端的软件详情列表,私有化调用path为：capi/Software/DescribeSoftwareInformation
        /// </summary>
        /// <param name="req"><see cref="DescribeSoftwareInformationRequest"/></param>
        /// <returns><see cref="DescribeSoftwareInformationResponse"/></returns>
        public DescribeSoftwareInformationResponse DescribeSoftwareInformationSync(DescribeSoftwareInformationRequest req)
        {
            return InternalRequestAsync<DescribeSoftwareInformationResponse>(req, "DescribeSoftwareInformation")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 列表虚拟组的账户
        /// </summary>
        /// <param name="req"><see cref="DescribeVirtualAccountsRequest"/></param>
        /// <returns><see cref="DescribeVirtualAccountsResponse"/></returns>
        public Task<DescribeVirtualAccountsResponse> DescribeVirtualAccounts(DescribeVirtualAccountsRequest req)
        {
            return InternalRequestAsync<DescribeVirtualAccountsResponse>(req, "DescribeVirtualAccounts");
        }

        /// <summary>
        /// 列表虚拟组的账户
        /// </summary>
        /// <param name="req"><see cref="DescribeVirtualAccountsRequest"/></param>
        /// <returns><see cref="DescribeVirtualAccountsResponse"/></returns>
        public DescribeVirtualAccountsResponse DescribeVirtualAccountsSync(DescribeVirtualAccountsRequest req)
        {
            return InternalRequestAsync<DescribeVirtualAccountsResponse>(req, "DescribeVirtualAccounts")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 展示自定义分组终端列表，私有化调用path为：/capi/Assets/DescribeVirtualDevices
        /// </summary>
        /// <param name="req"><see cref="DescribeVirtualDevicesRequest"/></param>
        /// <returns><see cref="DescribeVirtualDevicesResponse"/></returns>
        public Task<DescribeVirtualDevicesResponse> DescribeVirtualDevices(DescribeVirtualDevicesRequest req)
        {
            return InternalRequestAsync<DescribeVirtualDevicesResponse>(req, "DescribeVirtualDevices");
        }

        /// <summary>
        /// 展示自定义分组终端列表，私有化调用path为：/capi/Assets/DescribeVirtualDevices
        /// </summary>
        /// <param name="req"><see cref="DescribeVirtualDevicesRequest"/></param>
        /// <returns><see cref="DescribeVirtualDevicesResponse"/></returns>
        public DescribeVirtualDevicesResponse DescribeVirtualDevicesSync(DescribeVirtualDevicesRequest req)
        {
            return InternalRequestAsync<DescribeVirtualDevicesResponse>(req, "DescribeVirtualDevices")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建终端导出任务，私有化调用path为：capi/Assets/Device/ExportDeviceDownloadTask
        /// </summary>
        /// <param name="req"><see cref="ExportDeviceDownloadTaskRequest"/></param>
        /// <returns><see cref="ExportDeviceDownloadTaskResponse"/></returns>
        public Task<ExportDeviceDownloadTaskResponse> ExportDeviceDownloadTask(ExportDeviceDownloadTaskRequest req)
        {
            return InternalRequestAsync<ExportDeviceDownloadTaskResponse>(req, "ExportDeviceDownloadTask");
        }

        /// <summary>
        /// 创建终端导出任务，私有化调用path为：capi/Assets/Device/ExportDeviceDownloadTask
        /// </summary>
        /// <param name="req"><see cref="ExportDeviceDownloadTaskRequest"/></param>
        /// <returns><see cref="ExportDeviceDownloadTaskResponse"/></returns>
        public ExportDeviceDownloadTaskResponse ExportDeviceDownloadTaskSync(ExportDeviceDownloadTaskRequest req)
        {
            return InternalRequestAsync<ExportDeviceDownloadTaskResponse>(req, "ExportDeviceDownloadTask")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 导出基于指定终端查看软件信息详情列表查询,私有化调用path为：capi/Software/ExportSoftwareInformationList
        /// </summary>
        /// <param name="req"><see cref="ExportSoftwareInformationListRequest"/></param>
        /// <returns><see cref="ExportSoftwareInformationListResponse"/></returns>
        public Task<ExportSoftwareInformationListResponse> ExportSoftwareInformationList(ExportSoftwareInformationListRequest req)
        {
            return InternalRequestAsync<ExportSoftwareInformationListResponse>(req, "ExportSoftwareInformationList");
        }

        /// <summary>
        /// 导出基于指定终端查看软件信息详情列表查询,私有化调用path为：capi/Software/ExportSoftwareInformationList
        /// </summary>
        /// <param name="req"><see cref="ExportSoftwareInformationListRequest"/></param>
        /// <returns><see cref="ExportSoftwareInformationListResponse"/></returns>
        public ExportSoftwareInformationListResponse ExportSoftwareInformationListSync(ExportSoftwareInformationListRequest req)
        {
            return InternalRequestAsync<ExportSoftwareInformationListResponse>(req, "ExportSoftwareInformationList")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 添加资源授权到账号组
        /// </summary>
        /// <param name="req"><see cref="GrantResourcesByAccountGroupsRequest"/></param>
        /// <returns><see cref="GrantResourcesByAccountGroupsResponse"/></returns>
        public Task<GrantResourcesByAccountGroupsResponse> GrantResourcesByAccountGroups(GrantResourcesByAccountGroupsRequest req)
        {
            return InternalRequestAsync<GrantResourcesByAccountGroupsResponse>(req, "GrantResourcesByAccountGroups");
        }

        /// <summary>
        /// 添加资源授权到账号组
        /// </summary>
        /// <param name="req"><see cref="GrantResourcesByAccountGroupsRequest"/></param>
        /// <returns><see cref="GrantResourcesByAccountGroupsResponse"/></returns>
        public GrantResourcesByAccountGroupsResponse GrantResourcesByAccountGroupsSync(GrantResourcesByAccountGroupsRequest req)
        {
            return InternalRequestAsync<GrantResourcesByAccountGroupsResponse>(req, "GrantResourcesByAccountGroups")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 添加资源授权到账号组
        /// </summary>
        /// <param name="req"><see cref="GrantResourcesByAccountsRequest"/></param>
        /// <returns><see cref="GrantResourcesByAccountsResponse"/></returns>
        public Task<GrantResourcesByAccountsResponse> GrantResourcesByAccounts(GrantResourcesByAccountsRequest req)
        {
            return InternalRequestAsync<GrantResourcesByAccountsResponse>(req, "GrantResourcesByAccounts");
        }

        /// <summary>
        /// 添加资源授权到账号组
        /// </summary>
        /// <param name="req"><see cref="GrantResourcesByAccountsRequest"/></param>
        /// <returns><see cref="GrantResourcesByAccountsResponse"/></returns>
        public GrantResourcesByAccountsResponse GrantResourcesByAccountsSync(GrantResourcesByAccountsRequest req)
        {
            return InternalRequestAsync<GrantResourcesByAccountsResponse>(req, "GrantResourcesByAccounts")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 添加资源授权到账号组
        /// </summary>
        /// <param name="req"><see cref="GrantResourcesByVirtualGroupsRequest"/></param>
        /// <returns><see cref="GrantResourcesByVirtualGroupsResponse"/></returns>
        public Task<GrantResourcesByVirtualGroupsResponse> GrantResourcesByVirtualGroups(GrantResourcesByVirtualGroupsRequest req)
        {
            return InternalRequestAsync<GrantResourcesByVirtualGroupsResponse>(req, "GrantResourcesByVirtualGroups");
        }

        /// <summary>
        /// 添加资源授权到账号组
        /// </summary>
        /// <param name="req"><see cref="GrantResourcesByVirtualGroupsRequest"/></param>
        /// <returns><see cref="GrantResourcesByVirtualGroupsResponse"/></returns>
        public GrantResourcesByVirtualGroupsResponse GrantResourcesByVirtualGroupsSync(GrantResourcesByVirtualGroupsRequest req)
        {
            return InternalRequestAsync<GrantResourcesByVirtualGroupsResponse>(req, "GrantResourcesByVirtualGroups")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改业务资源，会对一些必填参数进行校验和参数合法性校验，修改业务资源时，先调用下校验相同业务资源接口，看资源是不是有冲突。修改时也会做校验，但没有返回对应的异常信息
        /// </summary>
        /// <param name="req"><see cref="ModifyBusinessResourceRequest"/></param>
        /// <returns><see cref="ModifyBusinessResourceResponse"/></returns>
        public Task<ModifyBusinessResourceResponse> ModifyBusinessResource(ModifyBusinessResourceRequest req)
        {
            return InternalRequestAsync<ModifyBusinessResourceResponse>(req, "ModifyBusinessResource");
        }

        /// <summary>
        /// 修改业务资源，会对一些必填参数进行校验和参数合法性校验，修改业务资源时，先调用下校验相同业务资源接口，看资源是不是有冲突。修改时也会做校验，但没有返回对应的异常信息
        /// </summary>
        /// <param name="req"><see cref="ModifyBusinessResourceRequest"/></param>
        /// <returns><see cref="ModifyBusinessResourceResponse"/></returns>
        public ModifyBusinessResourceResponse ModifyBusinessResourceSync(ModifyBusinessResourceRequest req)
        {
            return InternalRequestAsync<ModifyBusinessResourceResponse>(req, "ModifyBusinessResource")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 编辑企业目录配置
        /// </summary>
        /// <param name="req"><see cref="ModifyCompanyDirectoryConfigRequest"/></param>
        /// <returns><see cref="ModifyCompanyDirectoryConfigResponse"/></returns>
        public Task<ModifyCompanyDirectoryConfigResponse> ModifyCompanyDirectoryConfig(ModifyCompanyDirectoryConfigRequest req)
        {
            return InternalRequestAsync<ModifyCompanyDirectoryConfigResponse>(req, "ModifyCompanyDirectoryConfig");
        }

        /// <summary>
        /// 编辑企业目录配置
        /// </summary>
        /// <param name="req"><see cref="ModifyCompanyDirectoryConfigRequest"/></param>
        /// <returns><see cref="ModifyCompanyDirectoryConfigResponse"/></returns>
        public ModifyCompanyDirectoryConfigResponse ModifyCompanyDirectoryConfigSync(ModifyCompanyDirectoryConfigRequest req)
        {
            return InternalRequestAsync<ModifyCompanyDirectoryConfigResponse>(req, "ModifyCompanyDirectoryConfig")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建或编辑日志转发服务器，私有化调用path为：capi/LogCenter/DeliveryLog/ModifyDeliveryServer
        /// </summary>
        /// <param name="req"><see cref="ModifyDeliveryServerRequest"/></param>
        /// <returns><see cref="ModifyDeliveryServerResponse"/></returns>
        public Task<ModifyDeliveryServerResponse> ModifyDeliveryServer(ModifyDeliveryServerRequest req)
        {
            return InternalRequestAsync<ModifyDeliveryServerResponse>(req, "ModifyDeliveryServer");
        }

        /// <summary>
        /// 创建或编辑日志转发服务器，私有化调用path为：capi/LogCenter/DeliveryLog/ModifyDeliveryServer
        /// </summary>
        /// <param name="req"><see cref="ModifyDeliveryServerRequest"/></param>
        /// <returns><see cref="ModifyDeliveryServerResponse"/></returns>
        public ModifyDeliveryServerResponse ModifyDeliveryServerSync(ModifyDeliveryServerRequest req)
        {
            return InternalRequestAsync<ModifyDeliveryServerResponse>(req, "ModifyDeliveryServer")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建或编辑日志转发策略，私有化调用path为：capi/LogCenter/DeliveryLog/ModifyDeliveryStrategy
        /// </summary>
        /// <param name="req"><see cref="ModifyDeliveryStrategyRequest"/></param>
        /// <returns><see cref="ModifyDeliveryStrategyResponse"/></returns>
        public Task<ModifyDeliveryStrategyResponse> ModifyDeliveryStrategy(ModifyDeliveryStrategyRequest req)
        {
            return InternalRequestAsync<ModifyDeliveryStrategyResponse>(req, "ModifyDeliveryStrategy");
        }

        /// <summary>
        /// 创建或编辑日志转发策略，私有化调用path为：capi/LogCenter/DeliveryLog/ModifyDeliveryStrategy
        /// </summary>
        /// <param name="req"><see cref="ModifyDeliveryStrategyRequest"/></param>
        /// <returns><see cref="ModifyDeliveryStrategyResponse"/></returns>
        public ModifyDeliveryStrategyResponse ModifyDeliveryStrategySync(ModifyDeliveryStrategyRequest req)
        {
            return InternalRequestAsync<ModifyDeliveryStrategyResponse>(req, "ModifyDeliveryStrategy")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 给接入设备加黑加白,私有化调用path为：capi/NGN/ModifyDeviceTrustStatus
        /// </summary>
        /// <param name="req"><see cref="ModifyDeviceTrustStatusRequest"/></param>
        /// <returns><see cref="ModifyDeviceTrustStatusResponse"/></returns>
        public Task<ModifyDeviceTrustStatusResponse> ModifyDeviceTrustStatus(ModifyDeviceTrustStatusRequest req)
        {
            return InternalRequestAsync<ModifyDeviceTrustStatusResponse>(req, "ModifyDeviceTrustStatus");
        }

        /// <summary>
        /// 给接入设备加黑加白,私有化调用path为：capi/NGN/ModifyDeviceTrustStatus
        /// </summary>
        /// <param name="req"><see cref="ModifyDeviceTrustStatusRequest"/></param>
        /// <returns><see cref="ModifyDeviceTrustStatusResponse"/></returns>
        public ModifyDeviceTrustStatusResponse ModifyDeviceTrustStatusSync(ModifyDeviceTrustStatusRequest req)
        {
            return InternalRequestAsync<ModifyDeviceTrustStatusResponse>(req, "ModifyDeviceTrustStatus")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改网络设备配置
        /// </summary>
        /// <param name="req"><see cref="ModifyINacNetDevConfigRequest"/></param>
        /// <returns><see cref="ModifyINacNetDevConfigResponse"/></returns>
        public Task<ModifyINacNetDevConfigResponse> ModifyINacNetDevConfig(ModifyINacNetDevConfigRequest req)
        {
            return InternalRequestAsync<ModifyINacNetDevConfigResponse>(req, "ModifyINacNetDevConfig");
        }

        /// <summary>
        /// 修改网络设备配置
        /// </summary>
        /// <param name="req"><see cref="ModifyINacNetDevConfigRequest"/></param>
        /// <returns><see cref="ModifyINacNetDevConfigResponse"/></returns>
        public ModifyINacNetDevConfigResponse ModifyINacNetDevConfigSync(ModifyINacNetDevConfigRequest req)
        {
            return InternalRequestAsync<ModifyINacNetDevConfigResponse>(req, "ModifyINacNetDevConfig")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 终端自定义分组批量增减终端，私有化调用path为：/capi/Assets/Device/ModifyVirtualDeviceGroups
        /// </summary>
        /// <param name="req"><see cref="ModifyVirtualDeviceGroupsRequest"/></param>
        /// <returns><see cref="ModifyVirtualDeviceGroupsResponse"/></returns>
        public Task<ModifyVirtualDeviceGroupsResponse> ModifyVirtualDeviceGroups(ModifyVirtualDeviceGroupsRequest req)
        {
            return InternalRequestAsync<ModifyVirtualDeviceGroupsResponse>(req, "ModifyVirtualDeviceGroups");
        }

        /// <summary>
        /// 终端自定义分组批量增减终端，私有化调用path为：/capi/Assets/Device/ModifyVirtualDeviceGroups
        /// </summary>
        /// <param name="req"><see cref="ModifyVirtualDeviceGroupsRequest"/></param>
        /// <returns><see cref="ModifyVirtualDeviceGroupsResponse"/></returns>
        public ModifyVirtualDeviceGroupsResponse ModifyVirtualDeviceGroupsSync(ModifyVirtualDeviceGroupsRequest req)
        {
            return InternalRequestAsync<ModifyVirtualDeviceGroupsResponse>(req, "ModifyVirtualDeviceGroups")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 取消关联账户到虚拟组上，支持批量，私有化调用path为：capi/Assets/UnbindVirtualAccount，从7.x版本开始支持
        /// </summary>
        /// <param name="req"><see cref="UnbindVirtualAccountsRequest"/></param>
        /// <returns><see cref="UnbindVirtualAccountsResponse"/></returns>
        public Task<UnbindVirtualAccountsResponse> UnbindVirtualAccounts(UnbindVirtualAccountsRequest req)
        {
            return InternalRequestAsync<UnbindVirtualAccountsResponse>(req, "UnbindVirtualAccounts");
        }

        /// <summary>
        /// 取消关联账户到虚拟组上，支持批量，私有化调用path为：capi/Assets/UnbindVirtualAccount，从7.x版本开始支持
        /// </summary>
        /// <param name="req"><see cref="UnbindVirtualAccountsRequest"/></param>
        /// <returns><see cref="UnbindVirtualAccountsResponse"/></returns>
        public UnbindVirtualAccountsResponse UnbindVirtualAccountsSync(UnbindVirtualAccountsRequest req)
        {
            return InternalRequestAsync<UnbindVirtualAccountsResponse>(req, "UnbindVirtualAccounts")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

    }
}
