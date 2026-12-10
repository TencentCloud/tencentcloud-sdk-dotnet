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

namespace TencentCloud.Omics.V20221128
{

   using System.Threading.Tasks;
   using TencentCloud.Omics.V20221128.Models;

   public class OmicsClient : TencentCloud.Common.AbstractClient{

       private const string endpoint = "omics.tencentcloudapi.com";
       private const string version = "2022-11-28";
       private const string sdkVersion = "SDK_NET_3.0.1551";

        /// <summary>
        /// Client constructor.
        /// </summary>
        /// <param name="credential">Credentials.</param>
        /// <param name="region">Region name, such as "ap-guangzhou".</param>
        public OmicsClient(TencentCloud.Common.Credential credential, string region)
            : this(credential, region, new TencentCloud.Common.Profile.ClientProfile { Language = TencentCloud.Common.Profile.Language.ZH_CN })
        {

        }

        /// <summary>
        /// Client Constructor.
        /// </summary>
        /// <param name="credential">Credentials.</param>
        /// <param name="region">Region name, such as "ap-guangzhou".</param>
        /// <param name="profile">Client profiles.</param>
        public OmicsClient(TencentCloud.Common.Credential credential, string region, TencentCloud.Common.Profile.ClientProfile profile)
            : base(endpoint, version, credential, region, profile)
        {
            SdkVersion = sdkVersion;
        }

        /// <summary>
        /// 创建组学平台计算环境。
        /// </summary>
        /// <param name="req"><see cref="CreateEnvironmentRequest"/></param>
        /// <returns><see cref="CreateEnvironmentResponse"/></returns>
        public Task<CreateEnvironmentResponse> CreateEnvironment(CreateEnvironmentRequest req)
        {
            return InternalRequestAsync<CreateEnvironmentResponse>(req, "CreateEnvironment");
        }

