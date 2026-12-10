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

namespace TencentCloud.Tcbr.V20220217
{

   using System.Threading.Tasks;
   using TencentCloud.Tcbr.V20220217.Models;

   public class TcbrClient : TencentCloud.Common.AbstractClient{

       private const string endpoint = "tcbr.tencentcloudapi.com";
       private const string version = "2022-02-17";
       private const string sdkVersion = "SDK_NET_3.0.1551";

        /// <summary>
        /// Client constructor.
        /// </summary>
        /// <param name="credential">Credentials.</param>
        /// <param name="region">Region name, such as "ap-guangzhou".</param>
        public TcbrClient(TencentCloud.Common.Credential credential, string region)
            : this(credential, region, new TencentCloud.Common.Profile.ClientProfile { Language = TencentCloud.Common.Profile.Language.ZH_CN })
        {

        }

        /// <summary>
        /// Client Constructor.
        /// </summary>
        /// <param name="credential">Credentials.</param>
        /// <param name="region">Region name, such as "ap-guangzhou".</param>
        /// <param name="profile">Client profiles.</param>
        public TcbrClient(TencentCloud.Common.Credential credential, string region, TencentCloud.Common.Profile.ClientProfile profile)
            : base(endpoint, version, credential, region, profile)
        {
            SdkVersion = sdkVersion;
        }

        /// <summary>
        /// 创建云托管环境，并开通资源。
        /// </summary>
        /// <param name="req"><see cref="CreateCloudRunEnvRequest"/></param>
        /// <returns><see cref="CreateCloudRunEnvResponse"/></returns>
        public Task<CreateCloudRunEnvResponse> CreateCloudRunEnv(CreateCloudRunEnvRequest req)
        {
            return InternalRequestAsync<CreateCloudRunEnvResponse>(req, "CreateCloudRunEnv");
        }

