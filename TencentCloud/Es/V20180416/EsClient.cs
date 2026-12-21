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

namespace TencentCloud.Es.V20180416
{

   using System.Threading.Tasks;
   using TencentCloud.Es.V20180416.Models;

   public class EsClient : TencentCloud.Common.AbstractClient{

       private const string endpoint = "es.tencentcloudapi.com";
       private const string version = "2018-04-16";
       private const string sdkVersion = "SDK_NET_3.0.1557";

        /// <summary>
        /// Client constructor.
        /// </summary>
        /// <param name="credential">Credentials.</param>
        /// <param name="region">Region name, such as "ap-guangzhou".</param>
        public EsClient(TencentCloud.Common.Credential credential, string region)
            : this(credential, region, new TencentCloud.Common.Profile.ClientProfile { Language = TencentCloud.Common.Profile.Language.ZH_CN })
        {

        }

        /// <summary>
        /// Client Constructor.
        /// </summary>
        /// <param name="credential">Credentials.</param>
        /// <param name="region">Region name, such as "ap-guangzhou".</param>
        /// <param name="profile">Client profiles.</param>
        public EsClient(TencentCloud.Common.Credential credential, string region, TencentCloud.Common.Profile.ClientProfile profile)
            : base(endpoint, version, credential, region, profile)
        {
            SdkVersion = sdkVersion;
        }

        /// <summary>
        /// 检查cos迁移索引元数据
        /// </summary>
        /// <param name="req"><see cref="CheckMigrateIndexMetaDataRequest"/></param>
        /// <returns><see cref="CheckMigrateIndexMetaDataResponse"/></returns>
        public Task<CheckMigrateIndexMetaDataResponse> CheckMigrateIndexMetaData(CheckMigrateIndexMetaDataRequest req)
        {
            return InternalRequestAsync<CheckMigrateIndexMetaDataResponse>(req, "CheckMigrateIndexMetaData");
        }

