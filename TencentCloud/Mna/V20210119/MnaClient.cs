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

namespace TencentCloud.Mna.V20210119
{

   using System.Threading.Tasks;
   using TencentCloud.Mna.V20210119.Models;

   public class MnaClient : TencentCloud.Common.AbstractClient{

       private const string endpoint = "mna.tencentcloudapi.com";
       private const string version = "2021-01-19";
       private const string sdkVersion = "SDK_NET_3.0.1551";

        /// <summary>
        /// Client constructor.
        /// </summary>
        /// <param name="credential">Credentials.</param>
        /// <param name="region">Region name, such as "ap-guangzhou".</param>
        public MnaClient(TencentCloud.Common.Credential credential, string region)
            : this(credential, region, new TencentCloud.Common.Profile.ClientProfile { Language = TencentCloud.Common.Profile.Language.ZH_CN })
        {

        }

        /// <summary>
        /// Client Constructor.
        /// </summary>
        /// <param name="credential">Credentials.</param>
        /// <param name="region">Region name, such as "ap-guangzhou".</param>
        /// <param name="profile">Client profiles.</param>
        public MnaClient(TencentCloud.Common.Credential credential, string region, TencentCloud.Common.Profile.ClientProfile profile)
            : base(endpoint, version, credential, region, profile)
        {
            SdkVersion = sdkVersion;
        }

        /// <summary>
        /// 激活硬件设备
        /// </summary>
        /// <param name="req"><see cref="ActivateHardwareRequest"/></param>
        /// <returns><see cref="ActivateHardwareResponse"/></returns>
        public Task<ActivateHardwareResponse> ActivateHardware(ActivateHardwareRequest req)
        {
            return InternalRequestAsync<ActivateHardwareResponse>(req, "ActivateHardware");
        }