        /// <summary>
        /// 创建云托管环境，并开通资源。
        /// </summary>
        /// <param name="req"><see cref="CreateCloudRunEnvRequest"/></param>
        /// <returns><see cref="CreateCloudRunEnvResponse"/></returns>
        public CreateCloudRunEnvResponse CreateCloudRunEnvSync(CreateCloudRunEnvRequest req)
        {
            return InternalRequestAsync<CreateCloudRunEnvResponse>(req, "CreateCloudRunEnv")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建云托管服务接口
        /// </summary>
        /// <param name="req"><see cref="CreateCloudRunServerRequest"/></param>
        /// <returns><see cref="CreateCloudRunServerResponse"/></returns>
        public Task<CreateCloudRunServerResponse> CreateCloudRunServer(CreateCloudRunServerRequest req)
        {
            return InternalRequestAsync<CreateCloudRunServerResponse>(req, "CreateCloudRunServer");
        }

        /// <summary>
        /// 创建云托管服务接口
        /// </summary>
        /// <param name="req"><see cref="CreateCloudRunServerRequest"/></param>
        /// <returns><see cref="CreateCloudRunServerResponse"/></returns>
        public CreateCloudRunServerResponse CreateCloudRunServerSync(CreateCloudRunServerRequest req)
        {
            return InternalRequestAsync<CreateCloudRunServerResponse>(req, "CreateCloudRunServer")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除云托管服务：包括服务下的版本，镜像，流水线
        /// </summary>
        /// <param name="req"><see cref="DeleteCloudRunServerRequest"/></param>
        /// <returns><see cref="DeleteCloudRunServerResponse"/></returns>
        public Task<DeleteCloudRunServerResponse> DeleteCloudRunServer(DeleteCloudRunServerRequest req)
        {
            return InternalRequestAsync<DeleteCloudRunServerResponse>(req, "DeleteCloudRunServer");
        }

        /// <summary>
        /// 删除云托管服务：包括服务下的版本，镜像，流水线
        /// </summary>
        /// <param name="req"><see cref="DeleteCloudRunServerRequest"/></param>
        /// <returns><see cref="DeleteCloudRunServerResponse"/></returns>
        public DeleteCloudRunServerResponse DeleteCloudRunServerSync(DeleteCloudRunServerRequest req)
        {
            return InternalRequestAsync<DeleteCloudRunServerResponse>(req, "DeleteCloudRunServer")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 批量删除版本
        /// </summary>
        /// <param name="req"><see cref="DeleteCloudRunVersionsRequest"/></param>
        /// <returns><see cref="DeleteCloudRunVersionsResponse"/></returns>
        public Task<DeleteCloudRunVersionsResponse> DeleteCloudRunVersions(DeleteCloudRunVersionsRequest req)
        {
            return InternalRequestAsync<DeleteCloudRunVersionsResponse>(req, "DeleteCloudRunVersions");
        }

        /// <summary>
        /// 批量删除版本
        /// </summary>
        /// <param name="req"><see cref="DeleteCloudRunVersionsRequest"/></param>
        /// <returns><see cref="DeleteCloudRunVersionsResponse"/></returns>
        public DeleteCloudRunVersionsResponse DeleteCloudRunVersionsSync(DeleteCloudRunVersionsRequest req)
        {
            return InternalRequestAsync<DeleteCloudRunVersionsResponse>(req, "DeleteCloudRunVersions")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询云托管部署记录
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudRunDeployRecordRequest"/></param>
        /// <returns><see cref="DescribeCloudRunDeployRecordResponse"/></returns>
        public Task<DescribeCloudRunDeployRecordResponse> DescribeCloudRunDeployRecord(DescribeCloudRunDeployRecordRequest req)
        {
            return InternalRequestAsync<DescribeCloudRunDeployRecordResponse>(req, "DescribeCloudRunDeployRecord");
        }

        /// <summary>
        /// 查询云托管部署记录
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudRunDeployRecordRequest"/></param>
        /// <returns><see cref="DescribeCloudRunDeployRecordResponse"/></returns>
        public DescribeCloudRunDeployRecordResponse DescribeCloudRunDeployRecordSync(DescribeCloudRunDeployRecordRequest req)
        {
            return InternalRequestAsync<DescribeCloudRunDeployRecordResponse>(req, "DescribeCloudRunDeployRecord")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取环境列表，含环境下的各个资源信息。尤其是各资源的唯一标识，是请求各资源的关键参数
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudRunEnvsRequest"/></param>
        /// <returns><see cref="DescribeCloudRunEnvsResponse"/></returns>
        public Task<DescribeCloudRunEnvsResponse> DescribeCloudRunEnvs(DescribeCloudRunEnvsRequest req)
        {
            return InternalRequestAsync<DescribeCloudRunEnvsResponse>(req, "DescribeCloudRunEnvs");
        }

        /// <summary>
        /// 获取环境列表，含环境下的各个资源信息。尤其是各资源的唯一标识，是请求各资源的关键参数
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudRunEnvsRequest"/></param>
        /// <returns><see cref="DescribeCloudRunEnvsResponse"/></returns>
        public DescribeCloudRunEnvsResponse DescribeCloudRunEnvsSync(DescribeCloudRunEnvsRequest req)
        {
            return InternalRequestAsync<DescribeCloudRunEnvsResponse>(req, "DescribeCloudRunEnvs")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询云托管Pod实例列表
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudRunPodListRequest"/></param>
        /// <returns><see cref="DescribeCloudRunPodListResponse"/></returns>
        public Task<DescribeCloudRunPodListResponse> DescribeCloudRunPodList(DescribeCloudRunPodListRequest req)
        {
            return InternalRequestAsync<DescribeCloudRunPodListResponse>(req, "DescribeCloudRunPodList");
        }

        /// <summary>
        /// 查询云托管Pod实例列表
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudRunPodListRequest"/></param>
        /// <returns><see cref="DescribeCloudRunPodListResponse"/></returns>
        public DescribeCloudRunPodListResponse DescribeCloudRunPodListSync(DescribeCloudRunPodListRequest req)
        {
            return InternalRequestAsync<DescribeCloudRunPodListResponse>(req, "DescribeCloudRunPodList")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询运行日志
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudRunProcessLogRequest"/></param>
        /// <returns><see cref="DescribeCloudRunProcessLogResponse"/></returns>
        public Task<DescribeCloudRunProcessLogResponse> DescribeCloudRunProcessLog(DescribeCloudRunProcessLogRequest req)
        {
            return InternalRequestAsync<DescribeCloudRunProcessLogResponse>(req, "DescribeCloudRunProcessLog");
        }

        /// <summary>
        /// 查询运行日志
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudRunProcessLogRequest"/></param>
        /// <returns><see cref="DescribeCloudRunProcessLogResponse"/></returns>
        public DescribeCloudRunProcessLogResponse DescribeCloudRunProcessLogSync(DescribeCloudRunProcessLogRequest req)
        {
            return InternalRequestAsync<DescribeCloudRunProcessLogResponse>(req, "DescribeCloudRunProcessLog")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询云托管服务详情
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudRunServerDetailRequest"/></param>
        /// <returns><see cref="DescribeCloudRunServerDetailResponse"/></returns>
        public Task<DescribeCloudRunServerDetailResponse> DescribeCloudRunServerDetail(DescribeCloudRunServerDetailRequest req)
        {
            return InternalRequestAsync<DescribeCloudRunServerDetailResponse>(req, "DescribeCloudRunServerDetail");
        }

        /// <summary>
        /// 查询云托管服务详情
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudRunServerDetailRequest"/></param>
        /// <returns><see cref="DescribeCloudRunServerDetailResponse"/></returns>
        public DescribeCloudRunServerDetailResponse DescribeCloudRunServerDetailSync(DescribeCloudRunServerDetailRequest req)
        {
            return InternalRequestAsync<DescribeCloudRunServerDetailResponse>(req, "DescribeCloudRunServerDetail")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询云托管服务列表接口
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudRunServersRequest"/></param>
        /// <returns><see cref="DescribeCloudRunServersResponse"/></returns>
        public Task<DescribeCloudRunServersResponse> DescribeCloudRunServers(DescribeCloudRunServersRequest req)
        {
            return InternalRequestAsync<DescribeCloudRunServersResponse>(req, "DescribeCloudRunServers");
        }

        /// <summary>
        /// 查询云托管服务列表接口
        /// </summary>
        /// <param name="req"><see cref="DescribeCloudRunServersRequest"/></param>
        /// <returns><see cref="DescribeCloudRunServersResponse"/></returns>
        public DescribeCloudRunServersResponse DescribeCloudRunServersSync(DescribeCloudRunServersRequest req)
        {
            return InternalRequestAsync<DescribeCloudRunServersResponse>(req, "DescribeCloudRunServers")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询环境基础信息
        /// </summary>
        /// <param name="req"><see cref="DescribeEnvBaseInfoRequest"/></param>
        /// <returns><see cref="DescribeEnvBaseInfoResponse"/></returns>
        public Task<DescribeEnvBaseInfoResponse> DescribeEnvBaseInfo(DescribeEnvBaseInfoRequest req)
        {
            return InternalRequestAsync<DescribeEnvBaseInfoResponse>(req, "DescribeEnvBaseInfo");
        }

        /// <summary>
        /// 查询环境基础信息
        /// </summary>
        /// <param name="req"><see cref="DescribeEnvBaseInfoRequest"/></param>
        /// <returns><see cref="DescribeEnvBaseInfoResponse"/></returns>
        public DescribeEnvBaseInfoResponse DescribeEnvBaseInfoSync(DescribeEnvBaseInfoRequest req)
        {
            return InternalRequestAsync<DescribeEnvBaseInfoResponse>(req, "DescribeEnvBaseInfo")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询发布单
        /// </summary>
        /// <param name="req"><see cref="DescribeReleaseOrderRequest"/></param>
        /// <returns><see cref="DescribeReleaseOrderResponse"/></returns>
        public Task<DescribeReleaseOrderResponse> DescribeReleaseOrder(DescribeReleaseOrderRequest req)
        {
            return InternalRequestAsync<DescribeReleaseOrderResponse>(req, "DescribeReleaseOrder");
        }

        /// <summary>
        /// 查询发布单
        /// </summary>
        /// <param name="req"><see cref="DescribeReleaseOrderRequest"/></param>
        /// <returns><see cref="DescribeReleaseOrderResponse"/></returns>
        public DescribeReleaseOrderResponse DescribeReleaseOrderSync(DescribeReleaseOrderRequest req)
        {
            return InternalRequestAsync<DescribeReleaseOrderResponse>(req, "DescribeReleaseOrder")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询服务管理任务信息
        /// </summary>
        /// <param name="req"><see cref="DescribeServerManageTaskRequest"/></param>
        /// <returns><see cref="DescribeServerManageTaskResponse"/></returns>
        public Task<DescribeServerManageTaskResponse> DescribeServerManageTask(DescribeServerManageTaskRequest req)
        {
            return InternalRequestAsync<DescribeServerManageTaskResponse>(req, "DescribeServerManageTask");
        }

        /// <summary>
        /// 查询服务管理任务信息
        /// </summary>
        /// <param name="req"><see cref="DescribeServerManageTaskRequest"/></param>
        /// <returns><see cref="DescribeServerManageTaskResponse"/></returns>
        public DescribeServerManageTaskResponse DescribeServerManageTaskSync(DescribeServerManageTaskRequest req)
        {
            return InternalRequestAsync<DescribeServerManageTaskResponse>(req, "DescribeServerManageTask")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取固定IP地址
        /// </summary>
        /// <param name="req"><see cref="DescribeStableIPRequest"/></param>
        /// <returns><see cref="DescribeStableIPResponse"/></returns>
        public Task<DescribeStableIPResponse> DescribeStableIP(DescribeStableIPRequest req)
        {
            return InternalRequestAsync<DescribeStableIPResponse>(req, "DescribeStableIP");
        }

        /// <summary>
        /// 获取固定IP地址
        /// </summary>
        /// <param name="req"><see cref="DescribeStableIPRequest"/></param>
        /// <returns><see cref="DescribeStableIPResponse"/></returns>
        public DescribeStableIPResponse DescribeStableIPSync(DescribeStableIPRequest req)
        {
            return InternalRequestAsync<DescribeStableIPResponse>(req, "DescribeStableIP")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口 DescribeStableIPTask 用于修改固定 IP 任务状态
        /// </summary>
        /// <param name="req"><see cref="DescribeStableIPTaskRequest"/></param>
        /// <returns><see cref="DescribeStableIPTaskResponse"/></returns>
        public Task<DescribeStableIPTaskResponse> DescribeStableIPTask(DescribeStableIPTaskRequest req)
        {
            return InternalRequestAsync<DescribeStableIPTaskResponse>(req, "DescribeStableIPTask");
        }

        /// <summary>
        /// 本接口 DescribeStableIPTask 用于修改固定 IP 任务状态
        /// </summary>
        /// <param name="req"><see cref="DescribeStableIPTaskRequest"/></param>
        /// <returns><see cref="DescribeStableIPTaskResponse"/></returns>
        public DescribeStableIPTaskResponse DescribeStableIPTaskSync(DescribeStableIPTaskRequest req)
        {
            return InternalRequestAsync<DescribeStableIPTaskResponse>(req, "DescribeStableIPTask")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询版本详情
        /// </summary>
        /// <param name="req"><see cref="DescribeVersionDetailRequest"/></param>
        /// <returns><see cref="DescribeVersionDetailResponse"/></returns>
        public Task<DescribeVersionDetailResponse> DescribeVersionDetail(DescribeVersionDetailRequest req)
        {
            return InternalRequestAsync<DescribeVersionDetailResponse>(req, "DescribeVersionDetail");
        }

        /// <summary>
        /// 查询版本详情
        /// </summary>
        /// <param name="req"><see cref="DescribeVersionDetailRequest"/></param>
        /// <returns><see cref="DescribeVersionDetailResponse"/></returns>
        public DescribeVersionDetailResponse DescribeVersionDetailSync(DescribeVersionDetailRequest req)
        {
            return InternalRequestAsync<DescribeVersionDetailResponse>(req, "DescribeVersionDetail")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建云托管环境，并开通资源。
        /// </summary>
        /// <param name="req"><see cref="InitializeCloudRunResourceRequest"/></param>
        /// <returns><see cref="InitializeCloudRunResourceResponse"/></returns>
        public Task<InitializeCloudRunResourceResponse> InitializeCloudRunResource(InitializeCloudRunResourceRequest req)
        {
            return InternalRequestAsync<InitializeCloudRunResourceResponse>(req, "InitializeCloudRunResource");
        }

        /// <summary>
        /// 创建云托管环境，并开通资源。
        /// </summary>
        /// <param name="req"><see cref="InitializeCloudRunResourceRequest"/></param>
        /// <returns><see cref="InitializeCloudRunResourceResponse"/></returns>
        public InitializeCloudRunResourceResponse InitializeCloudRunResourceSync(InitializeCloudRunResourceRequest req)
        {
            return InternalRequestAsync<InitializeCloudRunResourceResponse>(req, "InitializeCloudRunResource")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口 ModifyStableIPStatus 用于修改固定 IP 状态
        /// </summary>
        /// <param name="req"><see cref="ModifyStableIPStatusRequest"/></param>
        /// <returns><see cref="ModifyStableIPStatusResponse"/></returns>
        public Task<ModifyStableIPStatusResponse> ModifyStableIPStatus(ModifyStableIPStatusRequest req)
        {
            return InternalRequestAsync<ModifyStableIPStatusResponse>(req, "ModifyStableIPStatus");
        }

        /// <summary>
        /// 本接口 ModifyStableIPStatus 用于修改固定 IP 状态
        /// </summary>
        /// <param name="req"><see cref="ModifyStableIPStatusRequest"/></param>
        /// <returns><see cref="ModifyStableIPStatusResponse"/></returns>
        public ModifyStableIPStatusResponse ModifyStableIPStatusSync(ModifyStableIPStatusRequest req)
        {
            return InternalRequestAsync<ModifyStableIPStatusResponse>(req, "ModifyStableIPStatus")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 操作发布单
        /// </summary>
        /// <param name="req"><see cref="OperateServerManageRequest"/></param>
        /// <returns><see cref="OperateServerManageResponse"/></returns>
        public Task<OperateServerManageResponse> OperateServerManage(OperateServerManageRequest req)
        {
            return InternalRequestAsync<OperateServerManageResponse>(req, "OperateServerManage");
        }

        /// <summary>
        /// 操作发布单
        /// </summary>
        /// <param name="req"><see cref="OperateServerManageRequest"/></param>
        /// <returns><see cref="OperateServerManageResponse"/></returns>
        public OperateServerManageResponse OperateServerManageSync(OperateServerManageRequest req)
        {
            return InternalRequestAsync<OperateServerManageResponse>(req, "OperateServerManage")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 灰度发布
        /// </summary>
        /// <param name="req"><see cref="ReleaseGrayRequest"/></param>
        /// <returns><see cref="ReleaseGrayResponse"/></returns>
        public Task<ReleaseGrayResponse> ReleaseGray(ReleaseGrayRequest req)
        {
            return InternalRequestAsync<ReleaseGrayResponse>(req, "ReleaseGray");
        }

        /// <summary>
        /// 灰度发布
        /// </summary>
        /// <param name="req"><see cref="ReleaseGrayRequest"/></param>
        /// <returns><see cref="ReleaseGrayResponse"/></returns>
        public ReleaseGrayResponse ReleaseGraySync(ReleaseGrayRequest req)
        {
            return InternalRequestAsync<ReleaseGrayResponse>(req, "ReleaseGray")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询日志信息
        /// </summary>
        /// <param name="req"><see cref="SearchClsLogRequest"/></param>
        /// <returns><see cref="SearchClsLogResponse"/></returns>
        public Task<SearchClsLogResponse> SearchClsLog(SearchClsLogRequest req)
        {
            return InternalRequestAsync<SearchClsLogResponse>(req, "SearchClsLog");
        }

        /// <summary>
        /// 查询日志信息
        /// </summary>
        /// <param name="req"><see cref="SearchClsLogRequest"/></param>
        /// <returns><see cref="SearchClsLogResponse"/></returns>
        public SearchClsLogResponse SearchClsLogSync(SearchClsLogRequest req)
        {
            return InternalRequestAsync<SearchClsLogResponse>(req, "SearchClsLog")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 启动版本实例
        /// </summary>
        /// <param name="req"><see cref="StartVersionInstanceRequest"/></param>
        /// <returns><see cref="StartVersionInstanceResponse"/></returns>
        public Task<StartVersionInstanceResponse> StartVersionInstance(StartVersionInstanceRequest req)
        {
            return InternalRequestAsync<StartVersionInstanceResponse>(req, "StartVersionInstance");
        }

        /// <summary>
        /// 启动版本实例
        /// </summary>
        /// <param name="req"><see cref="StartVersionInstanceRequest"/></param>
        /// <returns><see cref="StartVersionInstanceResponse"/></returns>
        public StartVersionInstanceResponse StartVersionInstanceSync(StartVersionInstanceRequest req)
        {
            return InternalRequestAsync<StartVersionInstanceResponse>(req, "StartVersionInstance")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 停止版本实例
        /// </summary>
        /// <param name="req"><see cref="StopVersionInstanceRequest"/></param>
        /// <returns><see cref="StopVersionInstanceResponse"/></returns>
        public Task<StopVersionInstanceResponse> StopVersionInstance(StopVersionInstanceRequest req)
        {
            return InternalRequestAsync<StopVersionInstanceResponse>(req, "StopVersionInstance");
        }

        /// <summary>
        /// 停止版本实例
        /// </summary>
        /// <param name="req"><see cref="StopVersionInstanceRequest"/></param>
        /// <returns><see cref="StopVersionInstanceResponse"/></returns>
        public StopVersionInstanceResponse StopVersionInstanceSync(StopVersionInstanceRequest req)
        {
            return InternalRequestAsync<StopVersionInstanceResponse>(req, "StopVersionInstance")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 更新配置并使用最新镜像发布
        /// </summary>
        /// <param name="req"><see cref="SubmitServerConfigChangeDiffRequest"/></param>
        /// <returns><see cref="SubmitServerConfigChangeDiffResponse"/></returns>
        public Task<SubmitServerConfigChangeDiffResponse> SubmitServerConfigChangeDiff(SubmitServerConfigChangeDiffRequest req)
        {
            return InternalRequestAsync<SubmitServerConfigChangeDiffResponse>(req, "SubmitServerConfigChangeDiff");
        }

        /// <summary>
        /// 更新配置并使用最新镜像发布
        /// </summary>
        /// <param name="req"><see cref="SubmitServerConfigChangeDiffRequest"/></param>
        /// <returns><see cref="SubmitServerConfigChangeDiffResponse"/></returns>
        public SubmitServerConfigChangeDiffResponse SubmitServerConfigChangeDiffSync(SubmitServerConfigChangeDiffRequest req)
        {
            return InternalRequestAsync<SubmitServerConfigChangeDiffResponse>(req, "SubmitServerConfigChangeDiff")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 回滚版本
        /// </summary>
        /// <param name="req"><see cref="SubmitServerRollbackRequest"/></param>
        /// <returns><see cref="SubmitServerRollbackResponse"/></returns>
        public Task<SubmitServerRollbackResponse> SubmitServerRollback(SubmitServerRollbackRequest req)
        {
            return InternalRequestAsync<SubmitServerRollbackResponse>(req, "SubmitServerRollback");
        }

        /// <summary>
        /// 回滚版本
        /// </summary>
        /// <param name="req"><see cref="SubmitServerRollbackRequest"/></param>
        /// <returns><see cref="SubmitServerRollbackResponse"/></returns>
        public SubmitServerRollbackResponse SubmitServerRollbackSync(SubmitServerRollbackRequest req)
        {
            return InternalRequestAsync<SubmitServerRollbackResponse>(req, "SubmitServerRollback")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 更新云托管服务
        /// </summary>
        /// <param name="req"><see cref="UpdateCloudRunServerRequest"/></param>
        /// <returns><see cref="UpdateCloudRunServerResponse"/></returns>
        public Task<UpdateCloudRunServerResponse> UpdateCloudRunServer(UpdateCloudRunServerRequest req)
        {
            return InternalRequestAsync<UpdateCloudRunServerResponse>(req, "UpdateCloudRunServer");
        }

        /// <summary>
        /// 更新云托管服务
        /// </summary>
        /// <param name="req"><see cref="UpdateCloudRunServerRequest"/></param>
        /// <returns><see cref="UpdateCloudRunServerResponse"/></returns>
        public UpdateCloudRunServerResponse UpdateCloudRunServerSync(UpdateCloudRunServerRequest req)
        {
            return InternalRequestAsync<UpdateCloudRunServerResponse>(req, "UpdateCloudRunServer")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

    }
}
