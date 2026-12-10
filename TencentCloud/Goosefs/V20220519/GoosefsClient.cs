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

namespace TencentCloud.Goosefs.V20220519
{

   using System.Threading.Tasks;
   using TencentCloud.Goosefs.V20220519.Models;

   public class GoosefsClient : TencentCloud.Common.AbstractClient{

       private const string endpoint = "goosefs.tencentcloudapi.com";
       private const string version = "2022-05-19";
       private const string sdkVersion = "SDK_NET_3.0.1551";

        /// <summary>
        /// Client constructor.
        /// </summary>
        /// <param name="credential">Credentials.</param>
        /// <param name="region">Region name, such as "ap-guangzhou".</param>
        public GoosefsClient(TencentCloud.Common.Credential credential, string region)
            : this(credential, region, new TencentCloud.Common.Profile.ClientProfile { Language = TencentCloud.Common.Profile.Language.ZH_CN })
        {

        }

        /// <summary>
        /// Client Constructor.
        /// </summary>
        /// <param name="credential">Credentials.</param>
        /// <param name="region">Region name, such as "ap-guangzhou".</param>
        /// <param name="profile">Client profiles.</param>
        public GoosefsClient(TencentCloud.Common.Credential credential, string region, TencentCloud.Common.Profile.ClientProfile profile)
            : base(endpoint, version, credential, region, profile)
        {
            SdkVersion = sdkVersion;
        }

        /// <summary>
        /// 为客户端节点添加跨vpc或子网访问能力
        /// </summary>
        /// <param name="req"><see cref="AddCrossVpcSubnetSupportForClientNodeRequest"/></param>
        /// <returns><see cref="AddCrossVpcSubnetSupportForClientNodeResponse"/></returns>
        public Task<AddCrossVpcSubnetSupportForClientNodeResponse> AddCrossVpcSubnetSupportForClientNode(AddCrossVpcSubnetSupportForClientNodeRequest req)
        {
            return InternalRequestAsync<AddCrossVpcSubnetSupportForClientNodeResponse>(req, "AddCrossVpcSubnetSupportForClientNode");
        }