        /// <summary>
        /// 创建组学平台计算环境。
        /// </summary>
        /// <param name="req"><see cref="CreateEnvironmentRequest"/></param>
        /// <returns><see cref="CreateEnvironmentResponse"/></returns>
        public CreateEnvironmentResponse CreateEnvironmentSync(CreateEnvironmentRequest req)
        {
            return InternalRequestAsync<CreateEnvironmentResponse>(req, "CreateEnvironment")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建缓存卷。
        /// </summary>
        /// <param name="req"><see cref="CreateVolumeRequest"/></param>
        /// <returns><see cref="CreateVolumeResponse"/></returns>
        public Task<CreateVolumeResponse> CreateVolume(CreateVolumeRequest req)
        {
            return InternalRequestAsync<CreateVolumeResponse>(req, "CreateVolume");
        }

        /// <summary>
        /// 创建缓存卷。
        /// </summary>
        /// <param name="req"><see cref="CreateVolumeRequest"/></param>
        /// <returns><see cref="CreateVolumeResponse"/></returns>
        public CreateVolumeResponse CreateVolumeSync(CreateVolumeRequest req)
        {
            return InternalRequestAsync<CreateVolumeResponse>(req, "CreateVolume")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除环境。
        /// </summary>
        /// <param name="req"><see cref="DeleteEnvironmentRequest"/></param>
        /// <returns><see cref="DeleteEnvironmentResponse"/></returns>
        public Task<DeleteEnvironmentResponse> DeleteEnvironment(DeleteEnvironmentRequest req)
        {
            return InternalRequestAsync<DeleteEnvironmentResponse>(req, "DeleteEnvironment");
        }

        /// <summary>
        /// 删除环境。
        /// </summary>
        /// <param name="req"><see cref="DeleteEnvironmentRequest"/></param>
        /// <returns><see cref="DeleteEnvironmentResponse"/></returns>
        public DeleteEnvironmentResponse DeleteEnvironmentSync(DeleteEnvironmentRequest req)
        {
            return InternalRequestAsync<DeleteEnvironmentResponse>(req, "DeleteEnvironment")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除环境缓存。
        /// </summary>
        /// <param name="req"><see cref="DeleteEnvironmentCacheRequest"/></param>
        /// <returns><see cref="DeleteEnvironmentCacheResponse"/></returns>
        public Task<DeleteEnvironmentCacheResponse> DeleteEnvironmentCache(DeleteEnvironmentCacheRequest req)
        {
            return InternalRequestAsync<DeleteEnvironmentCacheResponse>(req, "DeleteEnvironmentCache");
        }

        /// <summary>
        /// 删除环境缓存。
        /// </summary>
        /// <param name="req"><see cref="DeleteEnvironmentCacheRequest"/></param>
        /// <returns><see cref="DeleteEnvironmentCacheResponse"/></returns>
        public DeleteEnvironmentCacheResponse DeleteEnvironmentCacheSync(DeleteEnvironmentCacheRequest req)
        {
            return InternalRequestAsync<DeleteEnvironmentCacheResponse>(req, "DeleteEnvironmentCache")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除缓存卷。
        /// </summary>
        /// <param name="req"><see cref="DeleteVolumeRequest"/></param>
        /// <returns><see cref="DeleteVolumeResponse"/></returns>
        public Task<DeleteVolumeResponse> DeleteVolume(DeleteVolumeRequest req)
        {
            return InternalRequestAsync<DeleteVolumeResponse>(req, "DeleteVolume");
        }

        /// <summary>
        /// 删除缓存卷。
        /// </summary>
        /// <param name="req"><see cref="DeleteVolumeRequest"/></param>
        /// <returns><see cref="DeleteVolumeResponse"/></returns>
        public DeleteVolumeResponse DeleteVolumeSync(DeleteVolumeRequest req)
        {
            return InternalRequestAsync<DeleteVolumeResponse>(req, "DeleteVolume")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除缓存卷数据。
        /// </summary>
        /// <param name="req"><see cref="DeleteVolumeDataRequest"/></param>
        /// <returns><see cref="DeleteVolumeDataResponse"/></returns>
        public Task<DeleteVolumeDataResponse> DeleteVolumeData(DeleteVolumeDataRequest req)
        {
            return InternalRequestAsync<DeleteVolumeDataResponse>(req, "DeleteVolumeData");
        }

        /// <summary>
        /// 删除缓存卷数据。
        /// </summary>
        /// <param name="req"><see cref="DeleteVolumeDataRequest"/></param>
        /// <returns><see cref="DeleteVolumeDataResponse"/></returns>
        public DeleteVolumeDataResponse DeleteVolumeDataSync(DeleteVolumeDataRequest req)
        {
            return InternalRequestAsync<DeleteVolumeDataResponse>(req, "DeleteVolumeData")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询应用版本列表
        /// </summary>
        /// <param name="req"><see cref="DescribeApplicationVersionsRequest"/></param>
        /// <returns><see cref="DescribeApplicationVersionsResponse"/></returns>
        public Task<DescribeApplicationVersionsResponse> DescribeApplicationVersions(DescribeApplicationVersionsRequest req)
        {
            return InternalRequestAsync<DescribeApplicationVersionsResponse>(req, "DescribeApplicationVersions");
        }

        /// <summary>
        /// 查询应用版本列表
        /// </summary>
        /// <param name="req"><see cref="DescribeApplicationVersionsRequest"/></param>
        /// <returns><see cref="DescribeApplicationVersionsResponse"/></returns>
        public DescribeApplicationVersionsResponse DescribeApplicationVersionsSync(DescribeApplicationVersionsRequest req)
        {
            return InternalRequestAsync<DescribeApplicationVersionsResponse>(req, "DescribeApplicationVersions")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询项目应用列表
        /// </summary>
        /// <param name="req"><see cref="DescribeApplicationsRequest"/></param>
        /// <returns><see cref="DescribeApplicationsResponse"/></returns>
        public Task<DescribeApplicationsResponse> DescribeApplications(DescribeApplicationsRequest req)
        {
            return InternalRequestAsync<DescribeApplicationsResponse>(req, "DescribeApplications");
        }

        /// <summary>
        /// 查询项目应用列表
        /// </summary>
        /// <param name="req"><see cref="DescribeApplicationsRequest"/></param>
        /// <returns><see cref="DescribeApplicationsResponse"/></returns>
        public DescribeApplicationsResponse DescribeApplicationsSync(DescribeApplicationsRequest req)
        {
            return InternalRequestAsync<DescribeApplicationsResponse>(req, "DescribeApplications")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询环境列表。
        /// </summary>
        /// <param name="req"><see cref="DescribeEnvironmentsRequest"/></param>
        /// <returns><see cref="DescribeEnvironmentsResponse"/></returns>
        public Task<DescribeEnvironmentsResponse> DescribeEnvironments(DescribeEnvironmentsRequest req)
        {
            return InternalRequestAsync<DescribeEnvironmentsResponse>(req, "DescribeEnvironments");
        }

        /// <summary>
        /// 查询环境列表。
        /// </summary>
        /// <param name="req"><see cref="DescribeEnvironmentsRequest"/></param>
        /// <returns><see cref="DescribeEnvironmentsResponse"/></returns>
        public DescribeEnvironmentsResponse DescribeEnvironmentsSync(DescribeEnvironmentsRequest req)
        {
            return InternalRequestAsync<DescribeEnvironmentsResponse>(req, "DescribeEnvironments")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询HPC集群列表。
        /// </summary>
        /// <param name="req"><see cref="DescribeHPCClustersRequest"/></param>
        /// <returns><see cref="DescribeHPCClustersResponse"/></returns>
        public Task<DescribeHPCClustersResponse> DescribeHPCClusters(DescribeHPCClustersRequest req)
        {
            return InternalRequestAsync<DescribeHPCClustersResponse>(req, "DescribeHPCClusters");
        }

        /// <summary>
        /// 查询HPC集群列表。
        /// </summary>
        /// <param name="req"><see cref="DescribeHPCClustersRequest"/></param>
        /// <returns><see cref="DescribeHPCClustersResponse"/></returns>
        public DescribeHPCClustersResponse DescribeHPCClustersSync(DescribeHPCClustersRequest req)
        {
            return InternalRequestAsync<DescribeHPCClustersResponse>(req, "DescribeHPCClusters")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询HPC节点列表。
        /// </summary>
        /// <param name="req"><see cref="DescribeHPCNodesRequest"/></param>
        /// <returns><see cref="DescribeHPCNodesResponse"/></returns>
        public Task<DescribeHPCNodesResponse> DescribeHPCNodes(DescribeHPCNodesRequest req)
        {
            return InternalRequestAsync<DescribeHPCNodesResponse>(req, "DescribeHPCNodes");
        }

        /// <summary>
        /// 查询HPC节点列表。
        /// </summary>
        /// <param name="req"><see cref="DescribeHPCNodesRequest"/></param>
        /// <returns><see cref="DescribeHPCNodesResponse"/></returns>
        public DescribeHPCNodesResponse DescribeHPCNodesSync(DescribeHPCNodesRequest req)
        {
            return InternalRequestAsync<DescribeHPCNodesResponse>(req, "DescribeHPCNodes")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询运行参数模板列表
        /// </summary>
        /// <param name="req"><see cref="DescribeInputTemplatesRequest"/></param>
        /// <returns><see cref="DescribeInputTemplatesResponse"/></returns>
        public Task<DescribeInputTemplatesResponse> DescribeInputTemplates(DescribeInputTemplatesRequest req)
        {
            return InternalRequestAsync<DescribeInputTemplatesResponse>(req, "DescribeInputTemplates");
        }

        /// <summary>
        /// 查询运行参数模板列表
        /// </summary>
        /// <param name="req"><see cref="DescribeInputTemplatesRequest"/></param>
        /// <returns><see cref="DescribeInputTemplatesResponse"/></returns>
        public DescribeInputTemplatesResponse DescribeInputTemplatesSync(DescribeInputTemplatesRequest req)
        {
            return InternalRequestAsync<DescribeInputTemplatesResponse>(req, "DescribeInputTemplates")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询项目列表
        /// </summary>
        /// <param name="req"><see cref="DescribeProjectsRequest"/></param>
        /// <returns><see cref="DescribeProjectsResponse"/></returns>
        public Task<DescribeProjectsResponse> DescribeProjects(DescribeProjectsRequest req)
        {
            return InternalRequestAsync<DescribeProjectsResponse>(req, "DescribeProjects");
        }

        /// <summary>
        /// 查询项目列表
        /// </summary>
        /// <param name="req"><see cref="DescribeProjectsRequest"/></param>
        /// <returns><see cref="DescribeProjectsResponse"/></returns>
        public DescribeProjectsResponse DescribeProjectsSync(DescribeProjectsRequest req)
        {
            return InternalRequestAsync<DescribeProjectsResponse>(req, "DescribeProjects")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询公共应用列表。
        /// </summary>
        /// <param name="req"><see cref="DescribePublicApplicationsRequest"/></param>
        /// <returns><see cref="DescribePublicApplicationsResponse"/></returns>
        public Task<DescribePublicApplicationsResponse> DescribePublicApplications(DescribePublicApplicationsRequest req)
        {
            return InternalRequestAsync<DescribePublicApplicationsResponse>(req, "DescribePublicApplications");
        }

        /// <summary>
        /// 查询公共应用列表。
        /// </summary>
        /// <param name="req"><see cref="DescribePublicApplicationsRequest"/></param>
        /// <returns><see cref="DescribePublicApplicationsResponse"/></returns>
        public DescribePublicApplicationsResponse DescribePublicApplicationsSync(DescribePublicApplicationsRequest req)
        {
            return InternalRequestAsync<DescribePublicApplicationsResponse>(req, "DescribePublicApplications")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询任务批次列表。
        /// </summary>
        /// <param name="req"><see cref="DescribeRunGroupsRequest"/></param>
        /// <returns><see cref="DescribeRunGroupsResponse"/></returns>
        public Task<DescribeRunGroupsResponse> DescribeRunGroups(DescribeRunGroupsRequest req)
        {
            return InternalRequestAsync<DescribeRunGroupsResponse>(req, "DescribeRunGroups");
        }

        /// <summary>
        /// 查询任务批次列表。
        /// </summary>
        /// <param name="req"><see cref="DescribeRunGroupsRequest"/></param>
        /// <returns><see cref="DescribeRunGroupsResponse"/></returns>
        public DescribeRunGroupsResponse DescribeRunGroupsSync(DescribeRunGroupsRequest req)
        {
            return InternalRequestAsync<DescribeRunGroupsResponse>(req, "DescribeRunGroups")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询任务列表。
        /// </summary>
        /// <param name="req"><see cref="DescribeRunsRequest"/></param>
        /// <returns><see cref="DescribeRunsResponse"/></returns>
        public Task<DescribeRunsResponse> DescribeRuns(DescribeRunsRequest req)
        {
            return InternalRequestAsync<DescribeRunsResponse>(req, "DescribeRuns");
        }

        /// <summary>
        /// 查询任务列表。
        /// </summary>
        /// <param name="req"><see cref="DescribeRunsRequest"/></param>
        /// <returns><see cref="DescribeRunsResponse"/></returns>
        public DescribeRunsResponse DescribeRunsSync(DescribeRunsRequest req)
        {
            return InternalRequestAsync<DescribeRunsResponse>(req, "DescribeRuns")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询表格。
        /// </summary>
        /// <param name="req"><see cref="DescribeTablesRequest"/></param>
        /// <returns><see cref="DescribeTablesResponse"/></returns>
        public Task<DescribeTablesResponse> DescribeTables(DescribeTablesRequest req)
        {
            return InternalRequestAsync<DescribeTablesResponse>(req, "DescribeTables");
        }

        /// <summary>
        /// 查询表格。
        /// </summary>
        /// <param name="req"><see cref="DescribeTablesRequest"/></param>
        /// <returns><see cref="DescribeTablesResponse"/></returns>
        public DescribeTablesResponse DescribeTablesSync(DescribeTablesRequest req)
        {
            return InternalRequestAsync<DescribeTablesResponse>(req, "DescribeTables")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询表格行数据。
        /// </summary>
        /// <param name="req"><see cref="DescribeTablesRowsRequest"/></param>
        /// <returns><see cref="DescribeTablesRowsResponse"/></returns>
        public Task<DescribeTablesRowsResponse> DescribeTablesRows(DescribeTablesRowsRequest req)
        {
            return InternalRequestAsync<DescribeTablesRowsResponse>(req, "DescribeTablesRows");
        }

        /// <summary>
        /// 查询表格行数据。
        /// </summary>
        /// <param name="req"><see cref="DescribeTablesRowsRequest"/></param>
        /// <returns><see cref="DescribeTablesRowsResponse"/></returns>
        public DescribeTablesRowsResponse DescribeTablesRowsSync(DescribeTablesRowsRequest req)
        {
            return InternalRequestAsync<DescribeTablesRowsResponse>(req, "DescribeTablesRows")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询缓存卷列表。
        /// </summary>
        /// <param name="req"><see cref="DescribeVolumesRequest"/></param>
        /// <returns><see cref="DescribeVolumesResponse"/></returns>
        public Task<DescribeVolumesResponse> DescribeVolumes(DescribeVolumesRequest req)
        {
            return InternalRequestAsync<DescribeVolumesResponse>(req, "DescribeVolumes");
        }

        /// <summary>
        /// 查询缓存卷列表。
        /// </summary>
        /// <param name="req"><see cref="DescribeVolumesRequest"/></param>
        /// <returns><see cref="DescribeVolumesResponse"/></returns>
        public DescribeVolumesResponse DescribeVolumesSync(DescribeVolumesRequest req)
        {
            return InternalRequestAsync<DescribeVolumesResponse>(req, "DescribeVolumes")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询运行参数模板内容
        /// </summary>
        /// <param name="req"><see cref="GetInputTemplateFileRequest"/></param>
        /// <returns><see cref="GetInputTemplateFileResponse"/></returns>
        public Task<GetInputTemplateFileResponse> GetInputTemplateFile(GetInputTemplateFileRequest req)
        {
            return InternalRequestAsync<GetInputTemplateFileResponse>(req, "GetInputTemplateFile");
        }

        /// <summary>
        /// 查询运行参数模板内容
        /// </summary>
        /// <param name="req"><see cref="GetInputTemplateFileRequest"/></param>
        /// <returns><see cref="GetInputTemplateFileResponse"/></returns>
        public GetInputTemplateFileResponse GetInputTemplateFileSync(GetInputTemplateFileRequest req)
        {
            return InternalRequestAsync<GetInputTemplateFileResponse>(req, "GetInputTemplateFile")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询作业详情。
        /// </summary>
        /// <param name="req"><see cref="GetRunCallsRequest"/></param>
        /// <returns><see cref="GetRunCallsResponse"/></returns>
        public Task<GetRunCallsResponse> GetRunCalls(GetRunCallsRequest req)
        {
            return InternalRequestAsync<GetRunCallsResponse>(req, "GetRunCalls");
        }

        /// <summary>
        /// 查询作业详情。
        /// </summary>
        /// <param name="req"><see cref="GetRunCallsRequest"/></param>
        /// <returns><see cref="GetRunCallsResponse"/></returns>
        public GetRunCallsResponse GetRunCallsSync(GetRunCallsRequest req)
        {
            return InternalRequestAsync<GetRunCallsResponse>(req, "GetRunCalls")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取任务详情文件。
        /// </summary>
        /// <param name="req"><see cref="GetRunJobLogRequest"/></param>
        /// <returns><see cref="GetRunJobLogResponse"/></returns>
        public Task<GetRunJobLogResponse> GetRunJobLog(GetRunJobLogRequest req)
        {
            return InternalRequestAsync<GetRunJobLogResponse>(req, "GetRunJobLog");
        }

        /// <summary>
        /// 获取任务详情文件。
        /// </summary>
        /// <param name="req"><see cref="GetRunJobLogRequest"/></param>
        /// <returns><see cref="GetRunJobLogResponse"/></returns>
        public GetRunJobLogResponse GetRunJobLogSync(GetRunJobLogRequest req)
        {
            return InternalRequestAsync<GetRunJobLogResponse>(req, "GetRunJobLog")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取任务详情文件。
        /// </summary>
        /// <param name="req"><see cref="GetRunMetadataFileRequest"/></param>
        /// <returns><see cref="GetRunMetadataFileResponse"/></returns>
        public Task<GetRunMetadataFileResponse> GetRunMetadataFile(GetRunMetadataFileRequest req)
        {
            return InternalRequestAsync<GetRunMetadataFileResponse>(req, "GetRunMetadataFile");
        }

        /// <summary>
        /// 获取任务详情文件。
        /// </summary>
        /// <param name="req"><see cref="GetRunMetadataFileRequest"/></param>
        /// <returns><see cref="GetRunMetadataFileResponse"/></returns>
        public GetRunMetadataFileResponse GetRunMetadataFileSync(GetRunMetadataFileRequest req)
        {
            return InternalRequestAsync<GetRunMetadataFileResponse>(req, "GetRunMetadataFile")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询任务详情。
        /// </summary>
        /// <param name="req"><see cref="GetRunStatusRequest"/></param>
        /// <returns><see cref="GetRunStatusResponse"/></returns>
        public Task<GetRunStatusResponse> GetRunStatus(GetRunStatusRequest req)
        {
            return InternalRequestAsync<GetRunStatusResponse>(req, "GetRunStatus");
        }

        /// <summary>
        /// 查询任务详情。
        /// </summary>
        /// <param name="req"><see cref="GetRunStatusRequest"/></param>
        /// <returns><see cref="GetRunStatusResponse"/></returns>
        public GetRunStatusResponse GetRunStatusSync(GetRunStatusRequest req)
        {
            return InternalRequestAsync<GetRunStatusResponse>(req, "GetRunStatus")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 导入公共应用到项目
        /// </summary>
        /// <param name="req"><see cref="ImportCommonApplicationRequest"/></param>
        /// <returns><see cref="ImportCommonApplicationResponse"/></returns>
        public Task<ImportCommonApplicationResponse> ImportCommonApplication(ImportCommonApplicationRequest req)
        {
            return InternalRequestAsync<ImportCommonApplicationResponse>(req, "ImportCommonApplication");
        }

        /// <summary>
        /// 导入公共应用到项目
        /// </summary>
        /// <param name="req"><see cref="ImportCommonApplicationRequest"/></param>
        /// <returns><see cref="ImportCommonApplicationResponse"/></returns>
        public ImportCommonApplicationResponse ImportCommonApplicationSync(ImportCommonApplicationRequest req)
        {
            return InternalRequestAsync<ImportCommonApplicationResponse>(req, "ImportCommonApplication")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 导入表格文件。
        /// </summary>
        /// <param name="req"><see cref="ImportTableFileRequest"/></param>
        /// <returns><see cref="ImportTableFileResponse"/></returns>
        public Task<ImportTableFileResponse> ImportTableFile(ImportTableFileRequest req)
        {
            return InternalRequestAsync<ImportTableFileResponse>(req, "ImportTableFile");
        }

        /// <summary>
        /// 导入表格文件。
        /// </summary>
        /// <param name="req"><see cref="ImportTableFileRequest"/></param>
        /// <returns><see cref="ImportTableFileResponse"/></returns>
        public ImportTableFileResponse ImportTableFileSync(ImportTableFileRequest req)
        {
            return InternalRequestAsync<ImportTableFileResponse>(req, "ImportTableFile")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改缓存卷。
        /// </summary>
        /// <param name="req"><see cref="ModifyVolumeRequest"/></param>
        /// <returns><see cref="ModifyVolumeResponse"/></returns>
        public Task<ModifyVolumeResponse> ModifyVolume(ModifyVolumeRequest req)
        {
            return InternalRequestAsync<ModifyVolumeResponse>(req, "ModifyVolume");
        }

        /// <summary>
        /// 修改缓存卷。
        /// </summary>
        /// <param name="req"><see cref="ModifyVolumeRequest"/></param>
        /// <returns><see cref="ModifyVolumeResponse"/></returns>
        public ModifyVolumeResponse ModifyVolumeSync(ModifyVolumeRequest req)
        {
            return InternalRequestAsync<ModifyVolumeResponse>(req, "ModifyVolume")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 重启HPC节点
        /// </summary>
        /// <param name="req"><see cref="RebootHPCNodesRequest"/></param>
        /// <returns><see cref="RebootHPCNodesResponse"/></returns>
        public Task<RebootHPCNodesResponse> RebootHPCNodes(RebootHPCNodesRequest req)
        {
            return InternalRequestAsync<RebootHPCNodesResponse>(req, "RebootHPCNodes");
        }

        /// <summary>
        /// 重启HPC节点
        /// </summary>
        /// <param name="req"><see cref="RebootHPCNodesRequest"/></param>
        /// <returns><see cref="RebootHPCNodesResponse"/></returns>
        public RebootHPCNodesResponse RebootHPCNodesSync(RebootHPCNodesRequest req)
        {
            return InternalRequestAsync<RebootHPCNodesResponse>(req, "RebootHPCNodes")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 重试任务。
        /// </summary>
        /// <param name="req"><see cref="RetryRunsRequest"/></param>
        /// <returns><see cref="RetryRunsResponse"/></returns>
        public Task<RetryRunsResponse> RetryRuns(RetryRunsRequest req)
        {
            return InternalRequestAsync<RetryRunsResponse>(req, "RetryRuns");
        }

        /// <summary>
        /// 重试任务。
        /// </summary>
        /// <param name="req"><see cref="RetryRunsRequest"/></param>
        /// <returns><see cref="RetryRunsResponse"/></returns>
        public RetryRunsResponse RetryRunsSync(RetryRunsRequest req)
        {
            return InternalRequestAsync<RetryRunsResponse>(req, "RetryRuns")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 运行应用。
        /// </summary>
        /// <param name="req"><see cref="RunApplicationRequest"/></param>
        /// <returns><see cref="RunApplicationResponse"/></returns>
        public Task<RunApplicationResponse> RunApplication(RunApplicationRequest req)
        {
            return InternalRequestAsync<RunApplicationResponse>(req, "RunApplication");
        }

        /// <summary>
        /// 运行应用。
        /// </summary>
        /// <param name="req"><see cref="RunApplicationRequest"/></param>
        /// <returns><see cref="RunApplicationResponse"/></returns>
        public RunApplicationResponse RunApplicationSync(RunApplicationRequest req)
        {
            return InternalRequestAsync<RunApplicationResponse>(req, "RunApplication")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 运行工作流。
        /// </summary>
        /// <param name="req"><see cref="RunWorkflowRequest"/></param>
        /// <returns><see cref="RunWorkflowResponse"/></returns>
        public Task<RunWorkflowResponse> RunWorkflow(RunWorkflowRequest req)
        {
            return InternalRequestAsync<RunWorkflowResponse>(req, "RunWorkflow");
        }

        /// <summary>
        /// 运行工作流。
        /// </summary>
        /// <param name="req"><see cref="RunWorkflowRequest"/></param>
        /// <returns><see cref="RunWorkflowResponse"/></returns>
        public RunWorkflowResponse RunWorkflowSync(RunWorkflowRequest req)
        {
            return InternalRequestAsync<RunWorkflowResponse>(req, "RunWorkflow")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 终止任务批次。
        /// </summary>
        /// <param name="req"><see cref="TerminateRunGroupRequest"/></param>
        /// <returns><see cref="TerminateRunGroupResponse"/></returns>
        public Task<TerminateRunGroupResponse> TerminateRunGroup(TerminateRunGroupRequest req)
        {
            return InternalRequestAsync<TerminateRunGroupResponse>(req, "TerminateRunGroup");
        }

        /// <summary>
        /// 终止任务批次。
        /// </summary>
        /// <param name="req"><see cref="TerminateRunGroupRequest"/></param>
        /// <returns><see cref="TerminateRunGroupResponse"/></returns>
        public TerminateRunGroupResponse TerminateRunGroupSync(TerminateRunGroupRequest req)
        {
            return InternalRequestAsync<TerminateRunGroupResponse>(req, "TerminateRunGroup")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

    }
}