        /// <summary>
        /// 检查cos迁移索引元数据
        /// </summary>
        /// <param name="req"><see cref="CheckMigrateIndexMetaDataRequest"/></param>
        /// <returns><see cref="CheckMigrateIndexMetaDataResponse"/></returns>
        public CheckMigrateIndexMetaDataResponse CheckMigrateIndexMetaDataSync(CheckMigrateIndexMetaDataRequest req)
        {
            return InternalRequestAsync<CheckMigrateIndexMetaDataResponse>(req, "CheckMigrateIndexMetaData")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 检查实例变配操作是否可以发起
        /// </summary>
        /// <param name="req"><see cref="CheckUpdateInstanceRequest"/></param>
        /// <returns><see cref="CheckUpdateInstanceResponse"/></returns>
        public Task<CheckUpdateInstanceResponse> CheckUpdateInstance(CheckUpdateInstanceRequest req)
        {
            return InternalRequestAsync<CheckUpdateInstanceResponse>(req, "CheckUpdateInstance");
        }

        /// <summary>
        /// 检查实例变配操作是否可以发起
        /// </summary>
        /// <param name="req"><see cref="CheckUpdateInstanceRequest"/></param>
        /// <returns><see cref="CheckUpdateInstanceResponse"/></returns>
        public CheckUpdateInstanceResponse CheckUpdateInstanceSync(CheckUpdateInstanceRequest req)
        {
            return InternalRequestAsync<CheckUpdateInstanceResponse>(req, "CheckUpdateInstance")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 新建自动备份快照策略
        /// </summary>
        /// <param name="req"><see cref="CreateAutoBackUpStrategyRequest"/></param>
        /// <returns><see cref="CreateAutoBackUpStrategyResponse"/></returns>
        public Task<CreateAutoBackUpStrategyResponse> CreateAutoBackUpStrategy(CreateAutoBackUpStrategyRequest req)
        {
            return InternalRequestAsync<CreateAutoBackUpStrategyResponse>(req, "CreateAutoBackUpStrategy");
        }

        /// <summary>
        /// 新建自动备份快照策略
        /// </summary>
        /// <param name="req"><see cref="CreateAutoBackUpStrategyRequest"/></param>
        /// <returns><see cref="CreateAutoBackUpStrategyResponse"/></returns>
        public CreateAutoBackUpStrategyResponse CreateAutoBackUpStrategySync(CreateAutoBackUpStrategyRequest req)
        {
            return InternalRequestAsync<CreateAutoBackUpStrategyResponse>(req, "CreateAutoBackUpStrategy")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 集群快照手动创建
        /// </summary>
        /// <param name="req"><see cref="CreateClusterSnapshotRequest"/></param>
        /// <returns><see cref="CreateClusterSnapshotResponse"/></returns>
        public Task<CreateClusterSnapshotResponse> CreateClusterSnapshot(CreateClusterSnapshotRequest req)
        {
            return InternalRequestAsync<CreateClusterSnapshotResponse>(req, "CreateClusterSnapshot");
        }

        /// <summary>
        /// 集群快照手动创建
        /// </summary>
        /// <param name="req"><see cref="CreateClusterSnapshotRequest"/></param>
        /// <returns><see cref="CreateClusterSnapshotResponse"/></returns>
        public CreateClusterSnapshotResponse CreateClusterSnapshotSync(CreateClusterSnapshotRequest req)
        {
            return InternalRequestAsync<CreateClusterSnapshotResponse>(req, "CreateClusterSnapshot")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 用于创建Beats采集器
        /// </summary>
        /// <param name="req"><see cref="CreateCollectorRequest"/></param>
        /// <returns><see cref="CreateCollectorResponse"/></returns>
        public Task<CreateCollectorResponse> CreateCollector(CreateCollectorRequest req)
        {
            return InternalRequestAsync<CreateCollectorResponse>(req, "CreateCollector");
        }

        /// <summary>
        /// 用于创建Beats采集器
        /// </summary>
        /// <param name="req"><see cref="CreateCollectorRequest"/></param>
        /// <returns><see cref="CreateCollectorResponse"/></returns>
        public CreateCollectorResponse CreateCollectorSync(CreateCollectorRequest req)
        {
            return InternalRequestAsync<CreateCollectorResponse>(req, "CreateCollector")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// cos迁移流程
        /// </summary>
        /// <param name="req"><see cref="CreateCosMigrateToServerlessInstanceRequest"/></param>
        /// <returns><see cref="CreateCosMigrateToServerlessInstanceResponse"/></returns>
        public Task<CreateCosMigrateToServerlessInstanceResponse> CreateCosMigrateToServerlessInstance(CreateCosMigrateToServerlessInstanceRequest req)
        {
            return InternalRequestAsync<CreateCosMigrateToServerlessInstanceResponse>(req, "CreateCosMigrateToServerlessInstance");
        }

        /// <summary>
        /// cos迁移流程
        /// </summary>
        /// <param name="req"><see cref="CreateCosMigrateToServerlessInstanceRequest"/></param>
        /// <returns><see cref="CreateCosMigrateToServerlessInstanceResponse"/></returns>
        public CreateCosMigrateToServerlessInstanceResponse CreateCosMigrateToServerlessInstanceSync(CreateCosMigrateToServerlessInstanceRequest req)
        {
            return InternalRequestAsync<CreateCosMigrateToServerlessInstanceResponse>(req, "CreateCosMigrateToServerlessInstance")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建索引
        /// </summary>
        /// <param name="req"><see cref="CreateIndexRequest"/></param>
        /// <returns><see cref="CreateIndexResponse"/></returns>
        public Task<CreateIndexResponse> CreateIndex(CreateIndexRequest req)
        {
            return InternalRequestAsync<CreateIndexResponse>(req, "CreateIndex");
        }

        /// <summary>
        /// 创建索引
        /// </summary>
        /// <param name="req"><see cref="CreateIndexRequest"/></param>
        /// <returns><see cref="CreateIndexResponse"/></returns>
        public CreateIndexResponse CreateIndexSync(CreateIndexRequest req)
        {
            return InternalRequestAsync<CreateIndexResponse>(req, "CreateIndex")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建指定规格的ES集群实例
        /// </summary>
        /// <param name="req"><see cref="CreateInstanceRequest"/></param>
        /// <returns><see cref="CreateInstanceResponse"/></returns>
        public Task<CreateInstanceResponse> CreateInstance(CreateInstanceRequest req)
        {
            return InternalRequestAsync<CreateInstanceResponse>(req, "CreateInstance");
        }

        /// <summary>
        /// 创建指定规格的ES集群实例
        /// </summary>
        /// <param name="req"><see cref="CreateInstanceRequest"/></param>
        /// <returns><see cref="CreateInstanceResponse"/></returns>
        public CreateInstanceResponse CreateInstanceSync(CreateInstanceRequest req)
        {
            return InternalRequestAsync<CreateInstanceResponse>(req, "CreateInstance")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 用于创建Logstash实例
        /// </summary>
        /// <param name="req"><see cref="CreateLogstashInstanceRequest"/></param>
        /// <returns><see cref="CreateLogstashInstanceResponse"/></returns>
        public Task<CreateLogstashInstanceResponse> CreateLogstashInstance(CreateLogstashInstanceRequest req)
        {
            return InternalRequestAsync<CreateLogstashInstanceResponse>(req, "CreateLogstashInstance");
        }

        /// <summary>
        /// 用于创建Logstash实例
        /// </summary>
        /// <param name="req"><see cref="CreateLogstashInstanceRequest"/></param>
        /// <returns><see cref="CreateLogstashInstanceResponse"/></returns>
        public CreateLogstashInstanceResponse CreateLogstashInstanceSync(CreateLogstashInstanceRequest req)
        {
            return InternalRequestAsync<CreateLogstashInstanceResponse>(req, "CreateLogstashInstance")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建Serverless索引
        /// </summary>
        /// <param name="req"><see cref="CreateServerlessInstanceRequest"/></param>
        /// <returns><see cref="CreateServerlessInstanceResponse"/></returns>
        public Task<CreateServerlessInstanceResponse> CreateServerlessInstance(CreateServerlessInstanceRequest req)
        {
            return InternalRequestAsync<CreateServerlessInstanceResponse>(req, "CreateServerlessInstance");
        }

        /// <summary>
        /// 创建Serverless索引
        /// </summary>
        /// <param name="req"><see cref="CreateServerlessInstanceRequest"/></param>
        /// <returns><see cref="CreateServerlessInstanceResponse"/></returns>
        public CreateServerlessInstanceResponse CreateServerlessInstanceSync(CreateServerlessInstanceRequest req)
        {
            return InternalRequestAsync<CreateServerlessInstanceResponse>(req, "CreateServerlessInstance")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建Serverless空间子用户
        /// </summary>
        /// <param name="req"><see cref="CreateServerlessSpaceUserRequest"/></param>
        /// <returns><see cref="CreateServerlessSpaceUserResponse"/></returns>
        public Task<CreateServerlessSpaceUserResponse> CreateServerlessSpaceUser(CreateServerlessSpaceUserRequest req)
        {
            return InternalRequestAsync<CreateServerlessSpaceUserResponse>(req, "CreateServerlessSpaceUser");
        }

        /// <summary>
        /// 创建Serverless空间子用户
        /// </summary>
        /// <param name="req"><see cref="CreateServerlessSpaceUserRequest"/></param>
        /// <returns><see cref="CreateServerlessSpaceUserResponse"/></returns>
        public CreateServerlessSpaceUserResponse CreateServerlessSpaceUserSync(CreateServerlessSpaceUserRequest req)
        {
            return InternalRequestAsync<CreateServerlessSpaceUserResponse>(req, "CreateServerlessSpaceUser")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建Serverless索引空间
        /// </summary>
        /// <param name="req"><see cref="CreateServerlessSpaceV2Request"/></param>
        /// <returns><see cref="CreateServerlessSpaceV2Response"/></returns>
        public Task<CreateServerlessSpaceV2Response> CreateServerlessSpaceV2(CreateServerlessSpaceV2Request req)
        {
            return InternalRequestAsync<CreateServerlessSpaceV2Response>(req, "CreateServerlessSpaceV2");
        }

        /// <summary>
        /// 创建Serverless索引空间
        /// </summary>
        /// <param name="req"><see cref="CreateServerlessSpaceV2Request"/></param>
        /// <returns><see cref="CreateServerlessSpaceV2Response"/></returns>
        public CreateServerlessSpaceV2Response CreateServerlessSpaceV2Sync(CreateServerlessSpaceV2Request req)
        {
            return InternalRequestAsync<CreateServerlessSpaceV2Response>(req, "CreateServerlessSpaceV2")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除自动备份快照策略
        /// </summary>
        /// <param name="req"><see cref="DeleteAutoBackUpStrategyRequest"/></param>
        /// <returns><see cref="DeleteAutoBackUpStrategyResponse"/></returns>
        public Task<DeleteAutoBackUpStrategyResponse> DeleteAutoBackUpStrategy(DeleteAutoBackUpStrategyRequest req)
        {
            return InternalRequestAsync<DeleteAutoBackUpStrategyResponse>(req, "DeleteAutoBackUpStrategy");
        }

        /// <summary>
        /// 删除自动备份快照策略
        /// </summary>
        /// <param name="req"><see cref="DeleteAutoBackUpStrategyRequest"/></param>
        /// <returns><see cref="DeleteAutoBackUpStrategyResponse"/></returns>
        public DeleteAutoBackUpStrategyResponse DeleteAutoBackUpStrategySync(DeleteAutoBackUpStrategyRequest req)
        {
            return InternalRequestAsync<DeleteAutoBackUpStrategyResponse>(req, "DeleteAutoBackUpStrategy")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除快照仓库里备份的快照
        /// </summary>
        /// <param name="req"><see cref="DeleteClusterSnapshotRequest"/></param>
        /// <returns><see cref="DeleteClusterSnapshotResponse"/></returns>
        public Task<DeleteClusterSnapshotResponse> DeleteClusterSnapshot(DeleteClusterSnapshotRequest req)
        {
            return InternalRequestAsync<DeleteClusterSnapshotResponse>(req, "DeleteClusterSnapshot");
        }

        /// <summary>
        /// 删除快照仓库里备份的快照
        /// </summary>
        /// <param name="req"><see cref="DeleteClusterSnapshotRequest"/></param>
        /// <returns><see cref="DeleteClusterSnapshotResponse"/></returns>
        public DeleteClusterSnapshotResponse DeleteClusterSnapshotSync(DeleteClusterSnapshotRequest req)
        {
            return InternalRequestAsync<DeleteClusterSnapshotResponse>(req, "DeleteClusterSnapshot")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除索引
        /// </summary>
        /// <param name="req"><see cref="DeleteIndexRequest"/></param>
        /// <returns><see cref="DeleteIndexResponse"/></returns>
        public Task<DeleteIndexResponse> DeleteIndex(DeleteIndexRequest req)
        {
            return InternalRequestAsync<DeleteIndexResponse>(req, "DeleteIndex");
        }

        /// <summary>
        /// 删除索引
        /// </summary>
        /// <param name="req"><see cref="DeleteIndexRequest"/></param>
        /// <returns><see cref="DeleteIndexResponse"/></returns>
        public DeleteIndexResponse DeleteIndexSync(DeleteIndexRequest req)
        {
            return InternalRequestAsync<DeleteIndexResponse>(req, "DeleteIndex")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 销毁集群实例
        /// </summary>
        /// <param name="req"><see cref="DeleteInstanceRequest"/></param>
        /// <returns><see cref="DeleteInstanceResponse"/></returns>
        public Task<DeleteInstanceResponse> DeleteInstance(DeleteInstanceRequest req)
        {
            return InternalRequestAsync<DeleteInstanceResponse>(req, "DeleteInstance");
        }

        /// <summary>
        /// 销毁集群实例
        /// </summary>
        /// <param name="req"><see cref="DeleteInstanceRequest"/></param>
        /// <returns><see cref="DeleteInstanceResponse"/></returns>
        public DeleteInstanceResponse DeleteInstanceSync(DeleteInstanceRequest req)
        {
            return InternalRequestAsync<DeleteInstanceResponse>(req, "DeleteInstance")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 用于删除Logstash实例
        /// </summary>
        /// <param name="req"><see cref="DeleteLogstashInstanceRequest"/></param>
        /// <returns><see cref="DeleteLogstashInstanceResponse"/></returns>
        public Task<DeleteLogstashInstanceResponse> DeleteLogstashInstance(DeleteLogstashInstanceRequest req)
        {
            return InternalRequestAsync<DeleteLogstashInstanceResponse>(req, "DeleteLogstashInstance");
        }

        /// <summary>
        /// 用于删除Logstash实例
        /// </summary>
        /// <param name="req"><see cref="DeleteLogstashInstanceRequest"/></param>
        /// <returns><see cref="DeleteLogstashInstanceResponse"/></returns>
        public DeleteLogstashInstanceResponse DeleteLogstashInstanceSync(DeleteLogstashInstanceRequest req)
        {
            return InternalRequestAsync<DeleteLogstashInstanceResponse>(req, "DeleteLogstashInstance")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 用于批量删除Logstash管道
        /// </summary>
        /// <param name="req"><see cref="DeleteLogstashPipelinesRequest"/></param>
        /// <returns><see cref="DeleteLogstashPipelinesResponse"/></returns>
        public Task<DeleteLogstashPipelinesResponse> DeleteLogstashPipelines(DeleteLogstashPipelinesRequest req)
        {
            return InternalRequestAsync<DeleteLogstashPipelinesResponse>(req, "DeleteLogstashPipelines");
        }

        /// <summary>
        /// 用于批量删除Logstash管道
        /// </summary>
        /// <param name="req"><see cref="DeleteLogstashPipelinesRequest"/></param>
        /// <returns><see cref="DeleteLogstashPipelinesResponse"/></returns>
        public DeleteLogstashPipelinesResponse DeleteLogstashPipelinesSync(DeleteLogstashPipelinesRequest req)
        {
            return InternalRequestAsync<DeleteLogstashPipelinesResponse>(req, "DeleteLogstashPipelines")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除Serverless索引
        /// </summary>
        /// <param name="req"><see cref="DeleteServerlessInstanceRequest"/></param>
        /// <returns><see cref="DeleteServerlessInstanceResponse"/></returns>
        public Task<DeleteServerlessInstanceResponse> DeleteServerlessInstance(DeleteServerlessInstanceRequest req)
        {
            return InternalRequestAsync<DeleteServerlessInstanceResponse>(req, "DeleteServerlessInstance");
        }

        /// <summary>
        /// 删除Serverless索引
        /// </summary>
        /// <param name="req"><see cref="DeleteServerlessInstanceRequest"/></param>
        /// <returns><see cref="DeleteServerlessInstanceResponse"/></returns>
        public DeleteServerlessInstanceResponse DeleteServerlessInstanceSync(DeleteServerlessInstanceRequest req)
        {
            return InternalRequestAsync<DeleteServerlessInstanceResponse>(req, "DeleteServerlessInstance")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除Serverless空间子用户
        /// </summary>
        /// <param name="req"><see cref="DeleteServerlessSpaceUserRequest"/></param>
        /// <returns><see cref="DeleteServerlessSpaceUserResponse"/></returns>
        public Task<DeleteServerlessSpaceUserResponse> DeleteServerlessSpaceUser(DeleteServerlessSpaceUserRequest req)
        {
            return InternalRequestAsync<DeleteServerlessSpaceUserResponse>(req, "DeleteServerlessSpaceUser");
        }

        /// <summary>
        /// 删除Serverless空间子用户
        /// </summary>
        /// <param name="req"><see cref="DeleteServerlessSpaceUserRequest"/></param>
        /// <returns><see cref="DeleteServerlessSpaceUserResponse"/></returns>
        public DeleteServerlessSpaceUserResponse DeleteServerlessSpaceUserSync(DeleteServerlessSpaceUserRequest req)
        {
            return InternalRequestAsync<DeleteServerlessSpaceUserResponse>(req, "DeleteServerlessSpaceUser")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取自动备份快照策略信息
        /// </summary>
        /// <param name="req"><see cref="DescribeAutoBackUpStrategyRequest"/></param>
        /// <returns><see cref="DescribeAutoBackUpStrategyResponse"/></returns>
        public Task<DescribeAutoBackUpStrategyResponse> DescribeAutoBackUpStrategy(DescribeAutoBackUpStrategyRequest req)
        {
            return InternalRequestAsync<DescribeAutoBackUpStrategyResponse>(req, "DescribeAutoBackUpStrategy");
        }

        /// <summary>
        /// 获取自动备份快照策略信息
        /// </summary>
        /// <param name="req"><see cref="DescribeAutoBackUpStrategyRequest"/></param>
        /// <returns><see cref="DescribeAutoBackUpStrategyResponse"/></returns>
        public DescribeAutoBackUpStrategyResponse DescribeAutoBackUpStrategySync(DescribeAutoBackUpStrategyRequest req)
        {
            return InternalRequestAsync<DescribeAutoBackUpStrategyResponse>(req, "DescribeAutoBackUpStrategy")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取自动扩盘参数
        /// </summary>
        /// <param name="req"><see cref="DescribeAutoScaleDiskInfoRequest"/></param>
        /// <returns><see cref="DescribeAutoScaleDiskInfoResponse"/></returns>
        public Task<DescribeAutoScaleDiskInfoResponse> DescribeAutoScaleDiskInfo(DescribeAutoScaleDiskInfoRequest req)
        {
            return InternalRequestAsync<DescribeAutoScaleDiskInfoResponse>(req, "DescribeAutoScaleDiskInfo");
        }

        /// <summary>
        /// 获取自动扩盘参数
        /// </summary>
        /// <param name="req"><see cref="DescribeAutoScaleDiskInfoRequest"/></param>
        /// <returns><see cref="DescribeAutoScaleDiskInfoResponse"/></returns>
        public DescribeAutoScaleDiskInfoResponse DescribeAutoScaleDiskInfoSync(DescribeAutoScaleDiskInfoRequest req)
        {
            return InternalRequestAsync<DescribeAutoScaleDiskInfoResponse>(req, "DescribeAutoScaleDiskInfo")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取集群节点磁盘大小上下限
        /// </summary>
        /// <param name="req"><see cref="DescribeClusterDiskRangeRequest"/></param>
        /// <returns><see cref="DescribeClusterDiskRangeResponse"/></returns>
        public Task<DescribeClusterDiskRangeResponse> DescribeClusterDiskRange(DescribeClusterDiskRangeRequest req)
        {
            return InternalRequestAsync<DescribeClusterDiskRangeResponse>(req, "DescribeClusterDiskRange");
        }

        /// <summary>
        /// 获取集群节点磁盘大小上下限
        /// </summary>
        /// <param name="req"><see cref="DescribeClusterDiskRangeRequest"/></param>
        /// <returns><see cref="DescribeClusterDiskRangeResponse"/></returns>
        public DescribeClusterDiskRangeResponse DescribeClusterDiskRangeSync(DescribeClusterDiskRangeRequest req)
        {
            return InternalRequestAsync<DescribeClusterDiskRangeResponse>(req, "DescribeClusterDiskRange")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取快照备份列表
        /// </summary>
        /// <param name="req"><see cref="DescribeClusterSnapshotRequest"/></param>
        /// <returns><see cref="DescribeClusterSnapshotResponse"/></returns>
        public Task<DescribeClusterSnapshotResponse> DescribeClusterSnapshot(DescribeClusterSnapshotRequest req)
        {
            return InternalRequestAsync<DescribeClusterSnapshotResponse>(req, "DescribeClusterSnapshot");
        }

        /// <summary>
        /// 获取快照备份列表
        /// </summary>
        /// <param name="req"><see cref="DescribeClusterSnapshotRequest"/></param>
        /// <returns><see cref="DescribeClusterSnapshotResponse"/></returns>
        public DescribeClusterSnapshotResponse DescribeClusterSnapshotSync(DescribeClusterSnapshotRequest req)
        {
            return InternalRequestAsync<DescribeClusterSnapshotResponse>(req, "DescribeClusterSnapshot")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取集群自动备份策略概览
        /// </summary>
        /// <param name="req"><see cref="DescribeCosBackupStrategyViewsRequest"/></param>
        /// <returns><see cref="DescribeCosBackupStrategyViewsResponse"/></returns>
        public Task<DescribeCosBackupStrategyViewsResponse> DescribeCosBackupStrategyViews(DescribeCosBackupStrategyViewsRequest req)
        {
            return InternalRequestAsync<DescribeCosBackupStrategyViewsResponse>(req, "DescribeCosBackupStrategyViews");
        }

        /// <summary>
        /// 获取集群自动备份策略概览
        /// </summary>
        /// <param name="req"><see cref="DescribeCosBackupStrategyViewsRequest"/></param>
        /// <returns><see cref="DescribeCosBackupStrategyViewsResponse"/></returns>
        public DescribeCosBackupStrategyViewsResponse DescribeCosBackupStrategyViewsSync(DescribeCosBackupStrategyViewsRequest req)
        {
            return InternalRequestAsync<DescribeCosBackupStrategyViewsResponse>(req, "DescribeCosBackupStrategyViews")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询智能运维诊断结果报告
        /// </summary>
        /// <param name="req"><see cref="DescribeDiagnoseRequest"/></param>
        /// <returns><see cref="DescribeDiagnoseResponse"/></returns>
        public Task<DescribeDiagnoseResponse> DescribeDiagnose(DescribeDiagnoseRequest req)
        {
            return InternalRequestAsync<DescribeDiagnoseResponse>(req, "DescribeDiagnose");
        }

        /// <summary>
        /// 查询智能运维诊断结果报告
        /// </summary>
        /// <param name="req"><see cref="DescribeDiagnoseRequest"/></param>
        /// <returns><see cref="DescribeDiagnoseResponse"/></returns>
        public DescribeDiagnoseResponse DescribeDiagnoseSync(DescribeDiagnoseRequest req)
        {
            return InternalRequestAsync<DescribeDiagnoseResponse>(req, "DescribeDiagnose")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询事件中心列表
        /// </summary>
        /// <param name="req"><see cref="DescribeEsInstanceEventListsRequest"/></param>
        /// <returns><see cref="DescribeEsInstanceEventListsResponse"/></returns>
        public Task<DescribeEsInstanceEventListsResponse> DescribeEsInstanceEventLists(DescribeEsInstanceEventListsRequest req)
        {
            return InternalRequestAsync<DescribeEsInstanceEventListsResponse>(req, "DescribeEsInstanceEventLists");
        }

        /// <summary>
        /// 查询事件中心列表
        /// </summary>
        /// <param name="req"><see cref="DescribeEsInstanceEventListsRequest"/></param>
        /// <returns><see cref="DescribeEsInstanceEventListsResponse"/></returns>
        public DescribeEsInstanceEventListsResponse DescribeEsInstanceEventListsSync(DescribeEsInstanceEventListsRequest req)
        {
            return InternalRequestAsync<DescribeEsInstanceEventListsResponse>(req, "DescribeEsInstanceEventLists")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询事件详情
        /// </summary>
        /// <param name="req"><see cref="DescribeEventDataDetailRequest"/></param>
        /// <returns><see cref="DescribeEventDataDetailResponse"/></returns>
        public Task<DescribeEventDataDetailResponse> DescribeEventDataDetail(DescribeEventDataDetailRequest req)
        {
            return InternalRequestAsync<DescribeEventDataDetailResponse>(req, "DescribeEventDataDetail");
        }

        /// <summary>
        /// 查询事件详情
        /// </summary>
        /// <param name="req"><see cref="DescribeEventDataDetailRequest"/></param>
        /// <returns><see cref="DescribeEventDataDetailResponse"/></returns>
        public DescribeEventDataDetailResponse DescribeEventDataDetailSync(DescribeEventDataDetailRequest req)
        {
            return InternalRequestAsync<DescribeEventDataDetailResponse>(req, "DescribeEventDataDetail")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询事件类型列表
        /// </summary>
        /// <param name="req"><see cref="DescribeEventInfoListRequest"/></param>
        /// <returns><see cref="DescribeEventInfoListResponse"/></returns>
        public Task<DescribeEventInfoListResponse> DescribeEventInfoList(DescribeEventInfoListRequest req)
        {
            return InternalRequestAsync<DescribeEventInfoListResponse>(req, "DescribeEventInfoList");
        }

        /// <summary>
        /// 查询事件类型列表
        /// </summary>
        /// <param name="req"><see cref="DescribeEventInfoListRequest"/></param>
        /// <returns><see cref="DescribeEventInfoListResponse"/></returns>
        public DescribeEventInfoListResponse DescribeEventInfoListSync(DescribeEventInfoListRequest req)
        {
            return InternalRequestAsync<DescribeEventInfoListResponse>(req, "DescribeEventInfoList")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询新增的forcemerge任务列表
        /// </summary>
        /// <param name="req"><see cref="DescribeForceMergeTaskRequest"/></param>
        /// <returns><see cref="DescribeForceMergeTaskResponse"/></returns>
        public Task<DescribeForceMergeTaskResponse> DescribeForceMergeTask(DescribeForceMergeTaskRequest req)
        {
            return InternalRequestAsync<DescribeForceMergeTaskResponse>(req, "DescribeForceMergeTask");
        }

        /// <summary>
        /// 查询新增的forcemerge任务列表
        /// </summary>
        /// <param name="req"><see cref="DescribeForceMergeTaskRequest"/></param>
        /// <returns><see cref="DescribeForceMergeTaskResponse"/></returns>
        public DescribeForceMergeTaskResponse DescribeForceMergeTaskSync(DescribeForceMergeTaskRequest req)
        {
            return InternalRequestAsync<DescribeForceMergeTaskResponse>(req, "DescribeForceMergeTask")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取索引列表
        /// </summary>
        /// <param name="req"><see cref="DescribeIndexListRequest"/></param>
        /// <returns><see cref="DescribeIndexListResponse"/></returns>
        public Task<DescribeIndexListResponse> DescribeIndexList(DescribeIndexListRequest req)
        {
            return InternalRequestAsync<DescribeIndexListResponse>(req, "DescribeIndexList");
        }

        /// <summary>
        /// 获取索引列表
        /// </summary>
        /// <param name="req"><see cref="DescribeIndexListRequest"/></param>
        /// <returns><see cref="DescribeIndexListResponse"/></returns>
        public DescribeIndexListResponse DescribeIndexListSync(DescribeIndexListRequest req)
        {
            return InternalRequestAsync<DescribeIndexListResponse>(req, "DescribeIndexList")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取索引元数据
        /// </summary>
        /// <param name="req"><see cref="DescribeIndexMetaRequest"/></param>
        /// <returns><see cref="DescribeIndexMetaResponse"/></returns>
        public Task<DescribeIndexMetaResponse> DescribeIndexMeta(DescribeIndexMetaRequest req)
        {
            return InternalRequestAsync<DescribeIndexMetaResponse>(req, "DescribeIndexMeta");
        }

        /// <summary>
        /// 获取索引元数据
        /// </summary>
        /// <param name="req"><see cref="DescribeIndexMetaRequest"/></param>
        /// <returns><see cref="DescribeIndexMetaResponse"/></returns>
        public DescribeIndexMetaResponse DescribeIndexMetaSync(DescribeIndexMetaRequest req)
        {
            return InternalRequestAsync<DescribeIndexMetaResponse>(req, "DescribeIndexMeta")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询用户该地域下符合条件的ES集群的日志
        /// </summary>
        /// <param name="req"><see cref="DescribeInstanceLogsRequest"/></param>
        /// <returns><see cref="DescribeInstanceLogsResponse"/></returns>
        public Task<DescribeInstanceLogsResponse> DescribeInstanceLogs(DescribeInstanceLogsRequest req)
        {
            return InternalRequestAsync<DescribeInstanceLogsResponse>(req, "DescribeInstanceLogs");
        }

        /// <summary>
        /// 查询用户该地域下符合条件的ES集群的日志
        /// </summary>
        /// <param name="req"><see cref="DescribeInstanceLogsRequest"/></param>
        /// <returns><see cref="DescribeInstanceLogsResponse"/></returns>
        public DescribeInstanceLogsResponse DescribeInstanceLogsSync(DescribeInstanceLogsRequest req)
        {
            return InternalRequestAsync<DescribeInstanceLogsResponse>(req, "DescribeInstanceLogs")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询实例指定条件下的操作记录
        /// </summary>
        /// <param name="req"><see cref="DescribeInstanceOperationsRequest"/></param>
        /// <returns><see cref="DescribeInstanceOperationsResponse"/></returns>
        public Task<DescribeInstanceOperationsResponse> DescribeInstanceOperations(DescribeInstanceOperationsRequest req)
        {
            return InternalRequestAsync<DescribeInstanceOperationsResponse>(req, "DescribeInstanceOperations");
        }

        /// <summary>
        /// 查询实例指定条件下的操作记录
        /// </summary>
        /// <param name="req"><see cref="DescribeInstanceOperationsRequest"/></param>
        /// <returns><see cref="DescribeInstanceOperationsResponse"/></returns>
        public DescribeInstanceOperationsResponse DescribeInstanceOperationsSync(DescribeInstanceOperationsRequest req)
        {
            return InternalRequestAsync<DescribeInstanceOperationsResponse>(req, "DescribeInstanceOperations")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询实例插件列表
        /// </summary>
        /// <param name="req"><see cref="DescribeInstancePluginListRequest"/></param>
        /// <returns><see cref="DescribeInstancePluginListResponse"/></returns>
        public Task<DescribeInstancePluginListResponse> DescribeInstancePluginList(DescribeInstancePluginListRequest req)
        {
            return InternalRequestAsync<DescribeInstancePluginListResponse>(req, "DescribeInstancePluginList");
        }

        /// <summary>
        /// 查询实例插件列表
        /// </summary>
        /// <param name="req"><see cref="DescribeInstancePluginListRequest"/></param>
        /// <returns><see cref="DescribeInstancePluginListResponse"/></returns>
        public DescribeInstancePluginListResponse DescribeInstancePluginListSync(DescribeInstancePluginListRequest req)
        {
            return InternalRequestAsync<DescribeInstancePluginListResponse>(req, "DescribeInstancePluginList")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询用户该地域下符合条件的所有实例
        /// </summary>
        /// <param name="req"><see cref="DescribeInstancesRequest"/></param>
        /// <returns><see cref="DescribeInstancesResponse"/></returns>
        public Task<DescribeInstancesResponse> DescribeInstances(DescribeInstancesRequest req)
        {
            return InternalRequestAsync<DescribeInstancesResponse>(req, "DescribeInstances");
        }

        /// <summary>
        /// 查询用户该地域下符合条件的所有实例
        /// </summary>
        /// <param name="req"><see cref="DescribeInstancesRequest"/></param>
        /// <returns><see cref="DescribeInstancesResponse"/></returns>
        public DescribeInstancesResponse DescribeInstancesSync(DescribeInstancesRequest req)
        {
            return InternalRequestAsync<DescribeInstancesResponse>(req, "DescribeInstances")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询用户该地域下符合条件的Logstash实例的日志
        /// </summary>
        /// <param name="req"><see cref="DescribeLogstashInstanceLogsRequest"/></param>
        /// <returns><see cref="DescribeLogstashInstanceLogsResponse"/></returns>
        public Task<DescribeLogstashInstanceLogsResponse> DescribeLogstashInstanceLogs(DescribeLogstashInstanceLogsRequest req)
        {
            return InternalRequestAsync<DescribeLogstashInstanceLogsResponse>(req, "DescribeLogstashInstanceLogs");
        }

        /// <summary>
        /// 查询用户该地域下符合条件的Logstash实例的日志
        /// </summary>
        /// <param name="req"><see cref="DescribeLogstashInstanceLogsRequest"/></param>
        /// <returns><see cref="DescribeLogstashInstanceLogsResponse"/></returns>
        public DescribeLogstashInstanceLogsResponse DescribeLogstashInstanceLogsSync(DescribeLogstashInstanceLogsRequest req)
        {
            return InternalRequestAsync<DescribeLogstashInstanceLogsResponse>(req, "DescribeLogstashInstanceLogs")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询实例指定条件下的操作记录
        /// </summary>
        /// <param name="req"><see cref="DescribeLogstashInstanceOperationsRequest"/></param>
        /// <returns><see cref="DescribeLogstashInstanceOperationsResponse"/></returns>
        public Task<DescribeLogstashInstanceOperationsResponse> DescribeLogstashInstanceOperations(DescribeLogstashInstanceOperationsRequest req)
        {
            return InternalRequestAsync<DescribeLogstashInstanceOperationsResponse>(req, "DescribeLogstashInstanceOperations");
        }

        /// <summary>
        /// 查询实例指定条件下的操作记录
        /// </summary>
        /// <param name="req"><see cref="DescribeLogstashInstanceOperationsRequest"/></param>
        /// <returns><see cref="DescribeLogstashInstanceOperationsResponse"/></returns>
        public DescribeLogstashInstanceOperationsResponse DescribeLogstashInstanceOperationsSync(DescribeLogstashInstanceOperationsRequest req)
        {
            return InternalRequestAsync<DescribeLogstashInstanceOperationsResponse>(req, "DescribeLogstashInstanceOperations")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询用户该地域下符合条件的所有Logstash实例
        /// </summary>
        /// <param name="req"><see cref="DescribeLogstashInstancesRequest"/></param>
        /// <returns><see cref="DescribeLogstashInstancesResponse"/></returns>
        public Task<DescribeLogstashInstancesResponse> DescribeLogstashInstances(DescribeLogstashInstancesRequest req)
        {
            return InternalRequestAsync<DescribeLogstashInstancesResponse>(req, "DescribeLogstashInstances");
        }

        /// <summary>
        /// 查询用户该地域下符合条件的所有Logstash实例
        /// </summary>
        /// <param name="req"><see cref="DescribeLogstashInstancesRequest"/></param>
        /// <returns><see cref="DescribeLogstashInstancesResponse"/></returns>
        public DescribeLogstashInstancesResponse DescribeLogstashInstancesSync(DescribeLogstashInstancesRequest req)
        {
            return InternalRequestAsync<DescribeLogstashInstancesResponse>(req, "DescribeLogstashInstances")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 用于获取Logstash实例管道列表
        /// </summary>
        /// <param name="req"><see cref="DescribeLogstashPipelinesRequest"/></param>
        /// <returns><see cref="DescribeLogstashPipelinesResponse"/></returns>
        public Task<DescribeLogstashPipelinesResponse> DescribeLogstashPipelines(DescribeLogstashPipelinesRequest req)
        {
            return InternalRequestAsync<DescribeLogstashPipelinesResponse>(req, "DescribeLogstashPipelines");
        }

        /// <summary>
        /// 用于获取Logstash实例管道列表
        /// </summary>
        /// <param name="req"><see cref="DescribeLogstashPipelinesRequest"/></param>
        /// <returns><see cref="DescribeLogstashPipelinesResponse"/></returns>
        public DescribeLogstashPipelinesResponse DescribeLogstashPipelinesSync(DescribeLogstashPipelinesRequest req)
        {
            return InternalRequestAsync<DescribeLogstashPipelinesResponse>(req, "DescribeLogstashPipelines")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询Logstash集群视图
        /// </summary>
        /// <param name="req"><see cref="DescribeLogstashViewsRequest"/></param>
        /// <returns><see cref="DescribeLogstashViewsResponse"/></returns>
        public Task<DescribeLogstashViewsResponse> DescribeLogstashViews(DescribeLogstashViewsRequest req)
        {
            return InternalRequestAsync<DescribeLogstashViewsResponse>(req, "DescribeLogstashViews");
        }

        /// <summary>
        /// 查询Logstash集群视图
        /// </summary>
        /// <param name="req"><see cref="DescribeLogstashViewsRequest"/></param>
        /// <returns><see cref="DescribeLogstashViewsResponse"/></returns>
        public DescribeLogstashViewsResponse DescribeLogstashViewsSync(DescribeLogstashViewsRequest req)
        {
            return InternalRequestAsync<DescribeLogstashViewsResponse>(req, "DescribeLogstashViews")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询ES支持的地域列表
        /// </summary>
        /// <param name="req"><see cref="DescribeRegionsRequest"/></param>
        /// <returns><see cref="DescribeRegionsResponse"/></returns>
        public Task<DescribeRegionsResponse> DescribeRegions(DescribeRegionsRequest req)
        {
            return InternalRequestAsync<DescribeRegionsResponse>(req, "DescribeRegions");
        }

        /// <summary>
        /// 查询ES支持的地域列表
        /// </summary>
        /// <param name="req"><see cref="DescribeRegionsRequest"/></param>
        /// <returns><see cref="DescribeRegionsResponse"/></returns>
        public DescribeRegionsResponse DescribeRegionsSync(DescribeRegionsRequest req)
        {
            return InternalRequestAsync<DescribeRegionsResponse>(req, "DescribeRegions")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 集群可访问API展示
        /// </summary>
        /// <param name="req"><see cref="DescribeRequestInstancePolicyRequest"/></param>
        /// <returns><see cref="DescribeRequestInstancePolicyResponse"/></returns>
        public Task<DescribeRequestInstancePolicyResponse> DescribeRequestInstancePolicy(DescribeRequestInstancePolicyRequest req)
        {
            return InternalRequestAsync<DescribeRequestInstancePolicyResponse>(req, "DescribeRequestInstancePolicy");
        }

        /// <summary>
        /// 集群可访问API展示
        /// </summary>
        /// <param name="req"><see cref="DescribeRequestInstancePolicyRequest"/></param>
        /// <returns><see cref="DescribeRequestInstancePolicyResponse"/></returns>
        public DescribeRequestInstancePolicyResponse DescribeRequestInstancePolicySync(DescribeRequestInstancePolicyRequest req)
        {
            return InternalRequestAsync<DescribeRequestInstancePolicyResponse>(req, "DescribeRequestInstancePolicy")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// Serverless获取索引列表
        /// </summary>
        /// <param name="req"><see cref="DescribeServerlessInstancesRequest"/></param>
        /// <returns><see cref="DescribeServerlessInstancesResponse"/></returns>
        public Task<DescribeServerlessInstancesResponse> DescribeServerlessInstances(DescribeServerlessInstancesRequest req)
        {
            return InternalRequestAsync<DescribeServerlessInstancesResponse>(req, "DescribeServerlessInstances");
        }

        /// <summary>
        /// Serverless获取索引列表
        /// </summary>
        /// <param name="req"><see cref="DescribeServerlessInstancesRequest"/></param>
        /// <returns><see cref="DescribeServerlessInstancesResponse"/></returns>
        public DescribeServerlessInstancesResponse DescribeServerlessInstancesSync(DescribeServerlessInstancesRequest req)
        {
            return InternalRequestAsync<DescribeServerlessInstancesResponse>(req, "DescribeServerlessInstances")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取serverless实例对应指标，获取space维度时不需要传入indexid，获取index时不需要传入spaceid
        /// 获取一段时间时间范围内的指标数据
        /// </summary>
        /// <param name="req"><see cref="DescribeServerlessMetricsRequest"/></param>
        /// <returns><see cref="DescribeServerlessMetricsResponse"/></returns>
        public Task<DescribeServerlessMetricsResponse> DescribeServerlessMetrics(DescribeServerlessMetricsRequest req)
        {
            return InternalRequestAsync<DescribeServerlessMetricsResponse>(req, "DescribeServerlessMetrics");
        }

        /// <summary>
        /// 获取serverless实例对应指标，获取space维度时不需要传入indexid，获取index时不需要传入spaceid
        /// 获取一段时间时间范围内的指标数据
        /// </summary>
        /// <param name="req"><see cref="DescribeServerlessMetricsRequest"/></param>
        /// <returns><see cref="DescribeServerlessMetricsResponse"/></returns>
        public DescribeServerlessMetricsResponse DescribeServerlessMetricsSync(DescribeServerlessMetricsRequest req)
        {
            return InternalRequestAsync<DescribeServerlessMetricsResponse>(req, "DescribeServerlessMetrics")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查看Serverless空间子用户
        /// </summary>
        /// <param name="req"><see cref="DescribeServerlessSpaceUserRequest"/></param>
        /// <returns><see cref="DescribeServerlessSpaceUserResponse"/></returns>
        public Task<DescribeServerlessSpaceUserResponse> DescribeServerlessSpaceUser(DescribeServerlessSpaceUserRequest req)
        {
            return InternalRequestAsync<DescribeServerlessSpaceUserResponse>(req, "DescribeServerlessSpaceUser");
        }

        /// <summary>
        /// 查看Serverless空间子用户
        /// </summary>
        /// <param name="req"><see cref="DescribeServerlessSpaceUserRequest"/></param>
        /// <returns><see cref="DescribeServerlessSpaceUserResponse"/></returns>
        public DescribeServerlessSpaceUserResponse DescribeServerlessSpaceUserSync(DescribeServerlessSpaceUserRequest req)
        {
            return InternalRequestAsync<DescribeServerlessSpaceUserResponse>(req, "DescribeServerlessSpaceUser")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取Serverless索引空间列表
        /// </summary>
        /// <param name="req"><see cref="DescribeServerlessSpacesRequest"/></param>
        /// <returns><see cref="DescribeServerlessSpacesResponse"/></returns>
        public Task<DescribeServerlessSpacesResponse> DescribeServerlessSpaces(DescribeServerlessSpacesRequest req)
        {
            return InternalRequestAsync<DescribeServerlessSpacesResponse>(req, "DescribeServerlessSpaces");
        }

        /// <summary>
        /// 获取Serverless索引空间列表
        /// </summary>
        /// <param name="req"><see cref="DescribeServerlessSpacesRequest"/></param>
        /// <returns><see cref="DescribeServerlessSpacesResponse"/></returns>
        public DescribeServerlessSpacesResponse DescribeServerlessSpacesSync(DescribeServerlessSpacesRequest req)
        {
            return InternalRequestAsync<DescribeServerlessSpacesResponse>(req, "DescribeServerlessSpaces")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取集群快照列表概览
        /// </summary>
        /// <param name="req"><see cref="DescribeSnapshotViewsRequest"/></param>
        /// <returns><see cref="DescribeSnapshotViewsResponse"/></returns>
        public Task<DescribeSnapshotViewsResponse> DescribeSnapshotViews(DescribeSnapshotViewsRequest req)
        {
            return InternalRequestAsync<DescribeSnapshotViewsResponse>(req, "DescribeSnapshotViews");
        }

        /// <summary>
        /// 获取集群快照列表概览
        /// </summary>
        /// <param name="req"><see cref="DescribeSnapshotViewsRequest"/></param>
        /// <returns><see cref="DescribeSnapshotViewsResponse"/></returns>
        public DescribeSnapshotViewsResponse DescribeSnapshotViewsSync(DescribeSnapshotViewsRequest req)
        {
            return InternalRequestAsync<DescribeSnapshotViewsResponse>(req, "DescribeSnapshotViews")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// space维度的kibana获取登录token
        /// </summary>
        /// <param name="req"><see cref="DescribeSpaceKibanaToolsRequest"/></param>
        /// <returns><see cref="DescribeSpaceKibanaToolsResponse"/></returns>
        public Task<DescribeSpaceKibanaToolsResponse> DescribeSpaceKibanaTools(DescribeSpaceKibanaToolsRequest req)
        {
            return InternalRequestAsync<DescribeSpaceKibanaToolsResponse>(req, "DescribeSpaceKibanaTools");
        }

        /// <summary>
        /// space维度的kibana获取登录token
        /// </summary>
        /// <param name="req"><see cref="DescribeSpaceKibanaToolsRequest"/></param>
        /// <returns><see cref="DescribeSpaceKibanaToolsResponse"/></returns>
        public DescribeSpaceKibanaToolsResponse DescribeSpaceKibanaToolsSync(DescribeSpaceKibanaToolsRequest req)
        {
            return InternalRequestAsync<DescribeSpaceKibanaToolsResponse>(req, "DescribeSpaceKibanaTools")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取实例可升级列表，包括可升级的大版本、商业特性
        /// </summary>
        /// <param name="req"><see cref="DescribeUpgradeRequest"/></param>
        /// <returns><see cref="DescribeUpgradeResponse"/></returns>
        public Task<DescribeUpgradeResponse> DescribeUpgrade(DescribeUpgradeRequest req)
        {
            return InternalRequestAsync<DescribeUpgradeResponse>(req, "DescribeUpgrade");
        }

        /// <summary>
        /// 获取实例可升级列表，包括可升级的大版本、商业特性
        /// </summary>
        /// <param name="req"><see cref="DescribeUpgradeRequest"/></param>
        /// <returns><see cref="DescribeUpgradeResponse"/></returns>
        public DescribeUpgradeResponse DescribeUpgradeSync(DescribeUpgradeRequest req)
        {
            return InternalRequestAsync<DescribeUpgradeResponse>(req, "DescribeUpgrade")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询快照信息接口
        /// </summary>
        /// <param name="req"><see cref="DescribeUserCosSnapshotListRequest"/></param>
        /// <returns><see cref="DescribeUserCosSnapshotListResponse"/></returns>
        public Task<DescribeUserCosSnapshotListResponse> DescribeUserCosSnapshotList(DescribeUserCosSnapshotListRequest req)
        {
            return InternalRequestAsync<DescribeUserCosSnapshotListResponse>(req, "DescribeUserCosSnapshotList");
        }

        /// <summary>
        /// 查询快照信息接口
        /// </summary>
        /// <param name="req"><see cref="DescribeUserCosSnapshotListRequest"/></param>
        /// <returns><see cref="DescribeUserCosSnapshotListResponse"/></returns>
        public DescribeUserCosSnapshotListResponse DescribeUserCosSnapshotListSync(DescribeUserCosSnapshotListRequest req)
        {
            return InternalRequestAsync<DescribeUserCosSnapshotListResponse>(req, "DescribeUserCosSnapshotList")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询集群各视图数据，包括集群维度、节点维度、Kibana维度
        /// </summary>
        /// <param name="req"><see cref="DescribeViewsRequest"/></param>
        /// <returns><see cref="DescribeViewsResponse"/></returns>
        public Task<DescribeViewsResponse> DescribeViews(DescribeViewsRequest req)
        {
            return InternalRequestAsync<DescribeViewsResponse>(req, "DescribeViews");
        }

        /// <summary>
        /// 查询集群各视图数据，包括集群维度、节点维度、Kibana维度
        /// </summary>
        /// <param name="req"><see cref="DescribeViewsRequest"/></param>
        /// <returns><see cref="DescribeViewsResponse"/></returns>
        public DescribeViewsResponse DescribeViewsSync(DescribeViewsRequest req)
        {
            return InternalRequestAsync<DescribeViewsResponse>(req, "DescribeViews")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 智能运维诊断集群
        /// </summary>
        /// <param name="req"><see cref="DiagnoseInstanceRequest"/></param>
        /// <returns><see cref="DiagnoseInstanceResponse"/></returns>
        public Task<DiagnoseInstanceResponse> DiagnoseInstance(DiagnoseInstanceRequest req)
        {
            return InternalRequestAsync<DiagnoseInstanceResponse>(req, "DiagnoseInstance");
        }

        /// <summary>
        /// 智能运维诊断集群
        /// </summary>
        /// <param name="req"><see cref="DiagnoseInstanceRequest"/></param>
        /// <returns><see cref="DiagnoseInstanceResponse"/></returns>
        public DiagnoseInstanceResponse DiagnoseInstanceSync(DiagnoseInstanceRequest req)
        {
            return InternalRequestAsync<DiagnoseInstanceResponse>(req, "DiagnoseInstance")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询IP溯源日志原始数据
        /// </summary>
        /// <param name="req"><see cref="ExportIpTraceLogRequest"/></param>
        /// <returns><see cref="ExportIpTraceLogResponse"/></returns>
        public Task<ExportIpTraceLogResponse> ExportIpTraceLog(ExportIpTraceLogRequest req)
        {
            return InternalRequestAsync<ExportIpTraceLogResponse>(req, "ExportIpTraceLog");
        }

        /// <summary>
        /// 查询IP溯源日志原始数据
        /// </summary>
        /// <param name="req"><see cref="ExportIpTraceLogRequest"/></param>
        /// <returns><see cref="ExportIpTraceLogResponse"/></returns>
        public ExportIpTraceLogResponse ExportIpTraceLogSync(ExportIpTraceLogRequest req)
        {
            return InternalRequestAsync<ExportIpTraceLogResponse>(req, "ExportIpTraceLog")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查看智能运维配置
        /// </summary>
        /// <param name="req"><see cref="GetDiagnoseSettingsRequest"/></param>
        /// <returns><see cref="GetDiagnoseSettingsResponse"/></returns>
        public Task<GetDiagnoseSettingsResponse> GetDiagnoseSettings(GetDiagnoseSettingsRequest req)
        {
            return InternalRequestAsync<GetDiagnoseSettingsResponse>(req, "GetDiagnoseSettings");
        }

        /// <summary>
        /// 查看智能运维配置
        /// </summary>
        /// <param name="req"><see cref="GetDiagnoseSettingsRequest"/></param>
        /// <returns><see cref="GetDiagnoseSettingsResponse"/></returns>
        public GetDiagnoseSettingsResponse GetDiagnoseSettingsSync(GetDiagnoseSettingsRequest req)
        {
            return InternalRequestAsync<GetDiagnoseSettingsResponse>(req, "GetDiagnoseSettings")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询IP溯源状态
        /// </summary>
        /// <param name="req"><see cref="GetIpTraceStatusRequest"/></param>
        /// <returns><see cref="GetIpTraceStatusResponse"/></returns>
        public Task<GetIpTraceStatusResponse> GetIpTraceStatus(GetIpTraceStatusRequest req)
        {
            return InternalRequestAsync<GetIpTraceStatusResponse>(req, "GetIpTraceStatus");
        }

        /// <summary>
        /// 查询IP溯源状态
        /// </summary>
        /// <param name="req"><see cref="GetIpTraceStatusRequest"/></param>
        /// <returns><see cref="GetIpTraceStatusResponse"/></returns>
        public GetIpTraceStatusResponse GetIpTraceStatusSync(GetIpTraceStatusRequest req)
        {
            return InternalRequestAsync<GetIpTraceStatusResponse>(req, "GetIpTraceStatus")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取接收客户端请求的节点类型
        /// </summary>
        /// <param name="req"><see cref="GetRequestTargetNodeTypesRequest"/></param>
        /// <returns><see cref="GetRequestTargetNodeTypesResponse"/></returns>
        public Task<GetRequestTargetNodeTypesResponse> GetRequestTargetNodeTypes(GetRequestTargetNodeTypesRequest req)
        {
            return InternalRequestAsync<GetRequestTargetNodeTypesResponse>(req, "GetRequestTargetNodeTypes");
        }

        /// <summary>
        /// 获取接收客户端请求的节点类型
        /// </summary>
        /// <param name="req"><see cref="GetRequestTargetNodeTypesRequest"/></param>
        /// <returns><see cref="GetRequestTargetNodeTypesResponse"/></returns>
        public GetRequestTargetNodeTypesResponse GetRequestTargetNodeTypesSync(GetRequestTargetNodeTypesRequest req)
        {
            return InternalRequestAsync<GetRequestTargetNodeTypesResponse>(req, "GetRequestTargetNodeTypes")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 集群续费询价接口，续费前通过调用该接口，可获取集群续费的价格。
        /// </summary>
        /// <param name="req"><see cref="InquirePriceRenewInstanceRequest"/></param>
        /// <returns><see cref="InquirePriceRenewInstanceResponse"/></returns>
        public Task<InquirePriceRenewInstanceResponse> InquirePriceRenewInstance(InquirePriceRenewInstanceRequest req)
        {
            return InternalRequestAsync<InquirePriceRenewInstanceResponse>(req, "InquirePriceRenewInstance");
        }

        /// <summary>
        /// 集群续费询价接口，续费前通过调用该接口，可获取集群续费的价格。
        /// </summary>
        /// <param name="req"><see cref="InquirePriceRenewInstanceRequest"/></param>
        /// <returns><see cref="InquirePriceRenewInstanceResponse"/></returns>
        public InquirePriceRenewInstanceResponse InquirePriceRenewInstanceSync(InquirePriceRenewInstanceRequest req)
        {
            return InternalRequestAsync<InquirePriceRenewInstanceResponse>(req, "InquirePriceRenewInstance")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// ES集群安装模型接口
        /// </summary>
        /// <param name="req"><see cref="InstallInstanceModelRequest"/></param>
        /// <returns><see cref="InstallInstanceModelResponse"/></returns>
        public Task<InstallInstanceModelResponse> InstallInstanceModel(InstallInstanceModelRequest req)
        {
            return InternalRequestAsync<InstallInstanceModelResponse>(req, "InstallInstanceModel");
        }

        /// <summary>
        /// ES集群安装模型接口
        /// </summary>
        /// <param name="req"><see cref="InstallInstanceModelRequest"/></param>
        /// <returns><see cref="InstallInstanceModelResponse"/></returns>
        public InstallInstanceModelResponse InstallInstanceModelSync(InstallInstanceModelRequest req)
        {
            return InternalRequestAsync<InstallInstanceModelResponse>(req, "InstallInstanceModel")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改自动备份快照策略公共信息
        /// </summary>
        /// <param name="req"><see cref="ModifyAutoBackUpCommonInfoRequest"/></param>
        /// <returns><see cref="ModifyAutoBackUpCommonInfoResponse"/></returns>
        public Task<ModifyAutoBackUpCommonInfoResponse> ModifyAutoBackUpCommonInfo(ModifyAutoBackUpCommonInfoRequest req)
        {
            return InternalRequestAsync<ModifyAutoBackUpCommonInfoResponse>(req, "ModifyAutoBackUpCommonInfo");
        }

        /// <summary>
        /// 修改自动备份快照策略公共信息
        /// </summary>
        /// <param name="req"><see cref="ModifyAutoBackUpCommonInfoRequest"/></param>
        /// <returns><see cref="ModifyAutoBackUpCommonInfoResponse"/></returns>
        public ModifyAutoBackUpCommonInfoResponse ModifyAutoBackUpCommonInfoSync(ModifyAutoBackUpCommonInfoRequest req)
        {
            return InternalRequestAsync<ModifyAutoBackUpCommonInfoResponse>(req, "ModifyAutoBackUpCommonInfo")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改自动备份快照策略
        /// </summary>
        /// <param name="req"><see cref="ModifyAutoBackUpStrategyRequest"/></param>
        /// <returns><see cref="ModifyAutoBackUpStrategyResponse"/></returns>
        public Task<ModifyAutoBackUpStrategyResponse> ModifyAutoBackUpStrategy(ModifyAutoBackUpStrategyRequest req)
        {
            return InternalRequestAsync<ModifyAutoBackUpStrategyResponse>(req, "ModifyAutoBackUpStrategy");
        }

        /// <summary>
        /// 修改自动备份快照策略
        /// </summary>
        /// <param name="req"><see cref="ModifyAutoBackUpStrategyRequest"/></param>
        /// <returns><see cref="ModifyAutoBackUpStrategyResponse"/></returns>
        public ModifyAutoBackUpStrategyResponse ModifyAutoBackUpStrategySync(ModifyAutoBackUpStrategyRequest req)
        {
            return InternalRequestAsync<ModifyAutoBackUpStrategyResponse>(req, "ModifyAutoBackUpStrategy")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改自动扩盘参数
        /// </summary>
        /// <param name="req"><see cref="ModifyAutoScaleDiskInfoRequest"/></param>
        /// <returns><see cref="ModifyAutoScaleDiskInfoResponse"/></returns>
        public Task<ModifyAutoScaleDiskInfoResponse> ModifyAutoScaleDiskInfo(ModifyAutoScaleDiskInfoRequest req)
        {
            return InternalRequestAsync<ModifyAutoScaleDiskInfoResponse>(req, "ModifyAutoScaleDiskInfo");
        }

        /// <summary>
        /// 修改自动扩盘参数
        /// </summary>
        /// <param name="req"><see cref="ModifyAutoScaleDiskInfoRequest"/></param>
        /// <returns><see cref="ModifyAutoScaleDiskInfoResponse"/></returns>
        public ModifyAutoScaleDiskInfoResponse ModifyAutoScaleDiskInfoSync(ModifyAutoScaleDiskInfoRequest req)
        {
            return InternalRequestAsync<ModifyAutoScaleDiskInfoResponse>(req, "ModifyAutoScaleDiskInfo")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改绑定VIP的安全组，传安全组id列表
        /// </summary>
        /// <param name="req"><see cref="ModifyEsVipSecurityGroupRequest"/></param>
        /// <returns><see cref="ModifyEsVipSecurityGroupResponse"/></returns>
        public Task<ModifyEsVipSecurityGroupResponse> ModifyEsVipSecurityGroup(ModifyEsVipSecurityGroupRequest req)
        {
            return InternalRequestAsync<ModifyEsVipSecurityGroupResponse>(req, "ModifyEsVipSecurityGroup");
        }

        /// <summary>
        /// 修改绑定VIP的安全组，传安全组id列表
        /// </summary>
        /// <param name="req"><see cref="ModifyEsVipSecurityGroupRequest"/></param>
        /// <returns><see cref="ModifyEsVipSecurityGroupResponse"/></returns>
        public ModifyEsVipSecurityGroupResponse ModifyEsVipSecurityGroupSync(ModifyEsVipSecurityGroupRequest req)
        {
            return InternalRequestAsync<ModifyEsVipSecurityGroupResponse>(req, "ModifyEsVipSecurityGroup")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询IP溯源日志
        /// </summary>
        /// <param name="req"><see cref="QueryIpTraceLogRequest"/></param>
        /// <returns><see cref="QueryIpTraceLogResponse"/></returns>
        public Task<QueryIpTraceLogResponse> QueryIpTraceLog(QueryIpTraceLogRequest req)
        {
            return InternalRequestAsync<QueryIpTraceLogResponse>(req, "QueryIpTraceLog");
        }

        /// <summary>
        /// 查询IP溯源日志
        /// </summary>
        /// <param name="req"><see cref="QueryIpTraceLogRequest"/></param>
        /// <returns><see cref="QueryIpTraceLogResponse"/></returns>
        public QueryIpTraceLogResponse QueryIpTraceLogSync(QueryIpTraceLogRequest req)
        {
            return InternalRequestAsync<QueryIpTraceLogResponse>(req, "QueryIpTraceLog")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取指定region下指定zone列表的资源情况
        /// </summary>
        /// <param name="req"><see cref="QueryZoneResourceRequest"/></param>
        /// <returns><see cref="QueryZoneResourceResponse"/></returns>
        public Task<QueryZoneResourceResponse> QueryZoneResource(QueryZoneResourceRequest req)
        {
            return InternalRequestAsync<QueryZoneResourceResponse>(req, "QueryZoneResource");
        }

        /// <summary>
        /// 获取指定region下指定zone列表的资源情况
        /// </summary>
        /// <param name="req"><see cref="QueryZoneResourceRequest"/></param>
        /// <returns><see cref="QueryZoneResourceResponse"/></returns>
        public QueryZoneResourceResponse QueryZoneResourceSync(QueryZoneResourceRequest req)
        {
            return InternalRequestAsync<QueryZoneResourceResponse>(req, "QueryZoneResource")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取Logstash指定region下指定zone列表的资源情况
        /// </summary>
        /// <param name="req"><see cref="QueryZoneResourceForLogstashRequest"/></param>
        /// <returns><see cref="QueryZoneResourceForLogstashResponse"/></returns>
        public Task<QueryZoneResourceForLogstashResponse> QueryZoneResourceForLogstash(QueryZoneResourceForLogstashRequest req)
        {
            return InternalRequestAsync<QueryZoneResourceForLogstashResponse>(req, "QueryZoneResourceForLogstash");
        }

        /// <summary>
        /// 获取Logstash指定region下指定zone列表的资源情况
        /// </summary>
        /// <param name="req"><see cref="QueryZoneResourceForLogstashRequest"/></param>
        /// <returns><see cref="QueryZoneResourceForLogstashResponse"/></returns>
        public QueryZoneResourceForLogstashResponse QueryZoneResourceForLogstashSync(QueryZoneResourceForLogstashRequest req)
        {
            return InternalRequestAsync<QueryZoneResourceForLogstashResponse>(req, "QueryZoneResourceForLogstash")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 请求集群实例
        /// </summary>
        /// <param name="req"><see cref="RequestInstancesRequest"/></param>
        /// <returns><see cref="RequestInstancesResponse"/></returns>
        public Task<RequestInstancesResponse> RequestInstances(RequestInstancesRequest req)
        {
            return InternalRequestAsync<RequestInstancesResponse>(req, "RequestInstances");
        }

        /// <summary>
        /// 请求集群实例
        /// </summary>
        /// <param name="req"><see cref="RequestInstancesRequest"/></param>
        /// <returns><see cref="RequestInstancesResponse"/></returns>
        public RequestInstancesResponse RequestInstancesSync(RequestInstancesRequest req)
        {
            return InternalRequestAsync<RequestInstancesResponse>(req, "RequestInstances")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// GET请求集群实例
        /// </summary>
        /// <param name="req"><see cref="RequestInstancesByGetRequest"/></param>
        /// <returns><see cref="RequestInstancesByGetResponse"/></returns>
        public Task<RequestInstancesByGetResponse> RequestInstancesByGet(RequestInstancesByGetRequest req)
        {
            return InternalRequestAsync<RequestInstancesByGetResponse>(req, "RequestInstancesByGet");
        }

        /// <summary>
        /// GET请求集群实例
        /// </summary>
        /// <param name="req"><see cref="RequestInstancesByGetRequest"/></param>
        /// <returns><see cref="RequestInstancesByGetResponse"/></returns>
        public RequestInstancesByGetResponse RequestInstancesByGetSync(RequestInstancesByGetRequest req)
        {
            return InternalRequestAsync<RequestInstancesByGetResponse>(req, "RequestInstancesByGet")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 重启ES集群实例(用于系统版本更新等操作)
        /// </summary>
        /// <param name="req"><see cref="RestartInstanceRequest"/></param>
        /// <returns><see cref="RestartInstanceResponse"/></returns>
        public Task<RestartInstanceResponse> RestartInstance(RestartInstanceRequest req)
        {
            return InternalRequestAsync<RestartInstanceResponse>(req, "RestartInstance");
        }

        /// <summary>
        /// 重启ES集群实例(用于系统版本更新等操作)
        /// </summary>
        /// <param name="req"><see cref="RestartInstanceRequest"/></param>
        /// <returns><see cref="RestartInstanceResponse"/></returns>
        public RestartInstanceResponse RestartInstanceSync(RestartInstanceRequest req)
        {
            return InternalRequestAsync<RestartInstanceResponse>(req, "RestartInstance")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 重启Kibana
        /// </summary>
        /// <param name="req"><see cref="RestartKibanaRequest"/></param>
        /// <returns><see cref="RestartKibanaResponse"/></returns>
        public Task<RestartKibanaResponse> RestartKibana(RestartKibanaRequest req)
        {
            return InternalRequestAsync<RestartKibanaResponse>(req, "RestartKibana");
        }

        /// <summary>
        /// 重启Kibana
        /// </summary>
        /// <param name="req"><see cref="RestartKibanaRequest"/></param>
        /// <returns><see cref="RestartKibanaResponse"/></returns>
        public RestartKibanaResponse RestartKibanaSync(RestartKibanaRequest req)
        {
            return InternalRequestAsync<RestartKibanaResponse>(req, "RestartKibana")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 用于重启Logstash实例
        /// </summary>
        /// <param name="req"><see cref="RestartLogstashInstanceRequest"/></param>
        /// <returns><see cref="RestartLogstashInstanceResponse"/></returns>
        public Task<RestartLogstashInstanceResponse> RestartLogstashInstance(RestartLogstashInstanceRequest req)
        {
            return InternalRequestAsync<RestartLogstashInstanceResponse>(req, "RestartLogstashInstance");
        }

        /// <summary>
        /// 用于重启Logstash实例
        /// </summary>
        /// <param name="req"><see cref="RestartLogstashInstanceRequest"/></param>
        /// <returns><see cref="RestartLogstashInstanceResponse"/></returns>
        public RestartLogstashInstanceResponse RestartLogstashInstanceSync(RestartLogstashInstanceRequest req)
        {
            return InternalRequestAsync<RestartLogstashInstanceResponse>(req, "RestartLogstashInstance")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 用于重启集群节点
        /// </summary>
        /// <param name="req"><see cref="RestartNodesRequest"/></param>
        /// <returns><see cref="RestartNodesResponse"/></returns>
        public Task<RestartNodesResponse> RestartNodes(RestartNodesRequest req)
        {
            return InternalRequestAsync<RestartNodesResponse>(req, "RestartNodes");
        }

        /// <summary>
        /// 用于重启集群节点
        /// </summary>
        /// <param name="req"><see cref="RestartNodesRequest"/></param>
        /// <returns><see cref="RestartNodesResponse"/></returns>
        public RestartNodesResponse RestartNodesSync(RestartNodesRequest req)
        {
            return InternalRequestAsync<RestartNodesResponse>(req, "RestartNodes")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 快照备份恢复，从仓库中恢复快照到集群中
        /// </summary>
        /// <param name="req"><see cref="RestoreClusterSnapshotRequest"/></param>
        /// <returns><see cref="RestoreClusterSnapshotResponse"/></returns>
        public Task<RestoreClusterSnapshotResponse> RestoreClusterSnapshot(RestoreClusterSnapshotRequest req)
        {
            return InternalRequestAsync<RestoreClusterSnapshotResponse>(req, "RestoreClusterSnapshot");
        }

        /// <summary>
        /// 快照备份恢复，从仓库中恢复快照到集群中
        /// </summary>
        /// <param name="req"><see cref="RestoreClusterSnapshotRequest"/></param>
        /// <returns><see cref="RestoreClusterSnapshotResponse"/></returns>
        public RestoreClusterSnapshotResponse RestoreClusterSnapshotSync(RestoreClusterSnapshotRequest req)
        {
            return InternalRequestAsync<RestoreClusterSnapshotResponse>(req, "RestoreClusterSnapshot")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 用于下发并且部署管道
        /// </summary>
        /// <param name="req"><see cref="SaveAndDeployLogstashPipelineRequest"/></param>
        /// <returns><see cref="SaveAndDeployLogstashPipelineResponse"/></returns>
        public Task<SaveAndDeployLogstashPipelineResponse> SaveAndDeployLogstashPipeline(SaveAndDeployLogstashPipelineRequest req)
        {
            return InternalRequestAsync<SaveAndDeployLogstashPipelineResponse>(req, "SaveAndDeployLogstashPipeline");
        }

        /// <summary>
        /// 用于下发并且部署管道
        /// </summary>
        /// <param name="req"><see cref="SaveAndDeployLogstashPipelineRequest"/></param>
        /// <returns><see cref="SaveAndDeployLogstashPipelineResponse"/></returns>
        public SaveAndDeployLogstashPipelineResponse SaveAndDeployLogstashPipelineSync(SaveAndDeployLogstashPipelineRequest req)
        {
            return InternalRequestAsync<SaveAndDeployLogstashPipelineResponse>(req, "SaveAndDeployLogstashPipeline")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 用于查询serverless space中的数据
        /// </summary>
        /// <param name="req"><see cref="SearchServerlessSpaceDataRequest"/></param>
        /// <returns><see cref="SearchServerlessSpaceDataResponse"/></returns>
        public Task<SearchServerlessSpaceDataResponse> SearchServerlessSpaceData(SearchServerlessSpaceDataRequest req)
        {
            return InternalRequestAsync<SearchServerlessSpaceDataResponse>(req, "SearchServerlessSpaceData");
        }

        /// <summary>
        /// 用于查询serverless space中的数据
        /// </summary>
        /// <param name="req"><see cref="SearchServerlessSpaceDataRequest"/></param>
        /// <returns><see cref="SearchServerlessSpaceDataResponse"/></returns>
        public SearchServerlessSpaceDataResponse SearchServerlessSpaceDataSync(SearchServerlessSpaceDataRequest req)
        {
            return InternalRequestAsync<SearchServerlessSpaceDataResponse>(req, "SearchServerlessSpaceData")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 用于启动Logstash管道
        /// </summary>
        /// <param name="req"><see cref="StartLogstashPipelinesRequest"/></param>
        /// <returns><see cref="StartLogstashPipelinesResponse"/></returns>
        public Task<StartLogstashPipelinesResponse> StartLogstashPipelines(StartLogstashPipelinesRequest req)
        {
            return InternalRequestAsync<StartLogstashPipelinesResponse>(req, "StartLogstashPipelines");
        }

        /// <summary>
        /// 用于启动Logstash管道
        /// </summary>
        /// <param name="req"><see cref="StartLogstashPipelinesRequest"/></param>
        /// <returns><see cref="StartLogstashPipelinesResponse"/></returns>
        public StartLogstashPipelinesResponse StartLogstashPipelinesSync(StartLogstashPipelinesRequest req)
        {
            return InternalRequestAsync<StartLogstashPipelinesResponse>(req, "StartLogstashPipelines")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 用于批量停止Logstash管道
        /// </summary>
        /// <param name="req"><see cref="StopLogstashPipelinesRequest"/></param>
        /// <returns><see cref="StopLogstashPipelinesResponse"/></returns>
        public Task<StopLogstashPipelinesResponse> StopLogstashPipelines(StopLogstashPipelinesRequest req)
        {
            return InternalRequestAsync<StopLogstashPipelinesResponse>(req, "StopLogstashPipelines");
        }

        /// <summary>
        /// 用于批量停止Logstash管道
        /// </summary>
        /// <param name="req"><see cref="StopLogstashPipelinesRequest"/></param>
        /// <returns><see cref="StopLogstashPipelinesResponse"/></returns>
        public StopLogstashPipelinesResponse StopLogstashPipelinesSync(StopLogstashPipelinesRequest req)
        {
            return InternalRequestAsync<StopLogstashPipelinesResponse>(req, "StopLogstashPipelines")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 更新智能运维配置
        /// </summary>
        /// <param name="req"><see cref="UpdateDiagnoseSettingsRequest"/></param>
        /// <returns><see cref="UpdateDiagnoseSettingsResponse"/></returns>
        public Task<UpdateDiagnoseSettingsResponse> UpdateDiagnoseSettings(UpdateDiagnoseSettingsRequest req)
        {
            return InternalRequestAsync<UpdateDiagnoseSettingsResponse>(req, "UpdateDiagnoseSettings");
        }

        /// <summary>
        /// 更新智能运维配置
        /// </summary>
        /// <param name="req"><see cref="UpdateDiagnoseSettingsRequest"/></param>
        /// <returns><see cref="UpdateDiagnoseSettingsResponse"/></returns>
        public UpdateDiagnoseSettingsResponse UpdateDiagnoseSettingsSync(UpdateDiagnoseSettingsRequest req)
        {
            return InternalRequestAsync<UpdateDiagnoseSettingsResponse>(req, "UpdateDiagnoseSettings")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 更新ES集群词典
        /// </summary>
        /// <param name="req"><see cref="UpdateDictionariesRequest"/></param>
        /// <returns><see cref="UpdateDictionariesResponse"/></returns>
        public Task<UpdateDictionariesResponse> UpdateDictionaries(UpdateDictionariesRequest req)
        {
            return InternalRequestAsync<UpdateDictionariesResponse>(req, "UpdateDictionaries");
        }

        /// <summary>
        /// 更新ES集群词典
        /// </summary>
        /// <param name="req"><see cref="UpdateDictionariesRequest"/></param>
        /// <returns><see cref="UpdateDictionariesResponse"/></returns>
        public UpdateDictionariesResponse UpdateDictionariesSync(UpdateDictionariesRequest req)
        {
            return InternalRequestAsync<UpdateDictionariesResponse>(req, "UpdateDictionaries")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 更新索引
        /// </summary>
        /// <param name="req"><see cref="UpdateIndexRequest"/></param>
        /// <returns><see cref="UpdateIndexResponse"/></returns>
        public Task<UpdateIndexResponse> UpdateIndex(UpdateIndexRequest req)
        {
            return InternalRequestAsync<UpdateIndexResponse>(req, "UpdateIndex");
        }

        /// <summary>
        /// 更新索引
        /// </summary>
        /// <param name="req"><see cref="UpdateIndexRequest"/></param>
        /// <returns><see cref="UpdateIndexResponse"/></returns>
        public UpdateIndexResponse UpdateIndexSync(UpdateIndexRequest req)
        {
            return InternalRequestAsync<UpdateIndexResponse>(req, "UpdateIndex")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 对集群进行节点规格变更，修改实例名称，修改配置，重置密码， 添加Kibana黑白名单等操作。参数中InstanceId为必传参数，ForceRestart为选填参数，剩余参数传递组合及含义如下：
        /// - InstanceName：修改实例名称(仅用于标识实例)
        /// - NodeInfoList: 修改节点配置（节点横向扩缩容，纵向扩缩容，增加主节点，增加冷节点等）
        /// - EsConfig：修改集群配置
        /// - Password：修改默认用户elastic的密码
        /// - EsAcl：修改访问控制列表
        /// - CosBackUp: 设置集群COS自动备份信息
        /// 以上参数组合只能传递一种，多传或少传均会导致请求失败
        /// </summary>
        /// <param name="req"><see cref="UpdateInstanceRequest"/></param>
        /// <returns><see cref="UpdateInstanceResponse"/></returns>
        public Task<UpdateInstanceResponse> UpdateInstance(UpdateInstanceRequest req)
        {
            return InternalRequestAsync<UpdateInstanceResponse>(req, "UpdateInstance");
        }

        /// <summary>
        /// 对集群进行节点规格变更，修改实例名称，修改配置，重置密码， 添加Kibana黑白名单等操作。参数中InstanceId为必传参数，ForceRestart为选填参数，剩余参数传递组合及含义如下：
        /// - InstanceName：修改实例名称(仅用于标识实例)
        /// - NodeInfoList: 修改节点配置（节点横向扩缩容，纵向扩缩容，增加主节点，增加冷节点等）
        /// - EsConfig：修改集群配置
        /// - Password：修改默认用户elastic的密码
        /// - EsAcl：修改访问控制列表
        /// - CosBackUp: 设置集群COS自动备份信息
        /// 以上参数组合只能传递一种，多传或少传均会导致请求失败
        /// </summary>
        /// <param name="req"><see cref="UpdateInstanceRequest"/></param>
        /// <returns><see cref="UpdateInstanceResponse"/></returns>
        public UpdateInstanceResponse UpdateInstanceSync(UpdateInstanceRequest req)
        {
            return InternalRequestAsync<UpdateInstanceResponse>(req, "UpdateInstance")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 更新ES集群实例的Kibana、cerebro公网开关
        /// </summary>
        /// <param name="req"><see cref="UpdateInstancePublicAccessRequest"/></param>
        /// <returns><see cref="UpdateInstancePublicAccessResponse"/></returns>
        public Task<UpdateInstancePublicAccessResponse> UpdateInstancePublicAccess(UpdateInstancePublicAccessRequest req)
        {
            return InternalRequestAsync<UpdateInstancePublicAccessResponse>(req, "UpdateInstancePublicAccess");
        }

        /// <summary>
        /// 更新ES集群实例的Kibana、cerebro公网开关
        /// </summary>
        /// <param name="req"><see cref="UpdateInstancePublicAccessRequest"/></param>
        /// <returns><see cref="UpdateInstancePublicAccessResponse"/></returns>
        public UpdateInstancePublicAccessResponse UpdateInstancePublicAccessSync(UpdateInstancePublicAccessRequest req)
        {
            return InternalRequestAsync<UpdateInstancePublicAccessResponse>(req, "UpdateInstancePublicAccess")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 更新ES集群IP溯源状态
        /// </summary>
        /// <param name="req"><see cref="UpdateIpTraceStatusRequest"/></param>
        /// <returns><see cref="UpdateIpTraceStatusResponse"/></returns>
        public Task<UpdateIpTraceStatusResponse> UpdateIpTraceStatus(UpdateIpTraceStatusRequest req)
        {
            return InternalRequestAsync<UpdateIpTraceStatusResponse>(req, "UpdateIpTraceStatus");
        }

        /// <summary>
        /// 更新ES集群IP溯源状态
        /// </summary>
        /// <param name="req"><see cref="UpdateIpTraceStatusRequest"/></param>
        /// <returns><see cref="UpdateIpTraceStatusResponse"/></returns>
        public UpdateIpTraceStatusResponse UpdateIpTraceStatusSync(UpdateIpTraceStatusRequest req)
        {
            return InternalRequestAsync<UpdateIpTraceStatusResponse>(req, "UpdateIpTraceStatus")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 更新实例Jdk配置
        /// </summary>
        /// <param name="req"><see cref="UpdateJdkRequest"/></param>
        /// <returns><see cref="UpdateJdkResponse"/></returns>
        public Task<UpdateJdkResponse> UpdateJdk(UpdateJdkRequest req)
        {
            return InternalRequestAsync<UpdateJdkResponse>(req, "UpdateJdk");
        }

        /// <summary>
        /// 更新实例Jdk配置
        /// </summary>
        /// <param name="req"><see cref="UpdateJdkRequest"/></param>
        /// <returns><see cref="UpdateJdkResponse"/></returns>
        public UpdateJdkResponse UpdateJdkSync(UpdateJdkRequest req)
        {
            return InternalRequestAsync<UpdateJdkResponse>(req, "UpdateJdk")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 对集群进行节点规格变更，修改实例名称，修改配置，等操作。参数中InstanceId为必传参数，参数传递组合及含义如下：
        /// - InstanceName：修改实例名称(仅用于标识实例)
        /// - NodeNum: 修改实例节点数量（节点横向扩缩容，纵向扩缩容等）
        /// - YMLConfig: 修改实例YML配置
        /// - BindedES：修改绑定的ES集群配置
        /// 以上参数组合只能传递一种，多传或少传均会导致请求失败
        /// </summary>
        /// <param name="req"><see cref="UpdateLogstashInstanceRequest"/></param>
        /// <returns><see cref="UpdateLogstashInstanceResponse"/></returns>
        public Task<UpdateLogstashInstanceResponse> UpdateLogstashInstance(UpdateLogstashInstanceRequest req)
        {
            return InternalRequestAsync<UpdateLogstashInstanceResponse>(req, "UpdateLogstashInstance");
        }

        /// <summary>
        /// 对集群进行节点规格变更，修改实例名称，修改配置，等操作。参数中InstanceId为必传参数，参数传递组合及含义如下：
        /// - InstanceName：修改实例名称(仅用于标识实例)
        /// - NodeNum: 修改实例节点数量（节点横向扩缩容，纵向扩缩容等）
        /// - YMLConfig: 修改实例YML配置
        /// - BindedES：修改绑定的ES集群配置
        /// 以上参数组合只能传递一种，多传或少传均会导致请求失败
        /// </summary>
        /// <param name="req"><see cref="UpdateLogstashInstanceRequest"/></param>
        /// <returns><see cref="UpdateLogstashInstanceResponse"/></returns>
        public UpdateLogstashInstanceResponse UpdateLogstashInstanceSync(UpdateLogstashInstanceRequest req)
        {
            return InternalRequestAsync<UpdateLogstashInstanceResponse>(req, "UpdateLogstashInstance")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 用于更新管道描述信息
        /// </summary>
        /// <param name="req"><see cref="UpdateLogstashPipelineDescRequest"/></param>
        /// <returns><see cref="UpdateLogstashPipelineDescResponse"/></returns>
        public Task<UpdateLogstashPipelineDescResponse> UpdateLogstashPipelineDesc(UpdateLogstashPipelineDescRequest req)
        {
            return InternalRequestAsync<UpdateLogstashPipelineDescResponse>(req, "UpdateLogstashPipelineDesc");
        }

        /// <summary>
        /// 用于更新管道描述信息
        /// </summary>
        /// <param name="req"><see cref="UpdateLogstashPipelineDescRequest"/></param>
        /// <returns><see cref="UpdateLogstashPipelineDescResponse"/></returns>
        public UpdateLogstashPipelineDescResponse UpdateLogstashPipelineDescSync(UpdateLogstashPipelineDescRequest req)
        {
            return InternalRequestAsync<UpdateLogstashPipelineDescResponse>(req, "UpdateLogstashPipelineDesc")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 变更插件列表
        /// </summary>
        /// <param name="req"><see cref="UpdatePluginsRequest"/></param>
        /// <returns><see cref="UpdatePluginsResponse"/></returns>
        public Task<UpdatePluginsResponse> UpdatePlugins(UpdatePluginsRequest req)
        {
            return InternalRequestAsync<UpdatePluginsResponse>(req, "UpdatePlugins");
        }

        /// <summary>
        /// 变更插件列表
        /// </summary>
        /// <param name="req"><see cref="UpdatePluginsRequest"/></param>
        /// <returns><see cref="UpdatePluginsResponse"/></returns>
        public UpdatePluginsResponse UpdatePluginsSync(UpdatePluginsRequest req)
        {
            return InternalRequestAsync<UpdatePluginsResponse>(req, "UpdatePlugins")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 更新接收客户端请求的节点类型
        /// </summary>
        /// <param name="req"><see cref="UpdateRequestTargetNodeTypesRequest"/></param>
        /// <returns><see cref="UpdateRequestTargetNodeTypesResponse"/></returns>
        public Task<UpdateRequestTargetNodeTypesResponse> UpdateRequestTargetNodeTypes(UpdateRequestTargetNodeTypesRequest req)
        {
            return InternalRequestAsync<UpdateRequestTargetNodeTypesResponse>(req, "UpdateRequestTargetNodeTypes");
        }

        /// <summary>
        /// 更新接收客户端请求的节点类型
        /// </summary>
        /// <param name="req"><see cref="UpdateRequestTargetNodeTypesRequest"/></param>
        /// <returns><see cref="UpdateRequestTargetNodeTypesResponse"/></returns>
        public UpdateRequestTargetNodeTypesResponse UpdateRequestTargetNodeTypesSync(UpdateRequestTargetNodeTypesRequest req)
        {
            return InternalRequestAsync<UpdateRequestTargetNodeTypesResponse>(req, "UpdateRequestTargetNodeTypes")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 更新serverless数据接入
        /// </summary>
        /// <param name="req"><see cref="UpdateServerlessDiRequest"/></param>
        /// <returns><see cref="UpdateServerlessDiResponse"/></returns>
        public Task<UpdateServerlessDiResponse> UpdateServerlessDi(UpdateServerlessDiRequest req)
        {
            return InternalRequestAsync<UpdateServerlessDiResponse>(req, "UpdateServerlessDi");
        }

        /// <summary>
        /// 更新serverless数据接入
        /// </summary>
        /// <param name="req"><see cref="UpdateServerlessDiRequest"/></param>
        /// <returns><see cref="UpdateServerlessDiResponse"/></returns>
        public UpdateServerlessDiResponse UpdateServerlessDiSync(UpdateServerlessDiRequest req)
        {
            return InternalRequestAsync<UpdateServerlessDiResponse>(req, "UpdateServerlessDi")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 更新Serverless索引
        /// </summary>
        /// <param name="req"><see cref="UpdateServerlessInstanceRequest"/></param>
        /// <returns><see cref="UpdateServerlessInstanceResponse"/></returns>
        public Task<UpdateServerlessInstanceResponse> UpdateServerlessInstance(UpdateServerlessInstanceRequest req)
        {
            return InternalRequestAsync<UpdateServerlessInstanceResponse>(req, "UpdateServerlessInstance");
        }

        /// <summary>
        /// 更新Serverless索引
        /// </summary>
        /// <param name="req"><see cref="UpdateServerlessInstanceRequest"/></param>
        /// <returns><see cref="UpdateServerlessInstanceResponse"/></returns>
        public UpdateServerlessInstanceResponse UpdateServerlessInstanceSync(UpdateServerlessInstanceRequest req)
        {
            return InternalRequestAsync<UpdateServerlessInstanceResponse>(req, "UpdateServerlessInstance")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 更新Serverless索引空间
        /// </summary>
        /// <param name="req"><see cref="UpdateServerlessSpaceRequest"/></param>
        /// <returns><see cref="UpdateServerlessSpaceResponse"/></returns>
        public Task<UpdateServerlessSpaceResponse> UpdateServerlessSpace(UpdateServerlessSpaceRequest req)
        {
            return InternalRequestAsync<UpdateServerlessSpaceResponse>(req, "UpdateServerlessSpace");
        }

        /// <summary>
        /// 更新Serverless索引空间
        /// </summary>
        /// <param name="req"><see cref="UpdateServerlessSpaceRequest"/></param>
        /// <returns><see cref="UpdateServerlessSpaceResponse"/></returns>
        public UpdateServerlessSpaceResponse UpdateServerlessSpaceSync(UpdateServerlessSpaceRequest req)
        {
            return InternalRequestAsync<UpdateServerlessSpaceResponse>(req, "UpdateServerlessSpace")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 升级ES集群版本
        /// </summary>
        /// <param name="req"><see cref="UpgradeInstanceRequest"/></param>
        /// <returns><see cref="UpgradeInstanceResponse"/></returns>
        public Task<UpgradeInstanceResponse> UpgradeInstance(UpgradeInstanceRequest req)
        {
            return InternalRequestAsync<UpgradeInstanceResponse>(req, "UpgradeInstance");
        }

        /// <summary>
        /// 升级ES集群版本
        /// </summary>
        /// <param name="req"><see cref="UpgradeInstanceRequest"/></param>
        /// <returns><see cref="UpgradeInstanceResponse"/></returns>
        public UpgradeInstanceResponse UpgradeInstanceSync(UpgradeInstanceRequest req)
        {
            return InternalRequestAsync<UpgradeInstanceResponse>(req, "UpgradeInstance")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 升级ES商业特性
        /// </summary>
        /// <param name="req"><see cref="UpgradeLicenseRequest"/></param>
        /// <returns><see cref="UpgradeLicenseResponse"/></returns>
        public Task<UpgradeLicenseResponse> UpgradeLicense(UpgradeLicenseRequest req)
        {
            return InternalRequestAsync<UpgradeLicenseResponse>(req, "UpgradeLicense");
        }

        /// <summary>
        /// 升级ES商业特性
        /// </summary>
        /// <param name="req"><see cref="UpgradeLicenseRequest"/></param>
        /// <returns><see cref="UpgradeLicenseResponse"/></returns>
        public UpgradeLicenseResponse UpgradeLicenseSync(UpgradeLicenseRequest req)
        {
            return InternalRequestAsync<UpgradeLicenseResponse>(req, "UpgradeLicense")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

    }
}
