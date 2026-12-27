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

namespace TencentCloud.Dbdc.V20201029
{

   using System.Threading.Tasks;
   using TencentCloud.Dbdc.V20201029.Models;

   public class DbdcClient : TencentCloud.Common.AbstractClient{

       private const string endpoint = "dbdc.tencentcloudapi.com";
       private const string version = "2020-10-29";
       private const string sdkVersion = "SDK_NET_3.0.1560";

        /// <summary>
        /// Client constructor.
        /// </summary>
        /// <param name="credential">Credentials.</param>
        /// <param name="region">Region name, such as "ap-guangzhou".</param>
        public DbdcClient(TencentCloud.Common.Credential credential, string region)
            : this(credential, region, new TencentCloud.Common.Profile.ClientProfile { Language = TencentCloud.Common.Profile.Language.ZH_CN })
        {

        }

        /// <summary>
        /// Client Constructor.
        /// </summary>
        /// <param name="credential">Credentials.</param>
        /// <param name="region">Region name, such as "ap-guangzhou".</param>
        /// <param name="profile">Client profiles.</param>
        public DbdcClient(TencentCloud.Common.Credential credential, string region, TencentCloud.Common.Profile.ClientProfile profile)
            : base(endpoint, version, credential, region, profile)
        {
            SdkVersion = sdkVersion;
        }

        /// <summary>
        /// 该接口（AddDBCustomClusterContainerSubnets）用于增加 DB Custom 集群的容器子网。
        /// </summary>
        /// <param name="req"><see cref="AddDBCustomClusterContainerSubnetsRequest"/></param>
        /// <returns><see cref="AddDBCustomClusterContainerSubnetsResponse"/></returns>
        public Task<AddDBCustomClusterContainerSubnetsResponse> AddDBCustomClusterContainerSubnets(AddDBCustomClusterContainerSubnetsRequest req)
        {
            return InternalRequestAsync<AddDBCustomClusterContainerSubnetsResponse>(req, "AddDBCustomClusterContainerSubnets");
        }

