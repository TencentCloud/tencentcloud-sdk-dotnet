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

namespace TencentCloud.Tdmysql.V20211122
{

   using System.Threading.Tasks;
   using TencentCloud.Tdmysql.V20211122.Models;

   public class TdmysqlClient : TencentCloud.Common.AbstractClient{

       private const string endpoint = "tdmysql.tencentcloudapi.com";
       private const string version = "2021-11-22";
       private const string sdkVersion = "SDK_NET_3.0.1551";

        /// <summary>
        /// Client constructor.
        /// </summary>
        /// <param name="credential">Credentials.</param>
        /// <param name="region">Region name, such as "ap-guangzhou".</param>
        public TdmysqlClient(TencentCloud.Common.Credential credential, string region)
            : this(credential, region, new TencentCloud.Common.Profile.ClientProfile { Language = TencentCloud.Common.Profile.Language.ZH_CN })
        {

        }

        /// <summary>
        /// Client Constructor.
        /// </summary>
        /// <param name="credential">Credentials.</param>
        /// <param name="region">Region name, such as "ap-guangzhou".</param>
        /// <param name="profile">Client profiles.</param>
        public TdmysqlClient(TencentCloud.Common.Credential credential, string region, TencentCloud.Common.Profile.ClientProfile profile)
            : base(endpoint, version, credential, region, profile)
        {
            SdkVersion = sdkVersion;
        }

        /// <summary>
        /// 本接口（BreakStandbyDBInstanceRelation）用于提供断开灾备实例主备连接功能
        /// </summary>
        /// <param name="req"><see cref="BreakStandbyDBInstanceRelationRequest"/></param>
        /// <returns><see cref="BreakStandbyDBInstanceRelationResponse"/></returns>
        public Task<BreakStandbyDBInstanceRelationResponse> BreakStandbyDBInstanceRelation(BreakStandbyDBInstanceRelationRequest req)
        {
            return InternalRequestAsync<BreakStandbyDBInstanceRelationResponse>(req, "BreakStandbyDBInstanceRelation");
        }