        /// <summary>
        /// 为客户端节点添加跨vpc或子网访问能力
        /// </summary>
        /// <param name="req"><see cref="AddCrossVpcSubnetSupportForClientNodeRequest"/></param>
        /// <returns><see cref="AddCrossVpcSubnetSupportForClientNodeResponse"/></returns>
        public AddCrossVpcSubnetSupportForClientNodeResponse AddCrossVpcSubnetSupportForClientNodeSync(AddCrossVpcSubnetSupportForClientNodeRequest req)
        {
            return InternalRequestAsync<AddCrossVpcSubnetSupportForClientNodeResponse>(req, "AddCrossVpcSubnetSupportForClientNode")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 为文件系统关联Bucket
        /// </summary>
        /// <param name="req"><see cref="AttachFileSystemBucketRequest"/></param>
        /// <returns><see cref="AttachFileSystemBucketResponse"/></returns>
        public Task<AttachFileSystemBucketResponse> AttachFileSystemBucket(AttachFileSystemBucketRequest req)
        {
            return InternalRequestAsync<AttachFileSystemBucketResponse>(req, "AttachFileSystemBucket");
        }

        /// <summary>
        /// 为文件系统关联Bucket
        /// </summary>
        /// <param name="req"><see cref="AttachFileSystemBucketRequest"/></param>
        /// <returns><see cref="AttachFileSystemBucketResponse"/></returns>
        public AttachFileSystemBucketResponse AttachFileSystemBucketSync(AttachFileSystemBucketRequest req)
        {
            return InternalRequestAsync<AttachFileSystemBucketResponse>(req, "AttachFileSystemBucket")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 批量添加客户端节点
        /// </summary>
        /// <param name="req"><see cref="BatchAddClientNodesRequest"/></param>
        /// <returns><see cref="BatchAddClientNodesResponse"/></returns>
        public Task<BatchAddClientNodesResponse> BatchAddClientNodes(BatchAddClientNodesRequest req)
        {
            return InternalRequestAsync<BatchAddClientNodesResponse>(req, "BatchAddClientNodes");
        }

        /// <summary>
        /// 批量添加客户端节点
        /// </summary>
        /// <param name="req"><see cref="BatchAddClientNodesRequest"/></param>
        /// <returns><see cref="BatchAddClientNodesResponse"/></returns>
        public BatchAddClientNodesResponse BatchAddClientNodesSync(BatchAddClientNodesRequest req)
        {
            return InternalRequestAsync<BatchAddClientNodesResponse>(req, "BatchAddClientNodes")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 批量删除客户端节点
        /// </summary>
        /// <param name="req"><see cref="BatchDeleteClientNodesRequest"/></param>
        /// <returns><see cref="BatchDeleteClientNodesResponse"/></returns>
        public Task<BatchDeleteClientNodesResponse> BatchDeleteClientNodes(BatchDeleteClientNodesRequest req)
        {
            return InternalRequestAsync<BatchDeleteClientNodesResponse>(req, "BatchDeleteClientNodes");
        }

        /// <summary>
        /// 批量删除客户端节点
        /// </summary>
        /// <param name="req"><see cref="BatchDeleteClientNodesRequest"/></param>
        /// <returns><see cref="BatchDeleteClientNodesResponse"/></returns>
        public BatchDeleteClientNodesResponse BatchDeleteClientNodesSync(BatchDeleteClientNodesRequest req)
        {
            return InternalRequestAsync<BatchDeleteClientNodesResponse>(req, "BatchDeleteClientNodes")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 生成客户端的挂载命令
        /// </summary>
        /// <param name="req"><see cref="BuildClientNodeMountCommandRequest"/></param>
        /// <returns><see cref="BuildClientNodeMountCommandResponse"/></returns>
        public Task<BuildClientNodeMountCommandResponse> BuildClientNodeMountCommand(BuildClientNodeMountCommandRequest req)
        {
            return InternalRequestAsync<BuildClientNodeMountCommandResponse>(req, "BuildClientNodeMountCommand");
        }

        /// <summary>
        /// 生成客户端的挂载命令
        /// </summary>
        /// <param name="req"><see cref="BuildClientNodeMountCommandRequest"/></param>
        /// <returns><see cref="BuildClientNodeMountCommandResponse"/></returns>
        public BuildClientNodeMountCommandResponse BuildClientNodeMountCommandSync(BuildClientNodeMountCommandRequest req)
        {
            return InternalRequestAsync<BuildClientNodeMountCommandResponse>(req, "BuildClientNodeMountCommand")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 构建客户端集群
        /// </summary>
        /// <param name="req"><see cref="BuildCustomerClusterRequest"/></param>
        /// <returns><see cref="BuildCustomerClusterResponse"/></returns>
        public Task<BuildCustomerClusterResponse> BuildCustomerCluster(BuildCustomerClusterRequest req)
        {
            return InternalRequestAsync<BuildCustomerClusterResponse>(req, "BuildCustomerCluster");
        }

        /// <summary>
        /// 构建客户端集群
        /// </summary>
        /// <param name="req"><see cref="BuildCustomerClusterRequest"/></param>
        /// <returns><see cref="BuildCustomerClusterResponse"/></returns>
        public BuildCustomerClusterResponse BuildCustomerClusterSync(BuildCustomerClusterRequest req)
        {
            return InternalRequestAsync<BuildCustomerClusterResponse>(req, "BuildCustomerCluster")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 取消单个预热任务，仅任务在 waiting、running 状态时可以调用此接口。注意，该接口需要 GooseFS 集群版本 ≥ 1.5.1。
        /// </summary>
        /// <param name="req"><see cref="CancelLoadTaskRequest"/></param>
        /// <returns><see cref="CancelLoadTaskResponse"/></returns>
        public Task<CancelLoadTaskResponse> CancelLoadTask(CancelLoadTaskRequest req)
        {
            return InternalRequestAsync<CancelLoadTaskResponse>(req, "CancelLoadTask");
        }

        /// <summary>
        /// 取消单个预热任务，仅任务在 waiting、running 状态时可以调用此接口。注意，该接口需要 GooseFS 集群版本 ≥ 1.5.1。
        /// </summary>
        /// <param name="req"><see cref="CancelLoadTaskRequest"/></param>
        /// <returns><see cref="CancelLoadTaskResponse"/></returns>
        public CancelLoadTaskResponse CancelLoadTaskSync(CancelLoadTaskRequest req)
        {
            return InternalRequestAsync<CancelLoadTaskResponse>(req, "CancelLoadTask")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 取消正在执行的扫描任务，正在扫描的任务取消后没有结果
        /// </summary>
        /// <param name="req"><see cref="CancelPolicyRuleExecuteRecordRequest"/></param>
        /// <returns><see cref="CancelPolicyRuleExecuteRecordResponse"/></returns>
        public Task<CancelPolicyRuleExecuteRecordResponse> CancelPolicyRuleExecuteRecord(CancelPolicyRuleExecuteRecordRequest req)
        {
            return InternalRequestAsync<CancelPolicyRuleExecuteRecordResponse>(req, "CancelPolicyRuleExecuteRecord");
        }

        /// <summary>
        /// 取消正在执行的扫描任务，正在扫描的任务取消后没有结果
        /// </summary>
        /// <param name="req"><see cref="CancelPolicyRuleExecuteRecordRequest"/></param>
        /// <returns><see cref="CancelPolicyRuleExecuteRecordResponse"/></returns>
        public CancelPolicyRuleExecuteRecordResponse CancelPolicyRuleExecuteRecordSync(CancelPolicyRuleExecuteRecordRequest req)
        {
            return InternalRequestAsync<CancelPolicyRuleExecuteRecordResponse>(req, "CancelPolicyRuleExecuteRecord")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建数据流通任务,包括从将文件系统的数据上传到存储桶下, 以及从存储桶下载到文件系统里。
        /// </summary>
        /// <param name="req"><see cref="CreateDataRepositoryTaskRequest"/></param>
        /// <returns><see cref="CreateDataRepositoryTaskResponse"/></returns>
        public Task<CreateDataRepositoryTaskResponse> CreateDataRepositoryTask(CreateDataRepositoryTaskRequest req)
        {
            return InternalRequestAsync<CreateDataRepositoryTaskResponse>(req, "CreateDataRepositoryTask");
        }

        /// <summary>
        /// 创建数据流通任务,包括从将文件系统的数据上传到存储桶下, 以及从存储桶下载到文件系统里。
        /// </summary>
        /// <param name="req"><see cref="CreateDataRepositoryTaskRequest"/></param>
        /// <returns><see cref="CreateDataRepositoryTaskResponse"/></returns>
        public CreateDataRepositoryTaskResponse CreateDataRepositoryTaskSync(CreateDataRepositoryTaskRequest req)
        {
            return InternalRequestAsync<CreateDataRepositoryTaskResponse>(req, "CreateDataRepositoryTask")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建文件系统
        /// </summary>
        /// <param name="req"><see cref="CreateFileSystemRequest"/></param>
        /// <returns><see cref="CreateFileSystemResponse"/></returns>
        public Task<CreateFileSystemResponse> CreateFileSystem(CreateFileSystemRequest req)
        {
            return InternalRequestAsync<CreateFileSystemResponse>(req, "CreateFileSystem");
        }

        /// <summary>
        /// 创建文件系统
        /// </summary>
        /// <param name="req"><see cref="CreateFileSystemRequest"/></param>
        /// <returns><see cref="CreateFileSystemResponse"/></returns>
        public CreateFileSystemResponse CreateFileSystemSync(CreateFileSystemRequest req)
        {
            return InternalRequestAsync<CreateFileSystemResponse>(req, "CreateFileSystem")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建Fileset
        /// </summary>
        /// <param name="req"><see cref="CreateFilesetRequest"/></param>
        /// <returns><see cref="CreateFilesetResponse"/></returns>
        public Task<CreateFilesetResponse> CreateFileset(CreateFilesetRequest req)
        {
            return InternalRequestAsync<CreateFilesetResponse>(req, "CreateFileset");
        }

        /// <summary>
        /// 创建Fileset
        /// </summary>
        /// <param name="req"><see cref="CreateFilesetRequest"/></param>
        /// <returns><see cref="CreateFilesetResponse"/></returns>
        public CreateFilesetResponse CreateFilesetSync(CreateFilesetRequest req)
        {
            return InternalRequestAsync<CreateFilesetResponse>(req, "CreateFileset")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// GooseFS 预热相关接口，用于下发，列出，查询，修改预热任务。用于元数据预热、数据预热场景。 注意，该接口需要 GooseFS 集群版本 ≥ 1.5.1。
        /// </summary>
        /// <param name="req"><see cref="CreateLoadTaskRequest"/></param>
        /// <returns><see cref="CreateLoadTaskResponse"/></returns>
        public Task<CreateLoadTaskResponse> CreateLoadTask(CreateLoadTaskRequest req)
        {
            return InternalRequestAsync<CreateLoadTaskResponse>(req, "CreateLoadTask");
        }

        /// <summary>
        /// GooseFS 预热相关接口，用于下发，列出，查询，修改预热任务。用于元数据预热、数据预热场景。 注意，该接口需要 GooseFS 集群版本 ≥ 1.5.1。
        /// </summary>
        /// <param name="req"><see cref="CreateLoadTaskRequest"/></param>
        /// <returns><see cref="CreateLoadTaskResponse"/></returns>
        public CreateLoadTaskResponse CreateLoadTaskSync(CreateLoadTaskRequest req)
        {
            return InternalRequestAsync<CreateLoadTaskResponse>(req, "CreateLoadTask")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建数据洞察任务
        /// </summary>
        /// <param name="req"><see cref="CreatePolicyRuleRequest"/></param>
        /// <returns><see cref="CreatePolicyRuleResponse"/></returns>
        public Task<CreatePolicyRuleResponse> CreatePolicyRule(CreatePolicyRuleRequest req)
        {
            return InternalRequestAsync<CreatePolicyRuleResponse>(req, "CreatePolicyRule");
        }

        /// <summary>
        /// 创建数据洞察任务
        /// </summary>
        /// <param name="req"><see cref="CreatePolicyRuleRequest"/></param>
        /// <returns><see cref="CreatePolicyRuleResponse"/></returns>
        public CreatePolicyRuleResponse CreatePolicyRuleSync(CreatePolicyRuleRequest req)
        {
            return InternalRequestAsync<CreatePolicyRuleResponse>(req, "CreatePolicyRule")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建用户配额
        /// </summary>
        /// <param name="req"><see cref="CreateUserQuotaRequest"/></param>
        /// <returns><see cref="CreateUserQuotaResponse"/></returns>
        public Task<CreateUserQuotaResponse> CreateUserQuota(CreateUserQuotaRequest req)
        {
            return InternalRequestAsync<CreateUserQuotaResponse>(req, "CreateUserQuota");
        }

        /// <summary>
        /// 创建用户配额
        /// </summary>
        /// <param name="req"><see cref="CreateUserQuotaRequest"/></param>
        /// <returns><see cref="CreateUserQuotaResponse"/></returns>
        public CreateUserQuotaResponse CreateUserQuotaSync(CreateUserQuotaRequest req)
        {
            return InternalRequestAsync<CreateUserQuotaResponse>(req, "CreateUserQuota")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 为客户端节点删除跨vpc子网访问能力
        /// </summary>
        /// <param name="req"><see cref="DeleteCrossVpcSubnetSupportForClientNodeRequest"/></param>
        /// <returns><see cref="DeleteCrossVpcSubnetSupportForClientNodeResponse"/></returns>
        public Task<DeleteCrossVpcSubnetSupportForClientNodeResponse> DeleteCrossVpcSubnetSupportForClientNode(DeleteCrossVpcSubnetSupportForClientNodeRequest req)
        {
            return InternalRequestAsync<DeleteCrossVpcSubnetSupportForClientNodeResponse>(req, "DeleteCrossVpcSubnetSupportForClientNode");
        }

        /// <summary>
        /// 为客户端节点删除跨vpc子网访问能力
        /// </summary>
        /// <param name="req"><see cref="DeleteCrossVpcSubnetSupportForClientNodeRequest"/></param>
        /// <returns><see cref="DeleteCrossVpcSubnetSupportForClientNodeResponse"/></returns>
        public DeleteCrossVpcSubnetSupportForClientNodeResponse DeleteCrossVpcSubnetSupportForClientNodeSync(DeleteCrossVpcSubnetSupportForClientNodeRequest req)
        {
            return InternalRequestAsync<DeleteCrossVpcSubnetSupportForClientNodeResponse>(req, "DeleteCrossVpcSubnetSupportForClientNode")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除客户端集群
        /// </summary>
        /// <param name="req"><see cref="DeleteCustomerClusterRequest"/></param>
        /// <returns><see cref="DeleteCustomerClusterResponse"/></returns>
        public Task<DeleteCustomerClusterResponse> DeleteCustomerCluster(DeleteCustomerClusterRequest req)
        {
            return InternalRequestAsync<DeleteCustomerClusterResponse>(req, "DeleteCustomerCluster");
        }

        /// <summary>
        /// 删除客户端集群
        /// </summary>
        /// <param name="req"><see cref="DeleteCustomerClusterRequest"/></param>
        /// <returns><see cref="DeleteCustomerClusterResponse"/></returns>
        public DeleteCustomerClusterResponse DeleteCustomerClusterSync(DeleteCustomerClusterRequest req)
        {
            return InternalRequestAsync<DeleteCustomerClusterResponse>(req, "DeleteCustomerCluster")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除文件系统
        /// </summary>
        /// <param name="req"><see cref="DeleteFileSystemRequest"/></param>
        /// <returns><see cref="DeleteFileSystemResponse"/></returns>
        public Task<DeleteFileSystemResponse> DeleteFileSystem(DeleteFileSystemRequest req)
        {
            return InternalRequestAsync<DeleteFileSystemResponse>(req, "DeleteFileSystem");
        }

        /// <summary>
        /// 删除文件系统
        /// </summary>
        /// <param name="req"><see cref="DeleteFileSystemRequest"/></param>
        /// <returns><see cref="DeleteFileSystemResponse"/></returns>
        public DeleteFileSystemResponse DeleteFileSystemSync(DeleteFileSystemRequest req)
        {
            return InternalRequestAsync<DeleteFileSystemResponse>(req, "DeleteFileSystem")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除Fileset
        /// </summary>
        /// <param name="req"><see cref="DeleteFilesetRequest"/></param>
        /// <returns><see cref="DeleteFilesetResponse"/></returns>
        public Task<DeleteFilesetResponse> DeleteFileset(DeleteFilesetRequest req)
        {
            return InternalRequestAsync<DeleteFilesetResponse>(req, "DeleteFileset");
        }

        /// <summary>
        /// 删除Fileset
        /// </summary>
        /// <param name="req"><see cref="DeleteFilesetRequest"/></param>
        /// <returns><see cref="DeleteFilesetResponse"/></returns>
        public DeleteFilesetResponse DeleteFilesetSync(DeleteFilesetRequest req)
        {
            return InternalRequestAsync<DeleteFilesetResponse>(req, "DeleteFileset")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除扫描规则
        /// </summary>
        /// <param name="req"><see cref="DeletePolicyRuleRequest"/></param>
        /// <returns><see cref="DeletePolicyRuleResponse"/></returns>
        public Task<DeletePolicyRuleResponse> DeletePolicyRule(DeletePolicyRuleRequest req)
        {
            return InternalRequestAsync<DeletePolicyRuleResponse>(req, "DeletePolicyRule");
        }

        /// <summary>
        /// 删除扫描规则
        /// </summary>
        /// <param name="req"><see cref="DeletePolicyRuleRequest"/></param>
        /// <returns><see cref="DeletePolicyRuleResponse"/></returns>
        public DeletePolicyRuleResponse DeletePolicyRuleSync(DeletePolicyRuleRequest req)
        {
            return InternalRequestAsync<DeletePolicyRuleResponse>(req, "DeletePolicyRule")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除用户配额
        /// </summary>
        /// <param name="req"><see cref="DeleteUserQuotaRequest"/></param>
        /// <returns><see cref="DeleteUserQuotaResponse"/></returns>
        public Task<DeleteUserQuotaResponse> DeleteUserQuota(DeleteUserQuotaRequest req)
        {
            return InternalRequestAsync<DeleteUserQuotaResponse>(req, "DeleteUserQuota");
        }

        /// <summary>
        /// 删除用户配额
        /// </summary>
        /// <param name="req"><see cref="DeleteUserQuotaRequest"/></param>
        /// <returns><see cref="DeleteUserQuotaResponse"/></returns>
        public DeleteUserQuotaResponse DeleteUserQuotaSync(DeleteUserQuotaRequest req)
        {
            return InternalRequestAsync<DeleteUserQuotaResponse>(req, "DeleteUserQuota")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 列出集群中所有的客户端节点
        /// </summary>
        /// <param name="req"><see cref="DescribeClientNodesRequest"/></param>
        /// <returns><see cref="DescribeClientNodesResponse"/></returns>
        public Task<DescribeClientNodesResponse> DescribeClientNodes(DescribeClientNodesRequest req)
        {
            return InternalRequestAsync<DescribeClientNodesResponse>(req, "DescribeClientNodes");
        }

        /// <summary>
        /// 列出集群中所有的客户端节点
        /// </summary>
        /// <param name="req"><see cref="DescribeClientNodesRequest"/></param>
        /// <returns><see cref="DescribeClientNodesResponse"/></returns>
        public DescribeClientNodesResponse DescribeClientNodesSync(DescribeClientNodesRequest req)
        {
            return InternalRequestAsync<DescribeClientNodesResponse>(req, "DescribeClientNodes")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询GooseFS集群客户端凭证
        /// </summary>
        /// <param name="req"><see cref="DescribeClusterClientTokenRequest"/></param>
        /// <returns><see cref="DescribeClusterClientTokenResponse"/></returns>
        public Task<DescribeClusterClientTokenResponse> DescribeClusterClientToken(DescribeClusterClientTokenRequest req)
        {
            return InternalRequestAsync<DescribeClusterClientTokenResponse>(req, "DescribeClusterClientToken");
        }

        /// <summary>
        /// 查询GooseFS集群客户端凭证
        /// </summary>
        /// <param name="req"><see cref="DescribeClusterClientTokenRequest"/></param>
        /// <returns><see cref="DescribeClusterClientTokenResponse"/></returns>
        public DescribeClusterClientTokenResponse DescribeClusterClientTokenSync(DescribeClusterClientTokenRequest req)
        {
            return InternalRequestAsync<DescribeClusterClientTokenResponse>(req, "DescribeClusterClientToken")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询GooseFS集群角色凭证
        /// </summary>
        /// <param name="req"><see cref="DescribeClusterRoleTokenRequest"/></param>
        /// <returns><see cref="DescribeClusterRoleTokenResponse"/></returns>
        public Task<DescribeClusterRoleTokenResponse> DescribeClusterRoleToken(DescribeClusterRoleTokenRequest req)
        {
            return InternalRequestAsync<DescribeClusterRoleTokenResponse>(req, "DescribeClusterRoleToken");
        }

        /// <summary>
        /// 查询GooseFS集群角色凭证
        /// </summary>
        /// <param name="req"><see cref="DescribeClusterRoleTokenRequest"/></param>
        /// <returns><see cref="DescribeClusterRoleTokenResponse"/></returns>
        public DescribeClusterRoleTokenResponse DescribeClusterRoleTokenSync(DescribeClusterRoleTokenRequest req)
        {
            return InternalRequestAsync<DescribeClusterRoleTokenResponse>(req, "DescribeClusterRoleToken")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询客户端集群
        /// </summary>
        /// <param name="req"><see cref="DescribeCustomerClusterRequest"/></param>
        /// <returns><see cref="DescribeCustomerClusterResponse"/></returns>
        public Task<DescribeCustomerClusterResponse> DescribeCustomerCluster(DescribeCustomerClusterRequest req)
        {
            return InternalRequestAsync<DescribeCustomerClusterResponse>(req, "DescribeCustomerCluster");
        }

        /// <summary>
        /// 查询客户端集群
        /// </summary>
        /// <param name="req"><see cref="DescribeCustomerClusterRequest"/></param>
        /// <returns><see cref="DescribeCustomerClusterResponse"/></returns>
        public DescribeCustomerClusterResponse DescribeCustomerClusterSync(DescribeCustomerClusterRequest req)
        {
            return InternalRequestAsync<DescribeCustomerClusterResponse>(req, "DescribeCustomerCluster")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取数据流通任务实时状态，用作客户端控制
        /// </summary>
        /// <param name="req"><see cref="DescribeDataRepositoryTaskStatusRequest"/></param>
        /// <returns><see cref="DescribeDataRepositoryTaskStatusResponse"/></returns>
        public Task<DescribeDataRepositoryTaskStatusResponse> DescribeDataRepositoryTaskStatus(DescribeDataRepositoryTaskStatusRequest req)
        {
            return InternalRequestAsync<DescribeDataRepositoryTaskStatusResponse>(req, "DescribeDataRepositoryTaskStatus");
        }

        /// <summary>
        /// 获取数据流通任务实时状态，用作客户端控制
        /// </summary>
        /// <param name="req"><see cref="DescribeDataRepositoryTaskStatusRequest"/></param>
        /// <returns><see cref="DescribeDataRepositoryTaskStatusResponse"/></returns>
        public DescribeDataRepositoryTaskStatusResponse DescribeDataRepositoryTaskStatusSync(DescribeDataRepositoryTaskStatusRequest req)
        {
            return InternalRequestAsync<DescribeDataRepositoryTaskStatusResponse>(req, "DescribeDataRepositoryTaskStatus")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 列出所有的数据流通任务
        /// </summary>
        /// <param name="req"><see cref="DescribeDataRepositoryTasksRequest"/></param>
        /// <returns><see cref="DescribeDataRepositoryTasksResponse"/></returns>
        public Task<DescribeDataRepositoryTasksResponse> DescribeDataRepositoryTasks(DescribeDataRepositoryTasksRequest req)
        {
            return InternalRequestAsync<DescribeDataRepositoryTasksResponse>(req, "DescribeDataRepositoryTasks");
        }

        /// <summary>
        /// 列出所有的数据流通任务
        /// </summary>
        /// <param name="req"><see cref="DescribeDataRepositoryTasksRequest"/></param>
        /// <returns><see cref="DescribeDataRepositoryTasksResponse"/></returns>
        public DescribeDataRepositoryTasksResponse DescribeDataRepositoryTasksSync(DescribeDataRepositoryTasksRequest req)
        {
            return InternalRequestAsync<DescribeDataRepositoryTasksResponse>(req, "DescribeDataRepositoryTasks")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 罗列文件系统关联的Bucket映射
        /// </summary>
        /// <param name="req"><see cref="DescribeFileSystemBucketsRequest"/></param>
        /// <returns><see cref="DescribeFileSystemBucketsResponse"/></returns>
        public Task<DescribeFileSystemBucketsResponse> DescribeFileSystemBuckets(DescribeFileSystemBucketsRequest req)
        {
            return InternalRequestAsync<DescribeFileSystemBucketsResponse>(req, "DescribeFileSystemBuckets");
        }

        /// <summary>
        /// 罗列文件系统关联的Bucket映射
        /// </summary>
        /// <param name="req"><see cref="DescribeFileSystemBucketsRequest"/></param>
        /// <returns><see cref="DescribeFileSystemBucketsResponse"/></returns>
        public DescribeFileSystemBucketsResponse DescribeFileSystemBucketsSync(DescribeFileSystemBucketsRequest req)
        {
            return InternalRequestAsync<DescribeFileSystemBucketsResponse>(req, "DescribeFileSystemBuckets")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 列出所有的文件系统
        /// </summary>
        /// <param name="req"><see cref="DescribeFileSystemsRequest"/></param>
        /// <returns><see cref="DescribeFileSystemsResponse"/></returns>
        public Task<DescribeFileSystemsResponse> DescribeFileSystems(DescribeFileSystemsRequest req)
        {
            return InternalRequestAsync<DescribeFileSystemsResponse>(req, "DescribeFileSystems");
        }

        /// <summary>
        /// 列出所有的文件系统
        /// </summary>
        /// <param name="req"><see cref="DescribeFileSystemsRequest"/></param>
        /// <returns><see cref="DescribeFileSystemsResponse"/></returns>
        public DescribeFileSystemsResponse DescribeFileSystemsSync(DescribeFileSystemsRequest req)
        {
            return InternalRequestAsync<DescribeFileSystemsResponse>(req, "DescribeFileSystems")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询Fileset通用配置
        /// </summary>
        /// <param name="req"><see cref="DescribeFilesetGeneralConfigRequest"/></param>
        /// <returns><see cref="DescribeFilesetGeneralConfigResponse"/></returns>
        public Task<DescribeFilesetGeneralConfigResponse> DescribeFilesetGeneralConfig(DescribeFilesetGeneralConfigRequest req)
        {
            return InternalRequestAsync<DescribeFilesetGeneralConfigResponse>(req, "DescribeFilesetGeneralConfig");
        }

        /// <summary>
        /// 查询Fileset通用配置
        /// </summary>
        /// <param name="req"><see cref="DescribeFilesetGeneralConfigRequest"/></param>
        /// <returns><see cref="DescribeFilesetGeneralConfigResponse"/></returns>
        public DescribeFilesetGeneralConfigResponse DescribeFilesetGeneralConfigSync(DescribeFilesetGeneralConfigRequest req)
        {
            return InternalRequestAsync<DescribeFilesetGeneralConfigResponse>(req, "DescribeFilesetGeneralConfig")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询Fileset列表
        /// </summary>
        /// <param name="req"><see cref="DescribeFilesetsRequest"/></param>
        /// <returns><see cref="DescribeFilesetsResponse"/></returns>
        public Task<DescribeFilesetsResponse> DescribeFilesets(DescribeFilesetsRequest req)
        {
            return InternalRequestAsync<DescribeFilesetsResponse>(req, "DescribeFilesets");
        }

        /// <summary>
        /// 查询Fileset列表
        /// </summary>
        /// <param name="req"><see cref="DescribeFilesetsRequest"/></param>
        /// <returns><see cref="DescribeFilesetsResponse"/></returns>
        public DescribeFilesetsResponse DescribeFilesetsSync(DescribeFilesetsRequest req)
        {
            return InternalRequestAsync<DescribeFilesetsResponse>(req, "DescribeFilesets")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询单个预热任务执行情况。注意，该接口需要 GooseFS 集群版本 ≥ 1.5.1。
        /// </summary>
        /// <param name="req"><see cref="DescribeLoadTaskRequest"/></param>
        /// <returns><see cref="DescribeLoadTaskResponse"/></returns>
        public Task<DescribeLoadTaskResponse> DescribeLoadTask(DescribeLoadTaskRequest req)
        {
            return InternalRequestAsync<DescribeLoadTaskResponse>(req, "DescribeLoadTask");
        }

        /// <summary>
        /// 查询单个预热任务执行情况。注意，该接口需要 GooseFS 集群版本 ≥ 1.5.1。
        /// </summary>
        /// <param name="req"><see cref="DescribeLoadTaskRequest"/></param>
        /// <returns><see cref="DescribeLoadTaskResponse"/></returns>
        public DescribeLoadTaskResponse DescribeLoadTaskSync(DescribeLoadTaskRequest req)
        {
            return InternalRequestAsync<DescribeLoadTaskResponse>(req, "DescribeLoadTask")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 列出所有的扫描规则
        /// </summary>
        /// <param name="req"><see cref="DescribePolicyRuleRequest"/></param>
        /// <returns><see cref="DescribePolicyRuleResponse"/></returns>
        public Task<DescribePolicyRuleResponse> DescribePolicyRule(DescribePolicyRuleRequest req)
        {
            return InternalRequestAsync<DescribePolicyRuleResponse>(req, "DescribePolicyRule");
        }

        /// <summary>
        /// 列出所有的扫描规则
        /// </summary>
        /// <param name="req"><see cref="DescribePolicyRuleRequest"/></param>
        /// <returns><see cref="DescribePolicyRuleResponse"/></returns>
        public DescribePolicyRuleResponse DescribePolicyRuleSync(DescribePolicyRuleRequest req)
        {
            return InternalRequestAsync<DescribePolicyRuleResponse>(req, "DescribePolicyRule")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 列出指定扫描规则的执行记录
        /// </summary>
        /// <param name="req"><see cref="DescribePolicyRuleExecuteRecordRequest"/></param>
        /// <returns><see cref="DescribePolicyRuleExecuteRecordResponse"/></returns>
        public Task<DescribePolicyRuleExecuteRecordResponse> DescribePolicyRuleExecuteRecord(DescribePolicyRuleExecuteRecordRequest req)
        {
            return InternalRequestAsync<DescribePolicyRuleExecuteRecordResponse>(req, "DescribePolicyRuleExecuteRecord");
        }

        /// <summary>
        /// 列出指定扫描规则的执行记录
        /// </summary>
        /// <param name="req"><see cref="DescribePolicyRuleExecuteRecordRequest"/></param>
        /// <returns><see cref="DescribePolicyRuleExecuteRecordResponse"/></returns>
        public DescribePolicyRuleExecuteRecordResponse DescribePolicyRuleExecuteRecordSync(DescribePolicyRuleExecuteRecordRequest req)
        {
            return InternalRequestAsync<DescribePolicyRuleExecuteRecordResponse>(req, "DescribePolicyRuleExecuteRecord")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询用户配额
        /// </summary>
        /// <param name="req"><see cref="DescribeUserQuotaRequest"/></param>
        /// <returns><see cref="DescribeUserQuotaResponse"/></returns>
        public Task<DescribeUserQuotaResponse> DescribeUserQuota(DescribeUserQuotaRequest req)
        {
            return InternalRequestAsync<DescribeUserQuotaResponse>(req, "DescribeUserQuota");
        }

        /// <summary>
        /// 查询用户配额
        /// </summary>
        /// <param name="req"><see cref="DescribeUserQuotaRequest"/></param>
        /// <returns><see cref="DescribeUserQuotaResponse"/></returns>
        public DescribeUserQuotaResponse DescribeUserQuotaSync(DescribeUserQuotaRequest req)
        {
            return InternalRequestAsync<DescribeUserQuotaResponse>(req, "DescribeUserQuota")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 解绑文件系统与Bucket的映射
        /// </summary>
        /// <param name="req"><see cref="DetachFileSystemBucketRequest"/></param>
        /// <returns><see cref="DetachFileSystemBucketResponse"/></returns>
        public Task<DetachFileSystemBucketResponse> DetachFileSystemBucket(DetachFileSystemBucketRequest req)
        {
            return InternalRequestAsync<DetachFileSystemBucketResponse>(req, "DetachFileSystemBucket");
        }

        /// <summary>
        /// 解绑文件系统与Bucket的映射
        /// </summary>
        /// <param name="req"><see cref="DetachFileSystemBucketRequest"/></param>
        /// <returns><see cref="DetachFileSystemBucketResponse"/></returns>
        public DetachFileSystemBucketResponse DetachFileSystemBucketSync(DetachFileSystemBucketRequest req)
        {
            return InternalRequestAsync<DetachFileSystemBucketResponse>(req, "DetachFileSystemBucket")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 禁用扫描任务
        /// </summary>
        /// <param name="req"><see cref="DisablePolicyRuleRequest"/></param>
        /// <returns><see cref="DisablePolicyRuleResponse"/></returns>
        public Task<DisablePolicyRuleResponse> DisablePolicyRule(DisablePolicyRuleRequest req)
        {
            return InternalRequestAsync<DisablePolicyRuleResponse>(req, "DisablePolicyRule");
        }

        /// <summary>
        /// 禁用扫描任务
        /// </summary>
        /// <param name="req"><see cref="DisablePolicyRuleRequest"/></param>
        /// <returns><see cref="DisablePolicyRuleResponse"/></returns>
        public DisablePolicyRuleResponse DisablePolicyRuleSync(DisablePolicyRuleRequest req)
        {
            return InternalRequestAsync<DisablePolicyRuleResponse>(req, "DisablePolicyRule")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 启用扫描任务
        /// </summary>
        /// <param name="req"><see cref="EnablePolicyRuleRequest"/></param>
        /// <returns><see cref="EnablePolicyRuleResponse"/></returns>
        public Task<EnablePolicyRuleResponse> EnablePolicyRule(EnablePolicyRuleRequest req)
        {
            return InternalRequestAsync<EnablePolicyRuleResponse>(req, "EnablePolicyRule");
        }

        /// <summary>
        /// 启用扫描任务
        /// </summary>
        /// <param name="req"><see cref="EnablePolicyRuleRequest"/></param>
        /// <returns><see cref="EnablePolicyRuleResponse"/></returns>
        public EnablePolicyRuleResponse EnablePolicyRuleSync(EnablePolicyRuleRequest req)
        {
            return InternalRequestAsync<EnablePolicyRuleResponse>(req, "EnablePolicyRule")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 扩展文件系统容量
        /// </summary>
        /// <param name="req"><see cref="ExpandCapacityRequest"/></param>
        /// <returns><see cref="ExpandCapacityResponse"/></returns>
        public Task<ExpandCapacityResponse> ExpandCapacity(ExpandCapacityRequest req)
        {
            return InternalRequestAsync<ExpandCapacityResponse>(req, "ExpandCapacity");
        }

        /// <summary>
        /// 扩展文件系统容量
        /// </summary>
        /// <param name="req"><see cref="ExpandCapacityRequest"/></param>
        /// <returns><see cref="ExpandCapacityResponse"/></returns>
        public ExpandCapacityResponse ExpandCapacitySync(ExpandCapacityRequest req)
        {
            return InternalRequestAsync<ExpandCapacityResponse>(req, "ExpandCapacity")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 列出所有 GooseFS 集群
        /// </summary>
        /// <param name="req"><see cref="ListClustersRequest"/></param>
        /// <returns><see cref="ListClustersResponse"/></returns>
        public Task<ListClustersResponse> ListClusters(ListClustersRequest req)
        {
            return InternalRequestAsync<ListClustersResponse>(req, "ListClusters");
        }

        /// <summary>
        /// 列出所有 GooseFS 集群
        /// </summary>
        /// <param name="req"><see cref="ListClustersRequest"/></param>
        /// <returns><see cref="ListClustersResponse"/></returns>
        public ListClustersResponse ListClustersSync(ListClustersRequest req)
        {
            return InternalRequestAsync<ListClustersResponse>(req, "ListClusters")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 列出该集群下所有预热任务。注意，该接口需要 GooseFS 集群版本 ≥ 1.5.1。
        /// </summary>
        /// <param name="req"><see cref="ListLoadTasksRequest"/></param>
        /// <returns><see cref="ListLoadTasksResponse"/></returns>
        public Task<ListLoadTasksResponse> ListLoadTasks(ListLoadTasksRequest req)
        {
            return InternalRequestAsync<ListLoadTasksResponse>(req, "ListLoadTasks");
        }

        /// <summary>
        /// 列出该集群下所有预热任务。注意，该接口需要 GooseFS 集群版本 ≥ 1.5.1。
        /// </summary>
        /// <param name="req"><see cref="ListLoadTasksRequest"/></param>
        /// <returns><see cref="ListLoadTasksResponse"/></returns>
        public ListLoadTasksResponse ListLoadTasksSync(ListLoadTasksRequest req)
        {
            return InternalRequestAsync<ListLoadTasksResponse>(req, "ListLoadTasks")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改数据流动带宽
        /// </summary>
        /// <param name="req"><see cref="ModifyDataRepositoryBandwidthRequest"/></param>
        /// <returns><see cref="ModifyDataRepositoryBandwidthResponse"/></returns>
        public Task<ModifyDataRepositoryBandwidthResponse> ModifyDataRepositoryBandwidth(ModifyDataRepositoryBandwidthRequest req)
        {
            return InternalRequestAsync<ModifyDataRepositoryBandwidthResponse>(req, "ModifyDataRepositoryBandwidth");
        }

        /// <summary>
        /// 修改数据流动带宽
        /// </summary>
        /// <param name="req"><see cref="ModifyDataRepositoryBandwidthRequest"/></param>
        /// <returns><see cref="ModifyDataRepositoryBandwidthResponse"/></returns>
        public ModifyDataRepositoryBandwidthResponse ModifyDataRepositoryBandwidthSync(ModifyDataRepositoryBandwidthRequest req)
        {
            return InternalRequestAsync<ModifyDataRepositoryBandwidthResponse>(req, "ModifyDataRepositoryBandwidth")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改数据流动任务状态，目前支持任务暂停/恢复
        /// </summary>
        /// <param name="req"><see cref="ModifyDataRepositoryTaskStatusRequest"/></param>
        /// <returns><see cref="ModifyDataRepositoryTaskStatusResponse"/></returns>
        public Task<ModifyDataRepositoryTaskStatusResponse> ModifyDataRepositoryTaskStatus(ModifyDataRepositoryTaskStatusRequest req)
        {
            return InternalRequestAsync<ModifyDataRepositoryTaskStatusResponse>(req, "ModifyDataRepositoryTaskStatus");
        }

        /// <summary>
        /// 修改数据流动任务状态，目前支持任务暂停/恢复
        /// </summary>
        /// <param name="req"><see cref="ModifyDataRepositoryTaskStatusRequest"/></param>
        /// <returns><see cref="ModifyDataRepositoryTaskStatusResponse"/></returns>
        public ModifyDataRepositoryTaskStatusResponse ModifyDataRepositoryTaskStatusSync(ModifyDataRepositoryTaskStatusRequest req)
        {
            return InternalRequestAsync<ModifyDataRepositoryTaskStatusResponse>(req, "ModifyDataRepositoryTaskStatus")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 客户端集群挂载存储集群
        /// </summary>
        /// <param name="req"><see cref="MountMultipleStorageFileSystemRequest"/></param>
        /// <returns><see cref="MountMultipleStorageFileSystemResponse"/></returns>
        public Task<MountMultipleStorageFileSystemResponse> MountMultipleStorageFileSystem(MountMultipleStorageFileSystemRequest req)
        {
            return InternalRequestAsync<MountMultipleStorageFileSystemResponse>(req, "MountMultipleStorageFileSystem");
        }

        /// <summary>
        /// 客户端集群挂载存储集群
        /// </summary>
        /// <param name="req"><see cref="MountMultipleStorageFileSystemRequest"/></param>
        /// <returns><see cref="MountMultipleStorageFileSystemResponse"/></returns>
        public MountMultipleStorageFileSystemResponse MountMultipleStorageFileSystemSync(MountMultipleStorageFileSystemRequest req)
        {
            return InternalRequestAsync<MountMultipleStorageFileSystemResponse>(req, "MountMultipleStorageFileSystem")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 生成客户端的挂载命令
        /// </summary>
        /// <param name="req"><see cref="QueryClientNodeMountCommandRequest"/></param>
        /// <returns><see cref="QueryClientNodeMountCommandResponse"/></returns>
        public Task<QueryClientNodeMountCommandResponse> QueryClientNodeMountCommand(QueryClientNodeMountCommandRequest req)
        {
            return InternalRequestAsync<QueryClientNodeMountCommandResponse>(req, "QueryClientNodeMountCommand");
        }

        /// <summary>
        /// 生成客户端的挂载命令
        /// </summary>
        /// <param name="req"><see cref="QueryClientNodeMountCommandRequest"/></param>
        /// <returns><see cref="QueryClientNodeMountCommandResponse"/></returns>
        public QueryClientNodeMountCommandResponse QueryClientNodeMountCommandSync(QueryClientNodeMountCommandRequest req)
        {
            return InternalRequestAsync<QueryClientNodeMountCommandResponse>(req, "QueryClientNodeMountCommand")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询客户端节点跨vpc子网访问能力
        /// </summary>
        /// <param name="req"><see cref="QueryCrossVpcSubnetSupportForClientNodeRequest"/></param>
        /// <returns><see cref="QueryCrossVpcSubnetSupportForClientNodeResponse"/></returns>
        public Task<QueryCrossVpcSubnetSupportForClientNodeResponse> QueryCrossVpcSubnetSupportForClientNode(QueryCrossVpcSubnetSupportForClientNodeRequest req)
        {
            return InternalRequestAsync<QueryCrossVpcSubnetSupportForClientNodeResponse>(req, "QueryCrossVpcSubnetSupportForClientNode");
        }

        /// <summary>
        /// 查询客户端节点跨vpc子网访问能力
        /// </summary>
        /// <param name="req"><see cref="QueryCrossVpcSubnetSupportForClientNodeRequest"/></param>
        /// <returns><see cref="QueryCrossVpcSubnetSupportForClientNodeResponse"/></returns>
        public QueryCrossVpcSubnetSupportForClientNodeResponse QueryCrossVpcSubnetSupportForClientNodeSync(QueryCrossVpcSubnetSupportForClientNodeRequest req)
        {
            return InternalRequestAsync<QueryCrossVpcSubnetSupportForClientNodeResponse>(req, "QueryCrossVpcSubnetSupportForClientNode")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询数据流动带宽
        /// </summary>
        /// <param name="req"><see cref="QueryDataRepositoryBandwidthRequest"/></param>
        /// <returns><see cref="QueryDataRepositoryBandwidthResponse"/></returns>
        public Task<QueryDataRepositoryBandwidthResponse> QueryDataRepositoryBandwidth(QueryDataRepositoryBandwidthRequest req)
        {
            return InternalRequestAsync<QueryDataRepositoryBandwidthResponse>(req, "QueryDataRepositoryBandwidth");
        }

        /// <summary>
        /// 查询数据流动带宽
        /// </summary>
        /// <param name="req"><see cref="QueryDataRepositoryBandwidthRequest"/></param>
        /// <returns><see cref="QueryDataRepositoryBandwidthResponse"/></returns>
        public QueryDataRepositoryBandwidthResponse QueryDataRepositoryBandwidthSync(QueryDataRepositoryBandwidthRequest req)
        {
            return InternalRequestAsync<QueryDataRepositoryBandwidthResponse>(req, "QueryDataRepositoryBandwidth")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改FIleset
        /// </summary>
        /// <param name="req"><see cref="UpdateFilesetRequest"/></param>
        /// <returns><see cref="UpdateFilesetResponse"/></returns>
        public Task<UpdateFilesetResponse> UpdateFileset(UpdateFilesetRequest req)
        {
            return InternalRequestAsync<UpdateFilesetResponse>(req, "UpdateFileset");
        }

        /// <summary>
        /// 修改FIleset
        /// </summary>
        /// <param name="req"><see cref="UpdateFilesetRequest"/></param>
        /// <returns><see cref="UpdateFilesetResponse"/></returns>
        public UpdateFilesetResponse UpdateFilesetSync(UpdateFilesetRequest req)
        {
            return InternalRequestAsync<UpdateFilesetResponse>(req, "UpdateFileset")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改Fileset通用配置
        /// </summary>
        /// <param name="req"><see cref="UpdateFilesetGeneralConfigRequest"/></param>
        /// <returns><see cref="UpdateFilesetGeneralConfigResponse"/></returns>
        public Task<UpdateFilesetGeneralConfigResponse> UpdateFilesetGeneralConfig(UpdateFilesetGeneralConfigRequest req)
        {
            return InternalRequestAsync<UpdateFilesetGeneralConfigResponse>(req, "UpdateFilesetGeneralConfig");
        }

        /// <summary>
        /// 修改Fileset通用配置
        /// </summary>
        /// <param name="req"><see cref="UpdateFilesetGeneralConfigRequest"/></param>
        /// <returns><see cref="UpdateFilesetGeneralConfigResponse"/></returns>
        public UpdateFilesetGeneralConfigResponse UpdateFilesetGeneralConfigSync(UpdateFilesetGeneralConfigRequest req)
        {
            return InternalRequestAsync<UpdateFilesetGeneralConfigResponse>(req, "UpdateFilesetGeneralConfig")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 变更已有 GooseFS 预热任务配置，仅任务状态为 waiting 时可调用该接口。注意，该接口需要 GooseFS 集群版本 ≥ 1.5.1。
        /// </summary>
        /// <param name="req"><see cref="UpdateLoadTaskPriorityRequest"/></param>
        /// <returns><see cref="UpdateLoadTaskPriorityResponse"/></returns>
        public Task<UpdateLoadTaskPriorityResponse> UpdateLoadTaskPriority(UpdateLoadTaskPriorityRequest req)
        {
            return InternalRequestAsync<UpdateLoadTaskPriorityResponse>(req, "UpdateLoadTaskPriority");
        }

        /// <summary>
        /// 变更已有 GooseFS 预热任务配置，仅任务状态为 waiting 时可调用该接口。注意，该接口需要 GooseFS 集群版本 ≥ 1.5.1。
        /// </summary>
        /// <param name="req"><see cref="UpdateLoadTaskPriorityRequest"/></param>
        /// <returns><see cref="UpdateLoadTaskPriorityResponse"/></returns>
        public UpdateLoadTaskPriorityResponse UpdateLoadTaskPrioritySync(UpdateLoadTaskPriorityRequest req)
        {
            return InternalRequestAsync<UpdateLoadTaskPriorityResponse>(req, "UpdateLoadTaskPriority")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改用户配额
        /// </summary>
        /// <param name="req"><see cref="UpdateUserQuotaRequest"/></param>
        /// <returns><see cref="UpdateUserQuotaResponse"/></returns>
        public Task<UpdateUserQuotaResponse> UpdateUserQuota(UpdateUserQuotaRequest req)
        {
            return InternalRequestAsync<UpdateUserQuotaResponse>(req, "UpdateUserQuota");
        }

        /// <summary>
        /// 修改用户配额
        /// </summary>
        /// <param name="req"><see cref="UpdateUserQuotaRequest"/></param>
        /// <returns><see cref="UpdateUserQuotaResponse"/></returns>
        public UpdateUserQuotaResponse UpdateUserQuotaSync(UpdateUserQuotaRequest req)
        {
            return InternalRequestAsync<UpdateUserQuotaResponse>(req, "UpdateUserQuota")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

    }
}