        /// <summary>
        /// 该接口（AddDBCustomClusterContainerSubnets）用于增加 DB Custom 集群的容器子网。
        /// </summary>
        /// <param name="req"><see cref="AddDBCustomClusterContainerSubnetsRequest"/></param>
        /// <returns><see cref="AddDBCustomClusterContainerSubnetsResponse"/></returns>
        public AddDBCustomClusterContainerSubnetsResponse AddDBCustomClusterContainerSubnetsSync(AddDBCustomClusterContainerSubnetsRequest req)
        {
            return InternalRequestAsync<AddDBCustomClusterContainerSubnetsResponse>(req, "AddDBCustomClusterContainerSubnets")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 该接口（AddNodesToDBCustomCluster）用于为 DB Custom 集群添加已存在的节点。
        /// </summary>
        /// <param name="req"><see cref="AddNodesToDBCustomClusterRequest"/></param>
        /// <returns><see cref="AddNodesToDBCustomClusterResponse"/></returns>
        public Task<AddNodesToDBCustomClusterResponse> AddNodesToDBCustomCluster(AddNodesToDBCustomClusterRequest req)
        {
            return InternalRequestAsync<AddNodesToDBCustomClusterResponse>(req, "AddNodesToDBCustomCluster");
        }

        /// <summary>
        /// 该接口（AddNodesToDBCustomCluster）用于为 DB Custom 集群添加已存在的节点。
        /// </summary>
        /// <param name="req"><see cref="AddNodesToDBCustomClusterRequest"/></param>
        /// <returns><see cref="AddNodesToDBCustomClusterResponse"/></returns>
        public AddNodesToDBCustomClusterResponse AddNodesToDBCustomClusterSync(AddNodesToDBCustomClusterRequest req)
        {
            return InternalRequestAsync<AddNodesToDBCustomClusterResponse>(req, "AddNodesToDBCustomCluster")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 检查服务相关角色是否已创建
        /// </summary>
        /// <param name="req"><see cref="CheckRoleAuthorizedRequest"/></param>
        /// <returns><see cref="CheckRoleAuthorizedResponse"/></returns>
        public Task<CheckRoleAuthorizedResponse> CheckRoleAuthorized(CheckRoleAuthorizedRequest req)
        {
            return InternalRequestAsync<CheckRoleAuthorizedResponse>(req, "CheckRoleAuthorized");
        }

        /// <summary>
        /// 检查服务相关角色是否已创建
        /// </summary>
        /// <param name="req"><see cref="CheckRoleAuthorizedRequest"/></param>
        /// <returns><see cref="CheckRoleAuthorizedResponse"/></returns>
        public CheckRoleAuthorizedResponse CheckRoleAuthorizedSync(CheckRoleAuthorizedRequest req)
        {
            return InternalRequestAsync<CheckRoleAuthorizedResponse>(req, "CheckRoleAuthorized")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 该接口（CreateDBCustomCluster）用于创建 DB Custom 集群。
        /// </summary>
        /// <param name="req"><see cref="CreateDBCustomClusterRequest"/></param>
        /// <returns><see cref="CreateDBCustomClusterResponse"/></returns>
        public Task<CreateDBCustomClusterResponse> CreateDBCustomCluster(CreateDBCustomClusterRequest req)
        {
            return InternalRequestAsync<CreateDBCustomClusterResponse>(req, "CreateDBCustomCluster");
        }

        /// <summary>
        /// 该接口（CreateDBCustomCluster）用于创建 DB Custom 集群。
        /// </summary>
        /// <param name="req"><see cref="CreateDBCustomClusterRequest"/></param>
        /// <returns><see cref="CreateDBCustomClusterResponse"/></returns>
        public CreateDBCustomClusterResponse CreateDBCustomClusterSync(CreateDBCustomClusterRequest req)
        {
            return InternalRequestAsync<CreateDBCustomClusterResponse>(req, "CreateDBCustomCluster")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 该接口（CreateDBCustomDisasterRecoverGroup）用于创建 DB Custom 置放群组。
        /// </summary>
        /// <param name="req"><see cref="CreateDBCustomDisasterRecoverGroupRequest"/></param>
        /// <returns><see cref="CreateDBCustomDisasterRecoverGroupResponse"/></returns>
        public Task<CreateDBCustomDisasterRecoverGroupResponse> CreateDBCustomDisasterRecoverGroup(CreateDBCustomDisasterRecoverGroupRequest req)
        {
            return InternalRequestAsync<CreateDBCustomDisasterRecoverGroupResponse>(req, "CreateDBCustomDisasterRecoverGroup");
        }

        /// <summary>
        /// 该接口（CreateDBCustomDisasterRecoverGroup）用于创建 DB Custom 置放群组。
        /// </summary>
        /// <param name="req"><see cref="CreateDBCustomDisasterRecoverGroupRequest"/></param>
        /// <returns><see cref="CreateDBCustomDisasterRecoverGroupResponse"/></returns>
        public CreateDBCustomDisasterRecoverGroupResponse CreateDBCustomDisasterRecoverGroupSync(CreateDBCustomDisasterRecoverGroupRequest req)
        {
            return InternalRequestAsync<CreateDBCustomDisasterRecoverGroupResponse>(req, "CreateDBCustomDisasterRecoverGroup")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 该接口（CreateDBCustomNodes）用于创建 DB Custom 节点(需支付)。
        /// </summary>
        /// <param name="req"><see cref="CreateDBCustomNodesRequest"/></param>
        /// <returns><see cref="CreateDBCustomNodesResponse"/></returns>
        public Task<CreateDBCustomNodesResponse> CreateDBCustomNodes(CreateDBCustomNodesRequest req)
        {
            return InternalRequestAsync<CreateDBCustomNodesResponse>(req, "CreateDBCustomNodes");
        }

        /// <summary>
        /// 该接口（CreateDBCustomNodes）用于创建 DB Custom 节点(需支付)。
        /// </summary>
        /// <param name="req"><see cref="CreateDBCustomNodesRequest"/></param>
        /// <returns><see cref="CreateDBCustomNodesResponse"/></returns>
        public CreateDBCustomNodesResponse CreateDBCustomNodesSync(CreateDBCustomNodesRequest req)
        {
            return InternalRequestAsync<CreateDBCustomNodesResponse>(req, "CreateDBCustomNodes")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 该接口（DeleteDBCustomDisasterRecoverGroups）用于删除 DB Custom 置放群组。
        /// </summary>
        /// <param name="req"><see cref="DeleteDBCustomDisasterRecoverGroupsRequest"/></param>
        /// <returns><see cref="DeleteDBCustomDisasterRecoverGroupsResponse"/></returns>
        public Task<DeleteDBCustomDisasterRecoverGroupsResponse> DeleteDBCustomDisasterRecoverGroups(DeleteDBCustomDisasterRecoverGroupsRequest req)
        {
            return InternalRequestAsync<DeleteDBCustomDisasterRecoverGroupsResponse>(req, "DeleteDBCustomDisasterRecoverGroups");
        }

        /// <summary>
        /// 该接口（DeleteDBCustomDisasterRecoverGroups）用于删除 DB Custom 置放群组。
        /// </summary>
        /// <param name="req"><see cref="DeleteDBCustomDisasterRecoverGroupsRequest"/></param>
        /// <returns><see cref="DeleteDBCustomDisasterRecoverGroupsResponse"/></returns>
        public DeleteDBCustomDisasterRecoverGroupsResponse DeleteDBCustomDisasterRecoverGroupsSync(DeleteDBCustomDisasterRecoverGroupsRequest req)
        {
            return InternalRequestAsync<DeleteDBCustomDisasterRecoverGroupsResponse>(req, "DeleteDBCustomDisasterRecoverGroups")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 该接口（DeleteDBCustomNodesDisasterRecoverGroup）用于移除 DB Custom 节点的置放群组。
        /// </summary>
        /// <param name="req"><see cref="DeleteDBCustomNodesDisasterRecoverGroupRequest"/></param>
        /// <returns><see cref="DeleteDBCustomNodesDisasterRecoverGroupResponse"/></returns>
        public Task<DeleteDBCustomNodesDisasterRecoverGroupResponse> DeleteDBCustomNodesDisasterRecoverGroup(DeleteDBCustomNodesDisasterRecoverGroupRequest req)
        {
            return InternalRequestAsync<DeleteDBCustomNodesDisasterRecoverGroupResponse>(req, "DeleteDBCustomNodesDisasterRecoverGroup");
        }

        /// <summary>
        /// 该接口（DeleteDBCustomNodesDisasterRecoverGroup）用于移除 DB Custom 节点的置放群组。
        /// </summary>
        /// <param name="req"><see cref="DeleteDBCustomNodesDisasterRecoverGroupRequest"/></param>
        /// <returns><see cref="DeleteDBCustomNodesDisasterRecoverGroupResponse"/></returns>
        public DeleteDBCustomNodesDisasterRecoverGroupResponse DeleteDBCustomNodesDisasterRecoverGroupSync(DeleteDBCustomNodesDisasterRecoverGroupRequest req)
        {
            return InternalRequestAsync<DeleteDBCustomNodesDisasterRecoverGroupResponse>(req, "DeleteDBCustomNodesDisasterRecoverGroup")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 该接口（DescribeDBCustomAddons）用于查询 DB Custom 支持的组件列表。
        /// </summary>
        /// <param name="req"><see cref="DescribeDBCustomAddonsRequest"/></param>
        /// <returns><see cref="DescribeDBCustomAddonsResponse"/></returns>
        public Task<DescribeDBCustomAddonsResponse> DescribeDBCustomAddons(DescribeDBCustomAddonsRequest req)
        {
            return InternalRequestAsync<DescribeDBCustomAddonsResponse>(req, "DescribeDBCustomAddons");
        }

        /// <summary>
        /// 该接口（DescribeDBCustomAddons）用于查询 DB Custom 支持的组件列表。
        /// </summary>
        /// <param name="req"><see cref="DescribeDBCustomAddonsRequest"/></param>
        /// <returns><see cref="DescribeDBCustomAddonsResponse"/></returns>
        public DescribeDBCustomAddonsResponse DescribeDBCustomAddonsSync(DescribeDBCustomAddonsRequest req)
        {
            return InternalRequestAsync<DescribeDBCustomAddonsResponse>(req, "DescribeDBCustomAddons")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 该接口（DescribeDBCustomClusterAddonConfig）用于查询 DB Custom 集群中组件的配置。
        /// </summary>
        /// <param name="req"><see cref="DescribeDBCustomClusterAddonConfigRequest"/></param>
        /// <returns><see cref="DescribeDBCustomClusterAddonConfigResponse"/></returns>
        public Task<DescribeDBCustomClusterAddonConfigResponse> DescribeDBCustomClusterAddonConfig(DescribeDBCustomClusterAddonConfigRequest req)
        {
            return InternalRequestAsync<DescribeDBCustomClusterAddonConfigResponse>(req, "DescribeDBCustomClusterAddonConfig");
        }

        /// <summary>
        /// 该接口（DescribeDBCustomClusterAddonConfig）用于查询 DB Custom 集群中组件的配置。
        /// </summary>
        /// <param name="req"><see cref="DescribeDBCustomClusterAddonConfigRequest"/></param>
        /// <returns><see cref="DescribeDBCustomClusterAddonConfigResponse"/></returns>
        public DescribeDBCustomClusterAddonConfigResponse DescribeDBCustomClusterAddonConfigSync(DescribeDBCustomClusterAddonConfigRequest req)
        {
            return InternalRequestAsync<DescribeDBCustomClusterAddonConfigResponse>(req, "DescribeDBCustomClusterAddonConfig")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 该接口（DescribeDBCustomClusterAddons）用于查询 DB Custom 集群的组件列表
        /// </summary>
        /// <param name="req"><see cref="DescribeDBCustomClusterAddonsRequest"/></param>
        /// <returns><see cref="DescribeDBCustomClusterAddonsResponse"/></returns>
        public Task<DescribeDBCustomClusterAddonsResponse> DescribeDBCustomClusterAddons(DescribeDBCustomClusterAddonsRequest req)
        {
            return InternalRequestAsync<DescribeDBCustomClusterAddonsResponse>(req, "DescribeDBCustomClusterAddons");
        }

        /// <summary>
        /// 该接口（DescribeDBCustomClusterAddons）用于查询 DB Custom 集群的组件列表
        /// </summary>
        /// <param name="req"><see cref="DescribeDBCustomClusterAddonsRequest"/></param>
        /// <returns><see cref="DescribeDBCustomClusterAddonsResponse"/></returns>
        public DescribeDBCustomClusterAddonsResponse DescribeDBCustomClusterAddonsSync(DescribeDBCustomClusterAddonsRequest req)
        {
            return InternalRequestAsync<DescribeDBCustomClusterAddonsResponse>(req, "DescribeDBCustomClusterAddons")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 该接口(DescribeDBCustomClusterDetail) 用于查询 DB Custom 集群的详情信息。
        /// </summary>
        /// <param name="req"><see cref="DescribeDBCustomClusterDetailRequest"/></param>
        /// <returns><see cref="DescribeDBCustomClusterDetailResponse"/></returns>
        public Task<DescribeDBCustomClusterDetailResponse> DescribeDBCustomClusterDetail(DescribeDBCustomClusterDetailRequest req)
        {
            return InternalRequestAsync<DescribeDBCustomClusterDetailResponse>(req, "DescribeDBCustomClusterDetail");
        }

        /// <summary>
        /// 该接口(DescribeDBCustomClusterDetail) 用于查询 DB Custom 集群的详情信息。
        /// </summary>
        /// <param name="req"><see cref="DescribeDBCustomClusterDetailRequest"/></param>
        /// <returns><see cref="DescribeDBCustomClusterDetailResponse"/></returns>
        public DescribeDBCustomClusterDetailResponse DescribeDBCustomClusterDetailSync(DescribeDBCustomClusterDetailRequest req)
        {
            return InternalRequestAsync<DescribeDBCustomClusterDetailResponse>(req, "DescribeDBCustomClusterDetail")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 该接口（DescribeDBCustomClusterKubeconfig）用于查询 DB Custom 集群 Kubeconfig。
        /// </summary>
        /// <param name="req"><see cref="DescribeDBCustomClusterKubeconfigRequest"/></param>
        /// <returns><see cref="DescribeDBCustomClusterKubeconfigResponse"/></returns>
        public Task<DescribeDBCustomClusterKubeconfigResponse> DescribeDBCustomClusterKubeconfig(DescribeDBCustomClusterKubeconfigRequest req)
        {
            return InternalRequestAsync<DescribeDBCustomClusterKubeconfigResponse>(req, "DescribeDBCustomClusterKubeconfig");
        }

        /// <summary>
        /// 该接口（DescribeDBCustomClusterKubeconfig）用于查询 DB Custom 集群 Kubeconfig。
        /// </summary>
        /// <param name="req"><see cref="DescribeDBCustomClusterKubeconfigRequest"/></param>
        /// <returns><see cref="DescribeDBCustomClusterKubeconfigResponse"/></returns>
        public DescribeDBCustomClusterKubeconfigResponse DescribeDBCustomClusterKubeconfigSync(DescribeDBCustomClusterKubeconfigRequest req)
        {
            return InternalRequestAsync<DescribeDBCustomClusterKubeconfigResponse>(req, "DescribeDBCustomClusterKubeconfig")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 该接口（DescribeDBCustomClusterNodeConfig）用于查询 DB Custom 集群内节点的配置信息。
        /// </summary>
        /// <param name="req"><see cref="DescribeDBCustomClusterNodeConfigRequest"/></param>
        /// <returns><see cref="DescribeDBCustomClusterNodeConfigResponse"/></returns>
        public Task<DescribeDBCustomClusterNodeConfigResponse> DescribeDBCustomClusterNodeConfig(DescribeDBCustomClusterNodeConfigRequest req)
        {
            return InternalRequestAsync<DescribeDBCustomClusterNodeConfigResponse>(req, "DescribeDBCustomClusterNodeConfig");
        }

        /// <summary>
        /// 该接口（DescribeDBCustomClusterNodeConfig）用于查询 DB Custom 集群内节点的配置信息。
        /// </summary>
        /// <param name="req"><see cref="DescribeDBCustomClusterNodeConfigRequest"/></param>
        /// <returns><see cref="DescribeDBCustomClusterNodeConfigResponse"/></returns>
        public DescribeDBCustomClusterNodeConfigResponse DescribeDBCustomClusterNodeConfigSync(DescribeDBCustomClusterNodeConfigRequest req)
        {
            return InternalRequestAsync<DescribeDBCustomClusterNodeConfigResponse>(req, "DescribeDBCustomClusterNodeConfig")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 该接口（DescribeDBCustomClusterNodeResources）用于查询 DB Custom 集群内节点的资源信息。
        /// </summary>
        /// <param name="req"><see cref="DescribeDBCustomClusterNodeResourcesRequest"/></param>
        /// <returns><see cref="DescribeDBCustomClusterNodeResourcesResponse"/></returns>
        public Task<DescribeDBCustomClusterNodeResourcesResponse> DescribeDBCustomClusterNodeResources(DescribeDBCustomClusterNodeResourcesRequest req)
        {
            return InternalRequestAsync<DescribeDBCustomClusterNodeResourcesResponse>(req, "DescribeDBCustomClusterNodeResources");
        }

        /// <summary>
        /// 该接口（DescribeDBCustomClusterNodeResources）用于查询 DB Custom 集群内节点的资源信息。
        /// </summary>
        /// <param name="req"><see cref="DescribeDBCustomClusterNodeResourcesRequest"/></param>
        /// <returns><see cref="DescribeDBCustomClusterNodeResourcesResponse"/></returns>
        public DescribeDBCustomClusterNodeResourcesResponse DescribeDBCustomClusterNodeResourcesSync(DescribeDBCustomClusterNodeResourcesRequest req)
        {
            return InternalRequestAsync<DescribeDBCustomClusterNodeResourcesResponse>(req, "DescribeDBCustomClusterNodeResources")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 该接口（DescribeDBCustomClusterNodes）用于查询 DB Custom 集群中的节点列表。
        /// </summary>
        /// <param name="req"><see cref="DescribeDBCustomClusterNodesRequest"/></param>
        /// <returns><see cref="DescribeDBCustomClusterNodesResponse"/></returns>
        public Task<DescribeDBCustomClusterNodesResponse> DescribeDBCustomClusterNodes(DescribeDBCustomClusterNodesRequest req)
        {
            return InternalRequestAsync<DescribeDBCustomClusterNodesResponse>(req, "DescribeDBCustomClusterNodes");
        }

        /// <summary>
        /// 该接口（DescribeDBCustomClusterNodes）用于查询 DB Custom 集群中的节点列表。
        /// </summary>
        /// <param name="req"><see cref="DescribeDBCustomClusterNodesRequest"/></param>
        /// <returns><see cref="DescribeDBCustomClusterNodesResponse"/></returns>
        public DescribeDBCustomClusterNodesResponse DescribeDBCustomClusterNodesSync(DescribeDBCustomClusterNodesRequest req)
        {
            return InternalRequestAsync<DescribeDBCustomClusterNodesResponse>(req, "DescribeDBCustomClusterNodes")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 该接口（DescribeDBCustomClusterResources）用于查询 DB Custom 集群的资源信息。
        /// </summary>
        /// <param name="req"><see cref="DescribeDBCustomClusterResourcesRequest"/></param>
        /// <returns><see cref="DescribeDBCustomClusterResourcesResponse"/></returns>
        public Task<DescribeDBCustomClusterResourcesResponse> DescribeDBCustomClusterResources(DescribeDBCustomClusterResourcesRequest req)
        {
            return InternalRequestAsync<DescribeDBCustomClusterResourcesResponse>(req, "DescribeDBCustomClusterResources");
        }

        /// <summary>
        /// 该接口（DescribeDBCustomClusterResources）用于查询 DB Custom 集群的资源信息。
        /// </summary>
        /// <param name="req"><see cref="DescribeDBCustomClusterResourcesRequest"/></param>
        /// <returns><see cref="DescribeDBCustomClusterResourcesResponse"/></returns>
        public DescribeDBCustomClusterResourcesResponse DescribeDBCustomClusterResourcesSync(DescribeDBCustomClusterResourcesRequest req)
        {
            return InternalRequestAsync<DescribeDBCustomClusterResourcesResponse>(req, "DescribeDBCustomClusterResources")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 该接口（DescribeDBCustomClusters）为 DB Custom 集群列表查询接口。
        /// </summary>
        /// <param name="req"><see cref="DescribeDBCustomClustersRequest"/></param>
        /// <returns><see cref="DescribeDBCustomClustersResponse"/></returns>
        public Task<DescribeDBCustomClustersResponse> DescribeDBCustomClusters(DescribeDBCustomClustersRequest req)
        {
            return InternalRequestAsync<DescribeDBCustomClustersResponse>(req, "DescribeDBCustomClusters");
        }

        /// <summary>
        /// 该接口（DescribeDBCustomClusters）为 DB Custom 集群列表查询接口。
        /// </summary>
        /// <param name="req"><see cref="DescribeDBCustomClustersRequest"/></param>
        /// <returns><see cref="DescribeDBCustomClustersResponse"/></returns>
        public DescribeDBCustomClustersResponse DescribeDBCustomClustersSync(DescribeDBCustomClustersRequest req)
        {
            return InternalRequestAsync<DescribeDBCustomClustersResponse>(req, "DescribeDBCustomClusters")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 该接口（DescribeDBCustomDisasterRecoverGroupQuota）用于查询 DB Custom 置放群组配额。
        /// </summary>
        /// <param name="req"><see cref="DescribeDBCustomDisasterRecoverGroupQuotaRequest"/></param>
        /// <returns><see cref="DescribeDBCustomDisasterRecoverGroupQuotaResponse"/></returns>
        public Task<DescribeDBCustomDisasterRecoverGroupQuotaResponse> DescribeDBCustomDisasterRecoverGroupQuota(DescribeDBCustomDisasterRecoverGroupQuotaRequest req)
        {
            return InternalRequestAsync<DescribeDBCustomDisasterRecoverGroupQuotaResponse>(req, "DescribeDBCustomDisasterRecoverGroupQuota");
        }

        /// <summary>
        /// 该接口（DescribeDBCustomDisasterRecoverGroupQuota）用于查询 DB Custom 置放群组配额。
        /// </summary>
        /// <param name="req"><see cref="DescribeDBCustomDisasterRecoverGroupQuotaRequest"/></param>
        /// <returns><see cref="DescribeDBCustomDisasterRecoverGroupQuotaResponse"/></returns>
        public DescribeDBCustomDisasterRecoverGroupQuotaResponse DescribeDBCustomDisasterRecoverGroupQuotaSync(DescribeDBCustomDisasterRecoverGroupQuotaRequest req)
        {
            return InternalRequestAsync<DescribeDBCustomDisasterRecoverGroupQuotaResponse>(req, "DescribeDBCustomDisasterRecoverGroupQuota")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 该接口（DescribeDBCustomDisasterRecoverGroups）用于查询 DB Custom 置放群组列表。
        /// </summary>
        /// <param name="req"><see cref="DescribeDBCustomDisasterRecoverGroupsRequest"/></param>
        /// <returns><see cref="DescribeDBCustomDisasterRecoverGroupsResponse"/></returns>
        public Task<DescribeDBCustomDisasterRecoverGroupsResponse> DescribeDBCustomDisasterRecoverGroups(DescribeDBCustomDisasterRecoverGroupsRequest req)
        {
            return InternalRequestAsync<DescribeDBCustomDisasterRecoverGroupsResponse>(req, "DescribeDBCustomDisasterRecoverGroups");
        }

        /// <summary>
        /// 该接口（DescribeDBCustomDisasterRecoverGroups）用于查询 DB Custom 置放群组列表。
        /// </summary>
        /// <param name="req"><see cref="DescribeDBCustomDisasterRecoverGroupsRequest"/></param>
        /// <returns><see cref="DescribeDBCustomDisasterRecoverGroupsResponse"/></returns>
        public DescribeDBCustomDisasterRecoverGroupsResponse DescribeDBCustomDisasterRecoverGroupsSync(DescribeDBCustomDisasterRecoverGroupsRequest req)
        {
            return InternalRequestAsync<DescribeDBCustomDisasterRecoverGroupsResponse>(req, "DescribeDBCustomDisasterRecoverGroups")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 该接口（DescribeDBCustomImages）用于查询 DB Custom 可用的操作系统镜像列表。
        /// </summary>
        /// <param name="req"><see cref="DescribeDBCustomImagesRequest"/></param>
        /// <returns><see cref="DescribeDBCustomImagesResponse"/></returns>
        public Task<DescribeDBCustomImagesResponse> DescribeDBCustomImages(DescribeDBCustomImagesRequest req)
        {
            return InternalRequestAsync<DescribeDBCustomImagesResponse>(req, "DescribeDBCustomImages");
        }

        /// <summary>
        /// 该接口（DescribeDBCustomImages）用于查询 DB Custom 可用的操作系统镜像列表。
        /// </summary>
        /// <param name="req"><see cref="DescribeDBCustomImagesRequest"/></param>
        /// <returns><see cref="DescribeDBCustomImagesResponse"/></returns>
        public DescribeDBCustomImagesResponse DescribeDBCustomImagesSync(DescribeDBCustomImagesRequest req)
        {
            return InternalRequestAsync<DescribeDBCustomImagesResponse>(req, "DescribeDBCustomImages")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 该接口（DescribeDBCustomNodeSecurityGroups）用于查询 DB Custom 节点安全组信息。
        /// </summary>
        /// <param name="req"><see cref="DescribeDBCustomNodeSecurityGroupsRequest"/></param>
        /// <returns><see cref="DescribeDBCustomNodeSecurityGroupsResponse"/></returns>
        public Task<DescribeDBCustomNodeSecurityGroupsResponse> DescribeDBCustomNodeSecurityGroups(DescribeDBCustomNodeSecurityGroupsRequest req)
        {
            return InternalRequestAsync<DescribeDBCustomNodeSecurityGroupsResponse>(req, "DescribeDBCustomNodeSecurityGroups");
        }

        /// <summary>
        /// 该接口（DescribeDBCustomNodeSecurityGroups）用于查询 DB Custom 节点安全组信息。
        /// </summary>
        /// <param name="req"><see cref="DescribeDBCustomNodeSecurityGroupsRequest"/></param>
        /// <returns><see cref="DescribeDBCustomNodeSecurityGroupsResponse"/></returns>
        public DescribeDBCustomNodeSecurityGroupsResponse DescribeDBCustomNodeSecurityGroupsSync(DescribeDBCustomNodeSecurityGroupsRequest req)
        {
            return InternalRequestAsync<DescribeDBCustomNodeSecurityGroupsResponse>(req, "DescribeDBCustomNodeSecurityGroups")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 该接口(DescribeDBCustomNodeTypes) 用于查询 DB Custom 节点支持的机型信息。
        /// </summary>
        /// <param name="req"><see cref="DescribeDBCustomNodeTypesRequest"/></param>
        /// <returns><see cref="DescribeDBCustomNodeTypesResponse"/></returns>
        public Task<DescribeDBCustomNodeTypesResponse> DescribeDBCustomNodeTypes(DescribeDBCustomNodeTypesRequest req)
        {
            return InternalRequestAsync<DescribeDBCustomNodeTypesResponse>(req, "DescribeDBCustomNodeTypes");
        }

        /// <summary>
        /// 该接口(DescribeDBCustomNodeTypes) 用于查询 DB Custom 节点支持的机型信息。
        /// </summary>
        /// <param name="req"><see cref="DescribeDBCustomNodeTypesRequest"/></param>
        /// <returns><see cref="DescribeDBCustomNodeTypesResponse"/></returns>
        public DescribeDBCustomNodeTypesResponse DescribeDBCustomNodeTypesSync(DescribeDBCustomNodeTypesRequest req)
        {
            return InternalRequestAsync<DescribeDBCustomNodeTypesResponse>(req, "DescribeDBCustomNodeTypes")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 该接口（DescribeDBCustomNodes）用于查询 DB Custom 节点列表。
        /// </summary>
        /// <param name="req"><see cref="DescribeDBCustomNodesRequest"/></param>
        /// <returns><see cref="DescribeDBCustomNodesResponse"/></returns>
        public Task<DescribeDBCustomNodesResponse> DescribeDBCustomNodes(DescribeDBCustomNodesRequest req)
        {
            return InternalRequestAsync<DescribeDBCustomNodesResponse>(req, "DescribeDBCustomNodes");
        }

        /// <summary>
        /// 该接口（DescribeDBCustomNodes）用于查询 DB Custom 节点列表。
        /// </summary>
        /// <param name="req"><see cref="DescribeDBCustomNodesRequest"/></param>
        /// <returns><see cref="DescribeDBCustomNodesResponse"/></returns>
        public DescribeDBCustomNodesResponse DescribeDBCustomNodesSync(DescribeDBCustomNodesRequest req)
        {
            return InternalRequestAsync<DescribeDBCustomNodesResponse>(req, "DescribeDBCustomNodes")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 该接口(DescribeDBCustomRegions) 用于查询 DB Custom 支持的地域列表。
        /// </summary>
        /// <param name="req"><see cref="DescribeDBCustomRegionsRequest"/></param>
        /// <returns><see cref="DescribeDBCustomRegionsResponse"/></returns>
        public Task<DescribeDBCustomRegionsResponse> DescribeDBCustomRegions(DescribeDBCustomRegionsRequest req)
        {
            return InternalRequestAsync<DescribeDBCustomRegionsResponse>(req, "DescribeDBCustomRegions");
        }

        /// <summary>
        /// 该接口(DescribeDBCustomRegions) 用于查询 DB Custom 支持的地域列表。
        /// </summary>
        /// <param name="req"><see cref="DescribeDBCustomRegionsRequest"/></param>
        /// <returns><see cref="DescribeDBCustomRegionsResponse"/></returns>
        public DescribeDBCustomRegionsResponse DescribeDBCustomRegionsSync(DescribeDBCustomRegionsRequest req)
        {
            return InternalRequestAsync<DescribeDBCustomRegionsResponse>(req, "DescribeDBCustomRegions")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 该接口（DescribeDBCustomTaskStatus）用于查询 DB Custom 任务的状态。
        /// </summary>
        /// <param name="req"><see cref="DescribeDBCustomTaskStatusRequest"/></param>
        /// <returns><see cref="DescribeDBCustomTaskStatusResponse"/></returns>
        public Task<DescribeDBCustomTaskStatusResponse> DescribeDBCustomTaskStatus(DescribeDBCustomTaskStatusRequest req)
        {
            return InternalRequestAsync<DescribeDBCustomTaskStatusResponse>(req, "DescribeDBCustomTaskStatus");
        }

        /// <summary>
        /// 该接口（DescribeDBCustomTaskStatus）用于查询 DB Custom 任务的状态。
        /// </summary>
        /// <param name="req"><see cref="DescribeDBCustomTaskStatusRequest"/></param>
        /// <returns><see cref="DescribeDBCustomTaskStatusResponse"/></returns>
        public DescribeDBCustomTaskStatusResponse DescribeDBCustomTaskStatusSync(DescribeDBCustomTaskStatusRequest req)
        {
            return InternalRequestAsync<DescribeDBCustomTaskStatusResponse>(req, "DescribeDBCustomTaskStatus")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 该接口(DescribeDBCustomZones) 用于查询指定地域的 DB Custom 可用区列表。
        /// </summary>
        /// <param name="req"><see cref="DescribeDBCustomZonesRequest"/></param>
        /// <returns><see cref="DescribeDBCustomZonesResponse"/></returns>
        public Task<DescribeDBCustomZonesResponse> DescribeDBCustomZones(DescribeDBCustomZonesRequest req)
        {
            return InternalRequestAsync<DescribeDBCustomZonesResponse>(req, "DescribeDBCustomZones");
        }

        /// <summary>
        /// 该接口(DescribeDBCustomZones) 用于查询指定地域的 DB Custom 可用区列表。
        /// </summary>
        /// <param name="req"><see cref="DescribeDBCustomZonesRequest"/></param>
        /// <returns><see cref="DescribeDBCustomZonesResponse"/></returns>
        public DescribeDBCustomZonesResponse DescribeDBCustomZonesSync(DescribeDBCustomZonesRequest req)
        {
            return InternalRequestAsync<DescribeDBCustomZonesResponse>(req, "DescribeDBCustomZones")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口用于查询独享集群内的DB实例列表
        /// </summary>
        /// <param name="req"><see cref="DescribeDBInstancesRequest"/></param>
        /// <returns><see cref="DescribeDBInstancesResponse"/></returns>
        public Task<DescribeDBInstancesResponse> DescribeDBInstances(DescribeDBInstancesRequest req)
        {
            return InternalRequestAsync<DescribeDBInstancesResponse>(req, "DescribeDBInstances");
        }

        /// <summary>
        /// 本接口用于查询独享集群内的DB实例列表
        /// </summary>
        /// <param name="req"><see cref="DescribeDBInstancesRequest"/></param>
        /// <returns><see cref="DescribeDBInstancesResponse"/></returns>
        public DescribeDBInstancesResponse DescribeDBInstancesSync(DescribeDBInstancesRequest req)
        {
            return InternalRequestAsync<DescribeDBInstancesResponse>(req, "DescribeDBInstances")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口用于查询主机列表
        /// </summary>
        /// <param name="req"><see cref="DescribeHostListRequest"/></param>
        /// <returns><see cref="DescribeHostListResponse"/></returns>
        public Task<DescribeHostListResponse> DescribeHostList(DescribeHostListRequest req)
        {
            return InternalRequestAsync<DescribeHostListResponse>(req, "DescribeHostList");
        }

        /// <summary>
        /// 本接口用于查询主机列表
        /// </summary>
        /// <param name="req"><see cref="DescribeHostListRequest"/></param>
        /// <returns><see cref="DescribeHostListResponse"/></returns>
        public DescribeHostListResponse DescribeHostListSync(DescribeHostListRequest req)
        {
            return InternalRequestAsync<DescribeHostListResponse>(req, "DescribeHostList")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口用于查询独享集群详情
        /// </summary>
        /// <param name="req"><see cref="DescribeInstanceDetailRequest"/></param>
        /// <returns><see cref="DescribeInstanceDetailResponse"/></returns>
        public Task<DescribeInstanceDetailResponse> DescribeInstanceDetail(DescribeInstanceDetailRequest req)
        {
            return InternalRequestAsync<DescribeInstanceDetailResponse>(req, "DescribeInstanceDetail");
        }

        /// <summary>
        /// 本接口用于查询独享集群详情
        /// </summary>
        /// <param name="req"><see cref="DescribeInstanceDetailRequest"/></param>
        /// <returns><see cref="DescribeInstanceDetailResponse"/></returns>
        public DescribeInstanceDetailResponse DescribeInstanceDetailSync(DescribeInstanceDetailRequest req)
        {
            return InternalRequestAsync<DescribeInstanceDetailResponse>(req, "DescribeInstanceDetail")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口用于查询独享集群实例列表
        /// </summary>
        /// <param name="req"><see cref="DescribeInstanceListRequest"/></param>
        /// <returns><see cref="DescribeInstanceListResponse"/></returns>
        public Task<DescribeInstanceListResponse> DescribeInstanceList(DescribeInstanceListRequest req)
        {
            return InternalRequestAsync<DescribeInstanceListResponse>(req, "DescribeInstanceList");
        }

        /// <summary>
        /// 本接口用于查询独享集群实例列表
        /// </summary>
        /// <param name="req"><see cref="DescribeInstanceListRequest"/></param>
        /// <returns><see cref="DescribeInstanceListResponse"/></returns>
        public DescribeInstanceListResponse DescribeInstanceListSync(DescribeInstanceListRequest req)
        {
            return InternalRequestAsync<DescribeInstanceListResponse>(req, "DescribeInstanceList")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 根据不同地域不同用户，获取集群列表信息
        /// </summary>
        /// <param name="req"><see cref="DescribeInstancesRequest"/></param>
        /// <returns><see cref="DescribeInstancesResponse"/></returns>
        public Task<DescribeInstancesResponse> DescribeInstances(DescribeInstancesRequest req)
        {
            return InternalRequestAsync<DescribeInstancesResponse>(req, "DescribeInstances");
        }

        /// <summary>
        /// 根据不同地域不同用户，获取集群列表信息
        /// </summary>
        /// <param name="req"><see cref="DescribeInstancesRequest"/></param>
        /// <returns><see cref="DescribeInstancesResponse"/></returns>
        public DescribeInstancesResponse DescribeInstancesSync(DescribeInstancesRequest req)
        {
            return InternalRequestAsync<DescribeInstancesResponse>(req, "DescribeInstances")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 该接口（DestroyDBCustomCluster）用于销毁 DB Custom 集群。
        /// </summary>
        /// <param name="req"><see cref="DestroyDBCustomClusterRequest"/></param>
        /// <returns><see cref="DestroyDBCustomClusterResponse"/></returns>
        public Task<DestroyDBCustomClusterResponse> DestroyDBCustomCluster(DestroyDBCustomClusterRequest req)
        {
            return InternalRequestAsync<DestroyDBCustomClusterResponse>(req, "DestroyDBCustomCluster");
        }

        /// <summary>
        /// 该接口（DestroyDBCustomCluster）用于销毁 DB Custom 集群。
        /// </summary>
        /// <param name="req"><see cref="DestroyDBCustomClusterRequest"/></param>
        /// <returns><see cref="DestroyDBCustomClusterResponse"/></returns>
        public DestroyDBCustomClusterResponse DestroyDBCustomClusterSync(DestroyDBCustomClusterRequest req)
        {
            return InternalRequestAsync<DestroyDBCustomClusterResponse>(req, "DestroyDBCustomCluster")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 该接口（DestroyDBCustomNode）用于销毁 DB Custom 节点。
        /// </summary>
        /// <param name="req"><see cref="DestroyDBCustomNodeRequest"/></param>
        /// <returns><see cref="DestroyDBCustomNodeResponse"/></returns>
        public Task<DestroyDBCustomNodeResponse> DestroyDBCustomNode(DestroyDBCustomNodeRequest req)
        {
            return InternalRequestAsync<DestroyDBCustomNodeResponse>(req, "DestroyDBCustomNode");
        }

        /// <summary>
        /// 该接口（DestroyDBCustomNode）用于销毁 DB Custom 节点。
        /// </summary>
        /// <param name="req"><see cref="DestroyDBCustomNodeRequest"/></param>
        /// <returns><see cref="DestroyDBCustomNodeResponse"/></returns>
        public DestroyDBCustomNodeResponse DestroyDBCustomNodeSync(DestroyDBCustomNodeRequest req)
        {
            return InternalRequestAsync<DestroyDBCustomNodeResponse>(req, "DestroyDBCustomNode")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 该接口 (IsolateDBCustomNode) 用于隔离 DB Custom 节点。
        /// </summary>
        /// <param name="req"><see cref="IsolateDBCustomNodeRequest"/></param>
        /// <returns><see cref="IsolateDBCustomNodeResponse"/></returns>
        public Task<IsolateDBCustomNodeResponse> IsolateDBCustomNode(IsolateDBCustomNodeRequest req)
        {
            return InternalRequestAsync<IsolateDBCustomNodeResponse>(req, "IsolateDBCustomNode");
        }

        /// <summary>
        /// 该接口 (IsolateDBCustomNode) 用于隔离 DB Custom 节点。
        /// </summary>
        /// <param name="req"><see cref="IsolateDBCustomNodeRequest"/></param>
        /// <returns><see cref="IsolateDBCustomNodeResponse"/></returns>
        public IsolateDBCustomNodeResponse IsolateDBCustomNodeSync(IsolateDBCustomNodeRequest req)
        {
            return InternalRequestAsync<IsolateDBCustomNodeResponse>(req, "IsolateDBCustomNode")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 该接口（ModifyDBCustomClusterAddon）用于修改 DB Custom 集群中组件的配置。包括：开启/关闭集群中的某个组件，或者修改组件的运行配置。
        /// </summary>
        /// <param name="req"><see cref="ModifyDBCustomClusterAddonRequest"/></param>
        /// <returns><see cref="ModifyDBCustomClusterAddonResponse"/></returns>
        public Task<ModifyDBCustomClusterAddonResponse> ModifyDBCustomClusterAddon(ModifyDBCustomClusterAddonRequest req)
        {
            return InternalRequestAsync<ModifyDBCustomClusterAddonResponse>(req, "ModifyDBCustomClusterAddon");
        }

        /// <summary>
        /// 该接口（ModifyDBCustomClusterAddon）用于修改 DB Custom 集群中组件的配置。包括：开启/关闭集群中的某个组件，或者修改组件的运行配置。
        /// </summary>
        /// <param name="req"><see cref="ModifyDBCustomClusterAddonRequest"/></param>
        /// <returns><see cref="ModifyDBCustomClusterAddonResponse"/></returns>
        public ModifyDBCustomClusterAddonResponse ModifyDBCustomClusterAddonSync(ModifyDBCustomClusterAddonRequest req)
        {
            return InternalRequestAsync<ModifyDBCustomClusterAddonResponse>(req, "ModifyDBCustomClusterAddon")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 该接口（ModifyDBCustomClusterAttributes）用于修改 DB Custom 集群的属性。
        /// </summary>
        /// <param name="req"><see cref="ModifyDBCustomClusterAttributesRequest"/></param>
        /// <returns><see cref="ModifyDBCustomClusterAttributesResponse"/></returns>
        public Task<ModifyDBCustomClusterAttributesResponse> ModifyDBCustomClusterAttributes(ModifyDBCustomClusterAttributesRequest req)
        {
            return InternalRequestAsync<ModifyDBCustomClusterAttributesResponse>(req, "ModifyDBCustomClusterAttributes");
        }

        /// <summary>
        /// 该接口（ModifyDBCustomClusterAttributes）用于修改 DB Custom 集群的属性。
        /// </summary>
        /// <param name="req"><see cref="ModifyDBCustomClusterAttributesRequest"/></param>
        /// <returns><see cref="ModifyDBCustomClusterAttributesResponse"/></returns>
        public ModifyDBCustomClusterAttributesResponse ModifyDBCustomClusterAttributesSync(ModifyDBCustomClusterAttributesRequest req)
        {
            return InternalRequestAsync<ModifyDBCustomClusterAttributesResponse>(req, "ModifyDBCustomClusterAttributes")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 该接口（ModifyDBCustomClusterNodeConfig）用于修改 DB Custom 集群中节点的配置。
        /// </summary>
        /// <param name="req"><see cref="ModifyDBCustomClusterNodeConfigRequest"/></param>
        /// <returns><see cref="ModifyDBCustomClusterNodeConfigResponse"/></returns>
        public Task<ModifyDBCustomClusterNodeConfigResponse> ModifyDBCustomClusterNodeConfig(ModifyDBCustomClusterNodeConfigRequest req)
        {
            return InternalRequestAsync<ModifyDBCustomClusterNodeConfigResponse>(req, "ModifyDBCustomClusterNodeConfig");
        }

        /// <summary>
        /// 该接口（ModifyDBCustomClusterNodeConfig）用于修改 DB Custom 集群中节点的配置。
        /// </summary>
        /// <param name="req"><see cref="ModifyDBCustomClusterNodeConfigRequest"/></param>
        /// <returns><see cref="ModifyDBCustomClusterNodeConfigResponse"/></returns>
        public ModifyDBCustomClusterNodeConfigResponse ModifyDBCustomClusterNodeConfigSync(ModifyDBCustomClusterNodeConfigRequest req)
        {
            return InternalRequestAsync<ModifyDBCustomClusterNodeConfigResponse>(req, "ModifyDBCustomClusterNodeConfig")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 该接口（ModifyDBCustomClusterTags）用于修改 DB Custom 集群绑定的标签。
        /// </summary>
        /// <param name="req"><see cref="ModifyDBCustomClusterTagsRequest"/></param>
        /// <returns><see cref="ModifyDBCustomClusterTagsResponse"/></returns>
        public Task<ModifyDBCustomClusterTagsResponse> ModifyDBCustomClusterTags(ModifyDBCustomClusterTagsRequest req)
        {
            return InternalRequestAsync<ModifyDBCustomClusterTagsResponse>(req, "ModifyDBCustomClusterTags");
        }

        /// <summary>
        /// 该接口（ModifyDBCustomClusterTags）用于修改 DB Custom 集群绑定的标签。
        /// </summary>
        /// <param name="req"><see cref="ModifyDBCustomClusterTagsRequest"/></param>
        /// <returns><see cref="ModifyDBCustomClusterTagsResponse"/></returns>
        public ModifyDBCustomClusterTagsResponse ModifyDBCustomClusterTagsSync(ModifyDBCustomClusterTagsRequest req)
        {
            return InternalRequestAsync<ModifyDBCustomClusterTagsResponse>(req, "ModifyDBCustomClusterTags")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 该接口（ModifyDBCustomDisasterRecoverGroupAttribute）用于修改 DB Custom 置放群组的属性。
        /// </summary>
        /// <param name="req"><see cref="ModifyDBCustomDisasterRecoverGroupAttributeRequest"/></param>
        /// <returns><see cref="ModifyDBCustomDisasterRecoverGroupAttributeResponse"/></returns>
        public Task<ModifyDBCustomDisasterRecoverGroupAttributeResponse> ModifyDBCustomDisasterRecoverGroupAttribute(ModifyDBCustomDisasterRecoverGroupAttributeRequest req)
        {
            return InternalRequestAsync<ModifyDBCustomDisasterRecoverGroupAttributeResponse>(req, "ModifyDBCustomDisasterRecoverGroupAttribute");
        }

        /// <summary>
        /// 该接口（ModifyDBCustomDisasterRecoverGroupAttribute）用于修改 DB Custom 置放群组的属性。
        /// </summary>
        /// <param name="req"><see cref="ModifyDBCustomDisasterRecoverGroupAttributeRequest"/></param>
        /// <returns><see cref="ModifyDBCustomDisasterRecoverGroupAttributeResponse"/></returns>
        public ModifyDBCustomDisasterRecoverGroupAttributeResponse ModifyDBCustomDisasterRecoverGroupAttributeSync(ModifyDBCustomDisasterRecoverGroupAttributeRequest req)
        {
            return InternalRequestAsync<ModifyDBCustomDisasterRecoverGroupAttributeResponse>(req, "ModifyDBCustomDisasterRecoverGroupAttribute")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 该接口（ModifyDBCustomDisasterRecoverGroupTags）用于修改 DB Custom 置放群组绑定的标签。
        /// </summary>
        /// <param name="req"><see cref="ModifyDBCustomDisasterRecoverGroupTagsRequest"/></param>
        /// <returns><see cref="ModifyDBCustomDisasterRecoverGroupTagsResponse"/></returns>
        public Task<ModifyDBCustomDisasterRecoverGroupTagsResponse> ModifyDBCustomDisasterRecoverGroupTags(ModifyDBCustomDisasterRecoverGroupTagsRequest req)
        {
            return InternalRequestAsync<ModifyDBCustomDisasterRecoverGroupTagsResponse>(req, "ModifyDBCustomDisasterRecoverGroupTags");
        }

        /// <summary>
        /// 该接口（ModifyDBCustomDisasterRecoverGroupTags）用于修改 DB Custom 置放群组绑定的标签。
        /// </summary>
        /// <param name="req"><see cref="ModifyDBCustomDisasterRecoverGroupTagsRequest"/></param>
        /// <returns><see cref="ModifyDBCustomDisasterRecoverGroupTagsResponse"/></returns>
        public ModifyDBCustomDisasterRecoverGroupTagsResponse ModifyDBCustomDisasterRecoverGroupTagsSync(ModifyDBCustomDisasterRecoverGroupTagsRequest req)
        {
            return InternalRequestAsync<ModifyDBCustomDisasterRecoverGroupTagsResponse>(req, "ModifyDBCustomDisasterRecoverGroupTags")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 该接口（ModifyDBCustomNodeAttributes）用于修改 DB Custom 节点的属性。
        /// </summary>
        /// <param name="req"><see cref="ModifyDBCustomNodeAttributesRequest"/></param>
        /// <returns><see cref="ModifyDBCustomNodeAttributesResponse"/></returns>
        public Task<ModifyDBCustomNodeAttributesResponse> ModifyDBCustomNodeAttributes(ModifyDBCustomNodeAttributesRequest req)
        {
            return InternalRequestAsync<ModifyDBCustomNodeAttributesResponse>(req, "ModifyDBCustomNodeAttributes");
        }

        /// <summary>
        /// 该接口（ModifyDBCustomNodeAttributes）用于修改 DB Custom 节点的属性。
        /// </summary>
        /// <param name="req"><see cref="ModifyDBCustomNodeAttributesRequest"/></param>
        /// <returns><see cref="ModifyDBCustomNodeAttributesResponse"/></returns>
        public ModifyDBCustomNodeAttributesResponse ModifyDBCustomNodeAttributesSync(ModifyDBCustomNodeAttributesRequest req)
        {
            return InternalRequestAsync<ModifyDBCustomNodeAttributesResponse>(req, "ModifyDBCustomNodeAttributes")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 该接口（ModifyDBCustomNodeSecurityGroups）用于修改 DB Custom 节点安全组。
        /// </summary>
        /// <param name="req"><see cref="ModifyDBCustomNodeSecurityGroupsRequest"/></param>
        /// <returns><see cref="ModifyDBCustomNodeSecurityGroupsResponse"/></returns>
        public Task<ModifyDBCustomNodeSecurityGroupsResponse> ModifyDBCustomNodeSecurityGroups(ModifyDBCustomNodeSecurityGroupsRequest req)
        {
            return InternalRequestAsync<ModifyDBCustomNodeSecurityGroupsResponse>(req, "ModifyDBCustomNodeSecurityGroups");
        }

        /// <summary>
        /// 该接口（ModifyDBCustomNodeSecurityGroups）用于修改 DB Custom 节点安全组。
        /// </summary>
        /// <param name="req"><see cref="ModifyDBCustomNodeSecurityGroupsRequest"/></param>
        /// <returns><see cref="ModifyDBCustomNodeSecurityGroupsResponse"/></returns>
        public ModifyDBCustomNodeSecurityGroupsResponse ModifyDBCustomNodeSecurityGroupsSync(ModifyDBCustomNodeSecurityGroupsRequest req)
        {
            return InternalRequestAsync<ModifyDBCustomNodeSecurityGroupsResponse>(req, "ModifyDBCustomNodeSecurityGroups")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 该接口（ModifyDBCustomNodeTags）用于修改 DB Custom 节点绑定的标签。
        /// </summary>
        /// <param name="req"><see cref="ModifyDBCustomNodeTagsRequest"/></param>
        /// <returns><see cref="ModifyDBCustomNodeTagsResponse"/></returns>
        public Task<ModifyDBCustomNodeTagsResponse> ModifyDBCustomNodeTags(ModifyDBCustomNodeTagsRequest req)
        {
            return InternalRequestAsync<ModifyDBCustomNodeTagsResponse>(req, "ModifyDBCustomNodeTags");
        }

        /// <summary>
        /// 该接口（ModifyDBCustomNodeTags）用于修改 DB Custom 节点绑定的标签。
        /// </summary>
        /// <param name="req"><see cref="ModifyDBCustomNodeTagsRequest"/></param>
        /// <returns><see cref="ModifyDBCustomNodeTagsResponse"/></returns>
        public ModifyDBCustomNodeTagsResponse ModifyDBCustomNodeTagsSync(ModifyDBCustomNodeTagsRequest req)
        {
            return InternalRequestAsync<ModifyDBCustomNodeTagsResponse>(req, "ModifyDBCustomNodeTags")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 该接口（ModifyDBCustomNodeType）用于修改 DB Custom 节点配置。
        /// 修改节点配置过程中会重启节点。
        /// </summary>
        /// <param name="req"><see cref="ModifyDBCustomNodeTypeRequest"/></param>
        /// <returns><see cref="ModifyDBCustomNodeTypeResponse"/></returns>
        public Task<ModifyDBCustomNodeTypeResponse> ModifyDBCustomNodeType(ModifyDBCustomNodeTypeRequest req)
        {
            return InternalRequestAsync<ModifyDBCustomNodeTypeResponse>(req, "ModifyDBCustomNodeType");
        }

        /// <summary>
        /// 该接口（ModifyDBCustomNodeType）用于修改 DB Custom 节点配置。
        /// 修改节点配置过程中会重启节点。
        /// </summary>
        /// <param name="req"><see cref="ModifyDBCustomNodeTypeRequest"/></param>
        /// <returns><see cref="ModifyDBCustomNodeTypeResponse"/></returns>
        public ModifyDBCustomNodeTypeResponse ModifyDBCustomNodeTypeSync(ModifyDBCustomNodeTypeRequest req)
        {
            return InternalRequestAsync<ModifyDBCustomNodeTypeResponse>(req, "ModifyDBCustomNodeType")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 该接口（ModifyDBCustomNodesDisasterRecoverGroup）用于修改 DB Custom 节点的置放群组。
        /// </summary>
        /// <param name="req"><see cref="ModifyDBCustomNodesDisasterRecoverGroupRequest"/></param>
        /// <returns><see cref="ModifyDBCustomNodesDisasterRecoverGroupResponse"/></returns>
        public Task<ModifyDBCustomNodesDisasterRecoverGroupResponse> ModifyDBCustomNodesDisasterRecoverGroup(ModifyDBCustomNodesDisasterRecoverGroupRequest req)
        {
            return InternalRequestAsync<ModifyDBCustomNodesDisasterRecoverGroupResponse>(req, "ModifyDBCustomNodesDisasterRecoverGroup");
        }

        /// <summary>
        /// 该接口（ModifyDBCustomNodesDisasterRecoverGroup）用于修改 DB Custom 节点的置放群组。
        /// </summary>
        /// <param name="req"><see cref="ModifyDBCustomNodesDisasterRecoverGroupRequest"/></param>
        /// <returns><see cref="ModifyDBCustomNodesDisasterRecoverGroupResponse"/></returns>
        public ModifyDBCustomNodesDisasterRecoverGroupResponse ModifyDBCustomNodesDisasterRecoverGroupSync(ModifyDBCustomNodesDisasterRecoverGroupRequest req)
        {
            return InternalRequestAsync<ModifyDBCustomNodesDisasterRecoverGroupResponse>(req, "ModifyDBCustomNodesDisasterRecoverGroup")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口用于修改集群名称
        /// </summary>
        /// <param name="req"><see cref="ModifyInstanceNameRequest"/></param>
        /// <returns><see cref="ModifyInstanceNameResponse"/></returns>
        public Task<ModifyInstanceNameResponse> ModifyInstanceName(ModifyInstanceNameRequest req)
        {
            return InternalRequestAsync<ModifyInstanceNameResponse>(req, "ModifyInstanceName");
        }

        /// <summary>
        /// 本接口用于修改集群名称
        /// </summary>
        /// <param name="req"><see cref="ModifyInstanceNameRequest"/></param>
        /// <returns><see cref="ModifyInstanceNameResponse"/></returns>
        public ModifyInstanceNameResponse ModifyInstanceNameSync(ModifyInstanceNameRequest req)
        {
            return InternalRequestAsync<ModifyInstanceNameResponse>(req, "ModifyInstanceName")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 该接口（RebootDBCustomNodes）用于重启 DB Custom 节点。
        /// </summary>
        /// <param name="req"><see cref="RebootDBCustomNodesRequest"/></param>
        /// <returns><see cref="RebootDBCustomNodesResponse"/></returns>
        public Task<RebootDBCustomNodesResponse> RebootDBCustomNodes(RebootDBCustomNodesRequest req)
        {
            return InternalRequestAsync<RebootDBCustomNodesResponse>(req, "RebootDBCustomNodes");
        }

        /// <summary>
        /// 该接口（RebootDBCustomNodes）用于重启 DB Custom 节点。
        /// </summary>
        /// <param name="req"><see cref="RebootDBCustomNodesRequest"/></param>
        /// <returns><see cref="RebootDBCustomNodesResponse"/></returns>
        public RebootDBCustomNodesResponse RebootDBCustomNodesSync(RebootDBCustomNodesRequest req)
        {
            return InternalRequestAsync<RebootDBCustomNodesResponse>(req, "RebootDBCustomNodes")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 该接口（RemoveNodesFromDBCustomCluster）用于从 DB Custom 集群移出节点。
        /// </summary>
        /// <param name="req"><see cref="RemoveNodesFromDBCustomClusterRequest"/></param>
        /// <returns><see cref="RemoveNodesFromDBCustomClusterResponse"/></returns>
        public Task<RemoveNodesFromDBCustomClusterResponse> RemoveNodesFromDBCustomCluster(RemoveNodesFromDBCustomClusterRequest req)
        {
            return InternalRequestAsync<RemoveNodesFromDBCustomClusterResponse>(req, "RemoveNodesFromDBCustomCluster");
        }

        /// <summary>
        /// 该接口（RemoveNodesFromDBCustomCluster）用于从 DB Custom 集群移出节点。
        /// </summary>
        /// <param name="req"><see cref="RemoveNodesFromDBCustomClusterRequest"/></param>
        /// <returns><see cref="RemoveNodesFromDBCustomClusterResponse"/></returns>
        public RemoveNodesFromDBCustomClusterResponse RemoveNodesFromDBCustomClusterSync(RemoveNodesFromDBCustomClusterRequest req)
        {
            return InternalRequestAsync<RemoveNodesFromDBCustomClusterResponse>(req, "RemoveNodesFromDBCustomCluster")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 该接口（RenewDBCustomNode）用于给 DB Custom 节点续费，或者给已经隔离的实例解除隔离。
        /// </summary>
        /// <param name="req"><see cref="RenewDBCustomNodeRequest"/></param>
        /// <returns><see cref="RenewDBCustomNodeResponse"/></returns>
        public Task<RenewDBCustomNodeResponse> RenewDBCustomNode(RenewDBCustomNodeRequest req)
        {
            return InternalRequestAsync<RenewDBCustomNodeResponse>(req, "RenewDBCustomNode");
        }

        /// <summary>
        /// 该接口（RenewDBCustomNode）用于给 DB Custom 节点续费，或者给已经隔离的实例解除隔离。
        /// </summary>
        /// <param name="req"><see cref="RenewDBCustomNodeRequest"/></param>
        /// <returns><see cref="RenewDBCustomNodeResponse"/></returns>
        public RenewDBCustomNodeResponse RenewDBCustomNodeSync(RenewDBCustomNodeRequest req)
        {
            return InternalRequestAsync<RenewDBCustomNodeResponse>(req, "RenewDBCustomNode")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 该接口（ResetDBCustomNode）用于重装 DB Custom 节点的操作系统。
        /// </summary>
        /// <param name="req"><see cref="ResetDBCustomNodeRequest"/></param>
        /// <returns><see cref="ResetDBCustomNodeResponse"/></returns>
        public Task<ResetDBCustomNodeResponse> ResetDBCustomNode(ResetDBCustomNodeRequest req)
        {
            return InternalRequestAsync<ResetDBCustomNodeResponse>(req, "ResetDBCustomNode");
        }

        /// <summary>
        /// 该接口（ResetDBCustomNode）用于重装 DB Custom 节点的操作系统。
        /// </summary>
        /// <param name="req"><see cref="ResetDBCustomNodeRequest"/></param>
        /// <returns><see cref="ResetDBCustomNodeResponse"/></returns>
        public ResetDBCustomNodeResponse ResetDBCustomNodeSync(ResetDBCustomNodeRequest req)
        {
            return InternalRequestAsync<ResetDBCustomNodeResponse>(req, "ResetDBCustomNode")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 该接口（ResizeDBCustomNodeDisk）用于调整 DB Custom 节点磁盘容量。
        /// </summary>
        /// <param name="req"><see cref="ResizeDBCustomNodeDiskRequest"/></param>
        /// <returns><see cref="ResizeDBCustomNodeDiskResponse"/></returns>
        public Task<ResizeDBCustomNodeDiskResponse> ResizeDBCustomNodeDisk(ResizeDBCustomNodeDiskRequest req)
        {
            return InternalRequestAsync<ResizeDBCustomNodeDiskResponse>(req, "ResizeDBCustomNodeDisk");
        }

        /// <summary>
        /// 该接口（ResizeDBCustomNodeDisk）用于调整 DB Custom 节点磁盘容量。
        /// </summary>
        /// <param name="req"><see cref="ResizeDBCustomNodeDiskRequest"/></param>
        /// <returns><see cref="ResizeDBCustomNodeDiskResponse"/></returns>
        public ResizeDBCustomNodeDiskResponse ResizeDBCustomNodeDiskSync(ResizeDBCustomNodeDiskRequest req)
        {
            return InternalRequestAsync<ResizeDBCustomNodeDiskResponse>(req, "ResizeDBCustomNodeDisk")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 该接口（StartDBCustomNodes）用于开机 DB Custom 节点。
        /// </summary>
        /// <param name="req"><see cref="StartDBCustomNodesRequest"/></param>
        /// <returns><see cref="StartDBCustomNodesResponse"/></returns>
        public Task<StartDBCustomNodesResponse> StartDBCustomNodes(StartDBCustomNodesRequest req)
        {
            return InternalRequestAsync<StartDBCustomNodesResponse>(req, "StartDBCustomNodes");
        }

        /// <summary>
        /// 该接口（StartDBCustomNodes）用于开机 DB Custom 节点。
        /// </summary>
        /// <param name="req"><see cref="StartDBCustomNodesRequest"/></param>
        /// <returns><see cref="StartDBCustomNodesResponse"/></returns>
        public StartDBCustomNodesResponse StartDBCustomNodesSync(StartDBCustomNodesRequest req)
        {
            return InternalRequestAsync<StartDBCustomNodesResponse>(req, "StartDBCustomNodes")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 该接口（StopDBCustomNodes）用于关机 DB Custom 节点。
        /// </summary>
        /// <param name="req"><see cref="StopDBCustomNodesRequest"/></param>
        /// <returns><see cref="StopDBCustomNodesResponse"/></returns>
        public Task<StopDBCustomNodesResponse> StopDBCustomNodes(StopDBCustomNodesRequest req)
        {
            return InternalRequestAsync<StopDBCustomNodesResponse>(req, "StopDBCustomNodes");
        }

        /// <summary>
        /// 该接口（StopDBCustomNodes）用于关机 DB Custom 节点。
        /// </summary>
        /// <param name="req"><see cref="StopDBCustomNodesRequest"/></param>
        /// <returns><see cref="StopDBCustomNodesResponse"/></returns>
        public StopDBCustomNodesResponse StopDBCustomNodesSync(StopDBCustomNodesRequest req)
        {
            return InternalRequestAsync<StopDBCustomNodesResponse>(req, "StopDBCustomNodes")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

    }
}