        /// <summary>
        /// 本接口（BreakStandbyDBInstanceRelation）用于提供断开灾备实例主备连接功能
        /// </summary>
        /// <param name="req"><see cref="BreakStandbyDBInstanceRelationRequest"/></param>
        /// <returns><see cref="BreakStandbyDBInstanceRelationResponse"/></returns>
        public BreakStandbyDBInstanceRelationResponse BreakStandbyDBInstanceRelationSync(BreakStandbyDBInstanceRelationRequest req)
        {
            return InternalRequestAsync<BreakStandbyDBInstanceRelationResponse>(req, "BreakStandbyDBInstanceRelation")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（CancelIsolateDBInstances）提供批量解除隔离实例功能
        /// </summary>
        /// <param name="req"><see cref="CancelIsolateDBInstancesRequest"/></param>
        /// <returns><see cref="CancelIsolateDBInstancesResponse"/></returns>
        public Task<CancelIsolateDBInstancesResponse> CancelIsolateDBInstances(CancelIsolateDBInstancesRequest req)
        {
            return InternalRequestAsync<CancelIsolateDBInstancesResponse>(req, "CancelIsolateDBInstances");
        }

        /// <summary>
        /// 本接口（CancelIsolateDBInstances）提供批量解除隔离实例功能
        /// </summary>
        /// <param name="req"><see cref="CancelIsolateDBInstancesRequest"/></param>
        /// <returns><see cref="CancelIsolateDBInstancesResponse"/></returns>
        public CancelIsolateDBInstancesResponse CancelIsolateDBInstancesSync(CancelIsolateDBInstancesRequest req)
        {
            return InternalRequestAsync<CancelIsolateDBInstancesResponse>(req, "CancelIsolateDBInstances")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（CreateCloneInstance）提供创建克隆实例功能
        /// </summary>
        /// <param name="req"><see cref="CreateCloneInstanceRequest"/></param>
        /// <returns><see cref="CreateCloneInstanceResponse"/></returns>
        public Task<CreateCloneInstanceResponse> CreateCloneInstance(CreateCloneInstanceRequest req)
        {
            return InternalRequestAsync<CreateCloneInstanceResponse>(req, "CreateCloneInstance");
        }

        /// <summary>
        /// 本接口（CreateCloneInstance）提供创建克隆实例功能
        /// </summary>
        /// <param name="req"><see cref="CreateCloneInstanceRequest"/></param>
        /// <returns><see cref="CreateCloneInstanceResponse"/></returns>
        public CreateCloneInstanceResponse CreateCloneInstanceSync(CreateCloneInstanceRequest req)
        {
            return InternalRequestAsync<CreateCloneInstanceResponse>(req, "CreateCloneInstance")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（CreateDBInstances）提供批量创建实例功能
        /// </summary>
        /// <param name="req"><see cref="CreateDBInstancesRequest"/></param>
        /// <returns><see cref="CreateDBInstancesResponse"/></returns>
        public Task<CreateDBInstancesResponse> CreateDBInstances(CreateDBInstancesRequest req)
        {
            return InternalRequestAsync<CreateDBInstancesResponse>(req, "CreateDBInstances");
        }

        /// <summary>
        /// 本接口（CreateDBInstances）提供批量创建实例功能
        /// </summary>
        /// <param name="req"><see cref="CreateDBInstancesRequest"/></param>
        /// <returns><see cref="CreateDBInstancesResponse"/></returns>
        public CreateDBInstancesResponse CreateDBInstancesSync(CreateDBInstancesRequest req)
        {
            return InternalRequestAsync<CreateDBInstancesResponse>(req, "CreateDBInstances")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建实例手工备份  CreateDBSBackup
        /// </summary>
        /// <param name="req"><see cref="CreateDBSBackupRequest"/></param>
        /// <returns><see cref="CreateDBSBackupResponse"/></returns>
        public Task<CreateDBSBackupResponse> CreateDBSBackup(CreateDBSBackupRequest req)
        {
            return InternalRequestAsync<CreateDBSBackupResponse>(req, "CreateDBSBackup");
        }

        /// <summary>
        /// 创建实例手工备份  CreateDBSBackup
        /// </summary>
        /// <param name="req"><see cref="CreateDBSBackupRequest"/></param>
        /// <returns><see cref="CreateDBSBackupResponse"/></returns>
        public CreateDBSBackupResponse CreateDBSBackupSync(CreateDBSBackupRequest req)
        {
            return InternalRequestAsync<CreateDBSBackupResponse>(req, "CreateDBSBackup")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（CreateStandbyDBInstances）提供批量创建灾备实例功能
        /// </summary>
        /// <param name="req"><see cref="CreateStandbyDBInstanceRequest"/></param>
        /// <returns><see cref="CreateStandbyDBInstanceResponse"/></returns>
        public Task<CreateStandbyDBInstanceResponse> CreateStandbyDBInstance(CreateStandbyDBInstanceRequest req)
        {
            return InternalRequestAsync<CreateStandbyDBInstanceResponse>(req, "CreateStandbyDBInstance");
        }

        /// <summary>
        /// 本接口（CreateStandbyDBInstances）提供批量创建灾备实例功能
        /// </summary>
        /// <param name="req"><see cref="CreateStandbyDBInstanceRequest"/></param>
        /// <returns><see cref="CreateStandbyDBInstanceResponse"/></returns>
        public CreateStandbyDBInstanceResponse CreateStandbyDBInstanceSync(CreateStandbyDBInstanceRequest req)
        {
            return InternalRequestAsync<CreateStandbyDBInstanceResponse>(req, "CreateStandbyDBInstance")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（CreateUsers）用于批量创建用户
        /// </summary>
        /// <param name="req"><see cref="CreateUsersRequest"/></param>
        /// <returns><see cref="CreateUsersResponse"/></returns>
        public Task<CreateUsersResponse> CreateUsers(CreateUsersRequest req)
        {
            return InternalRequestAsync<CreateUsersResponse>(req, "CreateUsers");
        }

        /// <summary>
        /// 本接口（CreateUsers）用于批量创建用户
        /// </summary>
        /// <param name="req"><see cref="CreateUsersRequest"/></param>
        /// <returns><see cref="CreateUsersResponse"/></returns>
        public CreateUsersResponse CreateUsersSync(CreateUsersRequest req)
        {
            return InternalRequestAsync<CreateUsersResponse>(req, "CreateUsers")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除实例手工备份 DeleteDBSBackupSets
        /// </summary>
        /// <param name="req"><see cref="DeleteDBSBackupSetsRequest"/></param>
        /// <returns><see cref="DeleteDBSBackupSetsResponse"/></returns>
        public Task<DeleteDBSBackupSetsResponse> DeleteDBSBackupSets(DeleteDBSBackupSetsRequest req)
        {
            return InternalRequestAsync<DeleteDBSBackupSetsResponse>(req, "DeleteDBSBackupSets");
        }

        /// <summary>
        /// 删除实例手工备份 DeleteDBSBackupSets
        /// </summary>
        /// <param name="req"><see cref="DeleteDBSBackupSetsRequest"/></param>
        /// <returns><see cref="DeleteDBSBackupSetsResponse"/></returns>
        public DeleteDBSBackupSetsResponse DeleteDBSBackupSetsSync(DeleteDBSBackupSetsRequest req)
        {
            return InternalRequestAsync<DeleteDBSBackupSetsResponse>(req, "DeleteDBSBackupSets")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（DeleteUsers）用于批量删除用户
        /// </summary>
        /// <param name="req"><see cref="DeleteUsersRequest"/></param>
        /// <returns><see cref="DeleteUsersResponse"/></returns>
        public Task<DeleteUsersResponse> DeleteUsers(DeleteUsersRequest req)
        {
            return InternalRequestAsync<DeleteUsersResponse>(req, "DeleteUsers");
        }

        /// <summary>
        /// 本接口（DeleteUsers）用于批量删除用户
        /// </summary>
        /// <param name="req"><see cref="DeleteUsersRequest"/></param>
        /// <returns><see cref="DeleteUsersResponse"/></returns>
        public DeleteUsersResponse DeleteUsersSync(DeleteUsersRequest req)
        {
            return InternalRequestAsync<DeleteUsersResponse>(req, "DeleteUsers")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（DescribeDBCharsets）提供查询支持字符集功能
        /// </summary>
        /// <param name="req"><see cref="DescribeDBCharsetsRequest"/></param>
        /// <returns><see cref="DescribeDBCharsetsResponse"/></returns>
        public Task<DescribeDBCharsetsResponse> DescribeDBCharsets(DescribeDBCharsetsRequest req)
        {
            return InternalRequestAsync<DescribeDBCharsetsResponse>(req, "DescribeDBCharsets");
        }

        /// <summary>
        /// 本接口（DescribeDBCharsets）提供查询支持字符集功能
        /// </summary>
        /// <param name="req"><see cref="DescribeDBCharsetsRequest"/></param>
        /// <returns><see cref="DescribeDBCharsetsResponse"/></returns>
        public DescribeDBCharsetsResponse DescribeDBCharsetsSync(DescribeDBCharsetsRequest req)
        {
            return InternalRequestAsync<DescribeDBCharsetsResponse>(req, "DescribeDBCharsets")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（DescribeDBEngines）用于获取DB引擎版本列表
        /// </summary>
        /// <param name="req"><see cref="DescribeDBEnginesRequest"/></param>
        /// <returns><see cref="DescribeDBEnginesResponse"/></returns>
        public Task<DescribeDBEnginesResponse> DescribeDBEngines(DescribeDBEnginesRequest req)
        {
            return InternalRequestAsync<DescribeDBEnginesResponse>(req, "DescribeDBEngines");
        }

        /// <summary>
        /// 本接口（DescribeDBEngines）用于获取DB引擎版本列表
        /// </summary>
        /// <param name="req"><see cref="DescribeDBEnginesRequest"/></param>
        /// <returns><see cref="DescribeDBEnginesResponse"/></returns>
        public DescribeDBEnginesResponse DescribeDBEnginesSync(DescribeDBEnginesRequest req)
        {
            return InternalRequestAsync<DescribeDBEnginesResponse>(req, "DescribeDBEngines")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（DescribeDBInstanceDetail）提供查询实例详情功能
        /// </summary>
        /// <param name="req"><see cref="DescribeDBInstanceDetailRequest"/></param>
        /// <returns><see cref="DescribeDBInstanceDetailResponse"/></returns>
        public Task<DescribeDBInstanceDetailResponse> DescribeDBInstanceDetail(DescribeDBInstanceDetailRequest req)
        {
            return InternalRequestAsync<DescribeDBInstanceDetailResponse>(req, "DescribeDBInstanceDetail");
        }

        /// <summary>
        /// 本接口（DescribeDBInstanceDetail）提供查询实例详情功能
        /// </summary>
        /// <param name="req"><see cref="DescribeDBInstanceDetailRequest"/></param>
        /// <returns><see cref="DescribeDBInstanceDetailResponse"/></returns>
        public DescribeDBInstanceDetailResponse DescribeDBInstanceDetailSync(DescribeDBInstanceDetailRequest req)
        {
            return InternalRequestAsync<DescribeDBInstanceDetailResponse>(req, "DescribeDBInstanceDetail")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（DescribeDBInstances）提供查询实例列表功能
        /// </summary>
        /// <param name="req"><see cref="DescribeDBInstancesRequest"/></param>
        /// <returns><see cref="DescribeDBInstancesResponse"/></returns>
        public Task<DescribeDBInstancesResponse> DescribeDBInstances(DescribeDBInstancesRequest req)
        {
            return InternalRequestAsync<DescribeDBInstancesResponse>(req, "DescribeDBInstances");
        }

        /// <summary>
        /// 本接口（DescribeDBInstances）提供查询实例列表功能
        /// </summary>
        /// <param name="req"><see cref="DescribeDBInstancesRequest"/></param>
        /// <returns><see cref="DescribeDBInstancesResponse"/></returns>
        public DescribeDBInstancesResponse DescribeDBInstancesSync(DescribeDBInstancesRequest req)
        {
            return InternalRequestAsync<DescribeDBInstancesResponse>(req, "DescribeDBInstances")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（DescribeDBParameters）用于获取实例的当前参数设置。
        /// </summary>
        /// <param name="req"><see cref="DescribeDBParametersRequest"/></param>
        /// <returns><see cref="DescribeDBParametersResponse"/></returns>
        public Task<DescribeDBParametersResponse> DescribeDBParameters(DescribeDBParametersRequest req)
        {
            return InternalRequestAsync<DescribeDBParametersResponse>(req, "DescribeDBParameters");
        }

        /// <summary>
        /// 本接口（DescribeDBParameters）用于获取实例的当前参数设置。
        /// </summary>
        /// <param name="req"><see cref="DescribeDBParametersRequest"/></param>
        /// <returns><see cref="DescribeDBParametersResponse"/></returns>
        public DescribeDBParametersResponse DescribeDBParametersSync(DescribeDBParametersRequest req)
        {
            return InternalRequestAsync<DescribeDBParametersResponse>(req, "DescribeDBParameters")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询实例归档日志列表 DescribeDBSArchiveLogs
        /// </summary>
        /// <param name="req"><see cref="DescribeDBSArchiveLogsRequest"/></param>
        /// <returns><see cref="DescribeDBSArchiveLogsResponse"/></returns>
        public Task<DescribeDBSArchiveLogsResponse> DescribeDBSArchiveLogs(DescribeDBSArchiveLogsRequest req)
        {
            return InternalRequestAsync<DescribeDBSArchiveLogsResponse>(req, "DescribeDBSArchiveLogs");
        }

        /// <summary>
        /// 查询实例归档日志列表 DescribeDBSArchiveLogs
        /// </summary>
        /// <param name="req"><see cref="DescribeDBSArchiveLogsRequest"/></param>
        /// <returns><see cref="DescribeDBSArchiveLogsResponse"/></returns>
        public DescribeDBSArchiveLogsResponse DescribeDBSArchiveLogsSync(DescribeDBSArchiveLogsRequest req)
        {
            return InternalRequestAsync<DescribeDBSArchiveLogsResponse>(req, "DescribeDBSArchiveLogs")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取可恢复时间 DescribeDBSAvailableRecoveryTime
        /// </summary>
        /// <param name="req"><see cref="DescribeDBSAvailableRecoveryTimeRequest"/></param>
        /// <returns><see cref="DescribeDBSAvailableRecoveryTimeResponse"/></returns>
        public Task<DescribeDBSAvailableRecoveryTimeResponse> DescribeDBSAvailableRecoveryTime(DescribeDBSAvailableRecoveryTimeRequest req)
        {
            return InternalRequestAsync<DescribeDBSAvailableRecoveryTimeResponse>(req, "DescribeDBSAvailableRecoveryTime");
        }

        /// <summary>
        /// 获取可恢复时间 DescribeDBSAvailableRecoveryTime
        /// </summary>
        /// <param name="req"><see cref="DescribeDBSAvailableRecoveryTimeRequest"/></param>
        /// <returns><see cref="DescribeDBSAvailableRecoveryTimeResponse"/></returns>
        public DescribeDBSAvailableRecoveryTimeResponse DescribeDBSAvailableRecoveryTimeSync(DescribeDBSAvailableRecoveryTimeRequest req)
        {
            return InternalRequestAsync<DescribeDBSAvailableRecoveryTimeResponse>(req, "DescribeDBSAvailableRecoveryTime")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询实例备份策略 DescribeDBSBackupPolicy
        /// </summary>
        /// <param name="req"><see cref="DescribeDBSBackupPolicyRequest"/></param>
        /// <returns><see cref="DescribeDBSBackupPolicyResponse"/></returns>
        public Task<DescribeDBSBackupPolicyResponse> DescribeDBSBackupPolicy(DescribeDBSBackupPolicyRequest req)
        {
            return InternalRequestAsync<DescribeDBSBackupPolicyResponse>(req, "DescribeDBSBackupPolicy");
        }

        /// <summary>
        /// 查询实例备份策略 DescribeDBSBackupPolicy
        /// </summary>
        /// <param name="req"><see cref="DescribeDBSBackupPolicyRequest"/></param>
        /// <returns><see cref="DescribeDBSBackupPolicyResponse"/></returns>
        public DescribeDBSBackupPolicyResponse DescribeDBSBackupPolicySync(DescribeDBSBackupPolicyRequest req)
        {
            return InternalRequestAsync<DescribeDBSBackupPolicyResponse>(req, "DescribeDBSBackupPolicy")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询实例备份集信息 DescribeDBSBackupSets
        /// </summary>
        /// <param name="req"><see cref="DescribeDBSBackupSetsRequest"/></param>
        /// <returns><see cref="DescribeDBSBackupSetsResponse"/></returns>
        public Task<DescribeDBSBackupSetsResponse> DescribeDBSBackupSets(DescribeDBSBackupSetsRequest req)
        {
            return InternalRequestAsync<DescribeDBSBackupSetsResponse>(req, "DescribeDBSBackupSets");
        }

        /// <summary>
        /// 查询实例备份集信息 DescribeDBSBackupSets
        /// </summary>
        /// <param name="req"><see cref="DescribeDBSBackupSetsRequest"/></param>
        /// <returns><see cref="DescribeDBSBackupSetsResponse"/></returns>
        public DescribeDBSBackupSetsResponse DescribeDBSBackupSetsSync(DescribeDBSBackupSetsRequest req)
        {
            return InternalRequestAsync<DescribeDBSBackupSetsResponse>(req, "DescribeDBSBackupSets")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询实例备份空间概览 DescribeDBSBackupStatistics
        /// </summary>
        /// <param name="req"><see cref="DescribeDBSBackupStatisticsRequest"/></param>
        /// <returns><see cref="DescribeDBSBackupStatisticsResponse"/></returns>
        public Task<DescribeDBSBackupStatisticsResponse> DescribeDBSBackupStatistics(DescribeDBSBackupStatisticsRequest req)
        {
            return InternalRequestAsync<DescribeDBSBackupStatisticsResponse>(req, "DescribeDBSBackupStatistics");
        }

        /// <summary>
        /// 查询实例备份空间概览 DescribeDBSBackupStatistics
        /// </summary>
        /// <param name="req"><see cref="DescribeDBSBackupStatisticsRequest"/></param>
        /// <returns><see cref="DescribeDBSBackupStatisticsResponse"/></returns>
        public DescribeDBSBackupStatisticsResponse DescribeDBSBackupStatisticsSync(DescribeDBSBackupStatisticsRequest req)
        {
            return InternalRequestAsync<DescribeDBSBackupStatisticsResponse>(req, "DescribeDBSBackupStatistics")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询备份集统计详情 DescribeDBSBackupStatisticsDetail
        /// </summary>
        /// <param name="req"><see cref="DescribeDBSBackupStatisticsDetailRequest"/></param>
        /// <returns><see cref="DescribeDBSBackupStatisticsDetailResponse"/></returns>
        public Task<DescribeDBSBackupStatisticsDetailResponse> DescribeDBSBackupStatisticsDetail(DescribeDBSBackupStatisticsDetailRequest req)
        {
            return InternalRequestAsync<DescribeDBSBackupStatisticsDetailResponse>(req, "DescribeDBSBackupStatisticsDetail");
        }

        /// <summary>
        /// 查询备份集统计详情 DescribeDBSBackupStatisticsDetail
        /// </summary>
        /// <param name="req"><see cref="DescribeDBSBackupStatisticsDetailRequest"/></param>
        /// <returns><see cref="DescribeDBSBackupStatisticsDetailResponse"/></returns>
        public DescribeDBSBackupStatisticsDetailResponse DescribeDBSBackupStatisticsDetailSync(DescribeDBSBackupStatisticsDetailRequest req)
        {
            return InternalRequestAsync<DescribeDBSBackupStatisticsDetailResponse>(req, "DescribeDBSBackupStatisticsDetail")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询实例克隆列表 DescribeDBSCloneInstances
        /// </summary>
        /// <param name="req"><see cref="DescribeDBSCloneInstancesRequest"/></param>
        /// <returns><see cref="DescribeDBSCloneInstancesResponse"/></returns>
        public Task<DescribeDBSCloneInstancesResponse> DescribeDBSCloneInstances(DescribeDBSCloneInstancesRequest req)
        {
            return InternalRequestAsync<DescribeDBSCloneInstancesResponse>(req, "DescribeDBSCloneInstances");
        }

        /// <summary>
        /// 查询实例克隆列表 DescribeDBSCloneInstances
        /// </summary>
        /// <param name="req"><see cref="DescribeDBSCloneInstancesRequest"/></param>
        /// <returns><see cref="DescribeDBSCloneInstancesResponse"/></returns>
        public DescribeDBSCloneInstancesResponse DescribeDBSCloneInstancesSync(DescribeDBSCloneInstancesRequest req)
        {
            return InternalRequestAsync<DescribeDBSCloneInstancesResponse>(req, "DescribeDBSCloneInstances")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（DescribeDBSecurityGroups）用于查询实例安全组信息
        /// </summary>
        /// <param name="req"><see cref="DescribeDBSecurityGroupsRequest"/></param>
        /// <returns><see cref="DescribeDBSecurityGroupsResponse"/></returns>
        public Task<DescribeDBSecurityGroupsResponse> DescribeDBSecurityGroups(DescribeDBSecurityGroupsRequest req)
        {
            return InternalRequestAsync<DescribeDBSecurityGroupsResponse>(req, "DescribeDBSecurityGroups");
        }

        /// <summary>
        /// 本接口（DescribeDBSecurityGroups）用于查询实例安全组信息
        /// </summary>
        /// <param name="req"><see cref="DescribeDBSecurityGroupsRequest"/></param>
        /// <returns><see cref="DescribeDBSecurityGroupsResponse"/></returns>
        public DescribeDBSecurityGroupsResponse DescribeDBSecurityGroupsSync(DescribeDBSecurityGroupsRequest req)
        {
            return InternalRequestAsync<DescribeDBSecurityGroupsResponse>(req, "DescribeDBSecurityGroups")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（DescribeDatabaseObjects）用于查询云数据库实例的数据库中的对象列表，包含表、存储过程、视图和函数。
        /// </summary>
        /// <param name="req"><see cref="DescribeDatabaseObjectsRequest"/></param>
        /// <returns><see cref="DescribeDatabaseObjectsResponse"/></returns>
        public Task<DescribeDatabaseObjectsResponse> DescribeDatabaseObjects(DescribeDatabaseObjectsRequest req)
        {
            return InternalRequestAsync<DescribeDatabaseObjectsResponse>(req, "DescribeDatabaseObjects");
        }

        /// <summary>
        /// 本接口（DescribeDatabaseObjects）用于查询云数据库实例的数据库中的对象列表，包含表、存储过程、视图和函数。
        /// </summary>
        /// <param name="req"><see cref="DescribeDatabaseObjectsRequest"/></param>
        /// <returns><see cref="DescribeDatabaseObjectsResponse"/></returns>
        public DescribeDatabaseObjectsResponse DescribeDatabaseObjectsSync(DescribeDatabaseObjectsRequest req)
        {
            return InternalRequestAsync<DescribeDatabaseObjectsResponse>(req, "DescribeDatabaseObjects")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（DescribeDatabases）用于查询云数据库实例的数据库列表。
        /// </summary>
        /// <param name="req"><see cref="DescribeDatabasesRequest"/></param>
        /// <returns><see cref="DescribeDatabasesResponse"/></returns>
        public Task<DescribeDatabasesResponse> DescribeDatabases(DescribeDatabasesRequest req)
        {
            return InternalRequestAsync<DescribeDatabasesResponse>(req, "DescribeDatabases");
        }

        /// <summary>
        /// 本接口（DescribeDatabases）用于查询云数据库实例的数据库列表。
        /// </summary>
        /// <param name="req"><see cref="DescribeDatabasesRequest"/></param>
        /// <returns><see cref="DescribeDatabasesResponse"/></returns>
        public DescribeDatabasesResponse DescribeDatabasesSync(DescribeDatabasesRequest req)
        {
            return InternalRequestAsync<DescribeDatabasesResponse>(req, "DescribeDatabases")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（DescribeFlow）用于查询异步任务流程状态
        /// </summary>
        /// <param name="req"><see cref="DescribeFlowRequest"/></param>
        /// <returns><see cref="DescribeFlowResponse"/></returns>
        public Task<DescribeFlowResponse> DescribeFlow(DescribeFlowRequest req)
        {
            return InternalRequestAsync<DescribeFlowResponse>(req, "DescribeFlow");
        }

        /// <summary>
        /// 本接口（DescribeFlow）用于查询异步任务流程状态
        /// </summary>
        /// <param name="req"><see cref="DescribeFlowRequest"/></param>
        /// <returns><see cref="DescribeFlowResponse"/></returns>
        public DescribeFlowResponse DescribeFlowSync(DescribeFlowRequest req)
        {
            return InternalRequestAsync<DescribeFlowResponse>(req, "DescribeFlow")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（DescribeFlowTypes）用于获取所有任务类型
        /// </summary>
        /// <param name="req"><see cref="DescribeFlowTypesRequest"/></param>
        /// <returns><see cref="DescribeFlowTypesResponse"/></returns>
        public Task<DescribeFlowTypesResponse> DescribeFlowTypes(DescribeFlowTypesRequest req)
        {
            return InternalRequestAsync<DescribeFlowTypesResponse>(req, "DescribeFlowTypes");
        }

        /// <summary>
        /// 本接口（DescribeFlowTypes）用于获取所有任务类型
        /// </summary>
        /// <param name="req"><see cref="DescribeFlowTypesRequest"/></param>
        /// <returns><see cref="DescribeFlowTypesResponse"/></returns>
        public DescribeFlowTypesResponse DescribeFlowTypesSync(DescribeFlowTypesRequest req)
        {
            return InternalRequestAsync<DescribeFlowTypesResponse>(req, "DescribeFlowTypes")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（DescribeInstanceDataReservedSpace）提供查询实例数据保留空间
        /// </summary>
        /// <param name="req"><see cref="DescribeInstanceDataReservedSpaceRequest"/></param>
        /// <returns><see cref="DescribeInstanceDataReservedSpaceResponse"/></returns>
        public Task<DescribeInstanceDataReservedSpaceResponse> DescribeInstanceDataReservedSpace(DescribeInstanceDataReservedSpaceRequest req)
        {
            return InternalRequestAsync<DescribeInstanceDataReservedSpaceResponse>(req, "DescribeInstanceDataReservedSpace");
        }

        /// <summary>
        /// 本接口（DescribeInstanceDataReservedSpace）提供查询实例数据保留空间
        /// </summary>
        /// <param name="req"><see cref="DescribeInstanceDataReservedSpaceRequest"/></param>
        /// <returns><see cref="DescribeInstanceDataReservedSpaceResponse"/></returns>
        public DescribeInstanceDataReservedSpaceResponse DescribeInstanceDataReservedSpaceSync(DescribeInstanceDataReservedSpaceRequest req)
        {
            return InternalRequestAsync<DescribeInstanceDataReservedSpaceResponse>(req, "DescribeInstanceDataReservedSpace")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（DescribeInstanceSSLStatus）提供实例SSL状态查询
        /// </summary>
        /// <param name="req"><see cref="DescribeInstanceSSLStatusRequest"/></param>
        /// <returns><see cref="DescribeInstanceSSLStatusResponse"/></returns>
        public Task<DescribeInstanceSSLStatusResponse> DescribeInstanceSSLStatus(DescribeInstanceSSLStatusRequest req)
        {
            return InternalRequestAsync<DescribeInstanceSSLStatusResponse>(req, "DescribeInstanceSSLStatus");
        }

        /// <summary>
        /// 本接口（DescribeInstanceSSLStatus）提供实例SSL状态查询
        /// </summary>
        /// <param name="req"><see cref="DescribeInstanceSSLStatusRequest"/></param>
        /// <returns><see cref="DescribeInstanceSSLStatusResponse"/></returns>
        public DescribeInstanceSSLStatusResponse DescribeInstanceSSLStatusSync(DescribeInstanceSSLStatusRequest req)
        {
            return InternalRequestAsync<DescribeInstanceSSLStatusResponse>(req, "DescribeInstanceSSLStatus")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询维护时间窗口配置
        /// </summary>
        /// <param name="req"><see cref="DescribeMaintenanceWindowRequest"/></param>
        /// <returns><see cref="DescribeMaintenanceWindowResponse"/></returns>
        public Task<DescribeMaintenanceWindowResponse> DescribeMaintenanceWindow(DescribeMaintenanceWindowRequest req)
        {
            return InternalRequestAsync<DescribeMaintenanceWindowResponse>(req, "DescribeMaintenanceWindow");
        }

        /// <summary>
        /// 查询维护时间窗口配置
        /// </summary>
        /// <param name="req"><see cref="DescribeMaintenanceWindowRequest"/></param>
        /// <returns><see cref="DescribeMaintenanceWindowResponse"/></returns>
        public DescribeMaintenanceWindowResponse DescribeMaintenanceWindowSync(DescribeMaintenanceWindowRequest req)
        {
            return InternalRequestAsync<DescribeMaintenanceWindowResponse>(req, "DescribeMaintenanceWindow")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询实例的密码复杂度
        /// </summary>
        /// <param name="req"><see cref="DescribePasswordComplexityRequest"/></param>
        /// <returns><see cref="DescribePasswordComplexityResponse"/></returns>
        public Task<DescribePasswordComplexityResponse> DescribePasswordComplexity(DescribePasswordComplexityRequest req)
        {
            return InternalRequestAsync<DescribePasswordComplexityResponse>(req, "DescribePasswordComplexity");
        }

        /// <summary>
        /// 查询实例的密码复杂度
        /// </summary>
        /// <param name="req"><see cref="DescribePasswordComplexityRequest"/></param>
        /// <returns><see cref="DescribePasswordComplexityResponse"/></returns>
        public DescribePasswordComplexityResponse DescribePasswordComplexitySync(DescribePasswordComplexityRequest req)
        {
            return InternalRequestAsync<DescribePasswordComplexityResponse>(req, "DescribePasswordComplexity")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（DescribeSaleInfo）提供查询可用售卖地域功能
        /// </summary>
        /// <param name="req"><see cref="DescribeSaleInfoRequest"/></param>
        /// <returns><see cref="DescribeSaleInfoResponse"/></returns>
        public Task<DescribeSaleInfoResponse> DescribeSaleInfo(DescribeSaleInfoRequest req)
        {
            return InternalRequestAsync<DescribeSaleInfoResponse>(req, "DescribeSaleInfo");
        }

        /// <summary>
        /// 本接口（DescribeSaleInfo）提供查询可用售卖地域功能
        /// </summary>
        /// <param name="req"><see cref="DescribeSaleInfoRequest"/></param>
        /// <returns><see cref="DescribeSaleInfoResponse"/></returns>
        public DescribeSaleInfoResponse DescribeSaleInfoSync(DescribeSaleInfoRequest req)
        {
            return InternalRequestAsync<DescribeSaleInfoResponse>(req, "DescribeSaleInfo")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口提供查询慢日志功能
        /// </summary>
        /// <param name="req"><see cref="DescribeSlowLogsRequest"/></param>
        /// <returns><see cref="DescribeSlowLogsResponse"/></returns>
        public Task<DescribeSlowLogsResponse> DescribeSlowLogs(DescribeSlowLogsRequest req)
        {
            return InternalRequestAsync<DescribeSlowLogsResponse>(req, "DescribeSlowLogs");
        }

        /// <summary>
        /// 本接口提供查询慢日志功能
        /// </summary>
        /// <param name="req"><see cref="DescribeSlowLogsRequest"/></param>
        /// <returns><see cref="DescribeSlowLogsResponse"/></returns>
        public DescribeSlowLogsResponse DescribeSlowLogsSync(DescribeSlowLogsRequest req)
        {
            return InternalRequestAsync<DescribeSlowLogsResponse>(req, "DescribeSlowLogs")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（DescribeSpecs）提供查询售卖规格功能
        /// </summary>
        /// <param name="req"><see cref="DescribeSpecsRequest"/></param>
        /// <returns><see cref="DescribeSpecsResponse"/></returns>
        public Task<DescribeSpecsResponse> DescribeSpecs(DescribeSpecsRequest req)
        {
            return InternalRequestAsync<DescribeSpecsResponse>(req, "DescribeSpecs");
        }

        /// <summary>
        /// 本接口（DescribeSpecs）提供查询售卖规格功能
        /// </summary>
        /// <param name="req"><see cref="DescribeSpecsRequest"/></param>
        /// <returns><see cref="DescribeSpecsResponse"/></returns>
        public DescribeSpecsResponse DescribeSpecsSync(DescribeSpecsRequest req)
        {
            return InternalRequestAsync<DescribeSpecsResponse>(req, "DescribeSpecs")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（DescribeStandbyDBinstanceRelations）用于查询实例灾备连接关系
        /// </summary>
        /// <param name="req"><see cref="DescribeStandbyDBInstanceRelationDetailRequest"/></param>
        /// <returns><see cref="DescribeStandbyDBInstanceRelationDetailResponse"/></returns>
        public Task<DescribeStandbyDBInstanceRelationDetailResponse> DescribeStandbyDBInstanceRelationDetail(DescribeStandbyDBInstanceRelationDetailRequest req)
        {
            return InternalRequestAsync<DescribeStandbyDBInstanceRelationDetailResponse>(req, "DescribeStandbyDBInstanceRelationDetail");
        }

        /// <summary>
        /// 本接口（DescribeStandbyDBinstanceRelations）用于查询实例灾备连接关系
        /// </summary>
        /// <param name="req"><see cref="DescribeStandbyDBInstanceRelationDetailRequest"/></param>
        /// <returns><see cref="DescribeStandbyDBInstanceRelationDetailResponse"/></returns>
        public DescribeStandbyDBInstanceRelationDetailResponse DescribeStandbyDBInstanceRelationDetailSync(DescribeStandbyDBInstanceRelationDetailRequest req)
        {
            return InternalRequestAsync<DescribeStandbyDBInstanceRelationDetailResponse>(req, "DescribeStandbyDBInstanceRelationDetail")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（DescribeUserPrivileges）提供查询用户的权限功能
        /// </summary>
        /// <param name="req"><see cref="DescribeUserPrivilegesRequest"/></param>
        /// <returns><see cref="DescribeUserPrivilegesResponse"/></returns>
        public Task<DescribeUserPrivilegesResponse> DescribeUserPrivileges(DescribeUserPrivilegesRequest req)
        {
            return InternalRequestAsync<DescribeUserPrivilegesResponse>(req, "DescribeUserPrivileges");
        }

        /// <summary>
        /// 本接口（DescribeUserPrivileges）提供查询用户的权限功能
        /// </summary>
        /// <param name="req"><see cref="DescribeUserPrivilegesRequest"/></param>
        /// <returns><see cref="DescribeUserPrivilegesResponse"/></returns>
        public DescribeUserPrivilegesResponse DescribeUserPrivilegesSync(DescribeUserPrivilegesRequest req)
        {
            return InternalRequestAsync<DescribeUserPrivilegesResponse>(req, "DescribeUserPrivileges")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（DescribeUsers）提供查询用户列表功能
        /// </summary>
        /// <param name="req"><see cref="DescribeUsersRequest"/></param>
        /// <returns><see cref="DescribeUsersResponse"/></returns>
        public Task<DescribeUsersResponse> DescribeUsers(DescribeUsersRequest req)
        {
            return InternalRequestAsync<DescribeUsersResponse>(req, "DescribeUsers");
        }

        /// <summary>
        /// 本接口（DescribeUsers）提供查询用户列表功能
        /// </summary>
        /// <param name="req"><see cref="DescribeUsersRequest"/></param>
        /// <returns><see cref="DescribeUsersResponse"/></returns>
        public DescribeUsersResponse DescribeUsersSync(DescribeUsersRequest req)
        {
            return InternalRequestAsync<DescribeUsersResponse>(req, "DescribeUsers")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（DestroyInstances）提供批量销毁实例功能
        /// </summary>
        /// <param name="req"><see cref="DestroyInstancesRequest"/></param>
        /// <returns><see cref="DestroyInstancesResponse"/></returns>
        public Task<DestroyInstancesResponse> DestroyInstances(DestroyInstancesRequest req)
        {
            return InternalRequestAsync<DestroyInstancesResponse>(req, "DestroyInstances");
        }

        /// <summary>
        /// 本接口（DestroyInstances）提供批量销毁实例功能
        /// </summary>
        /// <param name="req"><see cref="DestroyInstancesRequest"/></param>
        /// <returns><see cref="DestroyInstancesResponse"/></returns>
        public DestroyInstancesResponse DestroyInstancesSync(DestroyInstancesRequest req)
        {
            return InternalRequestAsync<DestroyInstancesResponse>(req, "DestroyInstances")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（ExpandInstance）提供横向扩容实例功能
        /// </summary>
        /// <param name="req"><see cref="ExpandInstanceRequest"/></param>
        /// <returns><see cref="ExpandInstanceResponse"/></returns>
        public Task<ExpandInstanceResponse> ExpandInstance(ExpandInstanceRequest req)
        {
            return InternalRequestAsync<ExpandInstanceResponse>(req, "ExpandInstance");
        }

        /// <summary>
        /// 本接口（ExpandInstance）提供横向扩容实例功能
        /// </summary>
        /// <param name="req"><see cref="ExpandInstanceRequest"/></param>
        /// <returns><see cref="ExpandInstanceResponse"/></returns>
        public ExpandInstanceResponse ExpandInstanceSync(ExpandInstanceRequest req)
        {
            return InternalRequestAsync<ExpandInstanceResponse>(req, "ExpandInstance")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（IsolateDBInstance）提供批量隔离实例功能
        /// </summary>
        /// <param name="req"><see cref="IsolateDBInstanceRequest"/></param>
        /// <returns><see cref="IsolateDBInstanceResponse"/></returns>
        public Task<IsolateDBInstanceResponse> IsolateDBInstance(IsolateDBInstanceRequest req)
        {
            return InternalRequestAsync<IsolateDBInstanceResponse>(req, "IsolateDBInstance");
        }

        /// <summary>
        /// 本接口（IsolateDBInstance）提供批量隔离实例功能
        /// </summary>
        /// <param name="req"><see cref="IsolateDBInstanceRequest"/></param>
        /// <returns><see cref="IsolateDBInstanceResponse"/></returns>
        public IsolateDBInstanceResponse IsolateDBInstanceSync(IsolateDBInstanceRequest req)
        {
            return InternalRequestAsync<IsolateDBInstanceResponse>(req, "IsolateDBInstance")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（ModifyAutoRenewFlag）用于修改自动续费标志
        /// </summary>
        /// <param name="req"><see cref="ModifyAutoRenewFlagRequest"/></param>
        /// <returns><see cref="ModifyAutoRenewFlagResponse"/></returns>
        public Task<ModifyAutoRenewFlagResponse> ModifyAutoRenewFlag(ModifyAutoRenewFlagRequest req)
        {
            return InternalRequestAsync<ModifyAutoRenewFlagResponse>(req, "ModifyAutoRenewFlag");
        }

        /// <summary>
        /// 本接口（ModifyAutoRenewFlag）用于修改自动续费标志
        /// </summary>
        /// <param name="req"><see cref="ModifyAutoRenewFlagRequest"/></param>
        /// <returns><see cref="ModifyAutoRenewFlagResponse"/></returns>
        public ModifyAutoRenewFlagResponse ModifyAutoRenewFlagSync(ModifyAutoRenewFlagRequest req)
        {
            return InternalRequestAsync<ModifyAutoRenewFlagResponse>(req, "ModifyAutoRenewFlag")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（ModifyDBInstance）提供通用变配实例功能，合并纵向变配（UpgradeInstance）和横向变配（ExpandInstance）的能力，支持CPU/内存/磁盘/节点数/可用区/存储类型的复合变更。支持DryRun预检查模式，可在不实际执行变配的情况下获取变配计划。
        /// </summary>
        /// <param name="req"><see cref="ModifyDBInstanceRequest"/></param>
        /// <returns><see cref="ModifyDBInstanceResponse"/></returns>
        public Task<ModifyDBInstanceResponse> ModifyDBInstance(ModifyDBInstanceRequest req)
        {
            return InternalRequestAsync<ModifyDBInstanceResponse>(req, "ModifyDBInstance");
        }

        /// <summary>
        /// 本接口（ModifyDBInstance）提供通用变配实例功能，合并纵向变配（UpgradeInstance）和横向变配（ExpandInstance）的能力，支持CPU/内存/磁盘/节点数/可用区/存储类型的复合变更。支持DryRun预检查模式，可在不实际执行变配的情况下获取变配计划。
        /// </summary>
        /// <param name="req"><see cref="ModifyDBInstanceRequest"/></param>
        /// <returns><see cref="ModifyDBInstanceResponse"/></returns>
        public ModifyDBInstanceResponse ModifyDBInstanceSync(ModifyDBInstanceRequest req)
        {
            return InternalRequestAsync<ModifyDBInstanceResponse>(req, "ModifyDBInstance")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（ModifyDBInstanceSecurityGroups）用于修改云数据库安全组
        /// </summary>
        /// <param name="req"><see cref="ModifyDBInstanceSecurityGroupsRequest"/></param>
        /// <returns><see cref="ModifyDBInstanceSecurityGroupsResponse"/></returns>
        public Task<ModifyDBInstanceSecurityGroupsResponse> ModifyDBInstanceSecurityGroups(ModifyDBInstanceSecurityGroupsRequest req)
        {
            return InternalRequestAsync<ModifyDBInstanceSecurityGroupsResponse>(req, "ModifyDBInstanceSecurityGroups");
        }

        /// <summary>
        /// 本接口（ModifyDBInstanceSecurityGroups）用于修改云数据库安全组
        /// </summary>
        /// <param name="req"><see cref="ModifyDBInstanceSecurityGroupsRequest"/></param>
        /// <returns><see cref="ModifyDBInstanceSecurityGroupsResponse"/></returns>
        public ModifyDBInstanceSecurityGroupsResponse ModifyDBInstanceSecurityGroupsSync(ModifyDBInstanceSecurityGroupsRequest req)
        {
            return InternalRequestAsync<ModifyDBInstanceSecurityGroupsResponse>(req, "ModifyDBInstanceSecurityGroups")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口(ModifyDBInstanceVPort)修改实例VPC端口
        /// </summary>
        /// <param name="req"><see cref="ModifyDBInstanceVPortRequest"/></param>
        /// <returns><see cref="ModifyDBInstanceVPortResponse"/></returns>
        public Task<ModifyDBInstanceVPortResponse> ModifyDBInstanceVPort(ModifyDBInstanceVPortRequest req)
        {
            return InternalRequestAsync<ModifyDBInstanceVPortResponse>(req, "ModifyDBInstanceVPort");
        }

        /// <summary>
        /// 本接口(ModifyDBInstanceVPort)修改实例VPC端口
        /// </summary>
        /// <param name="req"><see cref="ModifyDBInstanceVPortRequest"/></param>
        /// <returns><see cref="ModifyDBInstanceVPortResponse"/></returns>
        public ModifyDBInstanceVPortResponse ModifyDBInstanceVPortSync(ModifyDBInstanceVPortRequest req)
        {
            return InternalRequestAsync<ModifyDBInstanceVPortResponse>(req, "ModifyDBInstanceVPort")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（ModifyDBParameters）用于修改实例参数。
        /// </summary>
        /// <param name="req"><see cref="ModifyDBParametersRequest"/></param>
        /// <returns><see cref="ModifyDBParametersResponse"/></returns>
        public Task<ModifyDBParametersResponse> ModifyDBParameters(ModifyDBParametersRequest req)
        {
            return InternalRequestAsync<ModifyDBParametersResponse>(req, "ModifyDBParameters");
        }

        /// <summary>
        /// 本接口（ModifyDBParameters）用于修改实例参数。
        /// </summary>
        /// <param name="req"><see cref="ModifyDBParametersRequest"/></param>
        /// <returns><see cref="ModifyDBParametersResponse"/></returns>
        public ModifyDBParametersResponse ModifyDBParametersSync(ModifyDBParametersRequest req)
        {
            return InternalRequestAsync<ModifyDBParametersResponse>(req, "ModifyDBParameters")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改实例备份策略 ModifyDBSBackupPolicy
        /// </summary>
        /// <param name="req"><see cref="ModifyDBSBackupPolicyRequest"/></param>
        /// <returns><see cref="ModifyDBSBackupPolicyResponse"/></returns>
        public Task<ModifyDBSBackupPolicyResponse> ModifyDBSBackupPolicy(ModifyDBSBackupPolicyRequest req)
        {
            return InternalRequestAsync<ModifyDBSBackupPolicyResponse>(req, "ModifyDBSBackupPolicy");
        }

        /// <summary>
        /// 修改实例备份策略 ModifyDBSBackupPolicy
        /// </summary>
        /// <param name="req"><see cref="ModifyDBSBackupPolicyRequest"/></param>
        /// <returns><see cref="ModifyDBSBackupPolicyResponse"/></returns>
        public ModifyDBSBackupPolicyResponse ModifyDBSBackupPolicySync(ModifyDBSBackupPolicyRequest req)
        {
            return InternalRequestAsync<ModifyDBSBackupPolicyResponse>(req, "ModifyDBSBackupPolicy")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改实例备份备注 ModifyDBSBackupSetComment
        /// </summary>
        /// <param name="req"><see cref="ModifyDBSBackupSetCommentRequest"/></param>
        /// <returns><see cref="ModifyDBSBackupSetCommentResponse"/></returns>
        public Task<ModifyDBSBackupSetCommentResponse> ModifyDBSBackupSetComment(ModifyDBSBackupSetCommentRequest req)
        {
            return InternalRequestAsync<ModifyDBSBackupSetCommentResponse>(req, "ModifyDBSBackupSetComment");
        }

        /// <summary>
        /// 修改实例备份备注 ModifyDBSBackupSetComment
        /// </summary>
        /// <param name="req"><see cref="ModifyDBSBackupSetCommentRequest"/></param>
        /// <returns><see cref="ModifyDBSBackupSetCommentResponse"/></returns>
        public ModifyDBSBackupSetCommentResponse ModifyDBSBackupSetCommentSync(ModifyDBSBackupSetCommentRequest req)
        {
            return InternalRequestAsync<ModifyDBSBackupSetCommentResponse>(req, "ModifyDBSBackupSetComment")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（ModifyInstanceDataReservedSpace）提供修改实例数据保留空间
        /// </summary>
        /// <param name="req"><see cref="ModifyInstanceDataReservedSpaceRequest"/></param>
        /// <returns><see cref="ModifyInstanceDataReservedSpaceResponse"/></returns>
        public Task<ModifyInstanceDataReservedSpaceResponse> ModifyInstanceDataReservedSpace(ModifyInstanceDataReservedSpaceRequest req)
        {
            return InternalRequestAsync<ModifyInstanceDataReservedSpaceResponse>(req, "ModifyInstanceDataReservedSpace");
        }

        /// <summary>
        /// 本接口（ModifyInstanceDataReservedSpace）提供修改实例数据保留空间
        /// </summary>
        /// <param name="req"><see cref="ModifyInstanceDataReservedSpaceRequest"/></param>
        /// <returns><see cref="ModifyInstanceDataReservedSpaceResponse"/></returns>
        public ModifyInstanceDataReservedSpaceResponse ModifyInstanceDataReservedSpaceSync(ModifyInstanceDataReservedSpaceRequest req)
        {
            return InternalRequestAsync<ModifyInstanceDataReservedSpaceResponse>(req, "ModifyInstanceDataReservedSpace")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（ModifyInstanceName）提供修改实例名称功能
        /// </summary>
        /// <param name="req"><see cref="ModifyInstanceNameRequest"/></param>
        /// <returns><see cref="ModifyInstanceNameResponse"/></returns>
        public Task<ModifyInstanceNameResponse> ModifyInstanceName(ModifyInstanceNameRequest req)
        {
            return InternalRequestAsync<ModifyInstanceNameResponse>(req, "ModifyInstanceName");
        }

        /// <summary>
        /// 本接口（ModifyInstanceName）提供修改实例名称功能
        /// </summary>
        /// <param name="req"><see cref="ModifyInstanceNameRequest"/></param>
        /// <returns><see cref="ModifyInstanceNameResponse"/></returns>
        public ModifyInstanceNameResponse ModifyInstanceNameSync(ModifyInstanceNameRequest req)
        {
            return InternalRequestAsync<ModifyInstanceNameResponse>(req, "ModifyInstanceName")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（ModifyInstanceNetwork）用于修改实例所属网络
        /// </summary>
        /// <param name="req"><see cref="ModifyInstanceNetworkRequest"/></param>
        /// <returns><see cref="ModifyInstanceNetworkResponse"/></returns>
        public Task<ModifyInstanceNetworkResponse> ModifyInstanceNetwork(ModifyInstanceNetworkRequest req)
        {
            return InternalRequestAsync<ModifyInstanceNetworkResponse>(req, "ModifyInstanceNetwork");
        }

        /// <summary>
        /// 本接口（ModifyInstanceNetwork）用于修改实例所属网络
        /// </summary>
        /// <param name="req"><see cref="ModifyInstanceNetworkRequest"/></param>
        /// <returns><see cref="ModifyInstanceNetworkResponse"/></returns>
        public ModifyInstanceNetworkResponse ModifyInstanceNetworkSync(ModifyInstanceNetworkRequest req)
        {
            return InternalRequestAsync<ModifyInstanceNetworkResponse>(req, "ModifyInstanceNetwork")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（ModifyInstanceSSLStatus）提供开关实例SSL的功能
        /// </summary>
        /// <param name="req"><see cref="ModifyInstanceSSLStatusRequest"/></param>
        /// <returns><see cref="ModifyInstanceSSLStatusResponse"/></returns>
        public Task<ModifyInstanceSSLStatusResponse> ModifyInstanceSSLStatus(ModifyInstanceSSLStatusRequest req)
        {
            return InternalRequestAsync<ModifyInstanceSSLStatusResponse>(req, "ModifyInstanceSSLStatus");
        }

        /// <summary>
        /// 本接口（ModifyInstanceSSLStatus）提供开关实例SSL的功能
        /// </summary>
        /// <param name="req"><see cref="ModifyInstanceSSLStatusRequest"/></param>
        /// <returns><see cref="ModifyInstanceSSLStatusResponse"/></returns>
        public ModifyInstanceSSLStatusResponse ModifyInstanceSSLStatusSync(ModifyInstanceSSLStatusRequest req)
        {
            return InternalRequestAsync<ModifyInstanceSSLStatusResponse>(req, "ModifyInstanceSSLStatus")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 新增/修改实例维护时间窗口配置
        /// </summary>
        /// <param name="req"><see cref="ModifyMaintenanceWindowRequest"/></param>
        /// <returns><see cref="ModifyMaintenanceWindowResponse"/></returns>
        public Task<ModifyMaintenanceWindowResponse> ModifyMaintenanceWindow(ModifyMaintenanceWindowRequest req)
        {
            return InternalRequestAsync<ModifyMaintenanceWindowResponse>(req, "ModifyMaintenanceWindow");
        }

        /// <summary>
        /// 新增/修改实例维护时间窗口配置
        /// </summary>
        /// <param name="req"><see cref="ModifyMaintenanceWindowRequest"/></param>
        /// <returns><see cref="ModifyMaintenanceWindowResponse"/></returns>
        public ModifyMaintenanceWindowResponse ModifyMaintenanceWindowSync(ModifyMaintenanceWindowRequest req)
        {
            return InternalRequestAsync<ModifyMaintenanceWindowResponse>(req, "ModifyMaintenanceWindow")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改密码复杂度
        /// </summary>
        /// <param name="req"><see cref="ModifyPasswordComplexityRequest"/></param>
        /// <returns><see cref="ModifyPasswordComplexityResponse"/></returns>
        public Task<ModifyPasswordComplexityResponse> ModifyPasswordComplexity(ModifyPasswordComplexityRequest req)
        {
            return InternalRequestAsync<ModifyPasswordComplexityResponse>(req, "ModifyPasswordComplexity");
        }

        /// <summary>
        /// 修改密码复杂度
        /// </summary>
        /// <param name="req"><see cref="ModifyPasswordComplexityRequest"/></param>
        /// <returns><see cref="ModifyPasswordComplexityResponse"/></returns>
        public ModifyPasswordComplexityResponse ModifyPasswordComplexitySync(ModifyPasswordComplexityRequest req)
        {
            return InternalRequestAsync<ModifyPasswordComplexityResponse>(req, "ModifyPasswordComplexity")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口(ModifyPrivileges)修改用户权限
        /// </summary>
        /// <param name="req"><see cref="ModifyUserPrivilegesRequest"/></param>
        /// <returns><see cref="ModifyUserPrivilegesResponse"/></returns>
        public Task<ModifyUserPrivilegesResponse> ModifyUserPrivileges(ModifyUserPrivilegesRequest req)
        {
            return InternalRequestAsync<ModifyUserPrivilegesResponse>(req, "ModifyUserPrivileges");
        }

        /// <summary>
        /// 本接口(ModifyPrivileges)修改用户权限
        /// </summary>
        /// <param name="req"><see cref="ModifyUserPrivilegesRequest"/></param>
        /// <returns><see cref="ModifyUserPrivilegesResponse"/></returns>
        public ModifyUserPrivilegesResponse ModifyUserPrivilegesSync(ModifyUserPrivilegesRequest req)
        {
            return InternalRequestAsync<ModifyUserPrivilegesResponse>(req, "ModifyUserPrivileges")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 重置dbaadmin账号权限
        /// </summary>
        /// <param name="req"><see cref="ResetDbaAdminPrivilegesRequest"/></param>
        /// <returns><see cref="ResetDbaAdminPrivilegesResponse"/></returns>
        public Task<ResetDbaAdminPrivilegesResponse> ResetDbaAdminPrivileges(ResetDbaAdminPrivilegesRequest req)
        {
            return InternalRequestAsync<ResetDbaAdminPrivilegesResponse>(req, "ResetDbaAdminPrivileges");
        }

        /// <summary>
        /// 重置dbaadmin账号权限
        /// </summary>
        /// <param name="req"><see cref="ResetDbaAdminPrivilegesRequest"/></param>
        /// <returns><see cref="ResetDbaAdminPrivilegesResponse"/></returns>
        public ResetDbaAdminPrivilegesResponse ResetDbaAdminPrivilegesSync(ResetDbaAdminPrivilegesRequest req)
        {
            return InternalRequestAsync<ResetDbaAdminPrivilegesResponse>(req, "ResetDbaAdminPrivileges")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（ResetUsersPassword）用于批量重置用户密码
        /// </summary>
        /// <param name="req"><see cref="ResetUsersPasswordRequest"/></param>
        /// <returns><see cref="ResetUsersPasswordResponse"/></returns>
        public Task<ResetUsersPasswordResponse> ResetUsersPassword(ResetUsersPasswordRequest req)
        {
            return InternalRequestAsync<ResetUsersPasswordResponse>(req, "ResetUsersPassword");
        }

        /// <summary>
        /// 本接口（ResetUsersPassword）用于批量重置用户密码
        /// </summary>
        /// <param name="req"><see cref="ResetUsersPasswordRequest"/></param>
        /// <returns><see cref="ResetUsersPasswordResponse"/></returns>
        public ResetUsersPasswordResponse ResetUsersPasswordSync(ResetUsersPasswordRequest req)
        {
            return InternalRequestAsync<ResetUsersPasswordResponse>(req, "ResetUsersPassword")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（RestartDBInstances）用于重启数据库实例
        /// </summary>
        /// <param name="req"><see cref="RestartDBInstancesRequest"/></param>
        /// <returns><see cref="RestartDBInstancesResponse"/></returns>
        public Task<RestartDBInstancesResponse> RestartDBInstances(RestartDBInstancesRequest req)
        {
            return InternalRequestAsync<RestartDBInstancesResponse>(req, "RestartDBInstances");
        }

        /// <summary>
        /// 本接口（RestartDBInstances）用于重启数据库实例
        /// </summary>
        /// <param name="req"><see cref="RestartDBInstancesRequest"/></param>
        /// <returns><see cref="RestartDBInstancesResponse"/></returns>
        public RestartDBInstancesResponse RestartDBInstancesSync(RestartDBInstancesRequest req)
        {
            return InternalRequestAsync<RestartDBInstancesResponse>(req, "RestartDBInstances")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（UpgradeInstance）提供纵向扩容实例功能
        /// </summary>
        /// <param name="req"><see cref="UpgradeInstanceRequest"/></param>
        /// <returns><see cref="UpgradeInstanceResponse"/></returns>
        public Task<UpgradeInstanceResponse> UpgradeInstance(UpgradeInstanceRequest req)
        {
            return InternalRequestAsync<UpgradeInstanceResponse>(req, "UpgradeInstance");
        }

        /// <summary>
        /// 本接口（UpgradeInstance）提供纵向扩容实例功能
        /// </summary>
        /// <param name="req"><see cref="UpgradeInstanceRequest"/></param>
        /// <returns><see cref="UpgradeInstanceResponse"/></returns>
        public UpgradeInstanceResponse UpgradeInstanceSync(UpgradeInstanceRequest req)
        {
            return InternalRequestAsync<UpgradeInstanceResponse>(req, "UpgradeInstance")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

    }
}