        /// <summary>
        /// 激活硬件设备
        /// </summary>
        /// <param name="req"><see cref="ActivateHardwareRequest"/></param>
        /// <returns><see cref="ActivateHardwareResponse"/></returns>
        public ActivateHardwareResponse ActivateHardwareSync(ActivateHardwareRequest req)
        {
            return InternalRequestAsync<ActivateHardwareResponse>(req, "ActivateHardware")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 新建应用
        /// </summary>
        /// <param name="req"><see cref="AddApplicationRequest"/></param>
        /// <returns><see cref="AddApplicationResponse"/></returns>
        public Task<AddApplicationResponse> AddApplication(AddApplicationRequest req)
        {
            return InternalRequestAsync<AddApplicationResponse>(req, "AddApplication");
        }

        /// <summary>
        /// 新建应用
        /// </summary>
        /// <param name="req"><see cref="AddApplicationRequest"/></param>
        /// <returns><see cref="AddApplicationResponse"/></returns>
        public AddApplicationResponse AddApplicationSync(AddApplicationRequest req)
        {
            return InternalRequestAsync<AddApplicationResponse>(req, "AddApplication")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建客户自有网关集群。
        /// 
        /// 用于承载客户侧的自有网关实例，创建成功后返回集群 ID。
        /// </summary>
        /// <param name="req"><see cref="AddCustomerGatewayClusterRequest"/></param>
        /// <returns><see cref="AddCustomerGatewayClusterResponse"/></returns>
        public Task<AddCustomerGatewayClusterResponse> AddCustomerGatewayCluster(AddCustomerGatewayClusterRequest req)
        {
            return InternalRequestAsync<AddCustomerGatewayClusterResponse>(req, "AddCustomerGatewayCluster");
        }

        /// <summary>
        /// 创建客户自有网关集群。
        /// 
        /// 用于承载客户侧的自有网关实例，创建成功后返回集群 ID。
        /// </summary>
        /// <param name="req"><see cref="AddCustomerGatewayClusterRequest"/></param>
        /// <returns><see cref="AddCustomerGatewayClusterResponse"/></returns>
        public AddCustomerGatewayClusterResponse AddCustomerGatewayClusterSync(AddCustomerGatewayClusterRequest req)
        {
            return InternalRequestAsync<AddCustomerGatewayClusterResponse>(req, "AddCustomerGatewayCluster")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 新建设备记录
        /// </summary>
        /// <param name="req"><see cref="AddDeviceRequest"/></param>
        /// <returns><see cref="AddDeviceResponse"/></returns>
        public Task<AddDeviceResponse> AddDevice(AddDeviceRequest req)
        {
            return InternalRequestAsync<AddDeviceResponse>(req, "AddDevice");
        }

        /// <summary>
        /// 新建设备记录
        /// </summary>
        /// <param name="req"><see cref="AddDeviceRequest"/></param>
        /// <returns><see cref="AddDeviceResponse"/></returns>
        public AddDeviceResponse AddDeviceSync(AddDeviceRequest req)
        {
            return InternalRequestAsync<AddDeviceResponse>(req, "AddDevice")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 向指定的客户自有网关集群注册一个网关实例。
        /// 
        /// 注册成功后返回网关实例 ID、鉴权 Token 及 Agent 相关地址信息，用于后续网关 Agent 上报。
        /// </summary>
        /// <param name="req"><see cref="AddGatewayRequest"/></param>
        /// <returns><see cref="AddGatewayResponse"/></returns>
        public Task<AddGatewayResponse> AddGateway(AddGatewayRequest req)
        {
            return InternalRequestAsync<AddGatewayResponse>(req, "AddGateway");
        }

        /// <summary>
        /// 向指定的客户自有网关集群注册一个网关实例。
        /// 
        /// 注册成功后返回网关实例 ID、鉴权 Token 及 Agent 相关地址信息，用于后续网关 Agent 上报。
        /// </summary>
        /// <param name="req"><see cref="AddGatewayRequest"/></param>
        /// <returns><see cref="AddGatewayResponse"/></returns>
        public AddGatewayResponse AddGatewaySync(AddGatewayRequest req)
        {
            return InternalRequestAsync<AddGatewayResponse>(req, "AddGateway")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 新建分组
        /// </summary>
        /// <param name="req"><see cref="AddGroupRequest"/></param>
        /// <returns><see cref="AddGroupResponse"/></returns>
        public Task<AddGroupResponse> AddGroup(AddGroupRequest req)
        {
            return InternalRequestAsync<AddGroupResponse>(req, "AddGroup");
        }

        /// <summary>
        /// 新建分组
        /// </summary>
        /// <param name="req"><see cref="AddGroupRequest"/></param>
        /// <returns><see cref="AddGroupResponse"/></returns>
        public AddGroupResponse AddGroupSync(AddGroupRequest req)
        {
            return InternalRequestAsync<AddGroupResponse>(req, "AddGroup")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 添加硬件设备，生成未激活的硬件设备，可支持批量添加
        /// </summary>
        /// <param name="req"><see cref="AddHardwareRequest"/></param>
        /// <returns><see cref="AddHardwareResponse"/></returns>
        public Task<AddHardwareResponse> AddHardware(AddHardwareRequest req)
        {
            return InternalRequestAsync<AddHardwareResponse>(req, "AddHardware");
        }

        /// <summary>
        /// 添加硬件设备，生成未激活的硬件设备，可支持批量添加
        /// </summary>
        /// <param name="req"><see cref="AddHardwareRequest"/></param>
        /// <returns><see cref="AddHardwareResponse"/></returns>
        public AddHardwareResponse AddHardwareSync(AddHardwareRequest req)
        {
            return InternalRequestAsync<AddHardwareResponse>(req, "AddHardware")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 新建互通规则
        /// </summary>
        /// <param name="req"><see cref="AddL3ConnRequest"/></param>
        /// <returns><see cref="AddL3ConnResponse"/></returns>
        public Task<AddL3ConnResponse> AddL3Conn(AddL3ConnRequest req)
        {
            return InternalRequestAsync<AddL3ConnResponse>(req, "AddL3Conn");
        }

        /// <summary>
        /// 新建互通规则
        /// </summary>
        /// <param name="req"><see cref="AddL3ConnRequest"/></param>
        /// <returns><see cref="AddL3ConnResponse"/></returns>
        public AddL3ConnResponse AddL3ConnSync(AddL3ConnRequest req)
        {
            return InternalRequestAsync<AddL3ConnResponse>(req, "AddL3Conn")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 通过此接口设置和更新预置密钥
        /// </summary>
        /// <param name="req"><see cref="CreateEncryptedKeyRequest"/></param>
        /// <returns><see cref="CreateEncryptedKeyResponse"/></returns>
        public Task<CreateEncryptedKeyResponse> CreateEncryptedKey(CreateEncryptedKeyRequest req)
        {
            return InternalRequestAsync<CreateEncryptedKeyResponse>(req, "CreateEncryptedKey");
        }

        /// <summary>
        /// 通过此接口设置和更新预置密钥
        /// </summary>
        /// <param name="req"><see cref="CreateEncryptedKeyRequest"/></param>
        /// <returns><see cref="CreateEncryptedKeyResponse"/></returns>
        public CreateEncryptedKeyResponse CreateEncryptedKeySync(CreateEncryptedKeyRequest req)
        {
            return InternalRequestAsync<CreateEncryptedKeyResponse>(req, "CreateEncryptedKey")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除应用
        /// </summary>
        /// <param name="req"><see cref="DeleteApplicationRequest"/></param>
        /// <returns><see cref="DeleteApplicationResponse"/></returns>
        public Task<DeleteApplicationResponse> DeleteApplication(DeleteApplicationRequest req)
        {
            return InternalRequestAsync<DeleteApplicationResponse>(req, "DeleteApplication");
        }

        /// <summary>
        /// 删除应用
        /// </summary>
        /// <param name="req"><see cref="DeleteApplicationRequest"/></param>
        /// <returns><see cref="DeleteApplicationResponse"/></returns>
        public DeleteApplicationResponse DeleteApplicationSync(DeleteApplicationRequest req)
        {
            return InternalRequestAsync<DeleteApplicationResponse>(req, "DeleteApplication")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除客户自有网关集群。
        /// 
        /// 删除指定的客户自有网关集群，操作不可逆。调用接口后，若通过 GetCustomerGatewayClusterList 接口查询不到对应集群，则表示删除成功。
        /// </summary>
        /// <param name="req"><see cref="DeleteCustomerGatewayClusterRequest"/></param>
        /// <returns><see cref="DeleteCustomerGatewayClusterResponse"/></returns>
        public Task<DeleteCustomerGatewayClusterResponse> DeleteCustomerGatewayCluster(DeleteCustomerGatewayClusterRequest req)
        {
            return InternalRequestAsync<DeleteCustomerGatewayClusterResponse>(req, "DeleteCustomerGatewayCluster");
        }

        /// <summary>
        /// 删除客户自有网关集群。
        /// 
        /// 删除指定的客户自有网关集群，操作不可逆。调用接口后，若通过 GetCustomerGatewayClusterList 接口查询不到对应集群，则表示删除成功。
        /// </summary>
        /// <param name="req"><see cref="DeleteCustomerGatewayClusterRequest"/></param>
        /// <returns><see cref="DeleteCustomerGatewayClusterResponse"/></returns>
        public DeleteCustomerGatewayClusterResponse DeleteCustomerGatewayClusterSync(DeleteCustomerGatewayClusterRequest req)
        {
            return InternalRequestAsync<DeleteCustomerGatewayClusterResponse>(req, "DeleteCustomerGatewayCluster")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除设备信息
        /// </summary>
        /// <param name="req"><see cref="DeleteDeviceRequest"/></param>
        /// <returns><see cref="DeleteDeviceResponse"/></returns>
        public Task<DeleteDeviceResponse> DeleteDevice(DeleteDeviceRequest req)
        {
            return InternalRequestAsync<DeleteDeviceResponse>(req, "DeleteDevice");
        }

        /// <summary>
        /// 删除设备信息
        /// </summary>
        /// <param name="req"><see cref="DeleteDeviceRequest"/></param>
        /// <returns><see cref="DeleteDeviceResponse"/></returns>
        public DeleteDeviceResponse DeleteDeviceSync(DeleteDeviceRequest req)
        {
            return InternalRequestAsync<DeleteDeviceResponse>(req, "DeleteDevice")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 从指定集群下删除一个客户自有网关实例。
        /// 
        /// 删除后，通过 GetCustomerGatewayClusterList 查询不到对应实例，则表示删除成功。
        /// </summary>
        /// <param name="req"><see cref="DeleteGatewayRequest"/></param>
        /// <returns><see cref="DeleteGatewayResponse"/></returns>
        public Task<DeleteGatewayResponse> DeleteGateway(DeleteGatewayRequest req)
        {
            return InternalRequestAsync<DeleteGatewayResponse>(req, "DeleteGateway");
        }

        /// <summary>
        /// 从指定集群下删除一个客户自有网关实例。
        /// 
        /// 删除后，通过 GetCustomerGatewayClusterList 查询不到对应实例，则表示删除成功。
        /// </summary>
        /// <param name="req"><see cref="DeleteGatewayRequest"/></param>
        /// <returns><see cref="DeleteGatewayResponse"/></returns>
        public DeleteGatewayResponse DeleteGatewaySync(DeleteGatewayRequest req)
        {
            return InternalRequestAsync<DeleteGatewayResponse>(req, "DeleteGateway")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除分组
        /// </summary>
        /// <param name="req"><see cref="DeleteGroupRequest"/></param>
        /// <returns><see cref="DeleteGroupResponse"/></returns>
        public Task<DeleteGroupResponse> DeleteGroup(DeleteGroupRequest req)
        {
            return InternalRequestAsync<DeleteGroupResponse>(req, "DeleteGroup");
        }

        /// <summary>
        /// 删除分组
        /// </summary>
        /// <param name="req"><see cref="DeleteGroupRequest"/></param>
        /// <returns><see cref="DeleteGroupResponse"/></returns>
        public DeleteGroupResponse DeleteGroupSync(DeleteGroupRequest req)
        {
            return InternalRequestAsync<DeleteGroupResponse>(req, "DeleteGroup")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除互通规则
        /// </summary>
        /// <param name="req"><see cref="DeleteL3ConnRequest"/></param>
        /// <returns><see cref="DeleteL3ConnResponse"/></returns>
        public Task<DeleteL3ConnResponse> DeleteL3Conn(DeleteL3ConnRequest req)
        {
            return InternalRequestAsync<DeleteL3ConnResponse>(req, "DeleteL3Conn");
        }

        /// <summary>
        /// 删除互通规则
        /// </summary>
        /// <param name="req"><see cref="DeleteL3ConnRequest"/></param>
        /// <returns><see cref="DeleteL3ConnResponse"/></returns>
        public DeleteL3ConnResponse DeleteL3ConnSync(DeleteL3ConnRequest req)
        {
            return InternalRequestAsync<DeleteL3ConnResponse>(req, "DeleteL3Conn")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 此接口用来查询接入点列表。
        /// </summary>
        /// <param name="req"><see cref="DescribeAccessPointListRequest"/></param>
        /// <returns><see cref="DescribeAccessPointListResponse"/></returns>
        public Task<DescribeAccessPointListResponse> DescribeAccessPointList(DescribeAccessPointListRequest req)
        {
            return InternalRequestAsync<DescribeAccessPointListResponse>(req, "DescribeAccessPointList");
        }

        /// <summary>
        /// 此接口用来查询接入点列表。
        /// </summary>
        /// <param name="req"><see cref="DescribeAccessPointListRequest"/></param>
        /// <returns><see cref="DescribeAccessPointListResponse"/></returns>
        public DescribeAccessPointListResponse DescribeAccessPointListSync(DescribeAccessPointListRequest req)
        {
            return InternalRequestAsync<DescribeAccessPointListResponse>(req, "DescribeAccessPointList")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询可接入地域列表。
        /// </summary>
        /// <param name="req"><see cref="DescribeAccessRegionsRequest"/></param>
        /// <returns><see cref="DescribeAccessRegionsResponse"/></returns>
        public Task<DescribeAccessRegionsResponse> DescribeAccessRegions(DescribeAccessRegionsRequest req)
        {
            return InternalRequestAsync<DescribeAccessRegionsResponse>(req, "DescribeAccessRegions");
        }

        /// <summary>
        /// 查询可接入地域列表。
        /// </summary>
        /// <param name="req"><see cref="DescribeAccessRegionsRequest"/></param>
        /// <returns><see cref="DescribeAccessRegionsResponse"/></returns>
        public DescribeAccessRegionsResponse DescribeAccessRegionsSync(DescribeAccessRegionsRequest req)
        {
            return InternalRequestAsync<DescribeAccessRegionsResponse>(req, "DescribeAccessRegions")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 下载活跃设备数量统计
        /// </summary>
        /// <param name="req"><see cref="DownloadActiveDeviceCountRequest"/></param>
        /// <returns><see cref="DownloadActiveDeviceCountResponse"/></returns>
        public Task<DownloadActiveDeviceCountResponse> DownloadActiveDeviceCount(DownloadActiveDeviceCountRequest req)
        {
            return InternalRequestAsync<DownloadActiveDeviceCountResponse>(req, "DownloadActiveDeviceCount");
        }

        /// <summary>
        /// 下载活跃设备数量统计
        /// </summary>
        /// <param name="req"><see cref="DownloadActiveDeviceCountRequest"/></param>
        /// <returns><see cref="DownloadActiveDeviceCountResponse"/></returns>
        public DownloadActiveDeviceCountResponse DownloadActiveDeviceCountSync(DownloadActiveDeviceCountRequest req)
        {
            return InternalRequestAsync<DownloadActiveDeviceCountResponse>(req, "DownloadActiveDeviceCount")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 活跃设备数量统计
        /// </summary>
        /// <param name="req"><see cref="GetActiveDeviceCountRequest"/></param>
        /// <returns><see cref="GetActiveDeviceCountResponse"/></returns>
        public Task<GetActiveDeviceCountResponse> GetActiveDeviceCount(GetActiveDeviceCountRequest req)
        {
            return InternalRequestAsync<GetActiveDeviceCountResponse>(req, "GetActiveDeviceCount");
        }

        /// <summary>
        /// 活跃设备数量统计
        /// </summary>
        /// <param name="req"><see cref="GetActiveDeviceCountRequest"/></param>
        /// <returns><see cref="GetActiveDeviceCountResponse"/></returns>
        public GetActiveDeviceCountResponse GetActiveDeviceCountSync(GetActiveDeviceCountRequest req)
        {
            return InternalRequestAsync<GetActiveDeviceCountResponse>(req, "GetActiveDeviceCount")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 应用查询
        /// </summary>
        /// <param name="req"><see cref="GetApplicationRequest"/></param>
        /// <returns><see cref="GetApplicationResponse"/></returns>
        public Task<GetApplicationResponse> GetApplication(GetApplicationRequest req)
        {
            return InternalRequestAsync<GetApplicationResponse>(req, "GetApplication");
        }

        /// <summary>
        /// 应用查询
        /// </summary>
        /// <param name="req"><see cref="GetApplicationRequest"/></param>
        /// <returns><see cref="GetApplicationResponse"/></returns>
        public GetApplicationResponse GetApplicationSync(GetApplicationRequest req)
        {
            return InternalRequestAsync<GetApplicationResponse>(req, "GetApplication")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询客户自有网关集群列表。
        /// 
        /// 支持按集群名称关键字过滤，使用 Offset/Limit 分页返回集群及其下网关实例信息。
        /// </summary>
        /// <param name="req"><see cref="GetCustomerGatewayClusterListRequest"/></param>
        /// <returns><see cref="GetCustomerGatewayClusterListResponse"/></returns>
        public Task<GetCustomerGatewayClusterListResponse> GetCustomerGatewayClusterList(GetCustomerGatewayClusterListRequest req)
        {
            return InternalRequestAsync<GetCustomerGatewayClusterListResponse>(req, "GetCustomerGatewayClusterList");
        }

        /// <summary>
        /// 查询客户自有网关集群列表。
        /// 
        /// 支持按集群名称关键字过滤，使用 Offset/Limit 分页返回集群及其下网关实例信息。
        /// </summary>
        /// <param name="req"><see cref="GetCustomerGatewayClusterListRequest"/></param>
        /// <returns><see cref="GetCustomerGatewayClusterListResponse"/></returns>
        public GetCustomerGatewayClusterListResponse GetCustomerGatewayClusterListSync(GetCustomerGatewayClusterListRequest req)
        {
            return InternalRequestAsync<GetCustomerGatewayClusterListResponse>(req, "GetCustomerGatewayClusterList")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 统计单个设备访问目标IP地址信息
        /// </summary>
        /// <param name="req"><see cref="GetDestIPByNameRequest"/></param>
        /// <returns><see cref="GetDestIPByNameResponse"/></returns>
        public Task<GetDestIPByNameResponse> GetDestIPByName(GetDestIPByNameRequest req)
        {
            return InternalRequestAsync<GetDestIPByNameResponse>(req, "GetDestIPByName");
        }

        /// <summary>
        /// 统计单个设备访问目标IP地址信息
        /// </summary>
        /// <param name="req"><see cref="GetDestIPByNameRequest"/></param>
        /// <returns><see cref="GetDestIPByNameResponse"/></returns>
        public GetDestIPByNameResponse GetDestIPByNameSync(GetDestIPByNameRequest req)
        {
            return InternalRequestAsync<GetDestIPByNameResponse>(req, "GetDestIPByName")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 通过指定设备的ID查找设备详细信息
        /// </summary>
        /// <param name="req"><see cref="GetDeviceRequest"/></param>
        /// <returns><see cref="GetDeviceResponse"/></returns>
        public Task<GetDeviceResponse> GetDevice(GetDeviceRequest req)
        {
            return InternalRequestAsync<GetDeviceResponse>(req, "GetDevice");
        }

        /// <summary>
        /// 通过指定设备的ID查找设备详细信息
        /// </summary>
        /// <param name="req"><see cref="GetDeviceRequest"/></param>
        /// <returns><see cref="GetDeviceResponse"/></returns>
        public GetDeviceResponse GetDeviceSync(GetDeviceRequest req)
        {
            return InternalRequestAsync<GetDeviceResponse>(req, "GetDevice")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取设备付费模式
        /// </summary>
        /// <param name="req"><see cref="GetDevicePayModeRequest"/></param>
        /// <returns><see cref="GetDevicePayModeResponse"/></returns>
        public Task<GetDevicePayModeResponse> GetDevicePayMode(GetDevicePayModeRequest req)
        {
            return InternalRequestAsync<GetDevicePayModeResponse>(req, "GetDevicePayMode");
        }

        /// <summary>
        /// 获取设备付费模式
        /// </summary>
        /// <param name="req"><see cref="GetDevicePayModeRequest"/></param>
        /// <returns><see cref="GetDevicePayModeResponse"/></returns>
        public GetDevicePayModeResponse GetDevicePayModeSync(GetDevicePayModeRequest req)
        {
            return InternalRequestAsync<GetDevicePayModeResponse>(req, "GetDevicePayMode")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取设备信息列表
        /// </summary>
        /// <param name="req"><see cref="GetDevicesRequest"/></param>
        /// <returns><see cref="GetDevicesResponse"/></returns>
        public Task<GetDevicesResponse> GetDevices(GetDevicesRequest req)
        {
            return InternalRequestAsync<GetDevicesResponse>(req, "GetDevices");
        }

        /// <summary>
        /// 获取设备信息列表
        /// </summary>
        /// <param name="req"><see cref="GetDevicesRequest"/></param>
        /// <returns><see cref="GetDevicesResponse"/></returns>
        public GetDevicesResponse GetDevicesSync(GetDevicesRequest req)
        {
            return InternalRequestAsync<GetDevicesResponse>(req, "GetDevices")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 根据AppId查询用户设置的流量告警信息，包括阈值，回调url和key
        /// </summary>
        /// <param name="req"><see cref="GetFlowAlarmInfoRequest"/></param>
        /// <returns><see cref="GetFlowAlarmInfoResponse"/></returns>
        public Task<GetFlowAlarmInfoResponse> GetFlowAlarmInfo(GetFlowAlarmInfoRequest req)
        {
            return InternalRequestAsync<GetFlowAlarmInfoResponse>(req, "GetFlowAlarmInfo");
        }

        /// <summary>
        /// 根据AppId查询用户设置的流量告警信息，包括阈值，回调url和key
        /// </summary>
        /// <param name="req"><see cref="GetFlowAlarmInfoRequest"/></param>
        /// <returns><see cref="GetFlowAlarmInfoResponse"/></returns>
        public GetFlowAlarmInfoResponse GetFlowAlarmInfoSync(GetFlowAlarmInfoRequest req)
        {
            return InternalRequestAsync<GetFlowAlarmInfoResponse>(req, "GetFlowAlarmInfo")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取流量包列表
        /// </summary>
        /// <param name="req"><see cref="GetFlowPackagesRequest"/></param>
        /// <returns><see cref="GetFlowPackagesResponse"/></returns>
        public Task<GetFlowPackagesResponse> GetFlowPackages(GetFlowPackagesRequest req)
        {
            return InternalRequestAsync<GetFlowPackagesResponse>(req, "GetFlowPackages");
        }

        /// <summary>
        /// 获取流量包列表
        /// </summary>
        /// <param name="req"><see cref="GetFlowPackagesRequest"/></param>
        /// <returns><see cref="GetFlowPackagesResponse"/></returns>
        public GetFlowPackagesResponse GetFlowPackagesSync(GetFlowPackagesRequest req)
        {
            return InternalRequestAsync<GetFlowPackagesResponse>(req, "GetFlowPackages")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取指定设备Id，指定时间点数据流量使用情况
        /// </summary>
        /// <param name="req"><see cref="GetFlowStatisticRequest"/></param>
        /// <returns><see cref="GetFlowStatisticResponse"/></returns>
        public Task<GetFlowStatisticResponse> GetFlowStatistic(GetFlowStatisticRequest req)
        {
            return InternalRequestAsync<GetFlowStatisticResponse>(req, "GetFlowStatistic");
        }

        /// <summary>
        /// 获取指定设备Id，指定时间点数据流量使用情况
        /// </summary>
        /// <param name="req"><see cref="GetFlowStatisticRequest"/></param>
        /// <returns><see cref="GetFlowStatisticResponse"/></returns>
        public GetFlowStatisticResponse GetFlowStatisticSync(GetFlowStatisticRequest req)
        {
            return InternalRequestAsync<GetFlowStatisticResponse>(req, "GetFlowStatistic")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取指定分组，指定时间数据流量使用情况
        /// </summary>
        /// <param name="req"><see cref="GetFlowStatisticByGroupRequest"/></param>
        /// <returns><see cref="GetFlowStatisticByGroupResponse"/></returns>
        public Task<GetFlowStatisticByGroupResponse> GetFlowStatisticByGroup(GetFlowStatisticByGroupRequest req)
        {
            return InternalRequestAsync<GetFlowStatisticByGroupResponse>(req, "GetFlowStatisticByGroup");
        }

        /// <summary>
        /// 获取指定分组，指定时间数据流量使用情况
        /// </summary>
        /// <param name="req"><see cref="GetFlowStatisticByGroupRequest"/></param>
        /// <returns><see cref="GetFlowStatisticByGroupResponse"/></returns>
        public GetFlowStatisticByGroupResponse GetFlowStatisticByGroupSync(GetFlowStatisticByGroupRequest req)
        {
            return InternalRequestAsync<GetFlowStatisticByGroupResponse>(req, "GetFlowStatisticByGroup")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取指定设备Id，指定时间点数据流量使用情况
        /// </summary>
        /// <param name="req"><see cref="GetFlowStatisticByNameRequest"/></param>
        /// <returns><see cref="GetFlowStatisticByNameResponse"/></returns>
        public Task<GetFlowStatisticByNameResponse> GetFlowStatisticByName(GetFlowStatisticByNameRequest req)
        {
            return InternalRequestAsync<GetFlowStatisticByNameResponse>(req, "GetFlowStatisticByName");
        }

        /// <summary>
        /// 获取指定设备Id，指定时间点数据流量使用情况
        /// </summary>
        /// <param name="req"><see cref="GetFlowStatisticByNameRequest"/></param>
        /// <returns><see cref="GetFlowStatisticByNameResponse"/></returns>
        public GetFlowStatisticByNameResponse GetFlowStatisticByNameSync(GetFlowStatisticByNameRequest req)
        {
            return InternalRequestAsync<GetFlowStatisticByNameResponse>(req, "GetFlowStatisticByName")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取指定区域，指定时间点数据流量使用情况
        /// </summary>
        /// <param name="req"><see cref="GetFlowStatisticByRegionRequest"/></param>
        /// <returns><see cref="GetFlowStatisticByRegionResponse"/></returns>
        public Task<GetFlowStatisticByRegionResponse> GetFlowStatisticByRegion(GetFlowStatisticByRegionRequest req)
        {
            return InternalRequestAsync<GetFlowStatisticByRegionResponse>(req, "GetFlowStatisticByRegion");
        }

        /// <summary>
        /// 获取指定区域，指定时间点数据流量使用情况
        /// </summary>
        /// <param name="req"><see cref="GetFlowStatisticByRegionRequest"/></param>
        /// <returns><see cref="GetFlowStatisticByRegionResponse"/></returns>
        public GetFlowStatisticByRegionResponse GetFlowStatisticByRegionSync(GetFlowStatisticByRegionRequest req)
        {
            return InternalRequestAsync<GetFlowStatisticByRegionResponse>(req, "GetFlowStatisticByRegion")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 支持网关列表查询。包含网关名称、创建时间和网关状态（正常/异常）。支持基于网关名称的查询。默认按照创建时间倒序排列。
        /// </summary>
        /// <param name="req"><see cref="GetGatewayListRequest"/></param>
        /// <returns><see cref="GetGatewayListResponse"/></returns>
        public Task<GetGatewayListResponse> GetGatewayList(GetGatewayListRequest req)
        {
            return InternalRequestAsync<GetGatewayListResponse>(req, "GetGatewayList");
        }

        /// <summary>
        /// 支持网关列表查询。包含网关名称、创建时间和网关状态（正常/异常）。支持基于网关名称的查询。默认按照创建时间倒序排列。
        /// </summary>
        /// <param name="req"><see cref="GetGatewayListRequest"/></param>
        /// <returns><see cref="GetGatewayListResponse"/></returns>
        public GetGatewayListResponse GetGatewayListSync(GetGatewayListRequest req)
        {
            return InternalRequestAsync<GetGatewayListResponse>(req, "GetGatewayList")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查看分组详细信息
        /// </summary>
        /// <param name="req"><see cref="GetGroupDetailRequest"/></param>
        /// <returns><see cref="GetGroupDetailResponse"/></returns>
        public Task<GetGroupDetailResponse> GetGroupDetail(GetGroupDetailRequest req)
        {
            return InternalRequestAsync<GetGroupDetailResponse>(req, "GetGroupDetail");
        }

        /// <summary>
        /// 查看分组详细信息
        /// </summary>
        /// <param name="req"><see cref="GetGroupDetailRequest"/></param>
        /// <returns><see cref="GetGroupDetailResponse"/></returns>
        public GetGroupDetailResponse GetGroupDetailSync(GetGroupDetailRequest req)
        {
            return InternalRequestAsync<GetGroupDetailResponse>(req, "GetGroupDetail")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取分组列表
        /// </summary>
        /// <param name="req"><see cref="GetGroupListRequest"/></param>
        /// <returns><see cref="GetGroupListResponse"/></returns>
        public Task<GetGroupListResponse> GetGroupList(GetGroupListRequest req)
        {
            return InternalRequestAsync<GetGroupListResponse>(req, "GetGroupList");
        }

        /// <summary>
        /// 获取分组列表
        /// </summary>
        /// <param name="req"><see cref="GetGroupListRequest"/></param>
        /// <returns><see cref="GetGroupListResponse"/></returns>
        public GetGroupListResponse GetGroupListSync(GetGroupListRequest req)
        {
            return InternalRequestAsync<GetGroupListResponse>(req, "GetGroupList")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取硬件设备信息
        /// </summary>
        /// <param name="req"><see cref="GetHardwareInfoRequest"/></param>
        /// <returns><see cref="GetHardwareInfoResponse"/></returns>
        public Task<GetHardwareInfoResponse> GetHardwareInfo(GetHardwareInfoRequest req)
        {
            return InternalRequestAsync<GetHardwareInfoResponse>(req, "GetHardwareInfo");
        }

        /// <summary>
        /// 获取硬件设备信息
        /// </summary>
        /// <param name="req"><see cref="GetHardwareInfoRequest"/></param>
        /// <returns><see cref="GetHardwareInfoResponse"/></returns>
        public GetHardwareInfoResponse GetHardwareInfoSync(GetHardwareInfoRequest req)
        {
            return InternalRequestAsync<GetHardwareInfoResponse>(req, "GetHardwareInfo")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取厂商硬件列表
        /// </summary>
        /// <param name="req"><see cref="GetHardwareListRequest"/></param>
        /// <returns><see cref="GetHardwareListResponse"/></returns>
        public Task<GetHardwareListResponse> GetHardwareList(GetHardwareListRequest req)
        {
            return InternalRequestAsync<GetHardwareListResponse>(req, "GetHardwareList");
        }

        /// <summary>
        /// 获取厂商硬件列表
        /// </summary>
        /// <param name="req"><see cref="GetHardwareListRequest"/></param>
        /// <returns><see cref="GetHardwareListResponse"/></returns>
        public GetHardwareListResponse GetHardwareListSync(GetHardwareListRequest req)
        {
            return InternalRequestAsync<GetHardwareListResponse>(req, "GetHardwareList")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取互通规则列表
        /// </summary>
        /// <param name="req"><see cref="GetL3ConnListRequest"/></param>
        /// <returns><see cref="GetL3ConnListResponse"/></returns>
        public Task<GetL3ConnListResponse> GetL3ConnList(GetL3ConnListRequest req)
        {
            return InternalRequestAsync<GetL3ConnListResponse>(req, "GetL3ConnList");
        }

        /// <summary>
        /// 获取互通规则列表
        /// </summary>
        /// <param name="req"><see cref="GetL3ConnListRequest"/></param>
        /// <returns><see cref="GetL3ConnListResponse"/></returns>
        public GetL3ConnListResponse GetL3ConnListSync(GetL3ConnListRequest req)
        {
            return InternalRequestAsync<GetL3ConnListResponse>(req, "GetL3ConnList")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取单个设备所有监控指标的下载文件链接
        /// </summary>
        /// <param name="req"><see cref="GetMonitorDataByNameRequest"/></param>
        /// <returns><see cref="GetMonitorDataByNameResponse"/></returns>
        public Task<GetMonitorDataByNameResponse> GetMonitorDataByName(GetMonitorDataByNameRequest req)
        {
            return InternalRequestAsync<GetMonitorDataByNameResponse>(req, "GetMonitorDataByName");
        }

        /// <summary>
        /// 获取单个设备所有监控指标的下载文件链接
        /// </summary>
        /// <param name="req"><see cref="GetMonitorDataByNameRequest"/></param>
        /// <returns><see cref="GetMonitorDataByNameResponse"/></returns>
        public GetMonitorDataByNameResponse GetMonitorDataByNameSync(GetMonitorDataByNameRequest req)
        {
            return InternalRequestAsync<GetMonitorDataByNameResponse>(req, "GetMonitorDataByName")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 批量获取设备流量统计曲线
        /// </summary>
        /// <param name="req"><see cref="GetMultiFlowStatisticRequest"/></param>
        /// <returns><see cref="GetMultiFlowStatisticResponse"/></returns>
        public Task<GetMultiFlowStatisticResponse> GetMultiFlowStatistic(GetMultiFlowStatisticRequest req)
        {
            return InternalRequestAsync<GetMultiFlowStatisticResponse>(req, "GetMultiFlowStatistic");
        }

        /// <summary>
        /// 批量获取设备流量统计曲线
        /// </summary>
        /// <param name="req"><see cref="GetMultiFlowStatisticRequest"/></param>
        /// <returns><see cref="GetMultiFlowStatisticResponse"/></returns>
        public GetMultiFlowStatisticResponse GetMultiFlowStatisticSync(GetMultiFlowStatisticRequest req)
        {
            return InternalRequestAsync<GetMultiFlowStatisticResponse>(req, "GetMultiFlowStatistic")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取单设备的实时流量统计指标
        /// </summary>
        /// <param name="req"><see cref="GetNetMonitorRequest"/></param>
        /// <returns><see cref="GetNetMonitorResponse"/></returns>
        public Task<GetNetMonitorResponse> GetNetMonitor(GetNetMonitorRequest req)
        {
            return InternalRequestAsync<GetNetMonitorResponse>(req, "GetNetMonitor");
        }

        /// <summary>
        /// 获取单设备的实时流量统计指标
        /// </summary>
        /// <param name="req"><see cref="GetNetMonitorRequest"/></param>
        /// <returns><see cref="GetNetMonitorResponse"/></returns>
        public GetNetMonitorResponse GetNetMonitorSync(GetNetMonitorRequest req)
        {
            return InternalRequestAsync<GetNetMonitorResponse>(req, "GetNetMonitor")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取单设备的实时流量统计指标
        /// </summary>
        /// <param name="req"><see cref="GetNetMonitorByNameRequest"/></param>
        /// <returns><see cref="GetNetMonitorByNameResponse"/></returns>
        public Task<GetNetMonitorByNameResponse> GetNetMonitorByName(GetNetMonitorByNameRequest req)
        {
            return InternalRequestAsync<GetNetMonitorByNameResponse>(req, "GetNetMonitorByName");
        }

        /// <summary>
        /// 获取单设备的实时流量统计指标
        /// </summary>
        /// <param name="req"><see cref="GetNetMonitorByNameRequest"/></param>
        /// <returns><see cref="GetNetMonitorByNameResponse"/></returns>
        public GetNetMonitorByNameResponse GetNetMonitorByNameSync(GetNetMonitorByNameRequest req)
        {
            return InternalRequestAsync<GetNetMonitorByNameResponse>(req, "GetNetMonitorByName")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取公钥用于验签
        /// </summary>
        /// <param name="req"><see cref="GetPublicKeyRequest"/></param>
        /// <returns><see cref="GetPublicKeyResponse"/></returns>
        public Task<GetPublicKeyResponse> GetPublicKey(GetPublicKeyRequest req)
        {
            return InternalRequestAsync<GetPublicKeyResponse>(req, "GetPublicKey");
        }

        /// <summary>
        /// 获取公钥用于验签
        /// </summary>
        /// <param name="req"><see cref="GetPublicKeyRequest"/></param>
        /// <returns><see cref="GetPublicKeyResponse"/></returns>
        public GetPublicKeyResponse GetPublicKeySync(GetPublicKeyRequest req)
        {
            return InternalRequestAsync<GetPublicKeyResponse>(req, "GetPublicKey")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 在用量统计页面下载流量数据
        /// </summary>
        /// <param name="req"><see cref="GetStatisticDataRequest"/></param>
        /// <returns><see cref="GetStatisticDataResponse"/></returns>
        public Task<GetStatisticDataResponse> GetStatisticData(GetStatisticDataRequest req)
        {
            return InternalRequestAsync<GetStatisticDataResponse>(req, "GetStatisticData");
        }

        /// <summary>
        /// 在用量统计页面下载流量数据
        /// </summary>
        /// <param name="req"><see cref="GetStatisticDataRequest"/></param>
        /// <returns><see cref="GetStatisticDataResponse"/></returns>
        public GetStatisticDataResponse GetStatisticDataSync(GetStatisticDataRequest req)
        {
            return InternalRequestAsync<GetStatisticDataResponse>(req, "GetStatisticData")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 在用量统计页面下载流量数据
        /// </summary>
        /// <param name="req"><see cref="GetStatisticDataByNameRequest"/></param>
        /// <returns><see cref="GetStatisticDataByNameResponse"/></returns>
        public Task<GetStatisticDataByNameResponse> GetStatisticDataByName(GetStatisticDataByNameRequest req)
        {
            return InternalRequestAsync<GetStatisticDataByNameResponse>(req, "GetStatisticDataByName");
        }

        /// <summary>
        /// 在用量统计页面下载流量数据
        /// </summary>
        /// <param name="req"><see cref="GetStatisticDataByNameRequest"/></param>
        /// <returns><see cref="GetStatisticDataByNameResponse"/></returns>
        public GetStatisticDataByNameResponse GetStatisticDataByNameSync(GetStatisticDataByNameRequest req)
        {
            return InternalRequestAsync<GetStatisticDataByNameResponse>(req, "GetStatisticDataByName")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取厂商硬件设备列表
        /// </summary>
        /// <param name="req"><see cref="GetVendorHardwareRequest"/></param>
        /// <returns><see cref="GetVendorHardwareResponse"/></returns>
        public Task<GetVendorHardwareResponse> GetVendorHardware(GetVendorHardwareRequest req)
        {
            return InternalRequestAsync<GetVendorHardwareResponse>(req, "GetVendorHardware");
        }

        /// <summary>
        /// 获取厂商硬件设备列表
        /// </summary>
        /// <param name="req"><see cref="GetVendorHardwareRequest"/></param>
        /// <returns><see cref="GetVendorHardwareResponse"/></returns>
        public GetVendorHardwareResponse GetVendorHardwareSync(GetVendorHardwareRequest req)
        {
            return InternalRequestAsync<GetVendorHardwareResponse>(req, "GetVendorHardware")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 向已存在分组中添加设备
        /// </summary>
        /// <param name="req"><see cref="GroupAddDeviceRequest"/></param>
        /// <returns><see cref="GroupAddDeviceResponse"/></returns>
        public Task<GroupAddDeviceResponse> GroupAddDevice(GroupAddDeviceRequest req)
        {
            return InternalRequestAsync<GroupAddDeviceResponse>(req, "GroupAddDevice");
        }

        /// <summary>
        /// 向已存在分组中添加设备
        /// </summary>
        /// <param name="req"><see cref="GroupAddDeviceRequest"/></param>
        /// <returns><see cref="GroupAddDeviceResponse"/></returns>
        public GroupAddDeviceResponse GroupAddDeviceSync(GroupAddDeviceRequest req)
        {
            return InternalRequestAsync<GroupAddDeviceResponse>(req, "GroupAddDevice")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除分组中的设备
        /// </summary>
        /// <param name="req"><see cref="GroupDeleteDeviceRequest"/></param>
        /// <returns><see cref="GroupDeleteDeviceResponse"/></returns>
        public Task<GroupDeleteDeviceResponse> GroupDeleteDevice(GroupDeleteDeviceRequest req)
        {
            return InternalRequestAsync<GroupDeleteDeviceResponse>(req, "GroupDeleteDevice");
        }

        /// <summary>
        /// 删除分组中的设备
        /// </summary>
        /// <param name="req"><see cref="GroupDeleteDeviceRequest"/></param>
        /// <returns><see cref="GroupDeleteDeviceResponse"/></returns>
        public GroupDeleteDeviceResponse GroupDeleteDeviceSync(GroupDeleteDeviceRequest req)
        {
            return InternalRequestAsync<GroupDeleteDeviceResponse>(req, "GroupDeleteDevice")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改设备接入地域。
        /// </summary>
        /// <param name="req"><see cref="ModifyDeviceAccessRegionsRequest"/></param>
        /// <returns><see cref="ModifyDeviceAccessRegionsResponse"/></returns>
        public Task<ModifyDeviceAccessRegionsResponse> ModifyDeviceAccessRegions(ModifyDeviceAccessRegionsRequest req)
        {
            return InternalRequestAsync<ModifyDeviceAccessRegionsResponse>(req, "ModifyDeviceAccessRegions");
        }

        /// <summary>
        /// 修改设备接入地域。
        /// </summary>
        /// <param name="req"><see cref="ModifyDeviceAccessRegionsRequest"/></param>
        /// <returns><see cref="ModifyDeviceAccessRegionsResponse"/></returns>
        public ModifyDeviceAccessRegionsResponse ModifyDeviceAccessRegionsSync(ModifyDeviceAccessRegionsRequest req)
        {
            return InternalRequestAsync<ModifyDeviceAccessRegionsResponse>(req, "ModifyDeviceAccessRegions")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改设备接入网关类型。
        /// </summary>
        /// <param name="req"><see cref="ModifyDeviceAccessScopeRequest"/></param>
        /// <returns><see cref="ModifyDeviceAccessScopeResponse"/></returns>
        public Task<ModifyDeviceAccessScopeResponse> ModifyDeviceAccessScope(ModifyDeviceAccessScopeRequest req)
        {
            return InternalRequestAsync<ModifyDeviceAccessScopeResponse>(req, "ModifyDeviceAccessScope");
        }

        /// <summary>
        /// 修改设备接入网关类型。
        /// </summary>
        /// <param name="req"><see cref="ModifyDeviceAccessScopeRequest"/></param>
        /// <returns><see cref="ModifyDeviceAccessScopeResponse"/></returns>
        public ModifyDeviceAccessScopeResponse ModifyDeviceAccessScopeSync(ModifyDeviceAccessScopeRequest req)
        {
            return InternalRequestAsync<ModifyDeviceAccessScopeResponse>(req, "ModifyDeviceAccessScope")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 可开启/关闭流量包自动续费，不影响当前周期正在生效的流量包。
        /// </summary>
        /// <param name="req"><see cref="ModifyPackageRenewFlagRequest"/></param>
        /// <returns><see cref="ModifyPackageRenewFlagResponse"/></returns>
        public Task<ModifyPackageRenewFlagResponse> ModifyPackageRenewFlag(ModifyPackageRenewFlagRequest req)
        {
            return InternalRequestAsync<ModifyPackageRenewFlagResponse>(req, "ModifyPackageRenewFlag");
        }

        /// <summary>
        /// 可开启/关闭流量包自动续费，不影响当前周期正在生效的流量包。
        /// </summary>
        /// <param name="req"><see cref="ModifyPackageRenewFlagRequest"/></param>
        /// <returns><see cref="ModifyPackageRenewFlagResponse"/></returns>
        public ModifyPackageRenewFlagResponse ModifyPackageRenewFlagSync(ModifyPackageRenewFlagRequest req)
        {
            return InternalRequestAsync<ModifyPackageRenewFlagResponse>(req, "ModifyPackageRenewFlag")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 购买预付费流量包
        /// </summary>
        /// <param name="req"><see cref="OrderFlowPackageRequest"/></param>
        /// <returns><see cref="OrderFlowPackageResponse"/></returns>
        public Task<OrderFlowPackageResponse> OrderFlowPackage(OrderFlowPackageRequest req)
        {
            return InternalRequestAsync<OrderFlowPackageResponse>(req, "OrderFlowPackage");
        }

        /// <summary>
        /// 购买预付费流量包
        /// </summary>
        /// <param name="req"><see cref="OrderFlowPackageRequest"/></param>
        /// <returns><see cref="OrderFlowPackageResponse"/></returns>
        public OrderFlowPackageResponse OrderFlowPackageSync(OrderFlowPackageRequest req)
        {
            return InternalRequestAsync<OrderFlowPackageResponse>(req, "OrderFlowPackage")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 购买一次性授权License
        /// </summary>
        /// <param name="req"><see cref="OrderPerLicenseRequest"/></param>
        /// <returns><see cref="OrderPerLicenseResponse"/></returns>
        public Task<OrderPerLicenseResponse> OrderPerLicense(OrderPerLicenseRequest req)
        {
            return InternalRequestAsync<OrderPerLicenseResponse>(req, "OrderPerLicense");
        }

        /// <summary>
        /// 购买一次性授权License
        /// </summary>
        /// <param name="req"><see cref="OrderPerLicenseRequest"/></param>
        /// <returns><see cref="OrderPerLicenseResponse"/></returns>
        public OrderPerLicenseResponse OrderPerLicenseSync(OrderPerLicenseRequest req)
        {
            return InternalRequestAsync<OrderPerLicenseResponse>(req, "OrderPerLicense")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 用户上报自定义的订单信息，多网聚合加速（腾讯云聚通）服务将相关信息进行保存
        /// </summary>
        /// <param name="req"><see cref="ReportOrderRequest"/></param>
        /// <returns><see cref="ReportOrderResponse"/></returns>
        public Task<ReportOrderResponse> ReportOrder(ReportOrderRequest req)
        {
            return InternalRequestAsync<ReportOrderResponse>(req, "ReportOrder");
        }

        /// <summary>
        /// 用户上报自定义的订单信息，多网聚合加速（腾讯云聚通）服务将相关信息进行保存
        /// </summary>
        /// <param name="req"><see cref="ReportOrderRequest"/></param>
        /// <returns><see cref="ReportOrderResponse"/></returns>
        public ReportOrderResponse ReportOrderSync(ReportOrderRequest req)
        {
            return InternalRequestAsync<ReportOrderResponse>(req, "ReportOrder")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 设置用户流量告警信息接口，通过该接口设置流量包告警阈值以及告警时回调的url和key
        /// </summary>
        /// <param name="req"><see cref="SetNotifyUrlRequest"/></param>
        /// <returns><see cref="SetNotifyUrlResponse"/></returns>
        public Task<SetNotifyUrlResponse> SetNotifyUrl(SetNotifyUrlRequest req)
        {
            return InternalRequestAsync<SetNotifyUrlResponse>(req, "SetNotifyUrl");
        }

        /// <summary>
        /// 设置用户流量告警信息接口，通过该接口设置流量包告警阈值以及告警时回调的url和key
        /// </summary>
        /// <param name="req"><see cref="SetNotifyUrlRequest"/></param>
        /// <returns><see cref="SetNotifyUrlResponse"/></returns>
        public SetNotifyUrlResponse SetNotifyUrlSync(SetNotifyUrlRequest req)
        {
            return InternalRequestAsync<SetNotifyUrlResponse>(req, "SetNotifyUrl")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 更新应用信息
        /// </summary>
        /// <param name="req"><see cref="UpdateApplicationInfoRequest"/></param>
        /// <returns><see cref="UpdateApplicationInfoResponse"/></returns>
        public Task<UpdateApplicationInfoResponse> UpdateApplicationInfo(UpdateApplicationInfoRequest req)
        {
            return InternalRequestAsync<UpdateApplicationInfoResponse>(req, "UpdateApplicationInfo");
        }

        /// <summary>
        /// 更新应用信息
        /// </summary>
        /// <param name="req"><see cref="UpdateApplicationInfoRequest"/></param>
        /// <returns><see cref="UpdateApplicationInfoResponse"/></returns>
        public UpdateApplicationInfoResponse UpdateApplicationInfoSync(UpdateApplicationInfoRequest req)
        {
            return InternalRequestAsync<UpdateApplicationInfoResponse>(req, "UpdateApplicationInfo")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 更新应用密钥
        /// </summary>
        /// <param name="req"><see cref="UpdateApplicationKeyRequest"/></param>
        /// <returns><see cref="UpdateApplicationKeyResponse"/></returns>
        public Task<UpdateApplicationKeyResponse> UpdateApplicationKey(UpdateApplicationKeyRequest req)
        {
            return InternalRequestAsync<UpdateApplicationKeyResponse>(req, "UpdateApplicationKey");
        }

        /// <summary>
        /// 更新应用密钥
        /// </summary>
        /// <param name="req"><see cref="UpdateApplicationKeyRequest"/></param>
        /// <returns><see cref="UpdateApplicationKeyResponse"/></returns>
        public UpdateApplicationKeyResponse UpdateApplicationKeySync(UpdateApplicationKeyRequest req)
        {
            return InternalRequestAsync<UpdateApplicationKeyResponse>(req, "UpdateApplicationKey")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 更新客户自有网关集群配置。
        /// 
        /// 目前仅支持修改集群的公网访问 IP。
        /// </summary>
        /// <param name="req"><see cref="UpdateCustomerGatewayClusterRequest"/></param>
        /// <returns><see cref="UpdateCustomerGatewayClusterResponse"/></returns>
        public Task<UpdateCustomerGatewayClusterResponse> UpdateCustomerGatewayCluster(UpdateCustomerGatewayClusterRequest req)
        {
            return InternalRequestAsync<UpdateCustomerGatewayClusterResponse>(req, "UpdateCustomerGatewayCluster");
        }

        /// <summary>
        /// 更新客户自有网关集群配置。
        /// 
        /// 目前仅支持修改集群的公网访问 IP。
        /// </summary>
        /// <param name="req"><see cref="UpdateCustomerGatewayClusterRequest"/></param>
        /// <returns><see cref="UpdateCustomerGatewayClusterResponse"/></returns>
        public UpdateCustomerGatewayClusterResponse UpdateCustomerGatewayClusterSync(UpdateCustomerGatewayClusterRequest req)
        {
            return InternalRequestAsync<UpdateCustomerGatewayClusterResponse>(req, "UpdateCustomerGatewayCluster")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 更新设备信息
        /// </summary>
        /// <param name="req"><see cref="UpdateDeviceRequest"/></param>
        /// <returns><see cref="UpdateDeviceResponse"/></returns>
        public Task<UpdateDeviceResponse> UpdateDevice(UpdateDeviceRequest req)
        {
            return InternalRequestAsync<UpdateDeviceResponse>(req, "UpdateDevice");
        }

        /// <summary>
        /// 更新设备信息
        /// </summary>
        /// <param name="req"><see cref="UpdateDeviceRequest"/></param>
        /// <returns><see cref="UpdateDeviceResponse"/></returns>
        public UpdateDeviceResponse UpdateDeviceSync(UpdateDeviceRequest req)
        {
            return InternalRequestAsync<UpdateDeviceResponse>(req, "UpdateDevice")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 更新分组备注
        /// </summary>
        /// <param name="req"><see cref="UpdateGroupRequest"/></param>
        /// <returns><see cref="UpdateGroupResponse"/></returns>
        public Task<UpdateGroupResponse> UpdateGroup(UpdateGroupRequest req)
        {
            return InternalRequestAsync<UpdateGroupResponse>(req, "UpdateGroup");
        }

        /// <summary>
        /// 更新分组备注
        /// </summary>
        /// <param name="req"><see cref="UpdateGroupRequest"/></param>
        /// <returns><see cref="UpdateGroupResponse"/></returns>
        public UpdateGroupResponse UpdateGroupSync(UpdateGroupRequest req)
        {
            return InternalRequestAsync<UpdateGroupResponse>(req, "UpdateGroup")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 更新硬件信息
        /// </summary>
        /// <param name="req"><see cref="UpdateHardwareRequest"/></param>
        /// <returns><see cref="UpdateHardwareResponse"/></returns>
        public Task<UpdateHardwareResponse> UpdateHardware(UpdateHardwareRequest req)
        {
            return InternalRequestAsync<UpdateHardwareResponse>(req, "UpdateHardware");
        }

        /// <summary>
        /// 更新硬件信息
        /// </summary>
        /// <param name="req"><see cref="UpdateHardwareRequest"/></param>
        /// <returns><see cref="UpdateHardwareResponse"/></returns>
        public UpdateHardwareResponse UpdateHardwareSync(UpdateHardwareRequest req)
        {
            return InternalRequestAsync<UpdateHardwareResponse>(req, "UpdateHardware")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 更新互通规则CIDR
        /// </summary>
        /// <param name="req"><see cref="UpdateL3CidrRequest"/></param>
        /// <returns><see cref="UpdateL3CidrResponse"/></returns>
        public Task<UpdateL3CidrResponse> UpdateL3Cidr(UpdateL3CidrRequest req)
        {
            return InternalRequestAsync<UpdateL3CidrResponse>(req, "UpdateL3Cidr");
        }

        /// <summary>
        /// 更新互通规则CIDR
        /// </summary>
        /// <param name="req"><see cref="UpdateL3CidrRequest"/></param>
        /// <returns><see cref="UpdateL3CidrResponse"/></returns>
        public UpdateL3CidrResponse UpdateL3CidrSync(UpdateL3CidrRequest req)
        {
            return InternalRequestAsync<UpdateL3CidrResponse>(req, "UpdateL3Cidr")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 更新互通规则备注
        /// </summary>
        /// <param name="req"><see cref="UpdateL3ConnRequest"/></param>
        /// <returns><see cref="UpdateL3ConnResponse"/></returns>
        public Task<UpdateL3ConnResponse> UpdateL3Conn(UpdateL3ConnRequest req)
        {
            return InternalRequestAsync<UpdateL3ConnResponse>(req, "UpdateL3Conn");
        }

        /// <summary>
        /// 更新互通规则备注
        /// </summary>
        /// <param name="req"><see cref="UpdateL3ConnRequest"/></param>
        /// <returns><see cref="UpdateL3ConnResponse"/></returns>
        public UpdateL3ConnResponse UpdateL3ConnSync(UpdateL3ConnRequest req)
        {
            return InternalRequestAsync<UpdateL3ConnResponse>(req, "UpdateL3Conn")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 更新互通规则开关
        /// </summary>
        /// <param name="req"><see cref="UpdateL3SwitchRequest"/></param>
        /// <returns><see cref="UpdateL3SwitchResponse"/></returns>
        public Task<UpdateL3SwitchResponse> UpdateL3Switch(UpdateL3SwitchRequest req)
        {
            return InternalRequestAsync<UpdateL3SwitchResponse>(req, "UpdateL3Switch");
        }

        /// <summary>
        /// 更新互通规则开关
        /// </summary>
        /// <param name="req"><see cref="UpdateL3SwitchRequest"/></param>
        /// <returns><see cref="UpdateL3SwitchResponse"/></returns>
        public UpdateL3SwitchResponse UpdateL3SwitchSync(UpdateL3SwitchRequest req)
        {
            return InternalRequestAsync<UpdateL3SwitchResponse>(req, "UpdateL3Switch")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

    }
}
