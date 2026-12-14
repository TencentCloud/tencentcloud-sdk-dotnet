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

namespace TencentCloud.Cynosdb.V20190107
{

   using System.Threading.Tasks;
   using TencentCloud.Cynosdb.V20190107.Models;

   public class CynosdbClient : TencentCloud.Common.AbstractClient{

       private const string endpoint = "cynosdb.tencentcloudapi.com";
       private const string version = "2019-01-07";
       private const string sdkVersion = "SDK_NET_3.0.1553";

        /// <summary>
        /// Client constructor.
        /// </summary>
        /// <param name="credential">Credentials.</param>
        /// <param name="region">Region name, such as "ap-guangzhou".</param>
        public CynosdbClient(TencentCloud.Common.Credential credential, string region)
            : this(credential, region, new TencentCloud.Common.Profile.ClientProfile { Language = TencentCloud.Common.Profile.Language.ZH_CN })
        {

        }

        /// <summary>
        /// Client Constructor.
        /// </summary>
        /// <param name="credential">Credentials.</param>
        /// <param name="region">Region name, such as "ap-guangzhou".</param>
        /// <param name="profile">Client profiles.</param>
        public CynosdbClient(TencentCloud.Common.Credential credential, string region, TencentCloud.Common.Profile.ClientProfile profile)
            : base(endpoint, version, credential, region, profile)
        {
            SdkVersion = sdkVersion;
        }

        /// <summary>
        /// 本接口（ActivateInstance）用于恢复已隔离的实例访问。
        /// </summary>
        /// <param name="req"><see cref="ActivateInstanceRequest"/></param>
        /// <returns><see cref="ActivateInstanceResponse"/></returns>
        public Task<ActivateInstanceResponse> ActivateInstance(ActivateInstanceRequest req)
        {
            return InternalRequestAsync<ActivateInstanceResponse>(req, "ActivateInstance");
        }

        /// <summary>
        /// 本接口（ActivateInstance）用于恢复已隔离的实例访问。
        /// </summary>
        /// <param name="req"><see cref="ActivateInstanceRequest"/></param>
        /// <returns><see cref="ActivateInstanceResponse"/></returns>
        public ActivateInstanceResponse ActivateInstanceSync(ActivateInstanceRequest req)
        {
            return InternalRequestAsync<ActivateInstanceResponse>(req, "ActivateInstance")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 解除分析集群隔离状态
        /// </summary>
        /// <param name="req"><see cref="ActivateLibraDBClusterRequest"/></param>
        /// <returns><see cref="ActivateLibraDBClusterResponse"/></returns>
        public Task<ActivateLibraDBClusterResponse> ActivateLibraDBCluster(ActivateLibraDBClusterRequest req)
        {
            return InternalRequestAsync<ActivateLibraDBClusterResponse>(req, "ActivateLibraDBCluster");
        }

        /// <summary>
        /// 解除分析集群隔离状态
        /// </summary>
        /// <param name="req"><see cref="ActivateLibraDBClusterRequest"/></param>
        /// <returns><see cref="ActivateLibraDBClusterResponse"/></returns>
        public ActivateLibraDBClusterResponse ActivateLibraDBClusterSync(ActivateLibraDBClusterRequest req)
        {
            return InternalRequestAsync<ActivateLibraDBClusterResponse>(req, "ActivateLibraDBCluster")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（ActivateLibraDBInstance）用于解除已隔离的只读分析引擎实例。
        /// </summary>
        /// <param name="req"><see cref="ActivateLibraDBInstanceRequest"/></param>
        /// <returns><see cref="ActivateLibraDBInstanceResponse"/></returns>
        public Task<ActivateLibraDBInstanceResponse> ActivateLibraDBInstance(ActivateLibraDBInstanceRequest req)
        {
            return InternalRequestAsync<ActivateLibraDBInstanceResponse>(req, "ActivateLibraDBInstance");
        }

        /// <summary>
        /// 本接口（ActivateLibraDBInstance）用于解除已隔离的只读分析引擎实例。
        /// </summary>
        /// <param name="req"><see cref="ActivateLibraDBInstanceRequest"/></param>
        /// <returns><see cref="ActivateLibraDBInstanceResponse"/></returns>
        public ActivateLibraDBInstanceResponse ActivateLibraDBInstanceSync(ActivateLibraDBInstanceRequest req)
        {
            return InternalRequestAsync<ActivateLibraDBInstanceResponse>(req, "ActivateLibraDBInstance")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（AddClusterSlaveZone）用于对集群开启多可用区部署。
        /// </summary>
        /// <param name="req"><see cref="AddClusterSlaveZoneRequest"/></param>
        /// <returns><see cref="AddClusterSlaveZoneResponse"/></returns>
        public Task<AddClusterSlaveZoneResponse> AddClusterSlaveZone(AddClusterSlaveZoneRequest req)
        {
            return InternalRequestAsync<AddClusterSlaveZoneResponse>(req, "AddClusterSlaveZone");
        }

        /// <summary>
        /// 本接口（AddClusterSlaveZone）用于对集群开启多可用区部署。
        /// </summary>
        /// <param name="req"><see cref="AddClusterSlaveZoneRequest"/></param>
        /// <returns><see cref="AddClusterSlaveZoneResponse"/></returns>
        public AddClusterSlaveZoneResponse AddClusterSlaveZoneSync(AddClusterSlaveZoneRequest req)
        {
            return InternalRequestAsync<AddClusterSlaveZoneResponse>(req, "AddClusterSlaveZone")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（AddInstances）用于集群添加实例。
        /// </summary>
        /// <param name="req"><see cref="AddInstancesRequest"/></param>
        /// <returns><see cref="AddInstancesResponse"/></returns>
        public Task<AddInstancesResponse> AddInstances(AddInstancesRequest req)
        {
            return InternalRequestAsync<AddInstancesResponse>(req, "AddInstances");
        }

        /// <summary>
        /// 本接口（AddInstances）用于集群添加实例。
        /// </summary>
        /// <param name="req"><see cref="AddInstancesRequest"/></param>
        /// <returns><see cref="AddInstancesResponse"/></returns>
        public AddInstancesResponse AddInstancesSync(AddInstancesRequest req)
        {
            return InternalRequestAsync<AddInstancesResponse>(req, "AddInstances")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（AddLibraDBInstances）用于集群添加只读分析引擎
        /// </summary>
        /// <param name="req"><see cref="AddLibraDBInstancesRequest"/></param>
        /// <returns><see cref="AddLibraDBInstancesResponse"/></returns>
        public Task<AddLibraDBInstancesResponse> AddLibraDBInstances(AddLibraDBInstancesRequest req)
        {
            return InternalRequestAsync<AddLibraDBInstancesResponse>(req, "AddLibraDBInstances");
        }

        /// <summary>
        /// 本接口（AddLibraDBInstances）用于集群添加只读分析引擎
        /// </summary>
        /// <param name="req"><see cref="AddLibraDBInstancesRequest"/></param>
        /// <returns><see cref="AddLibraDBInstancesResponse"/></returns>
        public AddLibraDBInstancesResponse AddLibraDBInstancesSync(AddLibraDBInstancesRequest req)
        {
            return InternalRequestAsync<AddLibraDBInstancesResponse>(req, "AddLibraDBInstances")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 添加serverless集群只读实例
        /// </summary>
        /// <param name="req"><see cref="AddServerlessRoInstancesRequest"/></param>
        /// <returns><see cref="AddServerlessRoInstancesResponse"/></returns>
        public Task<AddServerlessRoInstancesResponse> AddServerlessRoInstances(AddServerlessRoInstancesRequest req)
        {
            return InternalRequestAsync<AddServerlessRoInstancesResponse>(req, "AddServerlessRoInstances");
        }

        /// <summary>
        /// 添加serverless集群只读实例
        /// </summary>
        /// <param name="req"><see cref="AddServerlessRoInstancesRequest"/></param>
        /// <returns><see cref="AddServerlessRoInstancesResponse"/></returns>
        public AddServerlessRoInstancesResponse AddServerlessRoInstancesSync(AddServerlessRoInstancesRequest req)
        {
            return InternalRequestAsync<AddServerlessRoInstancesResponse>(req, "AddServerlessRoInstances")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（AssociateSecurityGroups）用于安全组批量绑定云资源。
        /// </summary>
        /// <param name="req"><see cref="AssociateSecurityGroupsRequest"/></param>
        /// <returns><see cref="AssociateSecurityGroupsResponse"/></returns>
        public Task<AssociateSecurityGroupsResponse> AssociateSecurityGroups(AssociateSecurityGroupsRequest req)
        {
            return InternalRequestAsync<AssociateSecurityGroupsResponse>(req, "AssociateSecurityGroups");
        }

        /// <summary>
        /// 本接口（AssociateSecurityGroups）用于安全组批量绑定云资源。
        /// </summary>
        /// <param name="req"><see cref="AssociateSecurityGroupsRequest"/></param>
        /// <returns><see cref="AssociateSecurityGroupsResponse"/></returns>
        public AssociateSecurityGroupsResponse AssociateSecurityGroupsSync(AssociateSecurityGroupsRequest req)
        {
            return InternalRequestAsync<AssociateSecurityGroupsResponse>(req, "AssociateSecurityGroups")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（BindClusterResourcePackages）用于为集群绑定资源包。
        /// </summary>
        /// <param name="req"><see cref="BindClusterResourcePackagesRequest"/></param>
        /// <returns><see cref="BindClusterResourcePackagesResponse"/></returns>
        public Task<BindClusterResourcePackagesResponse> BindClusterResourcePackages(BindClusterResourcePackagesRequest req)
        {
            return InternalRequestAsync<BindClusterResourcePackagesResponse>(req, "BindClusterResourcePackages");
        }

        /// <summary>
        /// 本接口（BindClusterResourcePackages）用于为集群绑定资源包。
        /// </summary>
        /// <param name="req"><see cref="BindClusterResourcePackagesRequest"/></param>
        /// <returns><see cref="BindClusterResourcePackagesResponse"/></returns>
        public BindClusterResourcePackagesResponse BindClusterResourcePackagesSync(BindClusterResourcePackagesRequest req)
        {
            return InternalRequestAsync<BindClusterResourcePackagesResponse>(req, "BindClusterResourcePackages")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 计算修改备份保留时长后将会过期删除的备份文件列表
        /// </summary>
        /// <param name="req"><see cref="CalculateBackupSaveSecExpiresRequest"/></param>
        /// <returns><see cref="CalculateBackupSaveSecExpiresResponse"/></returns>
        public Task<CalculateBackupSaveSecExpiresResponse> CalculateBackupSaveSecExpires(CalculateBackupSaveSecExpiresRequest req)
        {
            return InternalRequestAsync<CalculateBackupSaveSecExpiresResponse>(req, "CalculateBackupSaveSecExpires");
        }

        /// <summary>
        /// 计算修改备份保留时长后将会过期删除的备份文件列表
        /// </summary>
        /// <param name="req"><see cref="CalculateBackupSaveSecExpiresRequest"/></param>
        /// <returns><see cref="CalculateBackupSaveSecExpiresResponse"/></returns>
        public CalculateBackupSaveSecExpiresResponse CalculateBackupSaveSecExpiresSync(CalculateBackupSaveSecExpiresRequest req)
        {
            return InternalRequestAsync<CalculateBackupSaveSecExpiresResponse>(req, "CalculateBackupSaveSecExpires")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 取消Serverless集群的弹性计划
        /// </summary>
        /// <param name="req"><see cref="CancelClusterServerlessScalePlanRequest"/></param>
        /// <returns><see cref="CancelClusterServerlessScalePlanResponse"/></returns>
        public Task<CancelClusterServerlessScalePlanResponse> CancelClusterServerlessScalePlan(CancelClusterServerlessScalePlanRequest req)
        {
            return InternalRequestAsync<CancelClusterServerlessScalePlanResponse>(req, "CancelClusterServerlessScalePlan");
        }

        /// <summary>
        /// 取消Serverless集群的弹性计划
        /// </summary>
        /// <param name="req"><see cref="CancelClusterServerlessScalePlanRequest"/></param>
        /// <returns><see cref="CancelClusterServerlessScalePlanResponse"/></returns>
        public CancelClusterServerlessScalePlanResponse CancelClusterServerlessScalePlanSync(CancelClusterServerlessScalePlanRequest req)
        {
            return InternalRequestAsync<CancelClusterServerlessScalePlanResponse>(req, "CancelClusterServerlessScalePlan")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 取消等待执行的任务
        /// </summary>
        /// <param name="req"><see cref="CancelTaskRequest"/></param>
        /// <returns><see cref="CancelTaskResponse"/></returns>
        public Task<CancelTaskResponse> CancelTask(CancelTaskRequest req)
        {
            return InternalRequestAsync<CancelTaskResponse>(req, "CancelTask");
        }

        /// <summary>
        /// 取消等待执行的任务
        /// </summary>
        /// <param name="req"><see cref="CancelTaskRequest"/></param>
        /// <returns><see cref="CancelTaskResponse"/></returns>
        public CancelTaskResponse CancelTaskSync(CancelTaskRequest req)
        {
            return InternalRequestAsync<CancelTaskResponse>(req, "CancelTask")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（CheckCreateLibraDBInstance）用于校验集群是否可以添加只读分析引擎实例
        /// </summary>
        /// <param name="req"><see cref="CheckCreateLibraDBInstanceRequest"/></param>
        /// <returns><see cref="CheckCreateLibraDBInstanceResponse"/></returns>
        public Task<CheckCreateLibraDBInstanceResponse> CheckCreateLibraDBInstance(CheckCreateLibraDBInstanceRequest req)
        {
            return InternalRequestAsync<CheckCreateLibraDBInstanceResponse>(req, "CheckCreateLibraDBInstance");
        }

        /// <summary>
        /// 本接口（CheckCreateLibraDBInstance）用于校验集群是否可以添加只读分析引擎实例
        /// </summary>
        /// <param name="req"><see cref="CheckCreateLibraDBInstanceRequest"/></param>
        /// <returns><see cref="CheckCreateLibraDBInstanceResponse"/></returns>
        public CheckCreateLibraDBInstanceResponse CheckCreateLibraDBInstanceSync(CheckCreateLibraDBInstanceRequest req)
        {
            return InternalRequestAsync<CheckCreateLibraDBInstanceResponse>(req, "CheckCreateLibraDBInstance")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（CheckTransferClusterZone）用于检查是否可以发起跨可用区迁移。
        /// </summary>
        /// <param name="req"><see cref="CheckTransferClusterZoneRequest"/></param>
        /// <returns><see cref="CheckTransferClusterZoneResponse"/></returns>
        public Task<CheckTransferClusterZoneResponse> CheckTransferClusterZone(CheckTransferClusterZoneRequest req)
        {
            return InternalRequestAsync<CheckTransferClusterZoneResponse>(req, "CheckTransferClusterZone");
        }

        /// <summary>
        /// 本接口（CheckTransferClusterZone）用于检查是否可以发起跨可用区迁移。
        /// </summary>
        /// <param name="req"><see cref="CheckTransferClusterZoneRequest"/></param>
        /// <returns><see cref="CheckTransferClusterZoneResponse"/></returns>
        public CheckTransferClusterZoneResponse CheckTransferClusterZoneSync(CheckTransferClusterZoneRequest req)
        {
            return InternalRequestAsync<CheckTransferClusterZoneResponse>(req, "CheckTransferClusterZone")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（CloseAuditService）用于关闭 TDSQL-C MySQL 实例的数据库审计服务。
        /// </summary>
        /// <param name="req"><see cref="CloseAuditServiceRequest"/></param>
        /// <returns><see cref="CloseAuditServiceResponse"/></returns>
        public Task<CloseAuditServiceResponse> CloseAuditService(CloseAuditServiceRequest req)
        {
            return InternalRequestAsync<CloseAuditServiceResponse>(req, "CloseAuditService");
        }

        /// <summary>
        /// 本接口（CloseAuditService）用于关闭 TDSQL-C MySQL 实例的数据库审计服务。
        /// </summary>
        /// <param name="req"><see cref="CloseAuditServiceRequest"/></param>
        /// <returns><see cref="CloseAuditServiceResponse"/></returns>
        public CloseAuditServiceResponse CloseAuditServiceSync(CloseAuditServiceRequest req)
        {
            return InternalRequestAsync<CloseAuditServiceResponse>(req, "CloseAuditService")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（CloseClusterPasswordComplexity）用于关闭集群密码复杂度。
        /// </summary>
        /// <param name="req"><see cref="CloseClusterPasswordComplexityRequest"/></param>
        /// <returns><see cref="CloseClusterPasswordComplexityResponse"/></returns>
        public Task<CloseClusterPasswordComplexityResponse> CloseClusterPasswordComplexity(CloseClusterPasswordComplexityRequest req)
        {
            return InternalRequestAsync<CloseClusterPasswordComplexityResponse>(req, "CloseClusterPasswordComplexity");
        }

        /// <summary>
        /// 本接口（CloseClusterPasswordComplexity）用于关闭集群密码复杂度。
        /// </summary>
        /// <param name="req"><see cref="CloseClusterPasswordComplexityRequest"/></param>
        /// <returns><see cref="CloseClusterPasswordComplexityResponse"/></returns>
        public CloseClusterPasswordComplexityResponse CloseClusterPasswordComplexitySync(CloseClusterPasswordComplexityRequest req)
        {
            return InternalRequestAsync<CloseClusterPasswordComplexityResponse>(req, "CloseClusterPasswordComplexity")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（CloseProxy）用于关闭集群的数据库代理服务。
        /// </summary>
        /// <param name="req"><see cref="CloseProxyRequest"/></param>
        /// <returns><see cref="CloseProxyResponse"/></returns>
        public Task<CloseProxyResponse> CloseProxy(CloseProxyRequest req)
        {
            return InternalRequestAsync<CloseProxyResponse>(req, "CloseProxy");
        }

        /// <summary>
        /// 本接口（CloseProxy）用于关闭集群的数据库代理服务。
        /// </summary>
        /// <param name="req"><see cref="CloseProxyRequest"/></param>
        /// <returns><see cref="CloseProxyResponse"/></returns>
        public CloseProxyResponse CloseProxySync(CloseProxyRequest req)
        {
            return InternalRequestAsync<CloseProxyResponse>(req, "CloseProxy")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（CloseProxyEndPoint）用于关闭数据库代理连接地址。
        /// </summary>
        /// <param name="req"><see cref="CloseProxyEndPointRequest"/></param>
        /// <returns><see cref="CloseProxyEndPointResponse"/></returns>
        public Task<CloseProxyEndPointResponse> CloseProxyEndPoint(CloseProxyEndPointRequest req)
        {
            return InternalRequestAsync<CloseProxyEndPointResponse>(req, "CloseProxyEndPoint");
        }

        /// <summary>
        /// 本接口（CloseProxyEndPoint）用于关闭数据库代理连接地址。
        /// </summary>
        /// <param name="req"><see cref="CloseProxyEndPointRequest"/></param>
        /// <returns><see cref="CloseProxyEndPointResponse"/></returns>
        public CloseProxyEndPointResponse CloseProxyEndPointSync(CloseProxyEndPointRequest req)
        {
            return InternalRequestAsync<CloseProxyEndPointResponse>(req, "CloseProxyEndPoint")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 关闭SSL加密
        /// </summary>
        /// <param name="req"><see cref="CloseSSLRequest"/></param>
        /// <returns><see cref="CloseSSLResponse"/></returns>
        public Task<CloseSSLResponse> CloseSSL(CloseSSLRequest req)
        {
            return InternalRequestAsync<CloseSSLResponse>(req, "CloseSSL");
        }

        /// <summary>
        /// 关闭SSL加密
        /// </summary>
        /// <param name="req"><see cref="CloseSSLRequest"/></param>
        /// <returns><see cref="CloseSSLResponse"/></returns>
        public CloseSSLResponse CloseSSLSync(CloseSSLRequest req)
        {
            return InternalRequestAsync<CloseSSLResponse>(req, "CloseSSL")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（CloseWan）用于关闭外网。
        /// </summary>
        /// <param name="req"><see cref="CloseWanRequest"/></param>
        /// <returns><see cref="CloseWanResponse"/></returns>
        public Task<CloseWanResponse> CloseWan(CloseWanRequest req)
        {
            return InternalRequestAsync<CloseWanResponse>(req, "CloseWan");
        }

        /// <summary>
        /// 本接口（CloseWan）用于关闭外网。
        /// </summary>
        /// <param name="req"><see cref="CloseWanRequest"/></param>
        /// <returns><see cref="CloseWanResponse"/></returns>
        public CloseWanResponse CloseWanSync(CloseWanRequest req)
        {
            return InternalRequestAsync<CloseWanResponse>(req, "CloseWan")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 将备份文件复制到指定的备份保险箱
        /// </summary>
        /// <param name="req"><see cref="CopyBackupToVaultRequest"/></param>
        /// <returns><see cref="CopyBackupToVaultResponse"/></returns>
        public Task<CopyBackupToVaultResponse> CopyBackupToVault(CopyBackupToVaultRequest req)
        {
            return InternalRequestAsync<CopyBackupToVaultResponse>(req, "CopyBackupToVault");
        }

        /// <summary>
        /// 将备份文件复制到指定的备份保险箱
        /// </summary>
        /// <param name="req"><see cref="CopyBackupToVaultRequest"/></param>
        /// <returns><see cref="CopyBackupToVaultResponse"/></returns>
        public CopyBackupToVaultResponse CopyBackupToVaultSync(CopyBackupToVaultRequest req)
        {
            return InternalRequestAsync<CopyBackupToVaultResponse>(req, "CopyBackupToVault")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（CopyClusterPasswordComplexity）用于复制集群密码复杂度。
        /// </summary>
        /// <param name="req"><see cref="CopyClusterPasswordComplexityRequest"/></param>
        /// <returns><see cref="CopyClusterPasswordComplexityResponse"/></returns>
        public Task<CopyClusterPasswordComplexityResponse> CopyClusterPasswordComplexity(CopyClusterPasswordComplexityRequest req)
        {
            return InternalRequestAsync<CopyClusterPasswordComplexityResponse>(req, "CopyClusterPasswordComplexity");
        }

        /// <summary>
        /// 本接口（CopyClusterPasswordComplexity）用于复制集群密码复杂度。
        /// </summary>
        /// <param name="req"><see cref="CopyClusterPasswordComplexityRequest"/></param>
        /// <returns><see cref="CopyClusterPasswordComplexityResponse"/></returns>
        public CopyClusterPasswordComplexityResponse CopyClusterPasswordComplexitySync(CopyClusterPasswordComplexityRequest req)
        {
            return InternalRequestAsync<CopyClusterPasswordComplexityResponse>(req, "CopyClusterPasswordComplexity")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（CreateAccounts）用于创建用户账号。
        /// </summary>
        /// <param name="req"><see cref="CreateAccountsRequest"/></param>
        /// <returns><see cref="CreateAccountsResponse"/></returns>
        public Task<CreateAccountsResponse> CreateAccounts(CreateAccountsRequest req)
        {
            return InternalRequestAsync<CreateAccountsResponse>(req, "CreateAccounts");
        }

        /// <summary>
        /// 本接口（CreateAccounts）用于创建用户账号。
        /// </summary>
        /// <param name="req"><see cref="CreateAccountsRequest"/></param>
        /// <returns><see cref="CreateAccountsResponse"/></returns>
        public CreateAccountsResponse CreateAccountsSync(CreateAccountsRequest req)
        {
            return InternalRequestAsync<CreateAccountsResponse>(req, "CreateAccounts")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口(CreateAuditLogFile)用于创建云数据库实例的审计日志文件。
        /// </summary>
        /// <param name="req"><see cref="CreateAuditLogFileRequest"/></param>
        /// <returns><see cref="CreateAuditLogFileResponse"/></returns>
        public Task<CreateAuditLogFileResponse> CreateAuditLogFile(CreateAuditLogFileRequest req)
        {
            return InternalRequestAsync<CreateAuditLogFileResponse>(req, "CreateAuditLogFile");
        }

        /// <summary>
        /// 本接口(CreateAuditLogFile)用于创建云数据库实例的审计日志文件。
        /// </summary>
        /// <param name="req"><see cref="CreateAuditLogFileRequest"/></param>
        /// <returns><see cref="CreateAuditLogFileResponse"/></returns>
        public CreateAuditLogFileResponse CreateAuditLogFileSync(CreateAuditLogFileRequest req)
        {
            return InternalRequestAsync<CreateAuditLogFileResponse>(req, "CreateAuditLogFile")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（CreateAuditRuleTemplate）用于创建审计规则模板。
        /// </summary>
        /// <param name="req"><see cref="CreateAuditRuleTemplateRequest"/></param>
        /// <returns><see cref="CreateAuditRuleTemplateResponse"/></returns>
        public Task<CreateAuditRuleTemplateResponse> CreateAuditRuleTemplate(CreateAuditRuleTemplateRequest req)
        {
            return InternalRequestAsync<CreateAuditRuleTemplateResponse>(req, "CreateAuditRuleTemplate");
        }

        /// <summary>
        /// 本接口（CreateAuditRuleTemplate）用于创建审计规则模板。
        /// </summary>
        /// <param name="req"><see cref="CreateAuditRuleTemplateRequest"/></param>
        /// <returns><see cref="CreateAuditRuleTemplateResponse"/></returns>
        public CreateAuditRuleTemplateResponse CreateAuditRuleTemplateSync(CreateAuditRuleTemplateRequest req)
        {
            return InternalRequestAsync<CreateAuditRuleTemplateResponse>(req, "CreateAuditRuleTemplate")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（CreateBackup）用于为集群创建手动备份。
        /// </summary>
        /// <param name="req"><see cref="CreateBackupRequest"/></param>
        /// <returns><see cref="CreateBackupResponse"/></returns>
        public Task<CreateBackupResponse> CreateBackup(CreateBackupRequest req)
        {
            return InternalRequestAsync<CreateBackupResponse>(req, "CreateBackup");
        }

        /// <summary>
        /// 本接口（CreateBackup）用于为集群创建手动备份。
        /// </summary>
        /// <param name="req"><see cref="CreateBackupRequest"/></param>
        /// <returns><see cref="CreateBackupResponse"/></returns>
        public CreateBackupResponse CreateBackupSync(CreateBackupRequest req)
        {
            return InternalRequestAsync<CreateBackupResponse>(req, "CreateBackup")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（CreateCLSDelivery）用于创建日志投递。
        /// </summary>
        /// <param name="req"><see cref="CreateCLSDeliveryRequest"/></param>
        /// <returns><see cref="CreateCLSDeliveryResponse"/></returns>
        public Task<CreateCLSDeliveryResponse> CreateCLSDelivery(CreateCLSDeliveryRequest req)
        {
            return InternalRequestAsync<CreateCLSDeliveryResponse>(req, "CreateCLSDelivery");
        }

        /// <summary>
        /// 本接口（CreateCLSDelivery）用于创建日志投递。
        /// </summary>
        /// <param name="req"><see cref="CreateCLSDeliveryRequest"/></param>
        /// <returns><see cref="CreateCLSDeliveryResponse"/></returns>
        public CreateCLSDeliveryResponse CreateCLSDeliverySync(CreateCLSDeliveryRequest req)
        {
            return InternalRequestAsync<CreateCLSDeliveryResponse>(req, "CreateCLSDelivery")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（CreateClusterDatabase）用于创建数据库。
        /// </summary>
        /// <param name="req"><see cref="CreateClusterDatabaseRequest"/></param>
        /// <returns><see cref="CreateClusterDatabaseResponse"/></returns>
        public Task<CreateClusterDatabaseResponse> CreateClusterDatabase(CreateClusterDatabaseRequest req)
        {
            return InternalRequestAsync<CreateClusterDatabaseResponse>(req, "CreateClusterDatabase");
        }

        /// <summary>
        /// 本接口（CreateClusterDatabase）用于创建数据库。
        /// </summary>
        /// <param name="req"><see cref="CreateClusterDatabaseRequest"/></param>
        /// <returns><see cref="CreateClusterDatabaseResponse"/></returns>
        public CreateClusterDatabaseResponse CreateClusterDatabaseSync(CreateClusterDatabaseRequest req)
        {
            return InternalRequestAsync<CreateClusterDatabaseResponse>(req, "CreateClusterDatabase")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建集群的周期弹性策略
        /// </summary>
        /// <param name="req"><see cref="CreateClusterPeriodScalePolicyRequest"/></param>
        /// <returns><see cref="CreateClusterPeriodScalePolicyResponse"/></returns>
        public Task<CreateClusterPeriodScalePolicyResponse> CreateClusterPeriodScalePolicy(CreateClusterPeriodScalePolicyRequest req)
        {
            return InternalRequestAsync<CreateClusterPeriodScalePolicyResponse>(req, "CreateClusterPeriodScalePolicy");
        }

        /// <summary>
        /// 创建集群的周期弹性策略
        /// </summary>
        /// <param name="req"><see cref="CreateClusterPeriodScalePolicyRequest"/></param>
        /// <returns><see cref="CreateClusterPeriodScalePolicyResponse"/></returns>
        public CreateClusterPeriodScalePolicyResponse CreateClusterPeriodScalePolicySync(CreateClusterPeriodScalePolicyRequest req)
        {
            return InternalRequestAsync<CreateClusterPeriodScalePolicyResponse>(req, "CreateClusterPeriodScalePolicy")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（CreateClusters）用于新购集群。
        /// </summary>
        /// <param name="req"><see cref="CreateClustersRequest"/></param>
        /// <returns><see cref="CreateClustersResponse"/></returns>
        public Task<CreateClustersResponse> CreateClusters(CreateClustersRequest req)
        {
            return InternalRequestAsync<CreateClustersResponse>(req, "CreateClusters");
        }

        /// <summary>
        /// 本接口（CreateClusters）用于新购集群。
        /// </summary>
        /// <param name="req"><see cref="CreateClustersRequest"/></param>
        /// <returns><see cref="CreateClustersResponse"/></returns>
        public CreateClustersResponse CreateClustersSync(CreateClustersRequest req)
        {
            return InternalRequestAsync<CreateClustersResponse>(req, "CreateClusters")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（CreateClusters）用于新购集群。
        /// </summary>
        /// <param name="req"><see cref="CreateIntegrateClusterRequest"/></param>
        /// <returns><see cref="CreateIntegrateClusterResponse"/></returns>
        public Task<CreateIntegrateClusterResponse> CreateIntegrateCluster(CreateIntegrateClusterRequest req)
        {
            return InternalRequestAsync<CreateIntegrateClusterResponse>(req, "CreateIntegrateCluster");
        }

        /// <summary>
        /// 本接口（CreateClusters）用于新购集群。
        /// </summary>
        /// <param name="req"><see cref="CreateIntegrateClusterRequest"/></param>
        /// <returns><see cref="CreateIntegrateClusterResponse"/></returns>
        public CreateIntegrateClusterResponse CreateIntegrateClusterSync(CreateIntegrateClusterRequest req)
        {
            return InternalRequestAsync<CreateIntegrateClusterResponse>(req, "CreateIntegrateCluster")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（CreateLibraDBClusterAccounts）用于创建分析集群账号
        /// </summary>
        /// <param name="req"><see cref="CreateLibraDBClusterAccountsRequest"/></param>
        /// <returns><see cref="CreateLibraDBClusterAccountsResponse"/></returns>
        public Task<CreateLibraDBClusterAccountsResponse> CreateLibraDBClusterAccounts(CreateLibraDBClusterAccountsRequest req)
        {
            return InternalRequestAsync<CreateLibraDBClusterAccountsResponse>(req, "CreateLibraDBClusterAccounts");
        }

        /// <summary>
        /// 本接口（CreateLibraDBClusterAccounts）用于创建分析集群账号
        /// </summary>
        /// <param name="req"><see cref="CreateLibraDBClusterAccountsRequest"/></param>
        /// <returns><see cref="CreateLibraDBClusterAccountsResponse"/></returns>
        public CreateLibraDBClusterAccountsResponse CreateLibraDBClusterAccountsSync(CreateLibraDBClusterAccountsRequest req)
        {
            return InternalRequestAsync<CreateLibraDBClusterAccountsResponse>(req, "CreateLibraDBClusterAccounts")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建 TDSQL-C 分析集群
        /// </summary>
        /// <param name="req"><see cref="CreateLibraDBClustersRequest"/></param>
        /// <returns><see cref="CreateLibraDBClustersResponse"/></returns>
        public Task<CreateLibraDBClustersResponse> CreateLibraDBClusters(CreateLibraDBClustersRequest req)
        {
            return InternalRequestAsync<CreateLibraDBClustersResponse>(req, "CreateLibraDBClusters");
        }

        /// <summary>
        /// 创建 TDSQL-C 分析集群
        /// </summary>
        /// <param name="req"><see cref="CreateLibraDBClustersRequest"/></param>
        /// <returns><see cref="CreateLibraDBClustersResponse"/></returns>
        public CreateLibraDBClustersResponse CreateLibraDBClustersSync(CreateLibraDBClustersRequest req)
        {
            return InternalRequestAsync<CreateLibraDBClustersResponse>(req, "CreateLibraDBClusters")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（CreateParamTemplate）用于创建参数模板。
        /// </summary>
        /// <param name="req"><see cref="CreateParamTemplateRequest"/></param>
        /// <returns><see cref="CreateParamTemplateResponse"/></returns>
        public Task<CreateParamTemplateResponse> CreateParamTemplate(CreateParamTemplateRequest req)
        {
            return InternalRequestAsync<CreateParamTemplateResponse>(req, "CreateParamTemplate");
        }

        /// <summary>
        /// 本接口（CreateParamTemplate）用于创建参数模板。
        /// </summary>
        /// <param name="req"><see cref="CreateParamTemplateRequest"/></param>
        /// <returns><see cref="CreateParamTemplateResponse"/></returns>
        public CreateParamTemplateResponse CreateParamTemplateSync(CreateParamTemplateRequest req)
        {
            return InternalRequestAsync<CreateParamTemplateResponse>(req, "CreateParamTemplate")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（CreateProxy）用于开启集群的数据库代理。
        /// </summary>
        /// <param name="req"><see cref="CreateProxyRequest"/></param>
        /// <returns><see cref="CreateProxyResponse"/></returns>
        public Task<CreateProxyResponse> CreateProxy(CreateProxyRequest req)
        {
            return InternalRequestAsync<CreateProxyResponse>(req, "CreateProxy");
        }

        /// <summary>
        /// 本接口（CreateProxy）用于开启集群的数据库代理。
        /// </summary>
        /// <param name="req"><see cref="CreateProxyRequest"/></param>
        /// <returns><see cref="CreateProxyResponse"/></returns>
        public CreateProxyResponse CreateProxySync(CreateProxyRequest req)
        {
            return InternalRequestAsync<CreateProxyResponse>(req, "CreateProxy")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（CreateProxyEndPoint）用于创建数据库代理连接点。
        /// </summary>
        /// <param name="req"><see cref="CreateProxyEndPointRequest"/></param>
        /// <returns><see cref="CreateProxyEndPointResponse"/></returns>
        public Task<CreateProxyEndPointResponse> CreateProxyEndPoint(CreateProxyEndPointRequest req)
        {
            return InternalRequestAsync<CreateProxyEndPointResponse>(req, "CreateProxyEndPoint");
        }

        /// <summary>
        /// 本接口（CreateProxyEndPoint）用于创建数据库代理连接点。
        /// </summary>
        /// <param name="req"><see cref="CreateProxyEndPointRequest"/></param>
        /// <returns><see cref="CreateProxyEndPointResponse"/></returns>
        public CreateProxyEndPointResponse CreateProxyEndPointSync(CreateProxyEndPointRequest req)
        {
            return InternalRequestAsync<CreateProxyEndPointResponse>(req, "CreateProxyEndPoint")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（CreateProxyEndPoints）用于批量创建数据库代理连接点。
        /// </summary>
        /// <param name="req"><see cref="CreateProxyEndPointsRequest"/></param>
        /// <returns><see cref="CreateProxyEndPointsResponse"/></returns>
        public Task<CreateProxyEndPointsResponse> CreateProxyEndPoints(CreateProxyEndPointsRequest req)
        {
            return InternalRequestAsync<CreateProxyEndPointsResponse>(req, "CreateProxyEndPoints");
        }

        /// <summary>
        /// 本接口（CreateProxyEndPoints）用于批量创建数据库代理连接点。
        /// </summary>
        /// <param name="req"><see cref="CreateProxyEndPointsRequest"/></param>
        /// <returns><see cref="CreateProxyEndPointsResponse"/></returns>
        public CreateProxyEndPointsResponse CreateProxyEndPointsSync(CreateProxyEndPointsRequest req)
        {
            return InternalRequestAsync<CreateProxyEndPointsResponse>(req, "CreateProxyEndPoints")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（CreateResourcePackage）用于新购资源包。
        /// </summary>
        /// <param name="req"><see cref="CreateResourcePackageRequest"/></param>
        /// <returns><see cref="CreateResourcePackageResponse"/></returns>
        public Task<CreateResourcePackageResponse> CreateResourcePackage(CreateResourcePackageRequest req)
        {
            return InternalRequestAsync<CreateResourcePackageResponse>(req, "CreateResourcePackage");
        }

        /// <summary>
        /// 本接口（CreateResourcePackage）用于新购资源包。
        /// </summary>
        /// <param name="req"><see cref="CreateResourcePackageRequest"/></param>
        /// <returns><see cref="CreateResourcePackageResponse"/></returns>
        public CreateResourcePackageResponse CreateResourcePackageSync(CreateResourcePackageRequest req)
        {
            return InternalRequestAsync<CreateResourcePackageResponse>(req, "CreateResourcePackage")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建备份保险箱
        /// </summary>
        /// <param name="req"><see cref="CreateVaultRequest"/></param>
        /// <returns><see cref="CreateVaultResponse"/></returns>
        public Task<CreateVaultResponse> CreateVault(CreateVaultRequest req)
        {
            return InternalRequestAsync<CreateVaultResponse>(req, "CreateVault");
        }

        /// <summary>
        /// 创建备份保险箱
        /// </summary>
        /// <param name="req"><see cref="CreateVaultRequest"/></param>
        /// <returns><see cref="CreateVaultResponse"/></returns>
        public CreateVaultResponse CreateVaultSync(CreateVaultRequest req)
        {
            return InternalRequestAsync<CreateVaultResponse>(req, "CreateVault")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（DeleteAccounts）用于删除用户账号。
        /// </summary>
        /// <param name="req"><see cref="DeleteAccountsRequest"/></param>
        /// <returns><see cref="DeleteAccountsResponse"/></returns>
        public Task<DeleteAccountsResponse> DeleteAccounts(DeleteAccountsRequest req)
        {
            return InternalRequestAsync<DeleteAccountsResponse>(req, "DeleteAccounts");
        }

        /// <summary>
        /// 本接口（DeleteAccounts）用于删除用户账号。
        /// </summary>
        /// <param name="req"><see cref="DeleteAccountsRequest"/></param>
        /// <returns><see cref="DeleteAccountsResponse"/></returns>
        public DeleteAccountsResponse DeleteAccountsSync(DeleteAccountsRequest req)
        {
            return InternalRequestAsync<DeleteAccountsResponse>(req, "DeleteAccounts")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（DeleteAuditLogFile）用于删除云数据库实例的审计日志文件。
        /// </summary>
        /// <param name="req"><see cref="DeleteAuditLogFileRequest"/></param>
        /// <returns><see cref="DeleteAuditLogFileResponse"/></returns>
        public Task<DeleteAuditLogFileResponse> DeleteAuditLogFile(DeleteAuditLogFileRequest req)
        {
            return InternalRequestAsync<DeleteAuditLogFileResponse>(req, "DeleteAuditLogFile");
        }

        /// <summary>
        /// 本接口（DeleteAuditLogFile）用于删除云数据库实例的审计日志文件。
        /// </summary>
        /// <param name="req"><see cref="DeleteAuditLogFileRequest"/></param>
        /// <returns><see cref="DeleteAuditLogFileResponse"/></returns>
        public DeleteAuditLogFileResponse DeleteAuditLogFileSync(DeleteAuditLogFileRequest req)
        {
            return InternalRequestAsync<DeleteAuditLogFileResponse>(req, "DeleteAuditLogFile")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（DeleteAuditRuleTemplates）用于删除审计规则模板。
        /// </summary>
        /// <param name="req"><see cref="DeleteAuditRuleTemplatesRequest"/></param>
        /// <returns><see cref="DeleteAuditRuleTemplatesResponse"/></returns>
        public Task<DeleteAuditRuleTemplatesResponse> DeleteAuditRuleTemplates(DeleteAuditRuleTemplatesRequest req)
        {
            return InternalRequestAsync<DeleteAuditRuleTemplatesResponse>(req, "DeleteAuditRuleTemplates");
        }

        /// <summary>
        /// 本接口（DeleteAuditRuleTemplates）用于删除审计规则模板。
        /// </summary>
        /// <param name="req"><see cref="DeleteAuditRuleTemplatesRequest"/></param>
        /// <returns><see cref="DeleteAuditRuleTemplatesResponse"/></returns>
        public DeleteAuditRuleTemplatesResponse DeleteAuditRuleTemplatesSync(DeleteAuditRuleTemplatesRequest req)
        {
            return InternalRequestAsync<DeleteAuditRuleTemplatesResponse>(req, "DeleteAuditRuleTemplates")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（DeleteBackup）用于为集群删除手动备份，无法删除自动备份。
        /// </summary>
        /// <param name="req"><see cref="DeleteBackupRequest"/></param>
        /// <returns><see cref="DeleteBackupResponse"/></returns>
        public Task<DeleteBackupResponse> DeleteBackup(DeleteBackupRequest req)
        {
            return InternalRequestAsync<DeleteBackupResponse>(req, "DeleteBackup");
        }

        /// <summary>
        /// 本接口（DeleteBackup）用于为集群删除手动备份，无法删除自动备份。
        /// </summary>
        /// <param name="req"><see cref="DeleteBackupRequest"/></param>
        /// <returns><see cref="DeleteBackupResponse"/></returns>
        public DeleteBackupResponse DeleteBackupSync(DeleteBackupRequest req)
        {
            return InternalRequestAsync<DeleteBackupResponse>(req, "DeleteBackup")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 从备份保险箱中删除指定的备份文件
        /// </summary>
        /// <param name="req"><see cref="DeleteBackupVaultRequest"/></param>
        /// <returns><see cref="DeleteBackupVaultResponse"/></returns>
        public Task<DeleteBackupVaultResponse> DeleteBackupVault(DeleteBackupVaultRequest req)
        {
            return InternalRequestAsync<DeleteBackupVaultResponse>(req, "DeleteBackupVault");
        }

        /// <summary>
        /// 从备份保险箱中删除指定的备份文件
        /// </summary>
        /// <param name="req"><see cref="DeleteBackupVaultRequest"/></param>
        /// <returns><see cref="DeleteBackupVaultResponse"/></returns>
        public DeleteBackupVaultResponse DeleteBackupVaultSync(DeleteBackupVaultRequest req)
        {
            return InternalRequestAsync<DeleteBackupVaultResponse>(req, "DeleteBackupVault")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（DeleteCLSDelivery）用于删除日志投递。
        /// </summary>
        /// <param name="req"><see cref="DeleteCLSDeliveryRequest"/></param>
        /// <returns><see cref="DeleteCLSDeliveryResponse"/></returns>
        public Task<DeleteCLSDeliveryResponse> DeleteCLSDelivery(DeleteCLSDeliveryRequest req)
        {
            return InternalRequestAsync<DeleteCLSDeliveryResponse>(req, "DeleteCLSDelivery");
        }

        /// <summary>
        /// 本接口（DeleteCLSDelivery）用于删除日志投递。
        /// </summary>
        /// <param name="req"><see cref="DeleteCLSDeliveryRequest"/></param>
        /// <returns><see cref="DeleteCLSDeliveryResponse"/></returns>
        public DeleteCLSDeliveryResponse DeleteCLSDeliverySync(DeleteCLSDeliveryRequest req)
        {
            return InternalRequestAsync<DeleteCLSDeliveryResponse>(req, "DeleteCLSDelivery")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（DeleteClusterDatabase）用于删除数据库。
        /// </summary>
        /// <param name="req"><see cref="DeleteClusterDatabaseRequest"/></param>
        /// <returns><see cref="DeleteClusterDatabaseResponse"/></returns>
        public Task<DeleteClusterDatabaseResponse> DeleteClusterDatabase(DeleteClusterDatabaseRequest req)
        {
            return InternalRequestAsync<DeleteClusterDatabaseResponse>(req, "DeleteClusterDatabase");
        }

        /// <summary>
        /// 本接口（DeleteClusterDatabase）用于删除数据库。
        /// </summary>
        /// <param name="req"><see cref="DeleteClusterDatabaseRequest"/></param>
        /// <returns><see cref="DeleteClusterDatabaseResponse"/></returns>
        public DeleteClusterDatabaseResponse DeleteClusterDatabaseSync(DeleteClusterDatabaseRequest req)
        {
            return InternalRequestAsync<DeleteClusterDatabaseResponse>(req, "DeleteClusterDatabase")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除周期弹性策略
        /// </summary>
        /// <param name="req"><see cref="DeleteClusterPeriodScalePolicyRequest"/></param>
        /// <returns><see cref="DeleteClusterPeriodScalePolicyResponse"/></returns>
        public Task<DeleteClusterPeriodScalePolicyResponse> DeleteClusterPeriodScalePolicy(DeleteClusterPeriodScalePolicyRequest req)
        {
            return InternalRequestAsync<DeleteClusterPeriodScalePolicyResponse>(req, "DeleteClusterPeriodScalePolicy");
        }

        /// <summary>
        /// 删除周期弹性策略
        /// </summary>
        /// <param name="req"><see cref="DeleteClusterPeriodScalePolicyRequest"/></param>
        /// <returns><see cref="DeleteClusterPeriodScalePolicyResponse"/></returns>
        public DeleteClusterPeriodScalePolicyResponse DeleteClusterPeriodScalePolicySync(DeleteClusterPeriodScalePolicyRequest req)
        {
            return InternalRequestAsync<DeleteClusterPeriodScalePolicyResponse>(req, "DeleteClusterPeriodScalePolicy")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（DeleteClusterSaveBackup）用于为集群删除遗留备份
        /// </summary>
        /// <param name="req"><see cref="DeleteClusterSaveBackupRequest"/></param>
        /// <returns><see cref="DeleteClusterSaveBackupResponse"/></returns>
        public Task<DeleteClusterSaveBackupResponse> DeleteClusterSaveBackup(DeleteClusterSaveBackupRequest req)
        {
            return InternalRequestAsync<DeleteClusterSaveBackupResponse>(req, "DeleteClusterSaveBackup");
        }

        /// <summary>
        /// 本接口（DeleteClusterSaveBackup）用于为集群删除遗留备份
        /// </summary>
        /// <param name="req"><see cref="DeleteClusterSaveBackupRequest"/></param>
        /// <returns><see cref="DeleteClusterSaveBackupResponse"/></returns>
        public DeleteClusterSaveBackupResponse DeleteClusterSaveBackupSync(DeleteClusterSaveBackupRequest req)
        {
            return InternalRequestAsync<DeleteClusterSaveBackupResponse>(req, "DeleteClusterSaveBackup")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除 TDSQL-C 分析集群
        /// </summary>
        /// <param name="req"><see cref="DeleteLibraDBClusterRequest"/></param>
        /// <returns><see cref="DeleteLibraDBClusterResponse"/></returns>
        public Task<DeleteLibraDBClusterResponse> DeleteLibraDBCluster(DeleteLibraDBClusterRequest req)
        {
            return InternalRequestAsync<DeleteLibraDBClusterResponse>(req, "DeleteLibraDBCluster");
        }

        /// <summary>
        /// 删除 TDSQL-C 分析集群
        /// </summary>
        /// <param name="req"><see cref="DeleteLibraDBClusterRequest"/></param>
        /// <returns><see cref="DeleteLibraDBClusterResponse"/></returns>
        public DeleteLibraDBClusterResponse DeleteLibraDBClusterSync(DeleteLibraDBClusterRequest req)
        {
            return InternalRequestAsync<DeleteLibraDBClusterResponse>(req, "DeleteLibraDBCluster")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（DeleteLibraDBClusterAccounts）用于删除分析集群账号
        /// </summary>
        /// <param name="req"><see cref="DeleteLibraDBClusterAccountsRequest"/></param>
        /// <returns><see cref="DeleteLibraDBClusterAccountsResponse"/></returns>
        public Task<DeleteLibraDBClusterAccountsResponse> DeleteLibraDBClusterAccounts(DeleteLibraDBClusterAccountsRequest req)
        {
            return InternalRequestAsync<DeleteLibraDBClusterAccountsResponse>(req, "DeleteLibraDBClusterAccounts");
        }

        /// <summary>
        /// 本接口（DeleteLibraDBClusterAccounts）用于删除分析集群账号
        /// </summary>
        /// <param name="req"><see cref="DeleteLibraDBClusterAccountsRequest"/></param>
        /// <returns><see cref="DeleteLibraDBClusterAccountsResponse"/></returns>
        public DeleteLibraDBClusterAccountsResponse DeleteLibraDBClusterAccountsSync(DeleteLibraDBClusterAccountsRequest req)
        {
            return InternalRequestAsync<DeleteLibraDBClusterAccountsResponse>(req, "DeleteLibraDBClusterAccounts")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（DeleteParamTemplate）用于删除用户创建的参数模板。
        /// </summary>
        /// <param name="req"><see cref="DeleteParamTemplateRequest"/></param>
        /// <returns><see cref="DeleteParamTemplateResponse"/></returns>
        public Task<DeleteParamTemplateResponse> DeleteParamTemplate(DeleteParamTemplateRequest req)
        {
            return InternalRequestAsync<DeleteParamTemplateResponse>(req, "DeleteParamTemplate");
        }

        /// <summary>
        /// 本接口（DeleteParamTemplate）用于删除用户创建的参数模板。
        /// </summary>
        /// <param name="req"><see cref="DeleteParamTemplateRequest"/></param>
        /// <returns><see cref="DeleteParamTemplateResponse"/></returns>
        public DeleteParamTemplateResponse DeleteParamTemplateSync(DeleteParamTemplateRequest req)
        {
            return InternalRequestAsync<DeleteParamTemplateResponse>(req, "DeleteParamTemplate")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 批量删除备份保险箱
        /// </summary>
        /// <param name="req"><see cref="DeleteVaultsRequest"/></param>
        /// <returns><see cref="DeleteVaultsResponse"/></returns>
        public Task<DeleteVaultsResponse> DeleteVaults(DeleteVaultsRequest req)
        {
            return InternalRequestAsync<DeleteVaultsResponse>(req, "DeleteVaults");
        }

        /// <summary>
        /// 批量删除备份保险箱
        /// </summary>
        /// <param name="req"><see cref="DeleteVaultsRequest"/></param>
        /// <returns><see cref="DeleteVaultsResponse"/></returns>
        public DeleteVaultsResponse DeleteVaultsSync(DeleteVaultsRequest req)
        {
            return InternalRequestAsync<DeleteVaultsResponse>(req, "DeleteVaults")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（DescribeAccountAllGrantPrivileges）用于查询账号所有可授予的权限。
        /// </summary>
        /// <param name="req"><see cref="DescribeAccountAllGrantPrivilegesRequest"/></param>
        /// <returns><see cref="DescribeAccountAllGrantPrivilegesResponse"/></returns>
        public Task<DescribeAccountAllGrantPrivilegesResponse> DescribeAccountAllGrantPrivileges(DescribeAccountAllGrantPrivilegesRequest req)
        {
            return InternalRequestAsync<DescribeAccountAllGrantPrivilegesResponse>(req, "DescribeAccountAllGrantPrivileges");
        }

        /// <summary>
        /// 本接口（DescribeAccountAllGrantPrivileges）用于查询账号所有可授予的权限。
        /// </summary>
        /// <param name="req"><see cref="DescribeAccountAllGrantPrivilegesRequest"/></param>
        /// <returns><see cref="DescribeAccountAllGrantPrivilegesResponse"/></returns>
        public DescribeAccountAllGrantPrivilegesResponse DescribeAccountAllGrantPrivilegesSync(DescribeAccountAllGrantPrivilegesRequest req)
        {
            return InternalRequestAsync<DescribeAccountAllGrantPrivilegesResponse>(req, "DescribeAccountAllGrantPrivileges")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（DescribeAccountPrivileges）用于查询账号已有权限。
        /// </summary>
        /// <param name="req"><see cref="DescribeAccountPrivilegesRequest"/></param>
        /// <returns><see cref="DescribeAccountPrivilegesResponse"/></returns>
        public Task<DescribeAccountPrivilegesResponse> DescribeAccountPrivileges(DescribeAccountPrivilegesRequest req)
        {
            return InternalRequestAsync<DescribeAccountPrivilegesResponse>(req, "DescribeAccountPrivileges");
        }

        /// <summary>
        /// 本接口（DescribeAccountPrivileges）用于查询账号已有权限。
        /// </summary>
        /// <param name="req"><see cref="DescribeAccountPrivilegesRequest"/></param>
        /// <returns><see cref="DescribeAccountPrivilegesResponse"/></returns>
        public DescribeAccountPrivilegesResponse DescribeAccountPrivilegesSync(DescribeAccountPrivilegesRequest req)
        {
            return InternalRequestAsync<DescribeAccountPrivilegesResponse>(req, "DescribeAccountPrivileges")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（DescribeAccounts）用于查询数据库账号列表。
        /// </summary>
        /// <param name="req"><see cref="DescribeAccountsRequest"/></param>
        /// <returns><see cref="DescribeAccountsResponse"/></returns>
        public Task<DescribeAccountsResponse> DescribeAccounts(DescribeAccountsRequest req)
        {
            return InternalRequestAsync<DescribeAccountsResponse>(req, "DescribeAccounts");
        }

        /// <summary>
        /// 本接口（DescribeAccounts）用于查询数据库账号列表。
        /// </summary>
        /// <param name="req"><see cref="DescribeAccountsRequest"/></param>
        /// <returns><see cref="DescribeAccountsResponse"/></returns>
        public DescribeAccountsResponse DescribeAccountsSync(DescribeAccountsRequest req)
        {
            return InternalRequestAsync<DescribeAccountsResponse>(req, "DescribeAccounts")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（DescribeAuditInstanceList）用于获取数据库审计的实例列表。
        /// </summary>
        /// <param name="req"><see cref="DescribeAuditInstanceListRequest"/></param>
        /// <returns><see cref="DescribeAuditInstanceListResponse"/></returns>
        public Task<DescribeAuditInstanceListResponse> DescribeAuditInstanceList(DescribeAuditInstanceListRequest req)
        {
            return InternalRequestAsync<DescribeAuditInstanceListResponse>(req, "DescribeAuditInstanceList");
        }

        /// <summary>
        /// 本接口（DescribeAuditInstanceList）用于获取数据库审计的实例列表。
        /// </summary>
        /// <param name="req"><see cref="DescribeAuditInstanceListRequest"/></param>
        /// <returns><see cref="DescribeAuditInstanceListResponse"/></returns>
        public DescribeAuditInstanceListResponse DescribeAuditInstanceListSync(DescribeAuditInstanceListRequest req)
        {
            return InternalRequestAsync<DescribeAuditInstanceListResponse>(req, "DescribeAuditInstanceList")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口(DescribeAuditLogFiles)用于查询云数据库实例的审计日志文件。
        /// </summary>
        /// <param name="req"><see cref="DescribeAuditLogFilesRequest"/></param>
        /// <returns><see cref="DescribeAuditLogFilesResponse"/></returns>
        public Task<DescribeAuditLogFilesResponse> DescribeAuditLogFiles(DescribeAuditLogFilesRequest req)
        {
            return InternalRequestAsync<DescribeAuditLogFilesResponse>(req, "DescribeAuditLogFiles");
        }

        /// <summary>
        /// 本接口(DescribeAuditLogFiles)用于查询云数据库实例的审计日志文件。
        /// </summary>
        /// <param name="req"><see cref="DescribeAuditLogFilesRequest"/></param>
        /// <returns><see cref="DescribeAuditLogFilesResponse"/></returns>
        public DescribeAuditLogFilesResponse DescribeAuditLogFilesSync(DescribeAuditLogFilesRequest req)
        {
            return InternalRequestAsync<DescribeAuditLogFilesResponse>(req, "DescribeAuditLogFiles")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（DescribeAuditLogs）用于查询数据库审计日志。
        /// </summary>
        /// <param name="req"><see cref="DescribeAuditLogsRequest"/></param>
        /// <returns><see cref="DescribeAuditLogsResponse"/></returns>
        public Task<DescribeAuditLogsResponse> DescribeAuditLogs(DescribeAuditLogsRequest req)
        {
            return InternalRequestAsync<DescribeAuditLogsResponse>(req, "DescribeAuditLogs");
        }

        /// <summary>
        /// 本接口（DescribeAuditLogs）用于查询数据库审计日志。
        /// </summary>
        /// <param name="req"><see cref="DescribeAuditLogsRequest"/></param>
        /// <returns><see cref="DescribeAuditLogsResponse"/></returns>
        public DescribeAuditLogsResponse DescribeAuditLogsSync(DescribeAuditLogsRequest req)
        {
            return InternalRequestAsync<DescribeAuditLogsResponse>(req, "DescribeAuditLogs")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（DescribeAuditRuleTemplates）用于查询审计规则模板信息。
        /// </summary>
        /// <param name="req"><see cref="DescribeAuditRuleTemplatesRequest"/></param>
        /// <returns><see cref="DescribeAuditRuleTemplatesResponse"/></returns>
        public Task<DescribeAuditRuleTemplatesResponse> DescribeAuditRuleTemplates(DescribeAuditRuleTemplatesRequest req)
        {
            return InternalRequestAsync<DescribeAuditRuleTemplatesResponse>(req, "DescribeAuditRuleTemplates");
        }

        /// <summary>
        /// 本接口（DescribeAuditRuleTemplates）用于查询审计规则模板信息。
        /// </summary>
        /// <param name="req"><see cref="DescribeAuditRuleTemplatesRequest"/></param>
        /// <returns><see cref="DescribeAuditRuleTemplatesResponse"/></returns>
        public DescribeAuditRuleTemplatesResponse DescribeAuditRuleTemplatesSync(DescribeAuditRuleTemplatesRequest req)
        {
            return InternalRequestAsync<DescribeAuditRuleTemplatesResponse>(req, "DescribeAuditRuleTemplates")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（DescribeAuditRuleWithInstanceIds）用于获取实例的审计规则。
        /// </summary>
        /// <param name="req"><see cref="DescribeAuditRuleWithInstanceIdsRequest"/></param>
        /// <returns><see cref="DescribeAuditRuleWithInstanceIdsResponse"/></returns>
        public Task<DescribeAuditRuleWithInstanceIdsResponse> DescribeAuditRuleWithInstanceIds(DescribeAuditRuleWithInstanceIdsRequest req)
        {
            return InternalRequestAsync<DescribeAuditRuleWithInstanceIdsResponse>(req, "DescribeAuditRuleWithInstanceIds");
        }

        /// <summary>
        /// 本接口（DescribeAuditRuleWithInstanceIds）用于获取实例的审计规则。
        /// </summary>
        /// <param name="req"><see cref="DescribeAuditRuleWithInstanceIdsRequest"/></param>
        /// <returns><see cref="DescribeAuditRuleWithInstanceIdsResponse"/></returns>
        public DescribeAuditRuleWithInstanceIdsResponse DescribeAuditRuleWithInstanceIdsSync(DescribeAuditRuleWithInstanceIdsRequest req)
        {
            return InternalRequestAsync<DescribeAuditRuleWithInstanceIdsResponse>(req, "DescribeAuditRuleWithInstanceIds")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（DescribeBackupConfig）用于获取指定集群的备份配置信息，包括全量备份时间段、备份文件保留时间。
        /// </summary>
        /// <param name="req"><see cref="DescribeBackupConfigRequest"/></param>
        /// <returns><see cref="DescribeBackupConfigResponse"/></returns>
        public Task<DescribeBackupConfigResponse> DescribeBackupConfig(DescribeBackupConfigRequest req)
        {
            return InternalRequestAsync<DescribeBackupConfigResponse>(req, "DescribeBackupConfig");
        }

        /// <summary>
        /// 本接口（DescribeBackupConfig）用于获取指定集群的备份配置信息，包括全量备份时间段、备份文件保留时间。
        /// </summary>
        /// <param name="req"><see cref="DescribeBackupConfigRequest"/></param>
        /// <returns><see cref="DescribeBackupConfigResponse"/></returns>
        public DescribeBackupConfigResponse DescribeBackupConfigSync(DescribeBackupConfigRequest req)
        {
            return InternalRequestAsync<DescribeBackupConfigResponse>(req, "DescribeBackupConfig")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 该接口用户查询当前地域用户设置的默认备份下载来源限制
        /// </summary>
        /// <param name="req"><see cref="DescribeBackupDownloadRestrictionRequest"/></param>
        /// <returns><see cref="DescribeBackupDownloadRestrictionResponse"/></returns>
        public Task<DescribeBackupDownloadRestrictionResponse> DescribeBackupDownloadRestriction(DescribeBackupDownloadRestrictionRequest req)
        {
            return InternalRequestAsync<DescribeBackupDownloadRestrictionResponse>(req, "DescribeBackupDownloadRestriction");
        }

        /// <summary>
        /// 该接口用户查询当前地域用户设置的默认备份下载来源限制
        /// </summary>
        /// <param name="req"><see cref="DescribeBackupDownloadRestrictionRequest"/></param>
        /// <returns><see cref="DescribeBackupDownloadRestrictionResponse"/></returns>
        public DescribeBackupDownloadRestrictionResponse DescribeBackupDownloadRestrictionSync(DescribeBackupDownloadRestrictionRequest req)
        {
            return InternalRequestAsync<DescribeBackupDownloadRestrictionResponse>(req, "DescribeBackupDownloadRestriction")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（DescribeBackupDownloadUrl）用于查询集群备份文件下载地址。
        /// </summary>
        /// <param name="req"><see cref="DescribeBackupDownloadUrlRequest"/></param>
        /// <returns><see cref="DescribeBackupDownloadUrlResponse"/></returns>
        public Task<DescribeBackupDownloadUrlResponse> DescribeBackupDownloadUrl(DescribeBackupDownloadUrlRequest req)
        {
            return InternalRequestAsync<DescribeBackupDownloadUrlResponse>(req, "DescribeBackupDownloadUrl");
        }

        /// <summary>
        /// 本接口（DescribeBackupDownloadUrl）用于查询集群备份文件下载地址。
        /// </summary>
        /// <param name="req"><see cref="DescribeBackupDownloadUrlRequest"/></param>
        /// <returns><see cref="DescribeBackupDownloadUrlResponse"/></returns>
        public DescribeBackupDownloadUrlResponse DescribeBackupDownloadUrlSync(DescribeBackupDownloadUrlRequest req)
        {
            return InternalRequestAsync<DescribeBackupDownloadUrlResponse>(req, "DescribeBackupDownloadUrl")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 该接口用户查询当前地域用户级别设置的默认备份下载来源限制
        /// </summary>
        /// <param name="req"><see cref="DescribeBackupDownloadUserRestrictionRequest"/></param>
        /// <returns><see cref="DescribeBackupDownloadUserRestrictionResponse"/></returns>
        public Task<DescribeBackupDownloadUserRestrictionResponse> DescribeBackupDownloadUserRestriction(DescribeBackupDownloadUserRestrictionRequest req)
        {
            return InternalRequestAsync<DescribeBackupDownloadUserRestrictionResponse>(req, "DescribeBackupDownloadUserRestriction");
        }

        /// <summary>
        /// 该接口用户查询当前地域用户级别设置的默认备份下载来源限制
        /// </summary>
        /// <param name="req"><see cref="DescribeBackupDownloadUserRestrictionRequest"/></param>
        /// <returns><see cref="DescribeBackupDownloadUserRestrictionResponse"/></returns>
        public DescribeBackupDownloadUserRestrictionResponse DescribeBackupDownloadUserRestrictionSync(DescribeBackupDownloadUserRestrictionRequest req)
        {
            return InternalRequestAsync<DescribeBackupDownloadUserRestrictionResponse>(req, "DescribeBackupDownloadUserRestriction")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（DescribeBackupList）用于查询集群的备份文件列表。
        /// </summary>
        /// <param name="req"><see cref="DescribeBackupListRequest"/></param>
        /// <returns><see cref="DescribeBackupListResponse"/></returns>
        public Task<DescribeBackupListResponse> DescribeBackupList(DescribeBackupListRequest req)
        {
            return InternalRequestAsync<DescribeBackupListResponse>(req, "DescribeBackupList");
        }

        /// <summary>
        /// 本接口（DescribeBackupList）用于查询集群的备份文件列表。
        /// </summary>
        /// <param name="req"><see cref="DescribeBackupListRequest"/></param>
        /// <returns><see cref="DescribeBackupListResponse"/></returns>
        public DescribeBackupListResponse DescribeBackupListSync(DescribeBackupListRequest req)
        {
            return InternalRequestAsync<DescribeBackupListResponse>(req, "DescribeBackupList")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 根据保险箱ID查询备份文件列表
        /// </summary>
        /// <param name="req"><see cref="DescribeBackupListByVaultRequest"/></param>
        /// <returns><see cref="DescribeBackupListByVaultResponse"/></returns>
        public Task<DescribeBackupListByVaultResponse> DescribeBackupListByVault(DescribeBackupListByVaultRequest req)
        {
            return InternalRequestAsync<DescribeBackupListByVaultResponse>(req, "DescribeBackupListByVault");
        }

        /// <summary>
        /// 根据保险箱ID查询备份文件列表
        /// </summary>
        /// <param name="req"><see cref="DescribeBackupListByVaultRequest"/></param>
        /// <returns><see cref="DescribeBackupListByVaultResponse"/></returns>
        public DescribeBackupListByVaultResponse DescribeBackupListByVaultSync(DescribeBackupListByVaultRequest req)
        {
            return InternalRequestAsync<DescribeBackupListByVaultResponse>(req, "DescribeBackupListByVault")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（DescribeBackupOverview）用于查询备份用量总览。
        /// </summary>
        /// <param name="req"><see cref="DescribeBackupOverviewRequest"/></param>
        /// <returns><see cref="DescribeBackupOverviewResponse"/></returns>
        public Task<DescribeBackupOverviewResponse> DescribeBackupOverview(DescribeBackupOverviewRequest req)
        {
            return InternalRequestAsync<DescribeBackupOverviewResponse>(req, "DescribeBackupOverview");
        }

        /// <summary>
        /// 本接口（DescribeBackupOverview）用于查询备份用量总览。
        /// </summary>
        /// <param name="req"><see cref="DescribeBackupOverviewRequest"/></param>
        /// <returns><see cref="DescribeBackupOverviewResponse"/></returns>
        public DescribeBackupOverviewResponse DescribeBackupOverviewSync(DescribeBackupOverviewRequest req)
        {
            return InternalRequestAsync<DescribeBackupOverviewResponse>(req, "DescribeBackupOverview")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 该接口（DescribeBinlogConfig）用于查询binlog配置
        /// </summary>
        /// <param name="req"><see cref="DescribeBinlogConfigRequest"/></param>
        /// <returns><see cref="DescribeBinlogConfigResponse"/></returns>
        public Task<DescribeBinlogConfigResponse> DescribeBinlogConfig(DescribeBinlogConfigRequest req)
        {
            return InternalRequestAsync<DescribeBinlogConfigResponse>(req, "DescribeBinlogConfig");
        }

        /// <summary>
        /// 该接口（DescribeBinlogConfig）用于查询binlog配置
        /// </summary>
        /// <param name="req"><see cref="DescribeBinlogConfigRequest"/></param>
        /// <returns><see cref="DescribeBinlogConfigResponse"/></returns>
        public DescribeBinlogConfigResponse DescribeBinlogConfigSync(DescribeBinlogConfigRequest req)
        {
            return InternalRequestAsync<DescribeBinlogConfigResponse>(req, "DescribeBinlogConfig")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（DescribeBinlogDownloadUrl）用于查询 Binlog 的下载地址。
        /// </summary>
        /// <param name="req"><see cref="DescribeBinlogDownloadUrlRequest"/></param>
        /// <returns><see cref="DescribeBinlogDownloadUrlResponse"/></returns>
        public Task<DescribeBinlogDownloadUrlResponse> DescribeBinlogDownloadUrl(DescribeBinlogDownloadUrlRequest req)
        {
            return InternalRequestAsync<DescribeBinlogDownloadUrlResponse>(req, "DescribeBinlogDownloadUrl");
        }

        /// <summary>
        /// 本接口（DescribeBinlogDownloadUrl）用于查询 Binlog 的下载地址。
        /// </summary>
        /// <param name="req"><see cref="DescribeBinlogDownloadUrlRequest"/></param>
        /// <returns><see cref="DescribeBinlogDownloadUrlResponse"/></returns>
        public DescribeBinlogDownloadUrlResponse DescribeBinlogDownloadUrlSync(DescribeBinlogDownloadUrlRequest req)
        {
            return InternalRequestAsync<DescribeBinlogDownloadUrlResponse>(req, "DescribeBinlogDownloadUrl")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询保险箱内binlog备份
        /// </summary>
        /// <param name="req"><see cref="DescribeBinlogListByVaultRequest"/></param>
        /// <returns><see cref="DescribeBinlogListByVaultResponse"/></returns>
        public Task<DescribeBinlogListByVaultResponse> DescribeBinlogListByVault(DescribeBinlogListByVaultRequest req)
        {
            return InternalRequestAsync<DescribeBinlogListByVaultResponse>(req, "DescribeBinlogListByVault");
        }

        /// <summary>
        /// 查询保险箱内binlog备份
        /// </summary>
        /// <param name="req"><see cref="DescribeBinlogListByVaultRequest"/></param>
        /// <returns><see cref="DescribeBinlogListByVaultResponse"/></returns>
        public DescribeBinlogListByVaultResponse DescribeBinlogListByVaultSync(DescribeBinlogListByVaultRequest req)
        {
            return InternalRequestAsync<DescribeBinlogListByVaultResponse>(req, "DescribeBinlogListByVault")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 此接口（DescribeBinlogSaveDays）用于查询集群的Binlog保留天数。
        /// </summary>
        /// <param name="req"><see cref="DescribeBinlogSaveDaysRequest"/></param>
        /// <returns><see cref="DescribeBinlogSaveDaysResponse"/></returns>
        public Task<DescribeBinlogSaveDaysResponse> DescribeBinlogSaveDays(DescribeBinlogSaveDaysRequest req)
        {
            return InternalRequestAsync<DescribeBinlogSaveDaysResponse>(req, "DescribeBinlogSaveDays");
        }

        /// <summary>
        /// 此接口（DescribeBinlogSaveDays）用于查询集群的Binlog保留天数。
        /// </summary>
        /// <param name="req"><see cref="DescribeBinlogSaveDaysRequest"/></param>
        /// <returns><see cref="DescribeBinlogSaveDaysResponse"/></returns>
        public DescribeBinlogSaveDaysResponse DescribeBinlogSaveDaysSync(DescribeBinlogSaveDaysRequest req)
        {
            return InternalRequestAsync<DescribeBinlogSaveDaysResponse>(req, "DescribeBinlogSaveDays")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（DescribeBinlogs）用来查询集群 Binlog 日志列表。
        /// </summary>
        /// <param name="req"><see cref="DescribeBinlogsRequest"/></param>
        /// <returns><see cref="DescribeBinlogsResponse"/></returns>
        public Task<DescribeBinlogsResponse> DescribeBinlogs(DescribeBinlogsRequest req)
        {
            return InternalRequestAsync<DescribeBinlogsResponse>(req, "DescribeBinlogs");
        }

        /// <summary>
        /// 本接口（DescribeBinlogs）用来查询集群 Binlog 日志列表。
        /// </summary>
        /// <param name="req"><see cref="DescribeBinlogsRequest"/></param>
        /// <returns><see cref="DescribeBinlogsResponse"/></returns>
        public DescribeBinlogsResponse DescribeBinlogsSync(DescribeBinlogsRequest req)
        {
            return InternalRequestAsync<DescribeBinlogsResponse>(req, "DescribeBinlogs")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（DescribeChangedParamsAfterUpgrade）用于查询升降配运行参数对比。
        /// </summary>
        /// <param name="req"><see cref="DescribeChangedParamsAfterUpgradeRequest"/></param>
        /// <returns><see cref="DescribeChangedParamsAfterUpgradeResponse"/></returns>
        public Task<DescribeChangedParamsAfterUpgradeResponse> DescribeChangedParamsAfterUpgrade(DescribeChangedParamsAfterUpgradeRequest req)
        {
            return InternalRequestAsync<DescribeChangedParamsAfterUpgradeResponse>(req, "DescribeChangedParamsAfterUpgrade");
        }

        /// <summary>
        /// 本接口（DescribeChangedParamsAfterUpgrade）用于查询升降配运行参数对比。
        /// </summary>
        /// <param name="req"><see cref="DescribeChangedParamsAfterUpgradeRequest"/></param>
        /// <returns><see cref="DescribeChangedParamsAfterUpgradeResponse"/></returns>
        public DescribeChangedParamsAfterUpgradeResponse DescribeChangedParamsAfterUpgradeSync(DescribeChangedParamsAfterUpgradeRequest req)
        {
            return InternalRequestAsync<DescribeChangedParamsAfterUpgradeResponse>(req, "DescribeChangedParamsAfterUpgrade")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取table列表
        /// </summary>
        /// <param name="req"><see cref="DescribeClusterDatabaseTablesRequest"/></param>
        /// <returns><see cref="DescribeClusterDatabaseTablesResponse"/></returns>
        public Task<DescribeClusterDatabaseTablesResponse> DescribeClusterDatabaseTables(DescribeClusterDatabaseTablesRequest req)
        {
            return InternalRequestAsync<DescribeClusterDatabaseTablesResponse>(req, "DescribeClusterDatabaseTables");
        }

        /// <summary>
        /// 获取table列表
        /// </summary>
        /// <param name="req"><see cref="DescribeClusterDatabaseTablesRequest"/></param>
        /// <returns><see cref="DescribeClusterDatabaseTablesResponse"/></returns>
        public DescribeClusterDatabaseTablesResponse DescribeClusterDatabaseTablesSync(DescribeClusterDatabaseTablesRequest req)
        {
            return InternalRequestAsync<DescribeClusterDatabaseTablesResponse>(req, "DescribeClusterDatabaseTables")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（DescribeClusterDatabases）用于获取集群数据库列表。
        /// </summary>
        /// <param name="req"><see cref="DescribeClusterDatabasesRequest"/></param>
        /// <returns><see cref="DescribeClusterDatabasesResponse"/></returns>
        public Task<DescribeClusterDatabasesResponse> DescribeClusterDatabases(DescribeClusterDatabasesRequest req)
        {
            return InternalRequestAsync<DescribeClusterDatabasesResponse>(req, "DescribeClusterDatabases");
        }

        /// <summary>
        /// 本接口（DescribeClusterDatabases）用于获取集群数据库列表。
        /// </summary>
        /// <param name="req"><see cref="DescribeClusterDatabasesRequest"/></param>
        /// <returns><see cref="DescribeClusterDatabasesResponse"/></returns>
        public DescribeClusterDatabasesResponse DescribeClusterDatabasesSync(DescribeClusterDatabasesRequest req)
        {
            return InternalRequestAsync<DescribeClusterDatabasesResponse>(req, "DescribeClusterDatabases")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 该接口（DescribeClusterDetail）用于显示集群详情。
        /// </summary>
        /// <param name="req"><see cref="DescribeClusterDetailRequest"/></param>
        /// <returns><see cref="DescribeClusterDetailResponse"/></returns>
        public Task<DescribeClusterDetailResponse> DescribeClusterDetail(DescribeClusterDetailRequest req)
        {
            return InternalRequestAsync<DescribeClusterDetailResponse>(req, "DescribeClusterDetail");
        }

        /// <summary>
        /// 该接口（DescribeClusterDetail）用于显示集群详情。
        /// </summary>
        /// <param name="req"><see cref="DescribeClusterDetailRequest"/></param>
        /// <returns><see cref="DescribeClusterDetailResponse"/></returns>
        public DescribeClusterDetailResponse DescribeClusterDetailSync(DescribeClusterDetailRequest req)
        {
            return InternalRequestAsync<DescribeClusterDetailResponse>(req, "DescribeClusterDetail")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（DescribeClusterDetailDatabases）用于查询数据库列表。
        /// </summary>
        /// <param name="req"><see cref="DescribeClusterDetailDatabasesRequest"/></param>
        /// <returns><see cref="DescribeClusterDetailDatabasesResponse"/></returns>
        public Task<DescribeClusterDetailDatabasesResponse> DescribeClusterDetailDatabases(DescribeClusterDetailDatabasesRequest req)
        {
            return InternalRequestAsync<DescribeClusterDetailDatabasesResponse>(req, "DescribeClusterDetailDatabases");
        }

        /// <summary>
        /// 本接口（DescribeClusterDetailDatabases）用于查询数据库列表。
        /// </summary>
        /// <param name="req"><see cref="DescribeClusterDetailDatabasesRequest"/></param>
        /// <returns><see cref="DescribeClusterDetailDatabasesResponse"/></returns>
        public DescribeClusterDetailDatabasesResponse DescribeClusterDetailDatabasesSync(DescribeClusterDetailDatabasesRequest req)
        {
            return InternalRequestAsync<DescribeClusterDetailDatabasesResponse>(req, "DescribeClusterDetailDatabases")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（DescribeClusterInstanceGrps）用于查询实例组信息。
        /// </summary>
        /// <param name="req"><see cref="DescribeClusterInstanceGroupsRequest"/></param>
        /// <returns><see cref="DescribeClusterInstanceGroupsResponse"/></returns>
        public Task<DescribeClusterInstanceGroupsResponse> DescribeClusterInstanceGroups(DescribeClusterInstanceGroupsRequest req)
        {
            return InternalRequestAsync<DescribeClusterInstanceGroupsResponse>(req, "DescribeClusterInstanceGroups");
        }

        /// <summary>
        /// 本接口（DescribeClusterInstanceGrps）用于查询实例组信息。
        /// </summary>
        /// <param name="req"><see cref="DescribeClusterInstanceGroupsRequest"/></param>
        /// <returns><see cref="DescribeClusterInstanceGroupsResponse"/></returns>
        public DescribeClusterInstanceGroupsResponse DescribeClusterInstanceGroupsSync(DescribeClusterInstanceGroupsRequest req)
        {
            return InternalRequestAsync<DescribeClusterInstanceGroupsResponse>(req, "DescribeClusterInstanceGroups")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（DescribeClusterInstanceGrps）用于查询实例组信息。 该接口已废弃，推荐使用DescribeClusterInstanceGroups
        /// </summary>
        /// <param name="req"><see cref="DescribeClusterInstanceGrpsRequest"/></param>
        /// <returns><see cref="DescribeClusterInstanceGrpsResponse"/></returns>
        public Task<DescribeClusterInstanceGrpsResponse> DescribeClusterInstanceGrps(DescribeClusterInstanceGrpsRequest req)
        {
            return InternalRequestAsync<DescribeClusterInstanceGrpsResponse>(req, "DescribeClusterInstanceGrps");
        }

        /// <summary>
        /// 本接口（DescribeClusterInstanceGrps）用于查询实例组信息。 该接口已废弃，推荐使用DescribeClusterInstanceGroups
        /// </summary>
        /// <param name="req"><see cref="DescribeClusterInstanceGrpsRequest"/></param>
        /// <returns><see cref="DescribeClusterInstanceGrpsResponse"/></returns>
        public DescribeClusterInstanceGrpsResponse DescribeClusterInstanceGrpsSync(DescribeClusterInstanceGrpsRequest req)
        {
            return InternalRequestAsync<DescribeClusterInstanceGrpsResponse>(req, "DescribeClusterInstanceGrps")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询可支持的集群类型列表
        /// </summary>
        /// <param name="req"><see cref="DescribeClusterLevelsRequest"/></param>
        /// <returns><see cref="DescribeClusterLevelsResponse"/></returns>
        public Task<DescribeClusterLevelsResponse> DescribeClusterLevels(DescribeClusterLevelsRequest req)
        {
            return InternalRequestAsync<DescribeClusterLevelsResponse>(req, "DescribeClusterLevels");
        }

        /// <summary>
        /// 查询可支持的集群类型列表
        /// </summary>
        /// <param name="req"><see cref="DescribeClusterLevelsRequest"/></param>
        /// <returns><see cref="DescribeClusterLevelsResponse"/></returns>
        public DescribeClusterLevelsResponse DescribeClusterLevelsSync(DescribeClusterLevelsRequest req)
        {
            return InternalRequestAsync<DescribeClusterLevelsResponse>(req, "DescribeClusterLevels")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（DescribeClusterParamLogs）用于查询参数修改记录。
        /// </summary>
        /// <param name="req"><see cref="DescribeClusterParamLogsRequest"/></param>
        /// <returns><see cref="DescribeClusterParamLogsResponse"/></returns>
        public Task<DescribeClusterParamLogsResponse> DescribeClusterParamLogs(DescribeClusterParamLogsRequest req)
        {
            return InternalRequestAsync<DescribeClusterParamLogsResponse>(req, "DescribeClusterParamLogs");
        }

        /// <summary>
        /// 本接口（DescribeClusterParamLogs）用于查询参数修改记录。
        /// </summary>
        /// <param name="req"><see cref="DescribeClusterParamLogsRequest"/></param>
        /// <returns><see cref="DescribeClusterParamLogsResponse"/></returns>
        public DescribeClusterParamLogsResponse DescribeClusterParamLogsSync(DescribeClusterParamLogsRequest req)
        {
            return InternalRequestAsync<DescribeClusterParamLogsResponse>(req, "DescribeClusterParamLogs")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（DescribeClusterParams）用于查询集群参数。
        /// </summary>
        /// <param name="req"><see cref="DescribeClusterParamsRequest"/></param>
        /// <returns><see cref="DescribeClusterParamsResponse"/></returns>
        public Task<DescribeClusterParamsResponse> DescribeClusterParams(DescribeClusterParamsRequest req)
        {
            return InternalRequestAsync<DescribeClusterParamsResponse>(req, "DescribeClusterParams");
        }

        /// <summary>
        /// 本接口（DescribeClusterParams）用于查询集群参数。
        /// </summary>
        /// <param name="req"><see cref="DescribeClusterParamsRequest"/></param>
        /// <returns><see cref="DescribeClusterParamsResponse"/></returns>
        public DescribeClusterParamsResponse DescribeClusterParamsSync(DescribeClusterParamsRequest req)
        {
            return InternalRequestAsync<DescribeClusterParamsResponse>(req, "DescribeClusterParams")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（DescribeClusterPasswordComplexity）用于查看集群密码复杂度详情。
        /// </summary>
        /// <param name="req"><see cref="DescribeClusterPasswordComplexityRequest"/></param>
        /// <returns><see cref="DescribeClusterPasswordComplexityResponse"/></returns>
        public Task<DescribeClusterPasswordComplexityResponse> DescribeClusterPasswordComplexity(DescribeClusterPasswordComplexityRequest req)
        {
            return InternalRequestAsync<DescribeClusterPasswordComplexityResponse>(req, "DescribeClusterPasswordComplexity");
        }

        /// <summary>
        /// 本接口（DescribeClusterPasswordComplexity）用于查看集群密码复杂度详情。
        /// </summary>
        /// <param name="req"><see cref="DescribeClusterPasswordComplexityRequest"/></param>
        /// <returns><see cref="DescribeClusterPasswordComplexityResponse"/></returns>
        public DescribeClusterPasswordComplexityResponse DescribeClusterPasswordComplexitySync(DescribeClusterPasswordComplexityRequest req)
        {
            return InternalRequestAsync<DescribeClusterPasswordComplexityResponse>(req, "DescribeClusterPasswordComplexity")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询集群内所有的周期弹性策略
        /// </summary>
        /// <param name="req"><see cref="DescribeClusterPeriodScalePolicyRequest"/></param>
        /// <returns><see cref="DescribeClusterPeriodScalePolicyResponse"/></returns>
        public Task<DescribeClusterPeriodScalePolicyResponse> DescribeClusterPeriodScalePolicy(DescribeClusterPeriodScalePolicyRequest req)
        {
            return InternalRequestAsync<DescribeClusterPeriodScalePolicyResponse>(req, "DescribeClusterPeriodScalePolicy");
        }

        /// <summary>
        /// 查询集群内所有的周期弹性策略
        /// </summary>
        /// <param name="req"><see cref="DescribeClusterPeriodScalePolicyRequest"/></param>
        /// <returns><see cref="DescribeClusterPeriodScalePolicyResponse"/></returns>
        public DescribeClusterPeriodScalePolicyResponse DescribeClusterPeriodScalePolicySync(DescribeClusterPeriodScalePolicyRequest req)
        {
            return InternalRequestAsync<DescribeClusterPeriodScalePolicyResponse>(req, "DescribeClusterPeriodScalePolicy")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（DescribeClusterReadOnly）用于查询集群只读开关。
        /// </summary>
        /// <param name="req"><see cref="DescribeClusterReadOnlyRequest"/></param>
        /// <returns><see cref="DescribeClusterReadOnlyResponse"/></returns>
        public Task<DescribeClusterReadOnlyResponse> DescribeClusterReadOnly(DescribeClusterReadOnlyRequest req)
        {
            return InternalRequestAsync<DescribeClusterReadOnlyResponse>(req, "DescribeClusterReadOnly");
        }

        /// <summary>
        /// 本接口（DescribeClusterReadOnly）用于查询集群只读开关。
        /// </summary>
        /// <param name="req"><see cref="DescribeClusterReadOnlyRequest"/></param>
        /// <returns><see cref="DescribeClusterReadOnlyResponse"/></returns>
        public DescribeClusterReadOnlyResponse DescribeClusterReadOnlySync(DescribeClusterReadOnlyRequest req)
        {
            return InternalRequestAsync<DescribeClusterReadOnlyResponse>(req, "DescribeClusterReadOnly")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询Serverless弹性扩容计划
        /// </summary>
        /// <param name="req"><see cref="DescribeClusterServerlessScalePlansRequest"/></param>
        /// <returns><see cref="DescribeClusterServerlessScalePlansResponse"/></returns>
        public Task<DescribeClusterServerlessScalePlansResponse> DescribeClusterServerlessScalePlans(DescribeClusterServerlessScalePlansRequest req)
        {
            return InternalRequestAsync<DescribeClusterServerlessScalePlansResponse>(req, "DescribeClusterServerlessScalePlans");
        }

        /// <summary>
        /// 查询Serverless弹性扩容计划
        /// </summary>
        /// <param name="req"><see cref="DescribeClusterServerlessScalePlansRequest"/></param>
        /// <returns><see cref="DescribeClusterServerlessScalePlansResponse"/></returns>
        public DescribeClusterServerlessScalePlansResponse DescribeClusterServerlessScalePlansSync(DescribeClusterServerlessScalePlansRequest req)
        {
            return InternalRequestAsync<DescribeClusterServerlessScalePlansResponse>(req, "DescribeClusterServerlessScalePlans")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（DescribeClusterStorageAutoExpand）用于查询自动库容配置。
        /// </summary>
        /// <param name="req"><see cref="DescribeClusterStorageAutoExpandRequest"/></param>
        /// <returns><see cref="DescribeClusterStorageAutoExpandResponse"/></returns>
        public Task<DescribeClusterStorageAutoExpandResponse> DescribeClusterStorageAutoExpand(DescribeClusterStorageAutoExpandRequest req)
        {
            return InternalRequestAsync<DescribeClusterStorageAutoExpandResponse>(req, "DescribeClusterStorageAutoExpand");
        }

        /// <summary>
        /// 本接口（DescribeClusterStorageAutoExpand）用于查询自动库容配置。
        /// </summary>
        /// <param name="req"><see cref="DescribeClusterStorageAutoExpandRequest"/></param>
        /// <returns><see cref="DescribeClusterStorageAutoExpandResponse"/></returns>
        public DescribeClusterStorageAutoExpandResponse DescribeClusterStorageAutoExpandSync(DescribeClusterStorageAutoExpandRequest req)
        {
            return InternalRequestAsync<DescribeClusterStorageAutoExpandResponse>(req, "DescribeClusterStorageAutoExpand")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询集群透明加密信息
        /// </summary>
        /// <param name="req"><see cref="DescribeClusterTransparentEncryptInfoRequest"/></param>
        /// <returns><see cref="DescribeClusterTransparentEncryptInfoResponse"/></returns>
        public Task<DescribeClusterTransparentEncryptInfoResponse> DescribeClusterTransparentEncryptInfo(DescribeClusterTransparentEncryptInfoRequest req)
        {
            return InternalRequestAsync<DescribeClusterTransparentEncryptInfoResponse>(req, "DescribeClusterTransparentEncryptInfo");
        }

        /// <summary>
        /// 查询集群透明加密信息
        /// </summary>
        /// <param name="req"><see cref="DescribeClusterTransparentEncryptInfoRequest"/></param>
        /// <returns><see cref="DescribeClusterTransparentEncryptInfoResponse"/></returns>
        public DescribeClusterTransparentEncryptInfoResponse DescribeClusterTransparentEncryptInfoSync(DescribeClusterTransparentEncryptInfoRequest req)
        {
            return InternalRequestAsync<DescribeClusterTransparentEncryptInfoResponse>(req, "DescribeClusterTransparentEncryptInfo")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（DescribeClusters）用于查询集群列表。
        /// </summary>
        /// <param name="req"><see cref="DescribeClustersRequest"/></param>
        /// <returns><see cref="DescribeClustersResponse"/></returns>
        public Task<DescribeClustersResponse> DescribeClusters(DescribeClustersRequest req)
        {
            return InternalRequestAsync<DescribeClustersResponse>(req, "DescribeClusters");
        }

        /// <summary>
        /// 本接口（DescribeClusters）用于查询集群列表。
        /// </summary>
        /// <param name="req"><see cref="DescribeClustersRequest"/></param>
        /// <returns><see cref="DescribeClustersResponse"/></returns>
        public DescribeClustersResponse DescribeClustersSync(DescribeClustersRequest req)
        {
            return InternalRequestAsync<DescribeClustersResponse>(req, "DescribeClusters")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（DescribeDBSecurityGroups）用于查询实例安全组信息。
        /// </summary>
        /// <param name="req"><see cref="DescribeDBSecurityGroupsRequest"/></param>
        /// <returns><see cref="DescribeDBSecurityGroupsResponse"/></returns>
        public Task<DescribeDBSecurityGroupsResponse> DescribeDBSecurityGroups(DescribeDBSecurityGroupsRequest req)
        {
            return InternalRequestAsync<DescribeDBSecurityGroupsResponse>(req, "DescribeDBSecurityGroups");
        }

        /// <summary>
        /// 本接口（DescribeDBSecurityGroups）用于查询实例安全组信息。
        /// </summary>
        /// <param name="req"><see cref="DescribeDBSecurityGroupsRequest"/></param>
        /// <returns><see cref="DescribeDBSecurityGroupsResponse"/></returns>
        public DescribeDBSecurityGroupsResponse DescribeDBSecurityGroupsSync(DescribeDBSecurityGroupsRequest req)
        {
            return InternalRequestAsync<DescribeDBSecurityGroupsResponse>(req, "DescribeDBSecurityGroups")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（DescribeFlow）用于查询任务流信息。
        /// </summary>
        /// <param name="req"><see cref="DescribeFlowRequest"/></param>
        /// <returns><see cref="DescribeFlowResponse"/></returns>
        public Task<DescribeFlowResponse> DescribeFlow(DescribeFlowRequest req)
        {
            return InternalRequestAsync<DescribeFlowResponse>(req, "DescribeFlow");
        }

        /// <summary>
        /// 本接口（DescribeFlow）用于查询任务流信息。
        /// </summary>
        /// <param name="req"><see cref="DescribeFlowRequest"/></param>
        /// <returns><see cref="DescribeFlowResponse"/></returns>
        public DescribeFlowResponse DescribeFlowSync(DescribeFlowRequest req)
        {
            return InternalRequestAsync<DescribeFlowResponse>(req, "DescribeFlow")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（DescribeInstanceCLSLogDelivery）用于查询实例日志投递信息。
        /// </summary>
        /// <param name="req"><see cref="DescribeInstanceCLSLogDeliveryRequest"/></param>
        /// <returns><see cref="DescribeInstanceCLSLogDeliveryResponse"/></returns>
        public Task<DescribeInstanceCLSLogDeliveryResponse> DescribeInstanceCLSLogDelivery(DescribeInstanceCLSLogDeliveryRequest req)
        {
            return InternalRequestAsync<DescribeInstanceCLSLogDeliveryResponse>(req, "DescribeInstanceCLSLogDelivery");
        }

        /// <summary>
        /// 本接口（DescribeInstanceCLSLogDelivery）用于查询实例日志投递信息。
        /// </summary>
        /// <param name="req"><see cref="DescribeInstanceCLSLogDeliveryRequest"/></param>
        /// <returns><see cref="DescribeInstanceCLSLogDeliveryResponse"/></returns>
        public DescribeInstanceCLSLogDeliveryResponse DescribeInstanceCLSLogDeliverySync(DescribeInstanceCLSLogDeliveryRequest req)
        {
            return InternalRequestAsync<DescribeInstanceCLSLogDeliveryResponse>(req, "DescribeInstanceCLSLogDelivery")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口(DescribeInstanceDetail)用于查询实例详情。
        /// </summary>
        /// <param name="req"><see cref="DescribeInstanceDetailRequest"/></param>
        /// <returns><see cref="DescribeInstanceDetailResponse"/></returns>
        public Task<DescribeInstanceDetailResponse> DescribeInstanceDetail(DescribeInstanceDetailRequest req)
        {
            return InternalRequestAsync<DescribeInstanceDetailResponse>(req, "DescribeInstanceDetail");
        }

        /// <summary>
        /// 本接口(DescribeInstanceDetail)用于查询实例详情。
        /// </summary>
        /// <param name="req"><see cref="DescribeInstanceDetailRequest"/></param>
        /// <returns><see cref="DescribeInstanceDetailResponse"/></returns>
        public DescribeInstanceDetailResponse DescribeInstanceDetailSync(DescribeInstanceDetailRequest req)
        {
            return InternalRequestAsync<DescribeInstanceDetailResponse>(req, "DescribeInstanceDetail")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（DescribeInstanceErrorLogs）用于查询实例错误日志列表。
        /// </summary>
        /// <param name="req"><see cref="DescribeInstanceErrorLogsRequest"/></param>
        /// <returns><see cref="DescribeInstanceErrorLogsResponse"/></returns>
        public Task<DescribeInstanceErrorLogsResponse> DescribeInstanceErrorLogs(DescribeInstanceErrorLogsRequest req)
        {
            return InternalRequestAsync<DescribeInstanceErrorLogsResponse>(req, "DescribeInstanceErrorLogs");
        }

        /// <summary>
        /// 本接口（DescribeInstanceErrorLogs）用于查询实例错误日志列表。
        /// </summary>
        /// <param name="req"><see cref="DescribeInstanceErrorLogsRequest"/></param>
        /// <returns><see cref="DescribeInstanceErrorLogsResponse"/></returns>
        public DescribeInstanceErrorLogsResponse DescribeInstanceErrorLogsSync(DescribeInstanceErrorLogsRequest req)
        {
            return InternalRequestAsync<DescribeInstanceErrorLogsResponse>(req, "DescribeInstanceErrorLogs")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（DescribeInstanceParams）用于查询实例参数列表。
        /// </summary>
        /// <param name="req"><see cref="DescribeInstanceParamsRequest"/></param>
        /// <returns><see cref="DescribeInstanceParamsResponse"/></returns>
        public Task<DescribeInstanceParamsResponse> DescribeInstanceParams(DescribeInstanceParamsRequest req)
        {
            return InternalRequestAsync<DescribeInstanceParamsResponse>(req, "DescribeInstanceParams");
        }

        /// <summary>
        /// 本接口（DescribeInstanceParams）用于查询实例参数列表。
        /// </summary>
        /// <param name="req"><see cref="DescribeInstanceParamsRequest"/></param>
        /// <returns><see cref="DescribeInstanceParamsResponse"/></returns>
        public DescribeInstanceParamsResponse DescribeInstanceParamsSync(DescribeInstanceParamsRequest req)
        {
            return InternalRequestAsync<DescribeInstanceParamsResponse>(req, "DescribeInstanceParams")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询集群设置的serverless弹性配置
        /// </summary>
        /// <param name="req"><see cref="DescribeInstanceServerlessQuotaRequest"/></param>
        /// <returns><see cref="DescribeInstanceServerlessQuotaResponse"/></returns>
        public Task<DescribeInstanceServerlessQuotaResponse> DescribeInstanceServerlessQuota(DescribeInstanceServerlessQuotaRequest req)
        {
            return InternalRequestAsync<DescribeInstanceServerlessQuotaResponse>(req, "DescribeInstanceServerlessQuota");
        }

        /// <summary>
        /// 查询集群设置的serverless弹性配置
        /// </summary>
        /// <param name="req"><see cref="DescribeInstanceServerlessQuotaRequest"/></param>
        /// <returns><see cref="DescribeInstanceServerlessQuotaResponse"/></returns>
        public DescribeInstanceServerlessQuotaResponse DescribeInstanceServerlessQuotaSync(DescribeInstanceServerlessQuotaRequest req)
        {
            return InternalRequestAsync<DescribeInstanceServerlessQuotaResponse>(req, "DescribeInstanceServerlessQuota")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 此接口（DescribeInstanceSlowQueries）用于查询实例慢日志详情。受到平台返回大小限制，当返回结果过大时，可能会对超过限制的内容进行截断。
        /// </summary>
        /// <param name="req"><see cref="DescribeInstanceSlowQueriesRequest"/></param>
        /// <returns><see cref="DescribeInstanceSlowQueriesResponse"/></returns>
        public Task<DescribeInstanceSlowQueriesResponse> DescribeInstanceSlowQueries(DescribeInstanceSlowQueriesRequest req)
        {
            return InternalRequestAsync<DescribeInstanceSlowQueriesResponse>(req, "DescribeInstanceSlowQueries");
        }

        /// <summary>
        /// 此接口（DescribeInstanceSlowQueries）用于查询实例慢日志详情。受到平台返回大小限制，当返回结果过大时，可能会对超过限制的内容进行截断。
        /// </summary>
        /// <param name="req"><see cref="DescribeInstanceSlowQueriesRequest"/></param>
        /// <returns><see cref="DescribeInstanceSlowQueriesResponse"/></returns>
        public DescribeInstanceSlowQueriesResponse DescribeInstanceSlowQueriesSync(DescribeInstanceSlowQueriesRequest req)
        {
            return InternalRequestAsync<DescribeInstanceSlowQueriesResponse>(req, "DescribeInstanceSlowQueries")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（DescribeInstanceSpecs）用于查询购买页可购买的实例规格。
        /// </summary>
        /// <param name="req"><see cref="DescribeInstanceSpecsRequest"/></param>
        /// <returns><see cref="DescribeInstanceSpecsResponse"/></returns>
        public Task<DescribeInstanceSpecsResponse> DescribeInstanceSpecs(DescribeInstanceSpecsRequest req)
        {
            return InternalRequestAsync<DescribeInstanceSpecsResponse>(req, "DescribeInstanceSpecs");
        }

        /// <summary>
        /// 本接口（DescribeInstanceSpecs）用于查询购买页可购买的实例规格。
        /// </summary>
        /// <param name="req"><see cref="DescribeInstanceSpecsRequest"/></param>
        /// <returns><see cref="DescribeInstanceSpecsResponse"/></returns>
        public DescribeInstanceSpecsResponse DescribeInstanceSpecsSync(DescribeInstanceSpecsRequest req)
        {
            return InternalRequestAsync<DescribeInstanceSpecsResponse>(req, "DescribeInstanceSpecs")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 根据操作类型查询实例规格
        /// </summary>
        /// <param name="req"><see cref="DescribeInstanceSpecsByOperationTypeRequest"/></param>
        /// <returns><see cref="DescribeInstanceSpecsByOperationTypeResponse"/></returns>
        public Task<DescribeInstanceSpecsByOperationTypeResponse> DescribeInstanceSpecsByOperationType(DescribeInstanceSpecsByOperationTypeRequest req)
        {
            return InternalRequestAsync<DescribeInstanceSpecsByOperationTypeResponse>(req, "DescribeInstanceSpecsByOperationType");
        }

        /// <summary>
        /// 根据操作类型查询实例规格
        /// </summary>
        /// <param name="req"><see cref="DescribeInstanceSpecsByOperationTypeRequest"/></param>
        /// <returns><see cref="DescribeInstanceSpecsByOperationTypeResponse"/></returns>
        public DescribeInstanceSpecsByOperationTypeResponse DescribeInstanceSpecsByOperationTypeSync(DescribeInstanceSpecsByOperationTypeRequest req)
        {
            return InternalRequestAsync<DescribeInstanceSpecsByOperationTypeResponse>(req, "DescribeInstanceSpecsByOperationType")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口(DescribeInstances)用于查询实例列表。
        /// </summary>
        /// <param name="req"><see cref="DescribeInstancesRequest"/></param>
        /// <returns><see cref="DescribeInstancesResponse"/></returns>
        public Task<DescribeInstancesResponse> DescribeInstances(DescribeInstancesRequest req)
        {
            return InternalRequestAsync<DescribeInstancesResponse>(req, "DescribeInstances");
        }

        /// <summary>
        /// 本接口(DescribeInstances)用于查询实例列表。
        /// </summary>
        /// <param name="req"><see cref="DescribeInstancesRequest"/></param>
        /// <returns><see cref="DescribeInstancesResponse"/></returns>
        public DescribeInstancesResponse DescribeInstancesSync(DescribeInstancesRequest req)
        {
            return InternalRequestAsync<DescribeInstancesResponse>(req, "DescribeInstances")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（DescribeInstancesWithinSameCluster）用于查询同一集群下实例列表
        /// </summary>
        /// <param name="req"><see cref="DescribeInstancesWithinSameClusterRequest"/></param>
        /// <returns><see cref="DescribeInstancesWithinSameClusterResponse"/></returns>
        public Task<DescribeInstancesWithinSameClusterResponse> DescribeInstancesWithinSameCluster(DescribeInstancesWithinSameClusterRequest req)
        {
            return InternalRequestAsync<DescribeInstancesWithinSameClusterResponse>(req, "DescribeInstancesWithinSameCluster");
        }

        /// <summary>
        /// 本接口（DescribeInstancesWithinSameCluster）用于查询同一集群下实例列表
        /// </summary>
        /// <param name="req"><see cref="DescribeInstancesWithinSameClusterRequest"/></param>
        /// <returns><see cref="DescribeInstancesWithinSameClusterResponse"/></returns>
        public DescribeInstancesWithinSameClusterResponse DescribeInstancesWithinSameClusterSync(DescribeInstancesWithinSameClusterRequest req)
        {
            return InternalRequestAsync<DescribeInstancesWithinSameClusterResponse>(req, "DescribeInstancesWithinSameCluster")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（DescribeIntegrateTask）用于查询集群任务。
        /// </summary>
        /// <param name="req"><see cref="DescribeIntegrateTaskRequest"/></param>
        /// <returns><see cref="DescribeIntegrateTaskResponse"/></returns>
        public Task<DescribeIntegrateTaskResponse> DescribeIntegrateTask(DescribeIntegrateTaskRequest req)
        {
            return InternalRequestAsync<DescribeIntegrateTaskResponse>(req, "DescribeIntegrateTask");
        }

        /// <summary>
        /// 本接口（DescribeIntegrateTask）用于查询集群任务。
        /// </summary>
        /// <param name="req"><see cref="DescribeIntegrateTaskRequest"/></param>
        /// <returns><see cref="DescribeIntegrateTaskResponse"/></returns>
        public DescribeIntegrateTaskResponse DescribeIntegrateTaskSync(DescribeIntegrateTaskRequest req)
        {
            return InternalRequestAsync<DescribeIntegrateTaskResponse>(req, "DescribeIntegrateTask")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（DescribeIsolatedInstances）用于查询回收站实例列表。
        /// </summary>
        /// <param name="req"><see cref="DescribeIsolatedInstancesRequest"/></param>
        /// <returns><see cref="DescribeIsolatedInstancesResponse"/></returns>
        public Task<DescribeIsolatedInstancesResponse> DescribeIsolatedInstances(DescribeIsolatedInstancesRequest req)
        {
            return InternalRequestAsync<DescribeIsolatedInstancesResponse>(req, "DescribeIsolatedInstances");
        }

        /// <summary>
        /// 本接口（DescribeIsolatedInstances）用于查询回收站实例列表。
        /// </summary>
        /// <param name="req"><see cref="DescribeIsolatedInstancesRequest"/></param>
        /// <returns><see cref="DescribeIsolatedInstancesResponse"/></returns>
        public DescribeIsolatedInstancesResponse DescribeIsolatedInstancesSync(DescribeIsolatedInstancesRequest req)
        {
            return InternalRequestAsync<DescribeIsolatedInstancesResponse>(req, "DescribeIsolatedInstances")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（DescribeLibraDBClusterAccountAllPrivileges）用于查询分析集群账号全部权限
        /// </summary>
        /// <param name="req"><see cref="DescribeLibraDBClusterAccountAllPrivilegesRequest"/></param>
        /// <returns><see cref="DescribeLibraDBClusterAccountAllPrivilegesResponse"/></returns>
        public Task<DescribeLibraDBClusterAccountAllPrivilegesResponse> DescribeLibraDBClusterAccountAllPrivileges(DescribeLibraDBClusterAccountAllPrivilegesRequest req)
        {
            return InternalRequestAsync<DescribeLibraDBClusterAccountAllPrivilegesResponse>(req, "DescribeLibraDBClusterAccountAllPrivileges");
        }

        /// <summary>
        /// 本接口（DescribeLibraDBClusterAccountAllPrivileges）用于查询分析集群账号全部权限
        /// </summary>
        /// <param name="req"><see cref="DescribeLibraDBClusterAccountAllPrivilegesRequest"/></param>
        /// <returns><see cref="DescribeLibraDBClusterAccountAllPrivilegesResponse"/></returns>
        public DescribeLibraDBClusterAccountAllPrivilegesResponse DescribeLibraDBClusterAccountAllPrivilegesSync(DescribeLibraDBClusterAccountAllPrivilegesRequest req)
        {
            return InternalRequestAsync<DescribeLibraDBClusterAccountAllPrivilegesResponse>(req, "DescribeLibraDBClusterAccountAllPrivileges")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（DescribeLibraDBClusterAccountPrivileges）用于查询分析集群账号权限
        /// </summary>
        /// <param name="req"><see cref="DescribeLibraDBClusterAccountPrivilegesRequest"/></param>
        /// <returns><see cref="DescribeLibraDBClusterAccountPrivilegesResponse"/></returns>
        public Task<DescribeLibraDBClusterAccountPrivilegesResponse> DescribeLibraDBClusterAccountPrivileges(DescribeLibraDBClusterAccountPrivilegesRequest req)
        {
            return InternalRequestAsync<DescribeLibraDBClusterAccountPrivilegesResponse>(req, "DescribeLibraDBClusterAccountPrivileges");
        }

        /// <summary>
        /// 本接口（DescribeLibraDBClusterAccountPrivileges）用于查询分析集群账号权限
        /// </summary>
        /// <param name="req"><see cref="DescribeLibraDBClusterAccountPrivilegesRequest"/></param>
        /// <returns><see cref="DescribeLibraDBClusterAccountPrivilegesResponse"/></returns>
        public DescribeLibraDBClusterAccountPrivilegesResponse DescribeLibraDBClusterAccountPrivilegesSync(DescribeLibraDBClusterAccountPrivilegesRequest req)
        {
            return InternalRequestAsync<DescribeLibraDBClusterAccountPrivilegesResponse>(req, "DescribeLibraDBClusterAccountPrivileges")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（DescribeLibraDBClusterAccounts）用于查询分析集群账号
        /// </summary>
        /// <param name="req"><see cref="DescribeLibraDBClusterAccountsRequest"/></param>
        /// <returns><see cref="DescribeLibraDBClusterAccountsResponse"/></returns>
        public Task<DescribeLibraDBClusterAccountsResponse> DescribeLibraDBClusterAccounts(DescribeLibraDBClusterAccountsRequest req)
        {
            return InternalRequestAsync<DescribeLibraDBClusterAccountsResponse>(req, "DescribeLibraDBClusterAccounts");
        }

        /// <summary>
        /// 本接口（DescribeLibraDBClusterAccounts）用于查询分析集群账号
        /// </summary>
        /// <param name="req"><see cref="DescribeLibraDBClusterAccountsRequest"/></param>
        /// <returns><see cref="DescribeLibraDBClusterAccountsResponse"/></returns>
        public DescribeLibraDBClusterAccountsResponse DescribeLibraDBClusterAccountsSync(DescribeLibraDBClusterAccountsRequest req)
        {
            return InternalRequestAsync<DescribeLibraDBClusterAccountsResponse>(req, "DescribeLibraDBClusterAccounts")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（DescribeLibraDBClusterAutoMapRule）用于查看分析集群高级映射规则
        /// </summary>
        /// <param name="req"><see cref="DescribeLibraDBClusterAutoMapRuleRequest"/></param>
        /// <returns><see cref="DescribeLibraDBClusterAutoMapRuleResponse"/></returns>
        public Task<DescribeLibraDBClusterAutoMapRuleResponse> DescribeLibraDBClusterAutoMapRule(DescribeLibraDBClusterAutoMapRuleRequest req)
        {
            return InternalRequestAsync<DescribeLibraDBClusterAutoMapRuleResponse>(req, "DescribeLibraDBClusterAutoMapRule");
        }

        /// <summary>
        /// 本接口（DescribeLibraDBClusterAutoMapRule）用于查看分析集群高级映射规则
        /// </summary>
        /// <param name="req"><see cref="DescribeLibraDBClusterAutoMapRuleRequest"/></param>
        /// <returns><see cref="DescribeLibraDBClusterAutoMapRuleResponse"/></returns>
        public DescribeLibraDBClusterAutoMapRuleResponse DescribeLibraDBClusterAutoMapRuleSync(DescribeLibraDBClusterAutoMapRuleRequest req)
        {
            return InternalRequestAsync<DescribeLibraDBClusterAutoMapRuleResponse>(req, "DescribeLibraDBClusterAutoMapRule")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询 TDSQL-C 分析集群信息
        /// </summary>
        /// <param name="req"><see cref="DescribeLibraDBClusterDetailRequest"/></param>
        /// <returns><see cref="DescribeLibraDBClusterDetailResponse"/></returns>
        public Task<DescribeLibraDBClusterDetailResponse> DescribeLibraDBClusterDetail(DescribeLibraDBClusterDetailRequest req)
        {
            return InternalRequestAsync<DescribeLibraDBClusterDetailResponse>(req, "DescribeLibraDBClusterDetail");
        }

        /// <summary>
        /// 查询 TDSQL-C 分析集群信息
        /// </summary>
        /// <param name="req"><see cref="DescribeLibraDBClusterDetailRequest"/></param>
        /// <returns><see cref="DescribeLibraDBClusterDetailResponse"/></returns>
        public DescribeLibraDBClusterDetailResponse DescribeLibraDBClusterDetailSync(DescribeLibraDBClusterDetailRequest req)
        {
            return InternalRequestAsync<DescribeLibraDBClusterDetailResponse>(req, "DescribeLibraDBClusterDetail")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（ModifyLibraDBForwardConfig）用于查看分析集群库表映射关系
        /// </summary>
        /// <param name="req"><see cref="DescribeLibraDBClusterTableMappingRequest"/></param>
        /// <returns><see cref="DescribeLibraDBClusterTableMappingResponse"/></returns>
        public Task<DescribeLibraDBClusterTableMappingResponse> DescribeLibraDBClusterTableMapping(DescribeLibraDBClusterTableMappingRequest req)
        {
            return InternalRequestAsync<DescribeLibraDBClusterTableMappingResponse>(req, "DescribeLibraDBClusterTableMapping");
        }

        /// <summary>
        /// 本接口（ModifyLibraDBForwardConfig）用于查看分析集群库表映射关系
        /// </summary>
        /// <param name="req"><see cref="DescribeLibraDBClusterTableMappingRequest"/></param>
        /// <returns><see cref="DescribeLibraDBClusterTableMappingResponse"/></returns>
        public DescribeLibraDBClusterTableMappingResponse DescribeLibraDBClusterTableMappingSync(DescribeLibraDBClusterTableMappingRequest req)
        {
            return InternalRequestAsync<DescribeLibraDBClusterTableMappingResponse>(req, "DescribeLibraDBClusterTableMapping")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询分析集群列表
        /// </summary>
        /// <param name="req"><see cref="DescribeLibraDBClustersRequest"/></param>
        /// <returns><see cref="DescribeLibraDBClustersResponse"/></returns>
        public Task<DescribeLibraDBClustersResponse> DescribeLibraDBClusters(DescribeLibraDBClustersRequest req)
        {
            return InternalRequestAsync<DescribeLibraDBClustersResponse>(req, "DescribeLibraDBClusters");
        }

        /// <summary>
        /// 查询分析集群列表
        /// </summary>
        /// <param name="req"><see cref="DescribeLibraDBClustersRequest"/></param>
        /// <returns><see cref="DescribeLibraDBClustersResponse"/></returns>
        public DescribeLibraDBClustersResponse DescribeLibraDBClustersSync(DescribeLibraDBClustersRequest req)
        {
            return InternalRequestAsync<DescribeLibraDBClustersResponse>(req, "DescribeLibraDBClusters")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（DescribeLibraDBDataSource）用于查询分析集群的源实例信息
        /// </summary>
        /// <param name="req"><see cref="DescribeLibraDBDataSourceRequest"/></param>
        /// <returns><see cref="DescribeLibraDBDataSourceResponse"/></returns>
        public Task<DescribeLibraDBDataSourceResponse> DescribeLibraDBDataSource(DescribeLibraDBDataSourceRequest req)
        {
            return InternalRequestAsync<DescribeLibraDBDataSourceResponse>(req, "DescribeLibraDBDataSource");
        }

        /// <summary>
        /// 本接口（DescribeLibraDBDataSource）用于查询分析集群的源实例信息
        /// </summary>
        /// <param name="req"><see cref="DescribeLibraDBDataSourceRequest"/></param>
        /// <returns><see cref="DescribeLibraDBDataSourceResponse"/></returns>
        public DescribeLibraDBDataSourceResponse DescribeLibraDBDataSourceSync(DescribeLibraDBDataSourceRequest req)
        {
            return InternalRequestAsync<DescribeLibraDBDataSourceResponse>(req, "DescribeLibraDBDataSource")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（DescribeLibraDBForwardConfig）用于查询分析引擎转发参数
        /// </summary>
        /// <param name="req"><see cref="DescribeLibraDBForwardConfigRequest"/></param>
        /// <returns><see cref="DescribeLibraDBForwardConfigResponse"/></returns>
        public Task<DescribeLibraDBForwardConfigResponse> DescribeLibraDBForwardConfig(DescribeLibraDBForwardConfigRequest req)
        {
            return InternalRequestAsync<DescribeLibraDBForwardConfigResponse>(req, "DescribeLibraDBForwardConfig");
        }

        /// <summary>
        /// 本接口（DescribeLibraDBForwardConfig）用于查询分析引擎转发参数
        /// </summary>
        /// <param name="req"><see cref="DescribeLibraDBForwardConfigRequest"/></param>
        /// <returns><see cref="DescribeLibraDBForwardConfigResponse"/></returns>
        public DescribeLibraDBForwardConfigResponse DescribeLibraDBForwardConfigSync(DescribeLibraDBForwardConfigRequest req)
        {
            return InternalRequestAsync<DescribeLibraDBForwardConfigResponse>(req, "DescribeLibraDBForwardConfig")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口(DescribeLibraDBInstanceDetail)用于查询只读分析引擎详情
        /// </summary>
        /// <param name="req"><see cref="DescribeLibraDBInstanceDetailRequest"/></param>
        /// <returns><see cref="DescribeLibraDBInstanceDetailResponse"/></returns>
        public Task<DescribeLibraDBInstanceDetailResponse> DescribeLibraDBInstanceDetail(DescribeLibraDBInstanceDetailRequest req)
        {
            return InternalRequestAsync<DescribeLibraDBInstanceDetailResponse>(req, "DescribeLibraDBInstanceDetail");
        }

        /// <summary>
        /// 本接口(DescribeLibraDBInstanceDetail)用于查询只读分析引擎详情
        /// </summary>
        /// <param name="req"><see cref="DescribeLibraDBInstanceDetailRequest"/></param>
        /// <returns><see cref="DescribeLibraDBInstanceDetailResponse"/></returns>
        public DescribeLibraDBInstanceDetailResponse DescribeLibraDBInstanceDetailSync(DescribeLibraDBInstanceDetailRequest req)
        {
            return InternalRequestAsync<DescribeLibraDBInstanceDetailResponse>(req, "DescribeLibraDBInstanceDetail")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口(DescribeLibraDBInstanceSpecs)用于查询只读分析引擎在该地域支持的规格列表信息
        /// </summary>
        /// <param name="req"><see cref="DescribeLibraDBInstanceSpecsRequest"/></param>
        /// <returns><see cref="DescribeLibraDBInstanceSpecsResponse"/></returns>
        public Task<DescribeLibraDBInstanceSpecsResponse> DescribeLibraDBInstanceSpecs(DescribeLibraDBInstanceSpecsRequest req)
        {
            return InternalRequestAsync<DescribeLibraDBInstanceSpecsResponse>(req, "DescribeLibraDBInstanceSpecs");
        }

        /// <summary>
        /// 本接口(DescribeLibraDBInstanceSpecs)用于查询只读分析引擎在该地域支持的规格列表信息
        /// </summary>
        /// <param name="req"><see cref="DescribeLibraDBInstanceSpecsRequest"/></param>
        /// <returns><see cref="DescribeLibraDBInstanceSpecsResponse"/></returns>
        public DescribeLibraDBInstanceSpecsResponse DescribeLibraDBInstanceSpecsSync(DescribeLibraDBInstanceSpecsRequest req)
        {
            return InternalRequestAsync<DescribeLibraDBInstanceSpecsResponse>(req, "DescribeLibraDBInstanceSpecs")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（DescribeLibraDBSlowLogs）为只读分析引擎的慢 SQL 明细查询接口
        /// </summary>
        /// <param name="req"><see cref="DescribeLibraDBSlowLogsRequest"/></param>
        /// <returns><see cref="DescribeLibraDBSlowLogsResponse"/></returns>
        public Task<DescribeLibraDBSlowLogsResponse> DescribeLibraDBSlowLogs(DescribeLibraDBSlowLogsRequest req)
        {
            return InternalRequestAsync<DescribeLibraDBSlowLogsResponse>(req, "DescribeLibraDBSlowLogs");
        }

        /// <summary>
        /// 本接口（DescribeLibraDBSlowLogs）为只读分析引擎的慢 SQL 明细查询接口
        /// </summary>
        /// <param name="req"><see cref="DescribeLibraDBSlowLogsRequest"/></param>
        /// <returns><see cref="DescribeLibraDBSlowLogsResponse"/></returns>
        public DescribeLibraDBSlowLogsResponse DescribeLibraDBSlowLogsSync(DescribeLibraDBSlowLogsRequest req)
        {
            return InternalRequestAsync<DescribeLibraDBSlowLogsResponse>(req, "DescribeLibraDBSlowLogs")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询只读分析引擎支持的版本列表
        /// </summary>
        /// <param name="req"><see cref="DescribeLibraDBVersionRequest"/></param>
        /// <returns><see cref="DescribeLibraDBVersionResponse"/></returns>
        public Task<DescribeLibraDBVersionResponse> DescribeLibraDBVersion(DescribeLibraDBVersionRequest req)
        {
            return InternalRequestAsync<DescribeLibraDBVersionResponse>(req, "DescribeLibraDBVersion");
        }

        /// <summary>
        /// 查询只读分析引擎支持的版本列表
        /// </summary>
        /// <param name="req"><see cref="DescribeLibraDBVersionRequest"/></param>
        /// <returns><see cref="DescribeLibraDBVersionResponse"/></returns>
        public DescribeLibraDBVersionResponse DescribeLibraDBVersionSync(DescribeLibraDBVersionRequest req)
        {
            return InternalRequestAsync<DescribeLibraDBVersionResponse>(req, "DescribeLibraDBVersion")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（DescribeMaintainPeriod）用于查询实例维护时间窗。
        /// </summary>
        /// <param name="req"><see cref="DescribeMaintainPeriodRequest"/></param>
        /// <returns><see cref="DescribeMaintainPeriodResponse"/></returns>
        public Task<DescribeMaintainPeriodResponse> DescribeMaintainPeriod(DescribeMaintainPeriodRequest req)
        {
            return InternalRequestAsync<DescribeMaintainPeriodResponse>(req, "DescribeMaintainPeriod");
        }

        /// <summary>
        /// 本接口（DescribeMaintainPeriod）用于查询实例维护时间窗。
        /// </summary>
        /// <param name="req"><see cref="DescribeMaintainPeriodRequest"/></param>
        /// <returns><see cref="DescribeMaintainPeriodResponse"/></returns>
        public DescribeMaintainPeriodResponse DescribeMaintainPeriodSync(DescribeMaintainPeriodRequest req)
        {
            return InternalRequestAsync<DescribeMaintainPeriodResponse>(req, "DescribeMaintainPeriod")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（DescribeParamTemplateDetail）用于查询用户参数模板详情。
        /// </summary>
        /// <param name="req"><see cref="DescribeParamTemplateDetailRequest"/></param>
        /// <returns><see cref="DescribeParamTemplateDetailResponse"/></returns>
        public Task<DescribeParamTemplateDetailResponse> DescribeParamTemplateDetail(DescribeParamTemplateDetailRequest req)
        {
            return InternalRequestAsync<DescribeParamTemplateDetailResponse>(req, "DescribeParamTemplateDetail");
        }

        /// <summary>
        /// 本接口（DescribeParamTemplateDetail）用于查询用户参数模板详情。
        /// </summary>
        /// <param name="req"><see cref="DescribeParamTemplateDetailRequest"/></param>
        /// <returns><see cref="DescribeParamTemplateDetailResponse"/></returns>
        public DescribeParamTemplateDetailResponse DescribeParamTemplateDetailSync(DescribeParamTemplateDetailRequest req)
        {
            return InternalRequestAsync<DescribeParamTemplateDetailResponse>(req, "DescribeParamTemplateDetail")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（DescribeParamTemplates）用于查询用户指定产品下的所有参数模板信息。
        /// </summary>
        /// <param name="req"><see cref="DescribeParamTemplatesRequest"/></param>
        /// <returns><see cref="DescribeParamTemplatesResponse"/></returns>
        public Task<DescribeParamTemplatesResponse> DescribeParamTemplates(DescribeParamTemplatesRequest req)
        {
            return InternalRequestAsync<DescribeParamTemplatesResponse>(req, "DescribeParamTemplates");
        }

        /// <summary>
        /// 本接口（DescribeParamTemplates）用于查询用户指定产品下的所有参数模板信息。
        /// </summary>
        /// <param name="req"><see cref="DescribeParamTemplatesRequest"/></param>
        /// <returns><see cref="DescribeParamTemplatesResponse"/></returns>
        public DescribeParamTemplatesResponse DescribeParamTemplatesSync(DescribeParamTemplatesRequest req)
        {
            return InternalRequestAsync<DescribeParamTemplatesResponse>(req, "DescribeParamTemplates")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（DescribeProjectSecurityGroups）用于查询项目安全组信息。
        /// </summary>
        /// <param name="req"><see cref="DescribeProjectSecurityGroupsRequest"/></param>
        /// <returns><see cref="DescribeProjectSecurityGroupsResponse"/></returns>
        public Task<DescribeProjectSecurityGroupsResponse> DescribeProjectSecurityGroups(DescribeProjectSecurityGroupsRequest req)
        {
            return InternalRequestAsync<DescribeProjectSecurityGroupsResponse>(req, "DescribeProjectSecurityGroups");
        }

        /// <summary>
        /// 本接口（DescribeProjectSecurityGroups）用于查询项目安全组信息。
        /// </summary>
        /// <param name="req"><see cref="DescribeProjectSecurityGroupsRequest"/></param>
        /// <returns><see cref="DescribeProjectSecurityGroupsResponse"/></returns>
        public DescribeProjectSecurityGroupsResponse DescribeProjectSecurityGroupsSync(DescribeProjectSecurityGroupsRequest req)
        {
            return InternalRequestAsync<DescribeProjectSecurityGroupsResponse>(req, "DescribeProjectSecurityGroups")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（DescribeProxies）用于查询数据库代理列表。
        /// </summary>
        /// <param name="req"><see cref="DescribeProxiesRequest"/></param>
        /// <returns><see cref="DescribeProxiesResponse"/></returns>
        public Task<DescribeProxiesResponse> DescribeProxies(DescribeProxiesRequest req)
        {
            return InternalRequestAsync<DescribeProxiesResponse>(req, "DescribeProxies");
        }

        /// <summary>
        /// 本接口（DescribeProxies）用于查询数据库代理列表。
        /// </summary>
        /// <param name="req"><see cref="DescribeProxiesRequest"/></param>
        /// <returns><see cref="DescribeProxiesResponse"/></returns>
        public DescribeProxiesResponse DescribeProxiesSync(DescribeProxiesRequest req)
        {
            return InternalRequestAsync<DescribeProxiesResponse>(req, "DescribeProxies")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（DescribeProxyNodes）用于查询代理节点列表。
        /// </summary>
        /// <param name="req"><see cref="DescribeProxyNodesRequest"/></param>
        /// <returns><see cref="DescribeProxyNodesResponse"/></returns>
        public Task<DescribeProxyNodesResponse> DescribeProxyNodes(DescribeProxyNodesRequest req)
        {
            return InternalRequestAsync<DescribeProxyNodesResponse>(req, "DescribeProxyNodes");
        }

        /// <summary>
        /// 本接口（DescribeProxyNodes）用于查询代理节点列表。
        /// </summary>
        /// <param name="req"><see cref="DescribeProxyNodesRequest"/></param>
        /// <returns><see cref="DescribeProxyNodesResponse"/></returns>
        public DescribeProxyNodesResponse DescribeProxyNodesSync(DescribeProxyNodesRequest req)
        {
            return InternalRequestAsync<DescribeProxyNodesResponse>(req, "DescribeProxyNodes")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（DescribeProxySpecs）用于查询数据库代理规格。
        /// </summary>
        /// <param name="req"><see cref="DescribeProxySpecsRequest"/></param>
        /// <returns><see cref="DescribeProxySpecsResponse"/></returns>
        public Task<DescribeProxySpecsResponse> DescribeProxySpecs(DescribeProxySpecsRequest req)
        {
            return InternalRequestAsync<DescribeProxySpecsResponse>(req, "DescribeProxySpecs");
        }

        /// <summary>
        /// 本接口（DescribeProxySpecs）用于查询数据库代理规格。
        /// </summary>
        /// <param name="req"><see cref="DescribeProxySpecsRequest"/></param>
        /// <returns><see cref="DescribeProxySpecsResponse"/></returns>
        public DescribeProxySpecsResponse DescribeProxySpecsSync(DescribeProxySpecsRequest req)
        {
            return InternalRequestAsync<DescribeProxySpecsResponse>(req, "DescribeProxySpecs")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 该接口(DescribeProxyZoneStocks)查询数据库代理地域库存
        /// </summary>
        /// <param name="req"><see cref="DescribeProxyZoneStocksRequest"/></param>
        /// <returns><see cref="DescribeProxyZoneStocksResponse"/></returns>
        public Task<DescribeProxyZoneStocksResponse> DescribeProxyZoneStocks(DescribeProxyZoneStocksRequest req)
        {
            return InternalRequestAsync<DescribeProxyZoneStocksResponse>(req, "DescribeProxyZoneStocks");
        }

        /// <summary>
        /// 该接口(DescribeProxyZoneStocks)查询数据库代理地域库存
        /// </summary>
        /// <param name="req"><see cref="DescribeProxyZoneStocksRequest"/></param>
        /// <returns><see cref="DescribeProxyZoneStocksResponse"/></returns>
        public DescribeProxyZoneStocksResponse DescribeProxyZoneStocksSync(DescribeProxyZoneStocksRequest req)
        {
            return InternalRequestAsync<DescribeProxyZoneStocksResponse>(req, "DescribeProxyZoneStocks")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询RedoLog备份
        /// </summary>
        /// <param name="req"><see cref="DescribeRedoLogListByVaultRequest"/></param>
        /// <returns><see cref="DescribeRedoLogListByVaultResponse"/></returns>
        public Task<DescribeRedoLogListByVaultResponse> DescribeRedoLogListByVault(DescribeRedoLogListByVaultRequest req)
        {
            return InternalRequestAsync<DescribeRedoLogListByVaultResponse>(req, "DescribeRedoLogListByVault");
        }

        /// <summary>
        /// 查询RedoLog备份
        /// </summary>
        /// <param name="req"><see cref="DescribeRedoLogListByVaultRequest"/></param>
        /// <returns><see cref="DescribeRedoLogListByVaultResponse"/></returns>
        public DescribeRedoLogListByVaultResponse DescribeRedoLogListByVaultSync(DescribeRedoLogListByVaultRequest req)
        {
            return InternalRequestAsync<DescribeRedoLogListByVaultResponse>(req, "DescribeRedoLogListByVault")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（DescribeRedoLogs）用于查询redo日志列表。
        /// </summary>
        /// <param name="req"><see cref="DescribeRedoLogsRequest"/></param>
        /// <returns><see cref="DescribeRedoLogsResponse"/></returns>
        public Task<DescribeRedoLogsResponse> DescribeRedoLogs(DescribeRedoLogsRequest req)
        {
            return InternalRequestAsync<DescribeRedoLogsResponse>(req, "DescribeRedoLogs");
        }

        /// <summary>
        /// 本接口（DescribeRedoLogs）用于查询redo日志列表。
        /// </summary>
        /// <param name="req"><see cref="DescribeRedoLogsRequest"/></param>
        /// <returns><see cref="DescribeRedoLogsResponse"/></returns>
        public DescribeRedoLogsResponse DescribeRedoLogsSync(DescribeRedoLogsRequest req)
        {
            return InternalRequestAsync<DescribeRedoLogsResponse>(req, "DescribeRedoLogs")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（DescribeResourcePackageDetail）用于查询资源包使用详情。
        /// </summary>
        /// <param name="req"><see cref="DescribeResourcePackageDetailRequest"/></param>
        /// <returns><see cref="DescribeResourcePackageDetailResponse"/></returns>
        public Task<DescribeResourcePackageDetailResponse> DescribeResourcePackageDetail(DescribeResourcePackageDetailRequest req)
        {
            return InternalRequestAsync<DescribeResourcePackageDetailResponse>(req, "DescribeResourcePackageDetail");
        }

        /// <summary>
        /// 本接口（DescribeResourcePackageDetail）用于查询资源包使用详情。
        /// </summary>
        /// <param name="req"><see cref="DescribeResourcePackageDetailRequest"/></param>
        /// <returns><see cref="DescribeResourcePackageDetailResponse"/></returns>
        public DescribeResourcePackageDetailResponse DescribeResourcePackageDetailSync(DescribeResourcePackageDetailRequest req)
        {
            return InternalRequestAsync<DescribeResourcePackageDetailResponse>(req, "DescribeResourcePackageDetail")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（DescribeResourcePackageList）用于查询资源包列表。
        /// </summary>
        /// <param name="req"><see cref="DescribeResourcePackageListRequest"/></param>
        /// <returns><see cref="DescribeResourcePackageListResponse"/></returns>
        public Task<DescribeResourcePackageListResponse> DescribeResourcePackageList(DescribeResourcePackageListRequest req)
        {
            return InternalRequestAsync<DescribeResourcePackageListResponse>(req, "DescribeResourcePackageList");
        }

        /// <summary>
        /// 本接口（DescribeResourcePackageList）用于查询资源包列表。
        /// </summary>
        /// <param name="req"><see cref="DescribeResourcePackageListRequest"/></param>
        /// <returns><see cref="DescribeResourcePackageListResponse"/></returns>
        public DescribeResourcePackageListResponse DescribeResourcePackageListSync(DescribeResourcePackageListRequest req)
        {
            return InternalRequestAsync<DescribeResourcePackageListResponse>(req, "DescribeResourcePackageList")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（DescribeResourcePackageSaleSpec）用于查询资源包规格。
        /// </summary>
        /// <param name="req"><see cref="DescribeResourcePackageSaleSpecRequest"/></param>
        /// <returns><see cref="DescribeResourcePackageSaleSpecResponse"/></returns>
        public Task<DescribeResourcePackageSaleSpecResponse> DescribeResourcePackageSaleSpec(DescribeResourcePackageSaleSpecRequest req)
        {
            return InternalRequestAsync<DescribeResourcePackageSaleSpecResponse>(req, "DescribeResourcePackageSaleSpec");
        }

        /// <summary>
        /// 本接口（DescribeResourcePackageSaleSpec）用于查询资源包规格。
        /// </summary>
        /// <param name="req"><see cref="DescribeResourcePackageSaleSpecRequest"/></param>
        /// <returns><see cref="DescribeResourcePackageSaleSpecResponse"/></returns>
        public DescribeResourcePackageSaleSpecResponse DescribeResourcePackageSaleSpecSync(DescribeResourcePackageSaleSpecRequest req)
        {
            return InternalRequestAsync<DescribeResourcePackageSaleSpecResponse>(req, "DescribeResourcePackageSaleSpec")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（DescribeResourcesByDealName）用于查询订单关联实例。
        /// </summary>
        /// <param name="req"><see cref="DescribeResourcesByDealNameRequest"/></param>
        /// <returns><see cref="DescribeResourcesByDealNameResponse"/></returns>
        public Task<DescribeResourcesByDealNameResponse> DescribeResourcesByDealName(DescribeResourcesByDealNameRequest req)
        {
            return InternalRequestAsync<DescribeResourcesByDealNameResponse>(req, "DescribeResourcesByDealName");
        }

        /// <summary>
        /// 本接口（DescribeResourcesByDealName）用于查询订单关联实例。
        /// </summary>
        /// <param name="req"><see cref="DescribeResourcesByDealNameRequest"/></param>
        /// <returns><see cref="DescribeResourcesByDealNameResponse"/></returns>
        public DescribeResourcesByDealNameResponse DescribeResourcesByDealNameSync(DescribeResourcesByDealNameRequest req)
        {
            return InternalRequestAsync<DescribeResourcesByDealNameResponse>(req, "DescribeResourcesByDealName")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（DescribeRollbackTimeRange）用于查询回档时间范围。
        /// </summary>
        /// <param name="req"><see cref="DescribeRollbackTimeRangeRequest"/></param>
        /// <returns><see cref="DescribeRollbackTimeRangeResponse"/></returns>
        public Task<DescribeRollbackTimeRangeResponse> DescribeRollbackTimeRange(DescribeRollbackTimeRangeRequest req)
        {
            return InternalRequestAsync<DescribeRollbackTimeRangeResponse>(req, "DescribeRollbackTimeRange");
        }

        /// <summary>
        /// 本接口（DescribeRollbackTimeRange）用于查询回档时间范围。
        /// </summary>
        /// <param name="req"><see cref="DescribeRollbackTimeRangeRequest"/></param>
        /// <returns><see cref="DescribeRollbackTimeRangeResponse"/></returns>
        public DescribeRollbackTimeRangeResponse DescribeRollbackTimeRangeSync(DescribeRollbackTimeRangeRequest req)
        {
            return InternalRequestAsync<DescribeRollbackTimeRangeResponse>(req, "DescribeRollbackTimeRange")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口(DescribeSQLExecutionPlan)用于查询执行计划详情
        /// </summary>
        /// <param name="req"><see cref="DescribeSQLExecutionPlanRequest"/></param>
        /// <returns><see cref="DescribeSQLExecutionPlanResponse"/></returns>
        public Task<DescribeSQLExecutionPlanResponse> DescribeSQLExecutionPlan(DescribeSQLExecutionPlanRequest req)
        {
            return InternalRequestAsync<DescribeSQLExecutionPlanResponse>(req, "DescribeSQLExecutionPlan");
        }

        /// <summary>
        /// 本接口(DescribeSQLExecutionPlan)用于查询执行计划详情
        /// </summary>
        /// <param name="req"><see cref="DescribeSQLExecutionPlanRequest"/></param>
        /// <returns><see cref="DescribeSQLExecutionPlanResponse"/></returns>
        public DescribeSQLExecutionPlanResponse DescribeSQLExecutionPlanSync(DescribeSQLExecutionPlanRequest req)
        {
            return InternalRequestAsync<DescribeSQLExecutionPlanResponse>(req, "DescribeSQLExecutionPlan")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询实例SSL状态
        /// </summary>
        /// <param name="req"><see cref="DescribeSSLStatusRequest"/></param>
        /// <returns><see cref="DescribeSSLStatusResponse"/></returns>
        public Task<DescribeSSLStatusResponse> DescribeSSLStatus(DescribeSSLStatusRequest req)
        {
            return InternalRequestAsync<DescribeSSLStatusResponse>(req, "DescribeSSLStatus");
        }

        /// <summary>
        /// 查询实例SSL状态
        /// </summary>
        /// <param name="req"><see cref="DescribeSSLStatusRequest"/></param>
        /// <returns><see cref="DescribeSSLStatusResponse"/></returns>
        public DescribeSSLStatusResponse DescribeSSLStatusSync(DescribeSSLStatusRequest req)
        {
            return InternalRequestAsync<DescribeSSLStatusResponse>(req, "DescribeSSLStatus")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（DescribeSaveBackupClusters）用于查询遗留备份集群信息。
        /// </summary>
        /// <param name="req"><see cref="DescribeSaveBackupClustersRequest"/></param>
        /// <returns><see cref="DescribeSaveBackupClustersResponse"/></returns>
        public Task<DescribeSaveBackupClustersResponse> DescribeSaveBackupClusters(DescribeSaveBackupClustersRequest req)
        {
            return InternalRequestAsync<DescribeSaveBackupClustersResponse>(req, "DescribeSaveBackupClusters");
        }

        /// <summary>
        /// 本接口（DescribeSaveBackupClusters）用于查询遗留备份集群信息。
        /// </summary>
        /// <param name="req"><see cref="DescribeSaveBackupClustersRequest"/></param>
        /// <returns><see cref="DescribeSaveBackupClustersResponse"/></returns>
        public DescribeSaveBackupClustersResponse DescribeSaveBackupClustersSync(DescribeSaveBackupClustersRequest req)
        {
            return InternalRequestAsync<DescribeSaveBackupClustersResponse>(req, "DescribeSaveBackupClusters")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询Serverless实例可选规格
        /// </summary>
        /// <param name="req"><see cref="DescribeServerlessInstanceSpecsRequest"/></param>
        /// <returns><see cref="DescribeServerlessInstanceSpecsResponse"/></returns>
        public Task<DescribeServerlessInstanceSpecsResponse> DescribeServerlessInstanceSpecs(DescribeServerlessInstanceSpecsRequest req)
        {
            return InternalRequestAsync<DescribeServerlessInstanceSpecsResponse>(req, "DescribeServerlessInstanceSpecs");
        }

        /// <summary>
        /// 查询Serverless实例可选规格
        /// </summary>
        /// <param name="req"><see cref="DescribeServerlessInstanceSpecsRequest"/></param>
        /// <returns><see cref="DescribeServerlessInstanceSpecsResponse"/></returns>
        public DescribeServerlessInstanceSpecsResponse DescribeServerlessInstanceSpecsSync(DescribeServerlessInstanceSpecsRequest req)
        {
            return InternalRequestAsync<DescribeServerlessInstanceSpecsResponse>(req, "DescribeServerlessInstanceSpecs")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询serverless策略
        /// </summary>
        /// <param name="req"><see cref="DescribeServerlessStrategyRequest"/></param>
        /// <returns><see cref="DescribeServerlessStrategyResponse"/></returns>
        public Task<DescribeServerlessStrategyResponse> DescribeServerlessStrategy(DescribeServerlessStrategyRequest req)
        {
            return InternalRequestAsync<DescribeServerlessStrategyResponse>(req, "DescribeServerlessStrategy");
        }

        /// <summary>
        /// 查询serverless策略
        /// </summary>
        /// <param name="req"><see cref="DescribeServerlessStrategyRequest"/></param>
        /// <returns><see cref="DescribeServerlessStrategyResponse"/></returns>
        public DescribeServerlessStrategyResponse DescribeServerlessStrategySync(DescribeServerlessStrategyRequest req)
        {
            return InternalRequestAsync<DescribeServerlessStrategyResponse>(req, "DescribeServerlessStrategy")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询从可用区
        /// </summary>
        /// <param name="req"><see cref="DescribeSlaveZonesRequest"/></param>
        /// <returns><see cref="DescribeSlaveZonesResponse"/></returns>
        public Task<DescribeSlaveZonesResponse> DescribeSlaveZones(DescribeSlaveZonesRequest req)
        {
            return InternalRequestAsync<DescribeSlaveZonesResponse>(req, "DescribeSlaveZones");
        }

        /// <summary>
        /// 查询从可用区
        /// </summary>
        /// <param name="req"><see cref="DescribeSlaveZonesRequest"/></param>
        /// <returns><see cref="DescribeSlaveZonesResponse"/></returns>
        public DescribeSlaveZonesResponse DescribeSlaveZonesSync(DescribeSlaveZonesRequest req)
        {
            return InternalRequestAsync<DescribeSlaveZonesResponse>(req, "DescribeSlaveZones")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（DescribeSupportProxyVersion）用于查询支持的数据库代理版本。
        /// </summary>
        /// <param name="req"><see cref="DescribeSupportProxyVersionRequest"/></param>
        /// <returns><see cref="DescribeSupportProxyVersionResponse"/></returns>
        public Task<DescribeSupportProxyVersionResponse> DescribeSupportProxyVersion(DescribeSupportProxyVersionRequest req)
        {
            return InternalRequestAsync<DescribeSupportProxyVersionResponse>(req, "DescribeSupportProxyVersion");
        }

        /// <summary>
        /// 本接口（DescribeSupportProxyVersion）用于查询支持的数据库代理版本。
        /// </summary>
        /// <param name="req"><see cref="DescribeSupportProxyVersionRequest"/></param>
        /// <returns><see cref="DescribeSupportProxyVersionResponse"/></returns>
        public DescribeSupportProxyVersionResponse DescribeSupportProxyVersionSync(DescribeSupportProxyVersionRequest req)
        {
            return InternalRequestAsync<DescribeSupportProxyVersionResponse>(req, "DescribeSupportProxyVersion")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（DescribeTasks）用于查询任务列表。
        /// </summary>
        /// <param name="req"><see cref="DescribeTasksRequest"/></param>
        /// <returns><see cref="DescribeTasksResponse"/></returns>
        public Task<DescribeTasksResponse> DescribeTasks(DescribeTasksRequest req)
        {
            return InternalRequestAsync<DescribeTasksResponse>(req, "DescribeTasks");
        }

        /// <summary>
        /// 本接口（DescribeTasks）用于查询任务列表。
        /// </summary>
        /// <param name="req"><see cref="DescribeTasksRequest"/></param>
        /// <returns><see cref="DescribeTasksResponse"/></returns>
        public DescribeTasksResponse DescribeTasksSync(DescribeTasksRequest req)
        {
            return InternalRequestAsync<DescribeTasksResponse>(req, "DescribeTasks")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询备份保险箱关联的集群信息列表
        /// </summary>
        /// <param name="req"><see cref="DescribeVaultBackupClusterInfoRequest"/></param>
        /// <returns><see cref="DescribeVaultBackupClusterInfoResponse"/></returns>
        public Task<DescribeVaultBackupClusterInfoResponse> DescribeVaultBackupClusterInfo(DescribeVaultBackupClusterInfoRequest req)
        {
            return InternalRequestAsync<DescribeVaultBackupClusterInfoResponse>(req, "DescribeVaultBackupClusterInfo");
        }

        /// <summary>
        /// 查询备份保险箱关联的集群信息列表
        /// </summary>
        /// <param name="req"><see cref="DescribeVaultBackupClusterInfoRequest"/></param>
        /// <returns><see cref="DescribeVaultBackupClusterInfoResponse"/></returns>
        public DescribeVaultBackupClusterInfoResponse DescribeVaultBackupClusterInfoSync(DescribeVaultBackupClusterInfoRequest req)
        {
            return InternalRequestAsync<DescribeVaultBackupClusterInfoResponse>(req, "DescribeVaultBackupClusterInfo")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询备份保险箱列表，支持分页、筛选和排序
        /// </summary>
        /// <param name="req"><see cref="DescribeVaultsRequest"/></param>
        /// <returns><see cref="DescribeVaultsResponse"/></returns>
        public Task<DescribeVaultsResponse> DescribeVaults(DescribeVaultsRequest req)
        {
            return InternalRequestAsync<DescribeVaultsResponse>(req, "DescribeVaults");
        }

        /// <summary>
        /// 查询备份保险箱列表，支持分页、筛选和排序
        /// </summary>
        /// <param name="req"><see cref="DescribeVaultsRequest"/></param>
        /// <returns><see cref="DescribeVaultsResponse"/></returns>
        public DescribeVaultsResponse DescribeVaultsSync(DescribeVaultsRequest req)
        {
            return InternalRequestAsync<DescribeVaultsResponse>(req, "DescribeVaults")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（DescribeZones）用于查询可售卖地域可用区信息。
        /// </summary>
        /// <param name="req"><see cref="DescribeZonesRequest"/></param>
        /// <returns><see cref="DescribeZonesResponse"/></returns>
        public Task<DescribeZonesResponse> DescribeZones(DescribeZonesRequest req)
        {
            return InternalRequestAsync<DescribeZonesResponse>(req, "DescribeZones");
        }

        /// <summary>
        /// 本接口（DescribeZones）用于查询可售卖地域可用区信息。
        /// </summary>
        /// <param name="req"><see cref="DescribeZonesRequest"/></param>
        /// <returns><see cref="DescribeZonesResponse"/></returns>
        public DescribeZonesResponse DescribeZonesSync(DescribeZonesRequest req)
        {
            return InternalRequestAsync<DescribeZonesResponse>(req, "DescribeZones")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（DisassociateSecurityGroups）用于安全组批量解绑云资源。
        /// </summary>
        /// <param name="req"><see cref="DisassociateSecurityGroupsRequest"/></param>
        /// <returns><see cref="DisassociateSecurityGroupsResponse"/></returns>
        public Task<DisassociateSecurityGroupsResponse> DisassociateSecurityGroups(DisassociateSecurityGroupsRequest req)
        {
            return InternalRequestAsync<DisassociateSecurityGroupsResponse>(req, "DisassociateSecurityGroups");
        }

        /// <summary>
        /// 本接口（DisassociateSecurityGroups）用于安全组批量解绑云资源。
        /// </summary>
        /// <param name="req"><see cref="DisassociateSecurityGroupsRequest"/></param>
        /// <returns><see cref="DisassociateSecurityGroupsResponse"/></returns>
        public DisassociateSecurityGroupsResponse DisassociateSecurityGroupsSync(DisassociateSecurityGroupsRequest req)
        {
            return InternalRequestAsync<DisassociateSecurityGroupsResponse>(req, "DisassociateSecurityGroups")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 下载分析集群列表
        /// </summary>
        /// <param name="req"><see cref="DownloadLibraDBClusterListRequest"/></param>
        /// <returns><see cref="DownloadLibraDBClusterListResponse"/></returns>
        public Task<DownloadLibraDBClusterListResponse> DownloadLibraDBClusterList(DownloadLibraDBClusterListRequest req)
        {
            return InternalRequestAsync<DownloadLibraDBClusterListResponse>(req, "DownloadLibraDBClusterList");
        }

        /// <summary>
        /// 下载分析集群列表
        /// </summary>
        /// <param name="req"><see cref="DownloadLibraDBClusterListRequest"/></param>
        /// <returns><see cref="DownloadLibraDBClusterListResponse"/></returns>
        public DownloadLibraDBClusterListResponse DownloadLibraDBClusterListSync(DownloadLibraDBClusterListRequest req)
        {
            return InternalRequestAsync<DownloadLibraDBClusterListResponse>(req, "DownloadLibraDBClusterList")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 此接口（ExportInstanceErrorLogs）用于导出实例错误日志。
        /// </summary>
        /// <param name="req"><see cref="ExportInstanceErrorLogsRequest"/></param>
        /// <returns><see cref="ExportInstanceErrorLogsResponse"/></returns>
        public Task<ExportInstanceErrorLogsResponse> ExportInstanceErrorLogs(ExportInstanceErrorLogsRequest req)
        {
            return InternalRequestAsync<ExportInstanceErrorLogsResponse>(req, "ExportInstanceErrorLogs");
        }

        /// <summary>
        /// 此接口（ExportInstanceErrorLogs）用于导出实例错误日志。
        /// </summary>
        /// <param name="req"><see cref="ExportInstanceErrorLogsRequest"/></param>
        /// <returns><see cref="ExportInstanceErrorLogsResponse"/></returns>
        public ExportInstanceErrorLogsResponse ExportInstanceErrorLogsSync(ExportInstanceErrorLogsRequest req)
        {
            return InternalRequestAsync<ExportInstanceErrorLogsResponse>(req, "ExportInstanceErrorLogs")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（ExportInstanceSlowQueries）用于导出实例慢日志。
        /// </summary>
        /// <param name="req"><see cref="ExportInstanceSlowQueriesRequest"/></param>
        /// <returns><see cref="ExportInstanceSlowQueriesResponse"/></returns>
        public Task<ExportInstanceSlowQueriesResponse> ExportInstanceSlowQueries(ExportInstanceSlowQueriesRequest req)
        {
            return InternalRequestAsync<ExportInstanceSlowQueriesResponse>(req, "ExportInstanceSlowQueries");
        }

        /// <summary>
        /// 本接口（ExportInstanceSlowQueries）用于导出实例慢日志。
        /// </summary>
        /// <param name="req"><see cref="ExportInstanceSlowQueriesRequest"/></param>
        /// <returns><see cref="ExportInstanceSlowQueriesResponse"/></returns>
        public ExportInstanceSlowQueriesResponse ExportInstanceSlowQueriesSync(ExportInstanceSlowQueriesRequest req)
        {
            return InternalRequestAsync<ExportInstanceSlowQueriesResponse>(req, "ExportInstanceSlowQueries")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 资源包使用明细导出
        /// </summary>
        /// <param name="req"><see cref="ExportResourcePackageDeductDetailsRequest"/></param>
        /// <returns><see cref="ExportResourcePackageDeductDetailsResponse"/></returns>
        public Task<ExportResourcePackageDeductDetailsResponse> ExportResourcePackageDeductDetails(ExportResourcePackageDeductDetailsRequest req)
        {
            return InternalRequestAsync<ExportResourcePackageDeductDetailsResponse>(req, "ExportResourcePackageDeductDetails");
        }

        /// <summary>
        /// 资源包使用明细导出
        /// </summary>
        /// <param name="req"><see cref="ExportResourcePackageDeductDetailsRequest"/></param>
        /// <returns><see cref="ExportResourcePackageDeductDetailsResponse"/></returns>
        public ExportResourcePackageDeductDetailsResponse ExportResourcePackageDeductDetailsSync(ExportResourcePackageDeductDetailsRequest req)
        {
            return InternalRequestAsync<ExportResourcePackageDeductDetailsResponse>(req, "ExportResourcePackageDeductDetails")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（GrantAccountPrivileges）用于批量授权账号权限。
        /// </summary>
        /// <param name="req"><see cref="GrantAccountPrivilegesRequest"/></param>
        /// <returns><see cref="GrantAccountPrivilegesResponse"/></returns>
        public Task<GrantAccountPrivilegesResponse> GrantAccountPrivileges(GrantAccountPrivilegesRequest req)
        {
            return InternalRequestAsync<GrantAccountPrivilegesResponse>(req, "GrantAccountPrivileges");
        }

        /// <summary>
        /// 本接口（GrantAccountPrivileges）用于批量授权账号权限。
        /// </summary>
        /// <param name="req"><see cref="GrantAccountPrivilegesRequest"/></param>
        /// <returns><see cref="GrantAccountPrivilegesResponse"/></returns>
        public GrantAccountPrivilegesResponse GrantAccountPrivilegesSync(GrantAccountPrivilegesRequest req)
        {
            return InternalRequestAsync<GrantAccountPrivilegesResponse>(req, "GrantAccountPrivileges")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（InquirePriceCreate）用于新购集群的价格查询。
        /// </summary>
        /// <param name="req"><see cref="InquirePriceCreateRequest"/></param>
        /// <returns><see cref="InquirePriceCreateResponse"/></returns>
        public Task<InquirePriceCreateResponse> InquirePriceCreate(InquirePriceCreateRequest req)
        {
            return InternalRequestAsync<InquirePriceCreateResponse>(req, "InquirePriceCreate");
        }

        /// <summary>
        /// 本接口（InquirePriceCreate）用于新购集群的价格查询。
        /// </summary>
        /// <param name="req"><see cref="InquirePriceCreateRequest"/></param>
        /// <returns><see cref="InquirePriceCreateResponse"/></returns>
        public InquirePriceCreateResponse InquirePriceCreateSync(InquirePriceCreateRequest req)
        {
            return InternalRequestAsync<InquirePriceCreateResponse>(req, "InquirePriceCreate")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 变配预付费集群询价
        /// </summary>
        /// <param name="req"><see cref="InquirePriceModifyRequest"/></param>
        /// <returns><see cref="InquirePriceModifyResponse"/></returns>
        public Task<InquirePriceModifyResponse> InquirePriceModify(InquirePriceModifyRequest req)
        {
            return InternalRequestAsync<InquirePriceModifyResponse>(req, "InquirePriceModify");
        }

        /// <summary>
        /// 变配预付费集群询价
        /// </summary>
        /// <param name="req"><see cref="InquirePriceModifyRequest"/></param>
        /// <returns><see cref="InquirePriceModifyResponse"/></returns>
        public InquirePriceModifyResponse InquirePriceModifySync(InquirePriceModifyRequest req)
        {
            return InternalRequestAsync<InquirePriceModifyResponse>(req, "InquirePriceModify")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 此接口（InquirePriceMultiSpec）用于批量询价
        /// </summary>
        /// <param name="req"><see cref="InquirePriceMultiSpecRequest"/></param>
        /// <returns><see cref="InquirePriceMultiSpecResponse"/></returns>
        public Task<InquirePriceMultiSpecResponse> InquirePriceMultiSpec(InquirePriceMultiSpecRequest req)
        {
            return InternalRequestAsync<InquirePriceMultiSpecResponse>(req, "InquirePriceMultiSpec");
        }

        /// <summary>
        /// 此接口（InquirePriceMultiSpec）用于批量询价
        /// </summary>
        /// <param name="req"><see cref="InquirePriceMultiSpecRequest"/></param>
        /// <returns><see cref="InquirePriceMultiSpecResponse"/></returns>
        public InquirePriceMultiSpecResponse InquirePriceMultiSpecSync(InquirePriceMultiSpecRequest req)
        {
            return InternalRequestAsync<InquirePriceMultiSpecResponse>(req, "InquirePriceMultiSpec")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（InquirePriceRenew）用于查询续费集群价格。
        /// </summary>
        /// <param name="req"><see cref="InquirePriceRenewRequest"/></param>
        /// <returns><see cref="InquirePriceRenewResponse"/></returns>
        public Task<InquirePriceRenewResponse> InquirePriceRenew(InquirePriceRenewRequest req)
        {
            return InternalRequestAsync<InquirePriceRenewResponse>(req, "InquirePriceRenew");
        }

        /// <summary>
        /// 本接口（InquirePriceRenew）用于查询续费集群价格。
        /// </summary>
        /// <param name="req"><see cref="InquirePriceRenewRequest"/></param>
        /// <returns><see cref="InquirePriceRenewResponse"/></returns>
        public InquirePriceRenewResponse InquirePriceRenewSync(InquirePriceRenewRequest req)
        {
            return InternalRequestAsync<InquirePriceRenewResponse>(req, "InquirePriceRenew")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（IsolateCluster）用于隔离集群。
        /// </summary>
        /// <param name="req"><see cref="IsolateClusterRequest"/></param>
        /// <returns><see cref="IsolateClusterResponse"/></returns>
        public Task<IsolateClusterResponse> IsolateCluster(IsolateClusterRequest req)
        {
            return InternalRequestAsync<IsolateClusterResponse>(req, "IsolateCluster");
        }

        /// <summary>
        /// 本接口（IsolateCluster）用于隔离集群。
        /// </summary>
        /// <param name="req"><see cref="IsolateClusterRequest"/></param>
        /// <returns><see cref="IsolateClusterResponse"/></returns>
        public IsolateClusterResponse IsolateClusterSync(IsolateClusterRequest req)
        {
            return InternalRequestAsync<IsolateClusterResponse>(req, "IsolateCluster")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口(IsolateInstance)用于隔离实例。
        /// </summary>
        /// <param name="req"><see cref="IsolateInstanceRequest"/></param>
        /// <returns><see cref="IsolateInstanceResponse"/></returns>
        public Task<IsolateInstanceResponse> IsolateInstance(IsolateInstanceRequest req)
        {
            return InternalRequestAsync<IsolateInstanceResponse>(req, "IsolateInstance");
        }

        /// <summary>
        /// 本接口(IsolateInstance)用于隔离实例。
        /// </summary>
        /// <param name="req"><see cref="IsolateInstanceRequest"/></param>
        /// <returns><see cref="IsolateInstanceResponse"/></returns>
        public IsolateInstanceResponse IsolateInstanceSync(IsolateInstanceRequest req)
        {
            return InternalRequestAsync<IsolateInstanceResponse>(req, "IsolateInstance")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 隔离 TDSQL-C 分析集群
        /// </summary>
        /// <param name="req"><see cref="IsolateLibraDBClusterRequest"/></param>
        /// <returns><see cref="IsolateLibraDBClusterResponse"/></returns>
        public Task<IsolateLibraDBClusterResponse> IsolateLibraDBCluster(IsolateLibraDBClusterRequest req)
        {
            return InternalRequestAsync<IsolateLibraDBClusterResponse>(req, "IsolateLibraDBCluster");
        }

        /// <summary>
        /// 隔离 TDSQL-C 分析集群
        /// </summary>
        /// <param name="req"><see cref="IsolateLibraDBClusterRequest"/></param>
        /// <returns><see cref="IsolateLibraDBClusterResponse"/></returns>
        public IsolateLibraDBClusterResponse IsolateLibraDBClusterSync(IsolateLibraDBClusterRequest req)
        {
            return InternalRequestAsync<IsolateLibraDBClusterResponse>(req, "IsolateLibraDBCluster")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口(IsolateLibraDBInstance)用于隔离的只读分析引擎实例。
        /// </summary>
        /// <param name="req"><see cref="IsolateLibraDBInstanceRequest"/></param>
        /// <returns><see cref="IsolateLibraDBInstanceResponse"/></returns>
        public Task<IsolateLibraDBInstanceResponse> IsolateLibraDBInstance(IsolateLibraDBInstanceRequest req)
        {
            return InternalRequestAsync<IsolateLibraDBInstanceResponse>(req, "IsolateLibraDBInstance");
        }

        /// <summary>
        /// 本接口(IsolateLibraDBInstance)用于隔离的只读分析引擎实例。
        /// </summary>
        /// <param name="req"><see cref="IsolateLibraDBInstanceRequest"/></param>
        /// <returns><see cref="IsolateLibraDBInstanceResponse"/></returns>
        public IsolateLibraDBInstanceResponse IsolateLibraDBInstanceSync(IsolateLibraDBInstanceRequest req)
        {
            return InternalRequestAsync<IsolateLibraDBInstanceResponse>(req, "IsolateLibraDBInstance")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口(ModifyAccountDescription)用于修改数据库账号描述信息。
        /// </summary>
        /// <param name="req"><see cref="ModifyAccountDescriptionRequest"/></param>
        /// <returns><see cref="ModifyAccountDescriptionResponse"/></returns>
        public Task<ModifyAccountDescriptionResponse> ModifyAccountDescription(ModifyAccountDescriptionRequest req)
        {
            return InternalRequestAsync<ModifyAccountDescriptionResponse>(req, "ModifyAccountDescription");
        }

        /// <summary>
        /// 本接口(ModifyAccountDescription)用于修改数据库账号描述信息。
        /// </summary>
        /// <param name="req"><see cref="ModifyAccountDescriptionRequest"/></param>
        /// <returns><see cref="ModifyAccountDescriptionResponse"/></returns>
        public ModifyAccountDescriptionResponse ModifyAccountDescriptionSync(ModifyAccountDescriptionRequest req)
        {
            return InternalRequestAsync<ModifyAccountDescriptionResponse>(req, "ModifyAccountDescription")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（ModifyAccountHost）用于修改账号主机。
        /// </summary>
        /// <param name="req"><see cref="ModifyAccountHostRequest"/></param>
        /// <returns><see cref="ModifyAccountHostResponse"/></returns>
        public Task<ModifyAccountHostResponse> ModifyAccountHost(ModifyAccountHostRequest req)
        {
            return InternalRequestAsync<ModifyAccountHostResponse>(req, "ModifyAccountHost");
        }

        /// <summary>
        /// 本接口（ModifyAccountHost）用于修改账号主机。
        /// </summary>
        /// <param name="req"><see cref="ModifyAccountHostRequest"/></param>
        /// <returns><see cref="ModifyAccountHostResponse"/></returns>
        public ModifyAccountHostResponse ModifyAccountHostSync(ModifyAccountHostRequest req)
        {
            return InternalRequestAsync<ModifyAccountHostResponse>(req, "ModifyAccountHost")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（ModifyAccountParams）用于修改账号配置。
        /// </summary>
        /// <param name="req"><see cref="ModifyAccountParamsRequest"/></param>
        /// <returns><see cref="ModifyAccountParamsResponse"/></returns>
        public Task<ModifyAccountParamsResponse> ModifyAccountParams(ModifyAccountParamsRequest req)
        {
            return InternalRequestAsync<ModifyAccountParamsResponse>(req, "ModifyAccountParams");
        }

        /// <summary>
        /// 本接口（ModifyAccountParams）用于修改账号配置。
        /// </summary>
        /// <param name="req"><see cref="ModifyAccountParamsRequest"/></param>
        /// <returns><see cref="ModifyAccountParamsResponse"/></returns>
        public ModifyAccountParamsResponse ModifyAccountParamsSync(ModifyAccountParamsRequest req)
        {
            return InternalRequestAsync<ModifyAccountParamsResponse>(req, "ModifyAccountParams")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（ModifyAccountPrivileges）用于修改账号库表权限。
        /// </summary>
        /// <param name="req"><see cref="ModifyAccountPrivilegesRequest"/></param>
        /// <returns><see cref="ModifyAccountPrivilegesResponse"/></returns>
        public Task<ModifyAccountPrivilegesResponse> ModifyAccountPrivileges(ModifyAccountPrivilegesRequest req)
        {
            return InternalRequestAsync<ModifyAccountPrivilegesResponse>(req, "ModifyAccountPrivileges");
        }

        /// <summary>
        /// 本接口（ModifyAccountPrivileges）用于修改账号库表权限。
        /// </summary>
        /// <param name="req"><see cref="ModifyAccountPrivilegesRequest"/></param>
        /// <returns><see cref="ModifyAccountPrivilegesResponse"/></returns>
        public ModifyAccountPrivilegesResponse ModifyAccountPrivilegesSync(ModifyAccountPrivilegesRequest req)
        {
            return InternalRequestAsync<ModifyAccountPrivilegesResponse>(req, "ModifyAccountPrivileges")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（ModifyAuditRuleTemplates）用于修改审计规则模板。
        /// </summary>
        /// <param name="req"><see cref="ModifyAuditRuleTemplatesRequest"/></param>
        /// <returns><see cref="ModifyAuditRuleTemplatesResponse"/></returns>
        public Task<ModifyAuditRuleTemplatesResponse> ModifyAuditRuleTemplates(ModifyAuditRuleTemplatesRequest req)
        {
            return InternalRequestAsync<ModifyAuditRuleTemplatesResponse>(req, "ModifyAuditRuleTemplates");
        }

        /// <summary>
        /// 本接口（ModifyAuditRuleTemplates）用于修改审计规则模板。
        /// </summary>
        /// <param name="req"><see cref="ModifyAuditRuleTemplatesRequest"/></param>
        /// <returns><see cref="ModifyAuditRuleTemplatesResponse"/></returns>
        public ModifyAuditRuleTemplatesResponse ModifyAuditRuleTemplatesSync(ModifyAuditRuleTemplatesRequest req)
        {
            return InternalRequestAsync<ModifyAuditRuleTemplatesResponse>(req, "ModifyAuditRuleTemplates")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口(ModifyAuditService)用于修改云数据库审计日志保存时长、审计规则等服务配置。
        /// </summary>
        /// <param name="req"><see cref="ModifyAuditServiceRequest"/></param>
        /// <returns><see cref="ModifyAuditServiceResponse"/></returns>
        public Task<ModifyAuditServiceResponse> ModifyAuditService(ModifyAuditServiceRequest req)
        {
            return InternalRequestAsync<ModifyAuditServiceResponse>(req, "ModifyAuditService");
        }

        /// <summary>
        /// 本接口(ModifyAuditService)用于修改云数据库审计日志保存时长、审计规则等服务配置。
        /// </summary>
        /// <param name="req"><see cref="ModifyAuditServiceRequest"/></param>
        /// <returns><see cref="ModifyAuditServiceResponse"/></returns>
        public ModifyAuditServiceResponse ModifyAuditServiceSync(ModifyAuditServiceRequest req)
        {
            return InternalRequestAsync<ModifyAuditServiceResponse>(req, "ModifyAuditService")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（ModifyBackupConfig）用于修改指定集群的备份配置。
        /// </summary>
        /// <param name="req"><see cref="ModifyBackupConfigRequest"/></param>
        /// <returns><see cref="ModifyBackupConfigResponse"/></returns>
        public Task<ModifyBackupConfigResponse> ModifyBackupConfig(ModifyBackupConfigRequest req)
        {
            return InternalRequestAsync<ModifyBackupConfigResponse>(req, "ModifyBackupConfig");
        }

        /// <summary>
        /// 本接口（ModifyBackupConfig）用于修改指定集群的备份配置。
        /// </summary>
        /// <param name="req"><see cref="ModifyBackupConfigRequest"/></param>
        /// <returns><see cref="ModifyBackupConfigResponse"/></returns>
        public ModifyBackupConfigResponse ModifyBackupConfigSync(ModifyBackupConfigRequest req)
        {
            return InternalRequestAsync<ModifyBackupConfigResponse>(req, "ModifyBackupConfig")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 该接口用于修改用户当前地域的备份文件限制下载来源，可以设置内外网均可下载、仅内网可下载，或内网指定的vpc、ip可以下载。
        /// </summary>
        /// <param name="req"><see cref="ModifyBackupDownloadRestrictionRequest"/></param>
        /// <returns><see cref="ModifyBackupDownloadRestrictionResponse"/></returns>
        public Task<ModifyBackupDownloadRestrictionResponse> ModifyBackupDownloadRestriction(ModifyBackupDownloadRestrictionRequest req)
        {
            return InternalRequestAsync<ModifyBackupDownloadRestrictionResponse>(req, "ModifyBackupDownloadRestriction");
        }

        /// <summary>
        /// 该接口用于修改用户当前地域的备份文件限制下载来源，可以设置内外网均可下载、仅内网可下载，或内网指定的vpc、ip可以下载。
        /// </summary>
        /// <param name="req"><see cref="ModifyBackupDownloadRestrictionRequest"/></param>
        /// <returns><see cref="ModifyBackupDownloadRestrictionResponse"/></returns>
        public ModifyBackupDownloadRestrictionResponse ModifyBackupDownloadRestrictionSync(ModifyBackupDownloadRestrictionRequest req)
        {
            return InternalRequestAsync<ModifyBackupDownloadRestrictionResponse>(req, "ModifyBackupDownloadRestriction")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 该接口用于修改用户当前地域的备份文件限制下载来源，可以设置内外网均可下载、仅内网可下载，或内网指定的vpc、ip可以下载。
        /// </summary>
        /// <param name="req"><see cref="ModifyBackupDownloadUserRestrictionRequest"/></param>
        /// <returns><see cref="ModifyBackupDownloadUserRestrictionResponse"/></returns>
        public Task<ModifyBackupDownloadUserRestrictionResponse> ModifyBackupDownloadUserRestriction(ModifyBackupDownloadUserRestrictionRequest req)
        {
            return InternalRequestAsync<ModifyBackupDownloadUserRestrictionResponse>(req, "ModifyBackupDownloadUserRestriction");
        }

        /// <summary>
        /// 该接口用于修改用户当前地域的备份文件限制下载来源，可以设置内外网均可下载、仅内网可下载，或内网指定的vpc、ip可以下载。
        /// </summary>
        /// <param name="req"><see cref="ModifyBackupDownloadUserRestrictionRequest"/></param>
        /// <returns><see cref="ModifyBackupDownloadUserRestrictionResponse"/></returns>
        public ModifyBackupDownloadUserRestrictionResponse ModifyBackupDownloadUserRestrictionSync(ModifyBackupDownloadUserRestrictionRequest req)
        {
            return InternalRequestAsync<ModifyBackupDownloadUserRestrictionResponse>(req, "ModifyBackupDownloadUserRestriction")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 此接口（ModifyBackupName）用于修改备份文件备注名。
        /// </summary>
        /// <param name="req"><see cref="ModifyBackupNameRequest"/></param>
        /// <returns><see cref="ModifyBackupNameResponse"/></returns>
        public Task<ModifyBackupNameResponse> ModifyBackupName(ModifyBackupNameRequest req)
        {
            return InternalRequestAsync<ModifyBackupNameResponse>(req, "ModifyBackupName");
        }

        /// <summary>
        /// 此接口（ModifyBackupName）用于修改备份文件备注名。
        /// </summary>
        /// <param name="req"><see cref="ModifyBackupNameRequest"/></param>
        /// <returns><see cref="ModifyBackupNameResponse"/></returns>
        public ModifyBackupNameResponse ModifyBackupNameSync(ModifyBackupNameRequest req)
        {
            return InternalRequestAsync<ModifyBackupNameResponse>(req, "ModifyBackupName")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 该接口（ModifyBinlogConfig）用于修改Binlog配置
        /// </summary>
        /// <param name="req"><see cref="ModifyBinlogConfigRequest"/></param>
        /// <returns><see cref="ModifyBinlogConfigResponse"/></returns>
        public Task<ModifyBinlogConfigResponse> ModifyBinlogConfig(ModifyBinlogConfigRequest req)
        {
            return InternalRequestAsync<ModifyBinlogConfigResponse>(req, "ModifyBinlogConfig");
        }

        /// <summary>
        /// 该接口（ModifyBinlogConfig）用于修改Binlog配置
        /// </summary>
        /// <param name="req"><see cref="ModifyBinlogConfigRequest"/></param>
        /// <returns><see cref="ModifyBinlogConfigResponse"/></returns>
        public ModifyBinlogConfigResponse ModifyBinlogConfigSync(ModifyBinlogConfigRequest req)
        {
            return InternalRequestAsync<ModifyBinlogConfigResponse>(req, "ModifyBinlogConfig")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 此接口（ModifyBinlogSaveDays）用于修改集群Binlog保留天数。
        /// </summary>
        /// <param name="req"><see cref="ModifyBinlogSaveDaysRequest"/></param>
        /// <returns><see cref="ModifyBinlogSaveDaysResponse"/></returns>
        public Task<ModifyBinlogSaveDaysResponse> ModifyBinlogSaveDays(ModifyBinlogSaveDaysRequest req)
        {
            return InternalRequestAsync<ModifyBinlogSaveDaysResponse>(req, "ModifyBinlogSaveDays");
        }

        /// <summary>
        /// 此接口（ModifyBinlogSaveDays）用于修改集群Binlog保留天数。
        /// </summary>
        /// <param name="req"><see cref="ModifyBinlogSaveDaysRequest"/></param>
        /// <returns><see cref="ModifyBinlogSaveDaysResponse"/></returns>
        public ModifyBinlogSaveDaysResponse ModifyBinlogSaveDaysSync(ModifyBinlogSaveDaysRequest req)
        {
            return InternalRequestAsync<ModifyBinlogSaveDaysResponse>(req, "ModifyBinlogSaveDays")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改集群Binlog和RedoLog自动拷贝到保险箱的配置
        /// </summary>
        /// <param name="req"><see cref="ModifyClusterBinlogRedoLogAutoCopyVaultRequest"/></param>
        /// <returns><see cref="ModifyClusterBinlogRedoLogAutoCopyVaultResponse"/></returns>
        public Task<ModifyClusterBinlogRedoLogAutoCopyVaultResponse> ModifyClusterBinlogRedoLogAutoCopyVault(ModifyClusterBinlogRedoLogAutoCopyVaultRequest req)
        {
            return InternalRequestAsync<ModifyClusterBinlogRedoLogAutoCopyVaultResponse>(req, "ModifyClusterBinlogRedoLogAutoCopyVault");
        }

        /// <summary>
        /// 修改集群Binlog和RedoLog自动拷贝到保险箱的配置
        /// </summary>
        /// <param name="req"><see cref="ModifyClusterBinlogRedoLogAutoCopyVaultRequest"/></param>
        /// <returns><see cref="ModifyClusterBinlogRedoLogAutoCopyVaultResponse"/></returns>
        public ModifyClusterBinlogRedoLogAutoCopyVaultResponse ModifyClusterBinlogRedoLogAutoCopyVaultSync(ModifyClusterBinlogRedoLogAutoCopyVaultRequest req)
        {
            return InternalRequestAsync<ModifyClusterBinlogRedoLogAutoCopyVaultResponse>(req, "ModifyClusterBinlogRedoLogAutoCopyVault")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（ModifyClusterDatabase）用于修改数据库的账号授权。
        /// </summary>
        /// <param name="req"><see cref="ModifyClusterDatabaseRequest"/></param>
        /// <returns><see cref="ModifyClusterDatabaseResponse"/></returns>
        public Task<ModifyClusterDatabaseResponse> ModifyClusterDatabase(ModifyClusterDatabaseRequest req)
        {
            return InternalRequestAsync<ModifyClusterDatabaseResponse>(req, "ModifyClusterDatabase");
        }

        /// <summary>
        /// 本接口（ModifyClusterDatabase）用于修改数据库的账号授权。
        /// </summary>
        /// <param name="req"><see cref="ModifyClusterDatabaseRequest"/></param>
        /// <returns><see cref="ModifyClusterDatabaseResponse"/></returns>
        public ModifyClusterDatabaseResponse ModifyClusterDatabaseSync(ModifyClusterDatabaseRequest req)
        {
            return InternalRequestAsync<ModifyClusterDatabaseResponse>(req, "ModifyClusterDatabase")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 开关全局加密
        /// </summary>
        /// <param name="req"><see cref="ModifyClusterGlobalEncryptionRequest"/></param>
        /// <returns><see cref="ModifyClusterGlobalEncryptionResponse"/></returns>
        public Task<ModifyClusterGlobalEncryptionResponse> ModifyClusterGlobalEncryption(ModifyClusterGlobalEncryptionRequest req)
        {
            return InternalRequestAsync<ModifyClusterGlobalEncryptionResponse>(req, "ModifyClusterGlobalEncryption");
        }

        /// <summary>
        /// 开关全局加密
        /// </summary>
        /// <param name="req"><see cref="ModifyClusterGlobalEncryptionRequest"/></param>
        /// <returns><see cref="ModifyClusterGlobalEncryptionResponse"/></returns>
        public ModifyClusterGlobalEncryptionResponse ModifyClusterGlobalEncryptionSync(ModifyClusterGlobalEncryptionRequest req)
        {
            return InternalRequestAsync<ModifyClusterGlobalEncryptionResponse>(req, "ModifyClusterGlobalEncryption")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改集群级别
        /// </summary>
        /// <param name="req"><see cref="ModifyClusterLevelRequest"/></param>
        /// <returns><see cref="ModifyClusterLevelResponse"/></returns>
        public Task<ModifyClusterLevelResponse> ModifyClusterLevel(ModifyClusterLevelRequest req)
        {
            return InternalRequestAsync<ModifyClusterLevelResponse>(req, "ModifyClusterLevel");
        }

        /// <summary>
        /// 修改集群级别
        /// </summary>
        /// <param name="req"><see cref="ModifyClusterLevelRequest"/></param>
        /// <returns><see cref="ModifyClusterLevelResponse"/></returns>
        public ModifyClusterLevelResponse ModifyClusterLevelSync(ModifyClusterLevelRequest req)
        {
            return InternalRequestAsync<ModifyClusterLevelResponse>(req, "ModifyClusterLevel")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（ModifyClusterName）用于修改集群名称。
        /// </summary>
        /// <param name="req"><see cref="ModifyClusterNameRequest"/></param>
        /// <returns><see cref="ModifyClusterNameResponse"/></returns>
        public Task<ModifyClusterNameResponse> ModifyClusterName(ModifyClusterNameRequest req)
        {
            return InternalRequestAsync<ModifyClusterNameResponse>(req, "ModifyClusterName");
        }

        /// <summary>
        /// 本接口（ModifyClusterName）用于修改集群名称。
        /// </summary>
        /// <param name="req"><see cref="ModifyClusterNameRequest"/></param>
        /// <returns><see cref="ModifyClusterNameResponse"/></returns>
        public ModifyClusterNameResponse ModifyClusterNameSync(ModifyClusterNameRequest req)
        {
            return InternalRequestAsync<ModifyClusterNameResponse>(req, "ModifyClusterName")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（ModifyClusterParam）用于修改集群参数。
        /// </summary>
        /// <param name="req"><see cref="ModifyClusterParamRequest"/></param>
        /// <returns><see cref="ModifyClusterParamResponse"/></returns>
        public Task<ModifyClusterParamResponse> ModifyClusterParam(ModifyClusterParamRequest req)
        {
            return InternalRequestAsync<ModifyClusterParamResponse>(req, "ModifyClusterParam");
        }

        /// <summary>
        /// 本接口（ModifyClusterParam）用于修改集群参数。
        /// </summary>
        /// <param name="req"><see cref="ModifyClusterParamRequest"/></param>
        /// <returns><see cref="ModifyClusterParamResponse"/></returns>
        public ModifyClusterParamResponse ModifyClusterParamSync(ModifyClusterParamRequest req)
        {
            return InternalRequestAsync<ModifyClusterParamResponse>(req, "ModifyClusterParam")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（ModifyClusterPasswordComplexity）用于修改/开启集群密码复杂度。
        /// </summary>
        /// <param name="req"><see cref="ModifyClusterPasswordComplexityRequest"/></param>
        /// <returns><see cref="ModifyClusterPasswordComplexityResponse"/></returns>
        public Task<ModifyClusterPasswordComplexityResponse> ModifyClusterPasswordComplexity(ModifyClusterPasswordComplexityRequest req)
        {
            return InternalRequestAsync<ModifyClusterPasswordComplexityResponse>(req, "ModifyClusterPasswordComplexity");
        }

        /// <summary>
        /// 本接口（ModifyClusterPasswordComplexity）用于修改/开启集群密码复杂度。
        /// </summary>
        /// <param name="req"><see cref="ModifyClusterPasswordComplexityRequest"/></param>
        /// <returns><see cref="ModifyClusterPasswordComplexityResponse"/></returns>
        public ModifyClusterPasswordComplexityResponse ModifyClusterPasswordComplexitySync(ModifyClusterPasswordComplexityRequest req)
        {
            return InternalRequestAsync<ModifyClusterPasswordComplexityResponse>(req, "ModifyClusterPasswordComplexity")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 更新集群的周期弹性策略
        /// </summary>
        /// <param name="req"><see cref="ModifyClusterPeriodScalePolicyRequest"/></param>
        /// <returns><see cref="ModifyClusterPeriodScalePolicyResponse"/></returns>
        public Task<ModifyClusterPeriodScalePolicyResponse> ModifyClusterPeriodScalePolicy(ModifyClusterPeriodScalePolicyRequest req)
        {
            return InternalRequestAsync<ModifyClusterPeriodScalePolicyResponse>(req, "ModifyClusterPeriodScalePolicy");
        }

        /// <summary>
        /// 更新集群的周期弹性策略
        /// </summary>
        /// <param name="req"><see cref="ModifyClusterPeriodScalePolicyRequest"/></param>
        /// <returns><see cref="ModifyClusterPeriodScalePolicyResponse"/></returns>
        public ModifyClusterPeriodScalePolicyResponse ModifyClusterPeriodScalePolicySync(ModifyClusterPeriodScalePolicyRequest req)
        {
            return InternalRequestAsync<ModifyClusterPeriodScalePolicyResponse>(req, "ModifyClusterPeriodScalePolicy")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（ModifyClusterReadOnly）用于修改集群只读开关。
        /// </summary>
        /// <param name="req"><see cref="ModifyClusterReadOnlyRequest"/></param>
        /// <returns><see cref="ModifyClusterReadOnlyResponse"/></returns>
        public Task<ModifyClusterReadOnlyResponse> ModifyClusterReadOnly(ModifyClusterReadOnlyRequest req)
        {
            return InternalRequestAsync<ModifyClusterReadOnlyResponse>(req, "ModifyClusterReadOnly");
        }

        /// <summary>
        /// 本接口（ModifyClusterReadOnly）用于修改集群只读开关。
        /// </summary>
        /// <param name="req"><see cref="ModifyClusterReadOnlyRequest"/></param>
        /// <returns><see cref="ModifyClusterReadOnlyResponse"/></returns>
        public ModifyClusterReadOnlyResponse ModifyClusterReadOnlySync(ModifyClusterReadOnlyRequest req)
        {
            return InternalRequestAsync<ModifyClusterReadOnlyResponse>(req, "ModifyClusterReadOnly")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（ModifyClusterSlaveZone）用于变更集群的备可用区。
        /// </summary>
        /// <param name="req"><see cref="ModifyClusterSlaveZoneRequest"/></param>
        /// <returns><see cref="ModifyClusterSlaveZoneResponse"/></returns>
        public Task<ModifyClusterSlaveZoneResponse> ModifyClusterSlaveZone(ModifyClusterSlaveZoneRequest req)
        {
            return InternalRequestAsync<ModifyClusterSlaveZoneResponse>(req, "ModifyClusterSlaveZone");
        }

        /// <summary>
        /// 本接口（ModifyClusterSlaveZone）用于变更集群的备可用区。
        /// </summary>
        /// <param name="req"><see cref="ModifyClusterSlaveZoneRequest"/></param>
        /// <returns><see cref="ModifyClusterSlaveZoneResponse"/></returns>
        public ModifyClusterSlaveZoneResponse ModifyClusterSlaveZoneSync(ModifyClusterSlaveZoneRequest req)
        {
            return InternalRequestAsync<ModifyClusterSlaveZoneResponse>(req, "ModifyClusterSlaveZone")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（ModifyClusterStorage）用于调整包年包月存储容量。
        /// </summary>
        /// <param name="req"><see cref="ModifyClusterStorageRequest"/></param>
        /// <returns><see cref="ModifyClusterStorageResponse"/></returns>
        public Task<ModifyClusterStorageResponse> ModifyClusterStorage(ModifyClusterStorageRequest req)
        {
            return InternalRequestAsync<ModifyClusterStorageResponse>(req, "ModifyClusterStorage");
        }

        /// <summary>
        /// 本接口（ModifyClusterStorage）用于调整包年包月存储容量。
        /// </summary>
        /// <param name="req"><see cref="ModifyClusterStorageRequest"/></param>
        /// <returns><see cref="ModifyClusterStorageResponse"/></returns>
        public ModifyClusterStorageResponse ModifyClusterStorageSync(ModifyClusterStorageRequest req)
        {
            return InternalRequestAsync<ModifyClusterStorageResponse>(req, "ModifyClusterStorage")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（ModifyDBInstanceSecurityGroups）用于修改实例绑定的安全组。
        /// </summary>
        /// <param name="req"><see cref="ModifyDBInstanceSecurityGroupsRequest"/></param>
        /// <returns><see cref="ModifyDBInstanceSecurityGroupsResponse"/></returns>
        public Task<ModifyDBInstanceSecurityGroupsResponse> ModifyDBInstanceSecurityGroups(ModifyDBInstanceSecurityGroupsRequest req)
        {
            return InternalRequestAsync<ModifyDBInstanceSecurityGroupsResponse>(req, "ModifyDBInstanceSecurityGroups");
        }

        /// <summary>
        /// 本接口（ModifyDBInstanceSecurityGroups）用于修改实例绑定的安全组。
        /// </summary>
        /// <param name="req"><see cref="ModifyDBInstanceSecurityGroupsRequest"/></param>
        /// <returns><see cref="ModifyDBInstanceSecurityGroupsResponse"/></returns>
        public ModifyDBInstanceSecurityGroupsResponse ModifyDBInstanceSecurityGroupsSync(ModifyDBInstanceSecurityGroupsRequest req)
        {
            return InternalRequestAsync<ModifyDBInstanceSecurityGroupsResponse>(req, "ModifyDBInstanceSecurityGroups")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口(ModifyInstanceName)用于修改实例名称。
        /// </summary>
        /// <param name="req"><see cref="ModifyInstanceNameRequest"/></param>
        /// <returns><see cref="ModifyInstanceNameResponse"/></returns>
        public Task<ModifyInstanceNameResponse> ModifyInstanceName(ModifyInstanceNameRequest req)
        {
            return InternalRequestAsync<ModifyInstanceNameResponse>(req, "ModifyInstanceName");
        }

        /// <summary>
        /// 本接口(ModifyInstanceName)用于修改实例名称。
        /// </summary>
        /// <param name="req"><see cref="ModifyInstanceNameRequest"/></param>
        /// <returns><see cref="ModifyInstanceNameResponse"/></returns>
        public ModifyInstanceNameResponse ModifyInstanceNameSync(ModifyInstanceNameRequest req)
        {
            return InternalRequestAsync<ModifyInstanceNameResponse>(req, "ModifyInstanceName")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（ModifyInstanceParam）用于修改实例参数。
        /// </summary>
        /// <param name="req"><see cref="ModifyInstanceParamRequest"/></param>
        /// <returns><see cref="ModifyInstanceParamResponse"/></returns>
        public Task<ModifyInstanceParamResponse> ModifyInstanceParam(ModifyInstanceParamRequest req)
        {
            return InternalRequestAsync<ModifyInstanceParamResponse>(req, "ModifyInstanceParam");
        }

        /// <summary>
        /// 本接口（ModifyInstanceParam）用于修改实例参数。
        /// </summary>
        /// <param name="req"><see cref="ModifyInstanceParamRequest"/></param>
        /// <returns><see cref="ModifyInstanceParamResponse"/></returns>
        public ModifyInstanceParamResponse ModifyInstanceParamSync(ModifyInstanceParamRequest req)
        {
            return InternalRequestAsync<ModifyInstanceParamResponse>(req, "ModifyInstanceParam")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（ModifyInstanceUpgradeLimitDays）用于修改实例内核小版本的升级限制时间。
        /// </summary>
        /// <param name="req"><see cref="ModifyInstanceUpgradeLimitDaysRequest"/></param>
        /// <returns><see cref="ModifyInstanceUpgradeLimitDaysResponse"/></returns>
        public Task<ModifyInstanceUpgradeLimitDaysResponse> ModifyInstanceUpgradeLimitDays(ModifyInstanceUpgradeLimitDaysRequest req)
        {
            return InternalRequestAsync<ModifyInstanceUpgradeLimitDaysResponse>(req, "ModifyInstanceUpgradeLimitDays");
        }

        /// <summary>
        /// 本接口（ModifyInstanceUpgradeLimitDays）用于修改实例内核小版本的升级限制时间。
        /// </summary>
        /// <param name="req"><see cref="ModifyInstanceUpgradeLimitDaysRequest"/></param>
        /// <returns><see cref="ModifyInstanceUpgradeLimitDaysResponse"/></returns>
        public ModifyInstanceUpgradeLimitDaysResponse ModifyInstanceUpgradeLimitDaysSync(ModifyInstanceUpgradeLimitDaysRequest req)
        {
            return InternalRequestAsync<ModifyInstanceUpgradeLimitDaysResponse>(req, "ModifyInstanceUpgradeLimitDays")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（ModifyLibraDBClusterAccountDescription）用于修改分析集群账号描述
        /// </summary>
        /// <param name="req"><see cref="ModifyLibraDBClusterAccountDescriptionRequest"/></param>
        /// <returns><see cref="ModifyLibraDBClusterAccountDescriptionResponse"/></returns>
        public Task<ModifyLibraDBClusterAccountDescriptionResponse> ModifyLibraDBClusterAccountDescription(ModifyLibraDBClusterAccountDescriptionRequest req)
        {
            return InternalRequestAsync<ModifyLibraDBClusterAccountDescriptionResponse>(req, "ModifyLibraDBClusterAccountDescription");
        }

        /// <summary>
        /// 本接口（ModifyLibraDBClusterAccountDescription）用于修改分析集群账号描述
        /// </summary>
        /// <param name="req"><see cref="ModifyLibraDBClusterAccountDescriptionRequest"/></param>
        /// <returns><see cref="ModifyLibraDBClusterAccountDescriptionResponse"/></returns>
        public ModifyLibraDBClusterAccountDescriptionResponse ModifyLibraDBClusterAccountDescriptionSync(ModifyLibraDBClusterAccountDescriptionRequest req)
        {
            return InternalRequestAsync<ModifyLibraDBClusterAccountDescriptionResponse>(req, "ModifyLibraDBClusterAccountDescription")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（ModifyLibraDBClusterAccountHost）用于修改分析集群账号的可登录主机信息
        /// </summary>
        /// <param name="req"><see cref="ModifyLibraDBClusterAccountHostRequest"/></param>
        /// <returns><see cref="ModifyLibraDBClusterAccountHostResponse"/></returns>
        public Task<ModifyLibraDBClusterAccountHostResponse> ModifyLibraDBClusterAccountHost(ModifyLibraDBClusterAccountHostRequest req)
        {
            return InternalRequestAsync<ModifyLibraDBClusterAccountHostResponse>(req, "ModifyLibraDBClusterAccountHost");
        }

        /// <summary>
        /// 本接口（ModifyLibraDBClusterAccountHost）用于修改分析集群账号的可登录主机信息
        /// </summary>
        /// <param name="req"><see cref="ModifyLibraDBClusterAccountHostRequest"/></param>
        /// <returns><see cref="ModifyLibraDBClusterAccountHostResponse"/></returns>
        public ModifyLibraDBClusterAccountHostResponse ModifyLibraDBClusterAccountHostSync(ModifyLibraDBClusterAccountHostRequest req)
        {
            return InternalRequestAsync<ModifyLibraDBClusterAccountHostResponse>(req, "ModifyLibraDBClusterAccountHost")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（ModifyLibraDBClusterAccountPrivilege）用于修改分析集群账号权限
        /// </summary>
        /// <param name="req"><see cref="ModifyLibraDBClusterAccountPrivilegeRequest"/></param>
        /// <returns><see cref="ModifyLibraDBClusterAccountPrivilegeResponse"/></returns>
        public Task<ModifyLibraDBClusterAccountPrivilegeResponse> ModifyLibraDBClusterAccountPrivilege(ModifyLibraDBClusterAccountPrivilegeRequest req)
        {
            return InternalRequestAsync<ModifyLibraDBClusterAccountPrivilegeResponse>(req, "ModifyLibraDBClusterAccountPrivilege");
        }

        /// <summary>
        /// 本接口（ModifyLibraDBClusterAccountPrivilege）用于修改分析集群账号权限
        /// </summary>
        /// <param name="req"><see cref="ModifyLibraDBClusterAccountPrivilegeRequest"/></param>
        /// <returns><see cref="ModifyLibraDBClusterAccountPrivilegeResponse"/></returns>
        public ModifyLibraDBClusterAccountPrivilegeResponse ModifyLibraDBClusterAccountPrivilegeSync(ModifyLibraDBClusterAccountPrivilegeRequest req)
        {
            return InternalRequestAsync<ModifyLibraDBClusterAccountPrivilegeResponse>(req, "ModifyLibraDBClusterAccountPrivilege")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（ModifyLibraDBClusterDataSource）用于修改 TDSQL-C 分析集群数据源
        /// </summary>
        /// <param name="req"><see cref="ModifyLibraDBClusterDataSourceRequest"/></param>
        /// <returns><see cref="ModifyLibraDBClusterDataSourceResponse"/></returns>
        public Task<ModifyLibraDBClusterDataSourceResponse> ModifyLibraDBClusterDataSource(ModifyLibraDBClusterDataSourceRequest req)
        {
            return InternalRequestAsync<ModifyLibraDBClusterDataSourceResponse>(req, "ModifyLibraDBClusterDataSource");
        }

        /// <summary>
        /// 本接口（ModifyLibraDBClusterDataSource）用于修改 TDSQL-C 分析集群数据源
        /// </summary>
        /// <param name="req"><see cref="ModifyLibraDBClusterDataSourceRequest"/></param>
        /// <returns><see cref="ModifyLibraDBClusterDataSourceResponse"/></returns>
        public ModifyLibraDBClusterDataSourceResponse ModifyLibraDBClusterDataSourceSync(ModifyLibraDBClusterDataSourceRequest req)
        {
            return InternalRequestAsync<ModifyLibraDBClusterDataSourceResponse>(req, "ModifyLibraDBClusterDataSource")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改分析集群名称
        /// </summary>
        /// <param name="req"><see cref="ModifyLibraDBClusterNameRequest"/></param>
        /// <returns><see cref="ModifyLibraDBClusterNameResponse"/></returns>
        public Task<ModifyLibraDBClusterNameResponse> ModifyLibraDBClusterName(ModifyLibraDBClusterNameRequest req)
        {
            return InternalRequestAsync<ModifyLibraDBClusterNameResponse>(req, "ModifyLibraDBClusterName");
        }

        /// <summary>
        /// 修改分析集群名称
        /// </summary>
        /// <param name="req"><see cref="ModifyLibraDBClusterNameRequest"/></param>
        /// <returns><see cref="ModifyLibraDBClusterNameResponse"/></returns>
        public ModifyLibraDBClusterNameResponse ModifyLibraDBClusterNameSync(ModifyLibraDBClusterNameRequest req)
        {
            return InternalRequestAsync<ModifyLibraDBClusterNameResponse>(req, "ModifyLibraDBClusterName")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改分析集群项目 ID
        /// </summary>
        /// <param name="req"><see cref="ModifyLibraDBClusterProjectRequest"/></param>
        /// <returns><see cref="ModifyLibraDBClusterProjectResponse"/></returns>
        public Task<ModifyLibraDBClusterProjectResponse> ModifyLibraDBClusterProject(ModifyLibraDBClusterProjectRequest req)
        {
            return InternalRequestAsync<ModifyLibraDBClusterProjectResponse>(req, "ModifyLibraDBClusterProject");
        }

        /// <summary>
        /// 修改分析集群项目 ID
        /// </summary>
        /// <param name="req"><see cref="ModifyLibraDBClusterProjectRequest"/></param>
        /// <returns><see cref="ModifyLibraDBClusterProjectResponse"/></returns>
        public ModifyLibraDBClusterProjectResponse ModifyLibraDBClusterProjectSync(ModifyLibraDBClusterProjectRequest req)
        {
            return InternalRequestAsync<ModifyLibraDBClusterProjectResponse>(req, "ModifyLibraDBClusterProject")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（ModifyLibraDBClusterReplicationObject）用于修改分析集群同步对象
        /// </summary>
        /// <param name="req"><see cref="ModifyLibraDBClusterReplicationObjectRequest"/></param>
        /// <returns><see cref="ModifyLibraDBClusterReplicationObjectResponse"/></returns>
        public Task<ModifyLibraDBClusterReplicationObjectResponse> ModifyLibraDBClusterReplicationObject(ModifyLibraDBClusterReplicationObjectRequest req)
        {
            return InternalRequestAsync<ModifyLibraDBClusterReplicationObjectResponse>(req, "ModifyLibraDBClusterReplicationObject");
        }

        /// <summary>
        /// 本接口（ModifyLibraDBClusterReplicationObject）用于修改分析集群同步对象
        /// </summary>
        /// <param name="req"><see cref="ModifyLibraDBClusterReplicationObjectRequest"/></param>
        /// <returns><see cref="ModifyLibraDBClusterReplicationObjectResponse"/></returns>
        public ModifyLibraDBClusterReplicationObjectResponse ModifyLibraDBClusterReplicationObjectSync(ModifyLibraDBClusterReplicationObjectRequest req)
        {
            return InternalRequestAsync<ModifyLibraDBClusterReplicationObjectResponse>(req, "ModifyLibraDBClusterReplicationObject")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（ModifyLibraDBForwardConfig）用于修改只读分析实例自动转发参数
        /// </summary>
        /// <param name="req"><see cref="ModifyLibraDBForwardConfigRequest"/></param>
        /// <returns><see cref="ModifyLibraDBForwardConfigResponse"/></returns>
        public Task<ModifyLibraDBForwardConfigResponse> ModifyLibraDBForwardConfig(ModifyLibraDBForwardConfigRequest req)
        {
            return InternalRequestAsync<ModifyLibraDBForwardConfigResponse>(req, "ModifyLibraDBForwardConfig");
        }

        /// <summary>
        /// 本接口（ModifyLibraDBForwardConfig）用于修改只读分析实例自动转发参数
        /// </summary>
        /// <param name="req"><see cref="ModifyLibraDBForwardConfigRequest"/></param>
        /// <returns><see cref="ModifyLibraDBForwardConfigResponse"/></returns>
        public ModifyLibraDBForwardConfigResponse ModifyLibraDBForwardConfigSync(ModifyLibraDBForwardConfigRequest req)
        {
            return InternalRequestAsync<ModifyLibraDBForwardConfigResponse>(req, "ModifyLibraDBForwardConfig")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（ModifyMaintainPeriodConfig）用于修改维护时间配置。
        /// </summary>
        /// <param name="req"><see cref="ModifyMaintainPeriodConfigRequest"/></param>
        /// <returns><see cref="ModifyMaintainPeriodConfigResponse"/></returns>
        public Task<ModifyMaintainPeriodConfigResponse> ModifyMaintainPeriodConfig(ModifyMaintainPeriodConfigRequest req)
        {
            return InternalRequestAsync<ModifyMaintainPeriodConfigResponse>(req, "ModifyMaintainPeriodConfig");
        }

        /// <summary>
        /// 本接口（ModifyMaintainPeriodConfig）用于修改维护时间配置。
        /// </summary>
        /// <param name="req"><see cref="ModifyMaintainPeriodConfigRequest"/></param>
        /// <returns><see cref="ModifyMaintainPeriodConfigResponse"/></returns>
        public ModifyMaintainPeriodConfigResponse ModifyMaintainPeriodConfigSync(ModifyMaintainPeriodConfigRequest req)
        {
            return InternalRequestAsync<ModifyMaintainPeriodConfigResponse>(req, "ModifyMaintainPeriodConfig")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（ModifyParamTemplate）用于修改用户参数模板。
        /// </summary>
        /// <param name="req"><see cref="ModifyParamTemplateRequest"/></param>
        /// <returns><see cref="ModifyParamTemplateResponse"/></returns>
        public Task<ModifyParamTemplateResponse> ModifyParamTemplate(ModifyParamTemplateRequest req)
        {
            return InternalRequestAsync<ModifyParamTemplateResponse>(req, "ModifyParamTemplate");
        }

        /// <summary>
        /// 本接口（ModifyParamTemplate）用于修改用户参数模板。
        /// </summary>
        /// <param name="req"><see cref="ModifyParamTemplateRequest"/></param>
        /// <returns><see cref="ModifyParamTemplateResponse"/></returns>
        public ModifyParamTemplateResponse ModifyParamTemplateSync(ModifyParamTemplateRequest req)
        {
            return InternalRequestAsync<ModifyParamTemplateResponse>(req, "ModifyParamTemplate")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（ModifyProxyDesc）用于修改数据库代理描述。
        /// </summary>
        /// <param name="req"><see cref="ModifyProxyDescRequest"/></param>
        /// <returns><see cref="ModifyProxyDescResponse"/></returns>
        public Task<ModifyProxyDescResponse> ModifyProxyDesc(ModifyProxyDescRequest req)
        {
            return InternalRequestAsync<ModifyProxyDescResponse>(req, "ModifyProxyDesc");
        }

        /// <summary>
        /// 本接口（ModifyProxyDesc）用于修改数据库代理描述。
        /// </summary>
        /// <param name="req"><see cref="ModifyProxyDescRequest"/></param>
        /// <returns><see cref="ModifyProxyDescResponse"/></returns>
        public ModifyProxyDescResponse ModifyProxyDescSync(ModifyProxyDescRequest req)
        {
            return InternalRequestAsync<ModifyProxyDescResponse>(req, "ModifyProxyDesc")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（ModifyProxyRwSplit）用于配置数据库代理读写分离。
        /// </summary>
        /// <param name="req"><see cref="ModifyProxyRwSplitRequest"/></param>
        /// <returns><see cref="ModifyProxyRwSplitResponse"/></returns>
        public Task<ModifyProxyRwSplitResponse> ModifyProxyRwSplit(ModifyProxyRwSplitRequest req)
        {
            return InternalRequestAsync<ModifyProxyRwSplitResponse>(req, "ModifyProxyRwSplit");
        }

        /// <summary>
        /// 本接口（ModifyProxyRwSplit）用于配置数据库代理读写分离。
        /// </summary>
        /// <param name="req"><see cref="ModifyProxyRwSplitRequest"/></param>
        /// <returns><see cref="ModifyProxyRwSplitResponse"/></returns>
        public ModifyProxyRwSplitResponse ModifyProxyRwSplitSync(ModifyProxyRwSplitRequest req)
        {
            return InternalRequestAsync<ModifyProxyRwSplitResponse>(req, "ModifyProxyRwSplit")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（ModifyResourcePackageClusters）用于修改资源包与集群之间的绑定关系。
        /// </summary>
        /// <param name="req"><see cref="ModifyResourcePackageClustersRequest"/></param>
        /// <returns><see cref="ModifyResourcePackageClustersResponse"/></returns>
        public Task<ModifyResourcePackageClustersResponse> ModifyResourcePackageClusters(ModifyResourcePackageClustersRequest req)
        {
            return InternalRequestAsync<ModifyResourcePackageClustersResponse>(req, "ModifyResourcePackageClusters");
        }

        /// <summary>
        /// 本接口（ModifyResourcePackageClusters）用于修改资源包与集群之间的绑定关系。
        /// </summary>
        /// <param name="req"><see cref="ModifyResourcePackageClustersRequest"/></param>
        /// <returns><see cref="ModifyResourcePackageClustersResponse"/></returns>
        public ModifyResourcePackageClustersResponse ModifyResourcePackageClustersSync(ModifyResourcePackageClustersRequest req)
        {
            return InternalRequestAsync<ModifyResourcePackageClustersResponse>(req, "ModifyResourcePackageClusters")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（ModifyResourcePackageName）用于修改资源包名称。
        /// </summary>
        /// <param name="req"><see cref="ModifyResourcePackageNameRequest"/></param>
        /// <returns><see cref="ModifyResourcePackageNameResponse"/></returns>
        public Task<ModifyResourcePackageNameResponse> ModifyResourcePackageName(ModifyResourcePackageNameRequest req)
        {
            return InternalRequestAsync<ModifyResourcePackageNameResponse>(req, "ModifyResourcePackageName");
        }

        /// <summary>
        /// 本接口（ModifyResourcePackageName）用于修改资源包名称。
        /// </summary>
        /// <param name="req"><see cref="ModifyResourcePackageNameRequest"/></param>
        /// <returns><see cref="ModifyResourcePackageNameResponse"/></returns>
        public ModifyResourcePackageNameResponse ModifyResourcePackageNameSync(ModifyResourcePackageNameRequest req)
        {
            return InternalRequestAsync<ModifyResourcePackageNameResponse>(req, "ModifyResourcePackageName")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改已绑定资源包抵扣优先级
        /// </summary>
        /// <param name="req"><see cref="ModifyResourcePackagesDeductionPriorityRequest"/></param>
        /// <returns><see cref="ModifyResourcePackagesDeductionPriorityResponse"/></returns>
        public Task<ModifyResourcePackagesDeductionPriorityResponse> ModifyResourcePackagesDeductionPriority(ModifyResourcePackagesDeductionPriorityRequest req)
        {
            return InternalRequestAsync<ModifyResourcePackagesDeductionPriorityResponse>(req, "ModifyResourcePackagesDeductionPriority");
        }

        /// <summary>
        /// 修改已绑定资源包抵扣优先级
        /// </summary>
        /// <param name="req"><see cref="ModifyResourcePackagesDeductionPriorityRequest"/></param>
        /// <returns><see cref="ModifyResourcePackagesDeductionPriorityResponse"/></returns>
        public ModifyResourcePackagesDeductionPriorityResponse ModifyResourcePackagesDeductionPrioritySync(ModifyResourcePackagesDeductionPriorityRequest req)
        {
            return InternalRequestAsync<ModifyResourcePackagesDeductionPriorityResponse>(req, "ModifyResourcePackagesDeductionPriority")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 更换SSL证书
        /// </summary>
        /// <param name="req"><see cref="ModifySSLRequest"/></param>
        /// <returns><see cref="ModifySSLResponse"/></returns>
        public Task<ModifySSLResponse> ModifySSL(ModifySSLRequest req)
        {
            return InternalRequestAsync<ModifySSLResponse>(req, "ModifySSL");
        }

        /// <summary>
        /// 更换SSL证书
        /// </summary>
        /// <param name="req"><see cref="ModifySSLRequest"/></param>
        /// <returns><see cref="ModifySSLResponse"/></returns>
        public ModifySSLResponse ModifySSLSync(ModifySSLRequest req)
        {
            return InternalRequestAsync<ModifySSLResponse>(req, "ModifySSL")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改serverless策略
        /// </summary>
        /// <param name="req"><see cref="ModifyServerlessStrategyRequest"/></param>
        /// <returns><see cref="ModifyServerlessStrategyResponse"/></returns>
        public Task<ModifyServerlessStrategyResponse> ModifyServerlessStrategy(ModifyServerlessStrategyRequest req)
        {
            return InternalRequestAsync<ModifyServerlessStrategyResponse>(req, "ModifyServerlessStrategy");
        }

        /// <summary>
        /// 修改serverless策略
        /// </summary>
        /// <param name="req"><see cref="ModifyServerlessStrategyRequest"/></param>
        /// <returns><see cref="ModifyServerlessStrategyResponse"/></returns>
        public ModifyServerlessStrategyResponse ModifyServerlessStrategySync(ModifyServerlessStrategyRequest req)
        {
            return InternalRequestAsync<ModifyServerlessStrategyResponse>(req, "ModifyServerlessStrategy")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（ModifySnapBackupCrossRegionConfig）用于修改指定集群的快照备份跨地域配置。
        /// </summary>
        /// <param name="req"><see cref="ModifySnapBackupCrossRegionConfigRequest"/></param>
        /// <returns><see cref="ModifySnapBackupCrossRegionConfigResponse"/></returns>
        public Task<ModifySnapBackupCrossRegionConfigResponse> ModifySnapBackupCrossRegionConfig(ModifySnapBackupCrossRegionConfigRequest req)
        {
            return InternalRequestAsync<ModifySnapBackupCrossRegionConfigResponse>(req, "ModifySnapBackupCrossRegionConfig");
        }

        /// <summary>
        /// 本接口（ModifySnapBackupCrossRegionConfig）用于修改指定集群的快照备份跨地域配置。
        /// </summary>
        /// <param name="req"><see cref="ModifySnapBackupCrossRegionConfigRequest"/></param>
        /// <returns><see cref="ModifySnapBackupCrossRegionConfigResponse"/></returns>
        public ModifySnapBackupCrossRegionConfigResponse ModifySnapBackupCrossRegionConfigSync(ModifySnapBackupCrossRegionConfigRequest req)
        {
            return InternalRequestAsync<ModifySnapBackupCrossRegionConfigResponse>(req, "ModifySnapBackupCrossRegionConfig")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改备份保险箱配置，包括名称、描述、保留时长、加密密钥、锁定时间等
        /// </summary>
        /// <param name="req"><see cref="ModifyVaultRequest"/></param>
        /// <returns><see cref="ModifyVaultResponse"/></returns>
        public Task<ModifyVaultResponse> ModifyVault(ModifyVaultRequest req)
        {
            return InternalRequestAsync<ModifyVaultResponse>(req, "ModifyVault");
        }

        /// <summary>
        /// 修改备份保险箱配置，包括名称、描述、保留时长、加密密钥、锁定时间等
        /// </summary>
        /// <param name="req"><see cref="ModifyVaultRequest"/></param>
        /// <returns><see cref="ModifyVaultResponse"/></returns>
        public ModifyVaultResponse ModifyVaultSync(ModifyVaultRequest req)
        {
            return InternalRequestAsync<ModifyVaultResponse>(req, "ModifyVault")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（ModifyVipVport）用于修改实例组ip，端口。
        /// </summary>
        /// <param name="req"><see cref="ModifyVipVportRequest"/></param>
        /// <returns><see cref="ModifyVipVportResponse"/></returns>
        public Task<ModifyVipVportResponse> ModifyVipVport(ModifyVipVportRequest req)
        {
            return InternalRequestAsync<ModifyVipVportResponse>(req, "ModifyVipVport");
        }

        /// <summary>
        /// 本接口（ModifyVipVport）用于修改实例组ip，端口。
        /// </summary>
        /// <param name="req"><see cref="ModifyVipVportRequest"/></param>
        /// <returns><see cref="ModifyVipVportResponse"/></returns>
        public ModifyVipVportResponse ModifyVipVportSync(ModifyVipVportRequest req)
        {
            return InternalRequestAsync<ModifyVipVportResponse>(req, "ModifyVipVport")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（OfflineCluster）用于销毁集群。
        /// </summary>
        /// <param name="req"><see cref="OfflineClusterRequest"/></param>
        /// <returns><see cref="OfflineClusterResponse"/></returns>
        public Task<OfflineClusterResponse> OfflineCluster(OfflineClusterRequest req)
        {
            return InternalRequestAsync<OfflineClusterResponse>(req, "OfflineCluster");
        }

        /// <summary>
        /// 本接口（OfflineCluster）用于销毁集群。
        /// </summary>
        /// <param name="req"><see cref="OfflineClusterRequest"/></param>
        /// <returns><see cref="OfflineClusterResponse"/></returns>
        public OfflineClusterResponse OfflineClusterSync(OfflineClusterRequest req)
        {
            return InternalRequestAsync<OfflineClusterResponse>(req, "OfflineCluster")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（OfflineInstance）用于销毁实例。
        /// </summary>
        /// <param name="req"><see cref="OfflineInstanceRequest"/></param>
        /// <returns><see cref="OfflineInstanceResponse"/></returns>
        public Task<OfflineInstanceResponse> OfflineInstance(OfflineInstanceRequest req)
        {
            return InternalRequestAsync<OfflineInstanceResponse>(req, "OfflineInstance");
        }

        /// <summary>
        /// 本接口（OfflineInstance）用于销毁实例。
        /// </summary>
        /// <param name="req"><see cref="OfflineInstanceRequest"/></param>
        /// <returns><see cref="OfflineInstanceResponse"/></returns>
        public OfflineInstanceResponse OfflineInstanceSync(OfflineInstanceRequest req)
        {
            return InternalRequestAsync<OfflineInstanceResponse>(req, "OfflineInstance")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 下线分析集群
        /// </summary>
        /// <param name="req"><see cref="OfflineLibraDBClusterRequest"/></param>
        /// <returns><see cref="OfflineLibraDBClusterResponse"/></returns>
        public Task<OfflineLibraDBClusterResponse> OfflineLibraDBCluster(OfflineLibraDBClusterRequest req)
        {
            return InternalRequestAsync<OfflineLibraDBClusterResponse>(req, "OfflineLibraDBCluster");
        }

        /// <summary>
        /// 下线分析集群
        /// </summary>
        /// <param name="req"><see cref="OfflineLibraDBClusterRequest"/></param>
        /// <returns><see cref="OfflineLibraDBClusterResponse"/></returns>
        public OfflineLibraDBClusterResponse OfflineLibraDBClusterSync(OfflineLibraDBClusterRequest req)
        {
            return InternalRequestAsync<OfflineLibraDBClusterResponse>(req, "OfflineLibraDBCluster")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口(OfflineLibraDBInstance)用于下线的只读分析引擎实例。
        /// </summary>
        /// <param name="req"><see cref="OfflineLibraDBInstanceRequest"/></param>
        /// <returns><see cref="OfflineLibraDBInstanceResponse"/></returns>
        public Task<OfflineLibraDBInstanceResponse> OfflineLibraDBInstance(OfflineLibraDBInstanceRequest req)
        {
            return InternalRequestAsync<OfflineLibraDBInstanceResponse>(req, "OfflineLibraDBInstance");
        }

        /// <summary>
        /// 本接口(OfflineLibraDBInstance)用于下线的只读分析引擎实例。
        /// </summary>
        /// <param name="req"><see cref="OfflineLibraDBInstanceRequest"/></param>
        /// <returns><see cref="OfflineLibraDBInstanceResponse"/></returns>
        public OfflineLibraDBInstanceResponse OfflineLibraDBInstanceSync(OfflineLibraDBInstanceRequest req)
        {
            return InternalRequestAsync<OfflineLibraDBInstanceResponse>(req, "OfflineLibraDBInstance")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口(OpenAIOptimizer)用于开启实例的AI优化器开关。
        /// </summary>
        /// <param name="req"><see cref="OpenAIOptimizerRequest"/></param>
        /// <returns><see cref="OpenAIOptimizerResponse"/></returns>
        public Task<OpenAIOptimizerResponse> OpenAIOptimizer(OpenAIOptimizerRequest req)
        {
            return InternalRequestAsync<OpenAIOptimizerResponse>(req, "OpenAIOptimizer");
        }

        /// <summary>
        /// 本接口(OpenAIOptimizer)用于开启实例的AI优化器开关。
        /// </summary>
        /// <param name="req"><see cref="OpenAIOptimizerRequest"/></param>
        /// <returns><see cref="OpenAIOptimizerResponse"/></returns>
        public OpenAIOptimizerResponse OpenAIOptimizerSync(OpenAIOptimizerRequest req)
        {
            return InternalRequestAsync<OpenAIOptimizerResponse>(req, "OpenAIOptimizer")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（OpenAuditService）用于为实例开通数据库审计服务。
        /// </summary>
        /// <param name="req"><see cref="OpenAuditServiceRequest"/></param>
        /// <returns><see cref="OpenAuditServiceResponse"/></returns>
        public Task<OpenAuditServiceResponse> OpenAuditService(OpenAuditServiceRequest req)
        {
            return InternalRequestAsync<OpenAuditServiceResponse>(req, "OpenAuditService");
        }

        /// <summary>
        /// 本接口（OpenAuditService）用于为实例开通数据库审计服务。
        /// </summary>
        /// <param name="req"><see cref="OpenAuditServiceRequest"/></param>
        /// <returns><see cref="OpenAuditServiceResponse"/></returns>
        public OpenAuditServiceResponse OpenAuditServiceSync(OpenAuditServiceRequest req)
        {
            return InternalRequestAsync<OpenAuditServiceResponse>(req, "OpenAuditService")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（OpenClusterPasswordComplexity）用于开启自定义密码复杂度功能。
        /// </summary>
        /// <param name="req"><see cref="OpenClusterPasswordComplexityRequest"/></param>
        /// <returns><see cref="OpenClusterPasswordComplexityResponse"/></returns>
        public Task<OpenClusterPasswordComplexityResponse> OpenClusterPasswordComplexity(OpenClusterPasswordComplexityRequest req)
        {
            return InternalRequestAsync<OpenClusterPasswordComplexityResponse>(req, "OpenClusterPasswordComplexity");
        }

        /// <summary>
        /// 本接口（OpenClusterPasswordComplexity）用于开启自定义密码复杂度功能。
        /// </summary>
        /// <param name="req"><see cref="OpenClusterPasswordComplexityRequest"/></param>
        /// <returns><see cref="OpenClusterPasswordComplexityResponse"/></returns>
        public OpenClusterPasswordComplexityResponse OpenClusterPasswordComplexitySync(OpenClusterPasswordComplexityRequest req)
        {
            return InternalRequestAsync<OpenClusterPasswordComplexityResponse>(req, "OpenClusterPasswordComplexity")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（OpenClusterReadOnlyInstanceGroupAccess）用于开启只读实例组接入。
        /// </summary>
        /// <param name="req"><see cref="OpenClusterReadOnlyInstanceGroupAccessRequest"/></param>
        /// <returns><see cref="OpenClusterReadOnlyInstanceGroupAccessResponse"/></returns>
        public Task<OpenClusterReadOnlyInstanceGroupAccessResponse> OpenClusterReadOnlyInstanceGroupAccess(OpenClusterReadOnlyInstanceGroupAccessRequest req)
        {
            return InternalRequestAsync<OpenClusterReadOnlyInstanceGroupAccessResponse>(req, "OpenClusterReadOnlyInstanceGroupAccess");
        }

        /// <summary>
        /// 本接口（OpenClusterReadOnlyInstanceGroupAccess）用于开启只读实例组接入。
        /// </summary>
        /// <param name="req"><see cref="OpenClusterReadOnlyInstanceGroupAccessRequest"/></param>
        /// <returns><see cref="OpenClusterReadOnlyInstanceGroupAccessResponse"/></returns>
        public OpenClusterReadOnlyInstanceGroupAccessResponse OpenClusterReadOnlyInstanceGroupAccessSync(OpenClusterReadOnlyInstanceGroupAccessRequest req)
        {
            return InternalRequestAsync<OpenClusterReadOnlyInstanceGroupAccessResponse>(req, "OpenClusterReadOnlyInstanceGroupAccess")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 开通集群透明加密
        /// </summary>
        /// <param name="req"><see cref="OpenClusterTransparentEncryptRequest"/></param>
        /// <returns><see cref="OpenClusterTransparentEncryptResponse"/></returns>
        public Task<OpenClusterTransparentEncryptResponse> OpenClusterTransparentEncrypt(OpenClusterTransparentEncryptRequest req)
        {
            return InternalRequestAsync<OpenClusterTransparentEncryptResponse>(req, "OpenClusterTransparentEncrypt");
        }

        /// <summary>
        /// 开通集群透明加密
        /// </summary>
        /// <param name="req"><see cref="OpenClusterTransparentEncryptRequest"/></param>
        /// <returns><see cref="OpenClusterTransparentEncryptResponse"/></returns>
        public OpenClusterTransparentEncryptResponse OpenClusterTransparentEncryptSync(OpenClusterTransparentEncryptRequest req)
        {
            return InternalRequestAsync<OpenClusterTransparentEncryptResponse>(req, "OpenClusterTransparentEncrypt")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（OpenReadOnlyInstanceExclusiveAccess）用于开通只读实例独有访问接入组。
        /// </summary>
        /// <param name="req"><see cref="OpenReadOnlyInstanceExclusiveAccessRequest"/></param>
        /// <returns><see cref="OpenReadOnlyInstanceExclusiveAccessResponse"/></returns>
        public Task<OpenReadOnlyInstanceExclusiveAccessResponse> OpenReadOnlyInstanceExclusiveAccess(OpenReadOnlyInstanceExclusiveAccessRequest req)
        {
            return InternalRequestAsync<OpenReadOnlyInstanceExclusiveAccessResponse>(req, "OpenReadOnlyInstanceExclusiveAccess");
        }

        /// <summary>
        /// 本接口（OpenReadOnlyInstanceExclusiveAccess）用于开通只读实例独有访问接入组。
        /// </summary>
        /// <param name="req"><see cref="OpenReadOnlyInstanceExclusiveAccessRequest"/></param>
        /// <returns><see cref="OpenReadOnlyInstanceExclusiveAccessResponse"/></returns>
        public OpenReadOnlyInstanceExclusiveAccessResponse OpenReadOnlyInstanceExclusiveAccessSync(OpenReadOnlyInstanceExclusiveAccessRequest req)
        {
            return InternalRequestAsync<OpenReadOnlyInstanceExclusiveAccessResponse>(req, "OpenReadOnlyInstanceExclusiveAccess")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 开启SSL加密
        /// </summary>
        /// <param name="req"><see cref="OpenSSLRequest"/></param>
        /// <returns><see cref="OpenSSLResponse"/></returns>
        public Task<OpenSSLResponse> OpenSSL(OpenSSLRequest req)
        {
            return InternalRequestAsync<OpenSSLResponse>(req, "OpenSSL");
        }

        /// <summary>
        /// 开启SSL加密
        /// </summary>
        /// <param name="req"><see cref="OpenSSLRequest"/></param>
        /// <returns><see cref="OpenSSLResponse"/></returns>
        public OpenSSLResponse OpenSSLSync(OpenSSLRequest req)
        {
            return InternalRequestAsync<OpenSSLResponse>(req, "OpenSSL")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（OpenWan）用于开通外网。
        /// </summary>
        /// <param name="req"><see cref="OpenWanRequest"/></param>
        /// <returns><see cref="OpenWanResponse"/></returns>
        public Task<OpenWanResponse> OpenWan(OpenWanRequest req)
        {
            return InternalRequestAsync<OpenWanResponse>(req, "OpenWan");
        }

        /// <summary>
        /// 本接口（OpenWan）用于开通外网。
        /// </summary>
        /// <param name="req"><see cref="OpenWanRequest"/></param>
        /// <returns><see cref="OpenWanResponse"/></returns>
        public OpenWanResponse OpenWanSync(OpenWanRequest req)
        {
            return InternalRequestAsync<OpenWanResponse>(req, "OpenWan")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（PauseServerless）用于暂停 serverless 集群。
        /// </summary>
        /// <param name="req"><see cref="PauseServerlessRequest"/></param>
        /// <returns><see cref="PauseServerlessResponse"/></returns>
        public Task<PauseServerlessResponse> PauseServerless(PauseServerlessRequest req)
        {
            return InternalRequestAsync<PauseServerlessResponse>(req, "PauseServerless");
        }

        /// <summary>
        /// 本接口（PauseServerless）用于暂停 serverless 集群。
        /// </summary>
        /// <param name="req"><see cref="PauseServerlessRequest"/></param>
        /// <returns><see cref="PauseServerlessResponse"/></returns>
        public PauseServerlessResponse PauseServerlessSync(PauseServerlessRequest req)
        {
            return InternalRequestAsync<PauseServerlessResponse>(req, "PauseServerless")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（RefundResourcePackage）用于资源包退款。
        /// </summary>
        /// <param name="req"><see cref="RefundResourcePackageRequest"/></param>
        /// <returns><see cref="RefundResourcePackageResponse"/></returns>
        public Task<RefundResourcePackageResponse> RefundResourcePackage(RefundResourcePackageRequest req)
        {
            return InternalRequestAsync<RefundResourcePackageResponse>(req, "RefundResourcePackage");
        }

        /// <summary>
        /// 本接口（RefundResourcePackage）用于资源包退款。
        /// </summary>
        /// <param name="req"><see cref="RefundResourcePackageRequest"/></param>
        /// <returns><see cref="RefundResourcePackageResponse"/></returns>
        public RefundResourcePackageResponse RefundResourcePackageSync(RefundResourcePackageRequest req)
        {
            return InternalRequestAsync<RefundResourcePackageResponse>(req, "RefundResourcePackage")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（ReloadBalanceProxyNode）用于负载均衡数据库代理。
        /// </summary>
        /// <param name="req"><see cref="ReloadBalanceProxyNodeRequest"/></param>
        /// <returns><see cref="ReloadBalanceProxyNodeResponse"/></returns>
        public Task<ReloadBalanceProxyNodeResponse> ReloadBalanceProxyNode(ReloadBalanceProxyNodeRequest req)
        {
            return InternalRequestAsync<ReloadBalanceProxyNodeResponse>(req, "ReloadBalanceProxyNode");
        }

        /// <summary>
        /// 本接口（ReloadBalanceProxyNode）用于负载均衡数据库代理。
        /// </summary>
        /// <param name="req"><see cref="ReloadBalanceProxyNodeRequest"/></param>
        /// <returns><see cref="ReloadBalanceProxyNodeResponse"/></returns>
        public ReloadBalanceProxyNodeResponse ReloadBalanceProxyNodeSync(ReloadBalanceProxyNodeRequest req)
        {
            return InternalRequestAsync<ReloadBalanceProxyNodeResponse>(req, "ReloadBalanceProxyNode")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（RemoveClusterSlaveZone）用于关闭集群多可用区部署。
        /// </summary>
        /// <param name="req"><see cref="RemoveClusterSlaveZoneRequest"/></param>
        /// <returns><see cref="RemoveClusterSlaveZoneResponse"/></returns>
        public Task<RemoveClusterSlaveZoneResponse> RemoveClusterSlaveZone(RemoveClusterSlaveZoneRequest req)
        {
            return InternalRequestAsync<RemoveClusterSlaveZoneResponse>(req, "RemoveClusterSlaveZone");
        }

        /// <summary>
        /// 本接口（RemoveClusterSlaveZone）用于关闭集群多可用区部署。
        /// </summary>
        /// <param name="req"><see cref="RemoveClusterSlaveZoneRequest"/></param>
        /// <returns><see cref="RemoveClusterSlaveZoneResponse"/></returns>
        public RemoveClusterSlaveZoneResponse RemoveClusterSlaveZoneSync(RemoveClusterSlaveZoneRequest req)
        {
            return InternalRequestAsync<RemoveClusterSlaveZoneResponse>(req, "RemoveClusterSlaveZone")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 续费集群
        /// </summary>
        /// <param name="req"><see cref="RenewClustersRequest"/></param>
        /// <returns><see cref="RenewClustersResponse"/></returns>
        public Task<RenewClustersResponse> RenewClusters(RenewClustersRequest req)
        {
            return InternalRequestAsync<RenewClustersResponse>(req, "RenewClusters");
        }

        /// <summary>
        /// 续费集群
        /// </summary>
        /// <param name="req"><see cref="RenewClustersRequest"/></param>
        /// <returns><see cref="RenewClustersResponse"/></returns>
        public RenewClustersResponse RenewClustersSync(RenewClustersRequest req)
        {
            return InternalRequestAsync<RenewClustersResponse>(req, "RenewClusters")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 续费分析集群
        /// </summary>
        /// <param name="req"><see cref="RenewLibraDBClustersRequest"/></param>
        /// <returns><see cref="RenewLibraDBClustersResponse"/></returns>
        public Task<RenewLibraDBClustersResponse> RenewLibraDBClusters(RenewLibraDBClustersRequest req)
        {
            return InternalRequestAsync<RenewLibraDBClustersResponse>(req, "RenewLibraDBClusters");
        }

        /// <summary>
        /// 续费分析集群
        /// </summary>
        /// <param name="req"><see cref="RenewLibraDBClustersRequest"/></param>
        /// <returns><see cref="RenewLibraDBClustersResponse"/></returns>
        public RenewLibraDBClustersResponse RenewLibraDBClustersSync(RenewLibraDBClustersRequest req)
        {
            return InternalRequestAsync<RenewLibraDBClustersResponse>(req, "RenewLibraDBClusters")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 回放实例审计日志
        /// </summary>
        /// <param name="req"><see cref="ReplayInstanceAuditLogRequest"/></param>
        /// <returns><see cref="ReplayInstanceAuditLogResponse"/></returns>
        public Task<ReplayInstanceAuditLogResponse> ReplayInstanceAuditLog(ReplayInstanceAuditLogRequest req)
        {
            return InternalRequestAsync<ReplayInstanceAuditLogResponse>(req, "ReplayInstanceAuditLog");
        }

        /// <summary>
        /// 回放实例审计日志
        /// </summary>
        /// <param name="req"><see cref="ReplayInstanceAuditLogRequest"/></param>
        /// <returns><see cref="ReplayInstanceAuditLogResponse"/></returns>
        public ReplayInstanceAuditLogResponse ReplayInstanceAuditLogSync(ReplayInstanceAuditLogRequest req)
        {
            return InternalRequestAsync<ReplayInstanceAuditLogResponse>(req, "ReplayInstanceAuditLog")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（ResetAccountPassword）用于修改数据库账号密码。
        /// </summary>
        /// <param name="req"><see cref="ResetAccountPasswordRequest"/></param>
        /// <returns><see cref="ResetAccountPasswordResponse"/></returns>
        public Task<ResetAccountPasswordResponse> ResetAccountPassword(ResetAccountPasswordRequest req)
        {
            return InternalRequestAsync<ResetAccountPasswordResponse>(req, "ResetAccountPassword");
        }

        /// <summary>
        /// 本接口（ResetAccountPassword）用于修改数据库账号密码。
        /// </summary>
        /// <param name="req"><see cref="ResetAccountPasswordRequest"/></param>
        /// <returns><see cref="ResetAccountPasswordResponse"/></returns>
        public ResetAccountPasswordResponse ResetAccountPasswordSync(ResetAccountPasswordRequest req)
        {
            return InternalRequestAsync<ResetAccountPasswordResponse>(req, "ResetAccountPassword")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改分析集群账号密码
        /// </summary>
        /// <param name="req"><see cref="ResetLibraDBClusterAccountPasswordRequest"/></param>
        /// <returns><see cref="ResetLibraDBClusterAccountPasswordResponse"/></returns>
        public Task<ResetLibraDBClusterAccountPasswordResponse> ResetLibraDBClusterAccountPassword(ResetLibraDBClusterAccountPasswordRequest req)
        {
            return InternalRequestAsync<ResetLibraDBClusterAccountPasswordResponse>(req, "ResetLibraDBClusterAccountPassword");
        }

        /// <summary>
        /// 修改分析集群账号密码
        /// </summary>
        /// <param name="req"><see cref="ResetLibraDBClusterAccountPasswordRequest"/></param>
        /// <returns><see cref="ResetLibraDBClusterAccountPasswordResponse"/></returns>
        public ResetLibraDBClusterAccountPasswordResponse ResetLibraDBClusterAccountPasswordSync(ResetLibraDBClusterAccountPasswordRequest req)
        {
            return InternalRequestAsync<ResetLibraDBClusterAccountPasswordResponse>(req, "ResetLibraDBClusterAccountPassword")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（RestartInstance）用于重启实例。
        /// </summary>
        /// <param name="req"><see cref="RestartInstanceRequest"/></param>
        /// <returns><see cref="RestartInstanceResponse"/></returns>
        public Task<RestartInstanceResponse> RestartInstance(RestartInstanceRequest req)
        {
            return InternalRequestAsync<RestartInstanceResponse>(req, "RestartInstance");
        }

        /// <summary>
        /// 本接口（RestartInstance）用于重启实例。
        /// </summary>
        /// <param name="req"><see cref="RestartInstanceRequest"/></param>
        /// <returns><see cref="RestartInstanceResponse"/></returns>
        public RestartInstanceResponse RestartInstanceSync(RestartInstanceRequest req)
        {
            return InternalRequestAsync<RestartInstanceResponse>(req, "RestartInstance")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 重启只读分析引擎
        /// </summary>
        /// <param name="req"><see cref="RestartLibraDBInstanceRequest"/></param>
        /// <returns><see cref="RestartLibraDBInstanceResponse"/></returns>
        public Task<RestartLibraDBInstanceResponse> RestartLibraDBInstance(RestartLibraDBInstanceRequest req)
        {
            return InternalRequestAsync<RestartLibraDBInstanceResponse>(req, "RestartLibraDBInstance");
        }

        /// <summary>
        /// 重启只读分析引擎
        /// </summary>
        /// <param name="req"><see cref="RestartLibraDBInstanceRequest"/></param>
        /// <returns><see cref="RestartLibraDBInstanceResponse"/></returns>
        public RestartLibraDBInstanceResponse RestartLibraDBInstanceSync(RestartLibraDBInstanceRequest req)
        {
            return InternalRequestAsync<RestartLibraDBInstanceResponse>(req, "RestartLibraDBInstance")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（ResumeServerless）用于恢复 serverless 集群（启动暂停的集群）。
        /// </summary>
        /// <param name="req"><see cref="ResumeServerlessRequest"/></param>
        /// <returns><see cref="ResumeServerlessResponse"/></returns>
        public Task<ResumeServerlessResponse> ResumeServerless(ResumeServerlessRequest req)
        {
            return InternalRequestAsync<ResumeServerlessResponse>(req, "ResumeServerless");
        }

        /// <summary>
        /// 本接口（ResumeServerless）用于恢复 serverless 集群（启动暂停的集群）。
        /// </summary>
        /// <param name="req"><see cref="ResumeServerlessRequest"/></param>
        /// <returns><see cref="ResumeServerlessResponse"/></returns>
        public ResumeServerlessResponse ResumeServerlessSync(ResumeServerlessRequest req)
        {
            return InternalRequestAsync<ResumeServerlessResponse>(req, "ResumeServerless")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（RevokeAccountPrivileges）用于批量回收账号权限。
        /// </summary>
        /// <param name="req"><see cref="RevokeAccountPrivilegesRequest"/></param>
        /// <returns><see cref="RevokeAccountPrivilegesResponse"/></returns>
        public Task<RevokeAccountPrivilegesResponse> RevokeAccountPrivileges(RevokeAccountPrivilegesRequest req)
        {
            return InternalRequestAsync<RevokeAccountPrivilegesResponse>(req, "RevokeAccountPrivileges");
        }

        /// <summary>
        /// 本接口（RevokeAccountPrivileges）用于批量回收账号权限。
        /// </summary>
        /// <param name="req"><see cref="RevokeAccountPrivilegesRequest"/></param>
        /// <returns><see cref="RevokeAccountPrivilegesResponse"/></returns>
        public RevokeAccountPrivilegesResponse RevokeAccountPrivilegesSync(RevokeAccountPrivilegesRequest req)
        {
            return InternalRequestAsync<RevokeAccountPrivilegesResponse>(req, "RevokeAccountPrivileges")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（RollBackCluster）用于集群回档。
        /// </summary>
        /// <param name="req"><see cref="RollBackClusterRequest"/></param>
        /// <returns><see cref="RollBackClusterResponse"/></returns>
        public Task<RollBackClusterResponse> RollBackCluster(RollBackClusterRequest req)
        {
            return InternalRequestAsync<RollBackClusterResponse>(req, "RollBackCluster");
        }

        /// <summary>
        /// 本接口（RollBackCluster）用于集群回档。
        /// </summary>
        /// <param name="req"><see cref="RollBackClusterRequest"/></param>
        /// <returns><see cref="RollBackClusterResponse"/></returns>
        public RollBackClusterResponse RollBackClusterSync(RollBackClusterRequest req)
        {
            return InternalRequestAsync<RollBackClusterResponse>(req, "RollBackCluster")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（RollbackToNewCluster）用于回档到新集群。
        /// </summary>
        /// <param name="req"><see cref="RollbackToNewClusterRequest"/></param>
        /// <returns><see cref="RollbackToNewClusterResponse"/></returns>
        public Task<RollbackToNewClusterResponse> RollbackToNewCluster(RollbackToNewClusterRequest req)
        {
            return InternalRequestAsync<RollbackToNewClusterResponse>(req, "RollbackToNewCluster");
        }

        /// <summary>
        /// 本接口（RollbackToNewCluster）用于回档到新集群。
        /// </summary>
        /// <param name="req"><see cref="RollbackToNewClusterRequest"/></param>
        /// <returns><see cref="RollbackToNewClusterResponse"/></returns>
        public RollbackToNewClusterResponse RollbackToNewClusterSync(RollbackToNewClusterRequest req)
        {
            return InternalRequestAsync<RollbackToNewClusterResponse>(req, "RollbackToNewCluster")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（SearchClusterDatabases）用于搜索集群数据库列表。
        /// </summary>
        /// <param name="req"><see cref="SearchClusterDatabasesRequest"/></param>
        /// <returns><see cref="SearchClusterDatabasesResponse"/></returns>
        public Task<SearchClusterDatabasesResponse> SearchClusterDatabases(SearchClusterDatabasesRequest req)
        {
            return InternalRequestAsync<SearchClusterDatabasesResponse>(req, "SearchClusterDatabases");
        }

        /// <summary>
        /// 本接口（SearchClusterDatabases）用于搜索集群数据库列表。
        /// </summary>
        /// <param name="req"><see cref="SearchClusterDatabasesRequest"/></param>
        /// <returns><see cref="SearchClusterDatabasesResponse"/></returns>
        public SearchClusterDatabasesResponse SearchClusterDatabasesSync(SearchClusterDatabasesRequest req)
        {
            return InternalRequestAsync<SearchClusterDatabasesResponse>(req, "SearchClusterDatabases")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（SearchClusterTables）用于搜索集群数据表列表。
        /// </summary>
        /// <param name="req"><see cref="SearchClusterTablesRequest"/></param>
        /// <returns><see cref="SearchClusterTablesResponse"/></returns>
        public Task<SearchClusterTablesResponse> SearchClusterTables(SearchClusterTablesRequest req)
        {
            return InternalRequestAsync<SearchClusterTablesResponse>(req, "SearchClusterTables");
        }

        /// <summary>
        /// 本接口（SearchClusterTables）用于搜索集群数据表列表。
        /// </summary>
        /// <param name="req"><see cref="SearchClusterTablesRequest"/></param>
        /// <returns><see cref="SearchClusterTablesResponse"/></returns>
        public SearchClusterTablesResponse SearchClusterTablesSync(SearchClusterTablesRequest req)
        {
            return InternalRequestAsync<SearchClusterTablesResponse>(req, "SearchClusterTables")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 将普通集群转换为Serverless集群
        /// </summary>
        /// <param name="req"><see cref="SetInstanceServerlessQuotaRequest"/></param>
        /// <returns><see cref="SetInstanceServerlessQuotaResponse"/></returns>
        public Task<SetInstanceServerlessQuotaResponse> SetInstanceServerlessQuota(SetInstanceServerlessQuotaRequest req)
        {
            return InternalRequestAsync<SetInstanceServerlessQuotaResponse>(req, "SetInstanceServerlessQuota");
        }

        /// <summary>
        /// 将普通集群转换为Serverless集群
        /// </summary>
        /// <param name="req"><see cref="SetInstanceServerlessQuotaRequest"/></param>
        /// <returns><see cref="SetInstanceServerlessQuotaResponse"/></returns>
        public SetInstanceServerlessQuotaResponse SetInstanceServerlessQuotaSync(SetInstanceServerlessQuotaRequest req)
        {
            return InternalRequestAsync<SetInstanceServerlessQuotaResponse>(req, "SetInstanceServerlessQuota")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 设置 TDSQL-C 分析集群是否续费
        /// </summary>
        /// <param name="req"><see cref="SetLibraDBClusterRenewFlagRequest"/></param>
        /// <returns><see cref="SetLibraDBClusterRenewFlagResponse"/></returns>
        public Task<SetLibraDBClusterRenewFlagResponse> SetLibraDBClusterRenewFlag(SetLibraDBClusterRenewFlagRequest req)
        {
            return InternalRequestAsync<SetLibraDBClusterRenewFlagResponse>(req, "SetLibraDBClusterRenewFlag");
        }

        /// <summary>
        /// 设置 TDSQL-C 分析集群是否续费
        /// </summary>
        /// <param name="req"><see cref="SetLibraDBClusterRenewFlagRequest"/></param>
        /// <returns><see cref="SetLibraDBClusterRenewFlagResponse"/></returns>
        public SetLibraDBClusterRenewFlagResponse SetLibraDBClusterRenewFlagSync(SetLibraDBClusterRenewFlagRequest req)
        {
            return InternalRequestAsync<SetLibraDBClusterRenewFlagResponse>(req, "SetLibraDBClusterRenewFlag")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（SetRenewFlag）用于设置实例的自动续费功能。
        /// </summary>
        /// <param name="req"><see cref="SetRenewFlagRequest"/></param>
        /// <returns><see cref="SetRenewFlagResponse"/></returns>
        public Task<SetRenewFlagResponse> SetRenewFlag(SetRenewFlagRequest req)
        {
            return InternalRequestAsync<SetRenewFlagResponse>(req, "SetRenewFlag");
        }

        /// <summary>
        /// 本接口（SetRenewFlag）用于设置实例的自动续费功能。
        /// </summary>
        /// <param name="req"><see cref="SetRenewFlagRequest"/></param>
        /// <returns><see cref="SetRenewFlagResponse"/></returns>
        public SetRenewFlagResponse SetRenewFlagSync(SetRenewFlagRequest req)
        {
            return InternalRequestAsync<SetRenewFlagResponse>(req, "SetRenewFlag")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（StartCLSDelivery）用于开启日志投递功能。
        /// </summary>
        /// <param name="req"><see cref="StartCLSDeliveryRequest"/></param>
        /// <returns><see cref="StartCLSDeliveryResponse"/></returns>
        public Task<StartCLSDeliveryResponse> StartCLSDelivery(StartCLSDeliveryRequest req)
        {
            return InternalRequestAsync<StartCLSDeliveryResponse>(req, "StartCLSDelivery");
        }

        /// <summary>
        /// 本接口（StartCLSDelivery）用于开启日志投递功能。
        /// </summary>
        /// <param name="req"><see cref="StartCLSDeliveryRequest"/></param>
        /// <returns><see cref="StartCLSDeliveryResponse"/></returns>
        public StartCLSDeliveryResponse StartCLSDeliverySync(StartCLSDeliveryRequest req)
        {
            return InternalRequestAsync<StartCLSDeliveryResponse>(req, "StartCLSDelivery")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（StopCLSDelivery）用于停止日志投递功能。
        /// </summary>
        /// <param name="req"><see cref="StopCLSDeliveryRequest"/></param>
        /// <returns><see cref="StopCLSDeliveryResponse"/></returns>
        public Task<StopCLSDeliveryResponse> StopCLSDelivery(StopCLSDeliveryRequest req)
        {
            return InternalRequestAsync<StopCLSDeliveryResponse>(req, "StopCLSDelivery");
        }

        /// <summary>
        /// 本接口（StopCLSDelivery）用于停止日志投递功能。
        /// </summary>
        /// <param name="req"><see cref="StopCLSDeliveryRequest"/></param>
        /// <returns><see cref="StopCLSDeliveryResponse"/></returns>
        public StopCLSDeliveryResponse StopCLSDeliverySync(StopCLSDeliveryRequest req)
        {
            return InternalRequestAsync<StopCLSDeliveryResponse>(req, "StopCLSDelivery")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（SwitchClusterVpc）用于更换集群vpc。
        /// </summary>
        /// <param name="req"><see cref="SwitchClusterVpcRequest"/></param>
        /// <returns><see cref="SwitchClusterVpcResponse"/></returns>
        public Task<SwitchClusterVpcResponse> SwitchClusterVpc(SwitchClusterVpcRequest req)
        {
            return InternalRequestAsync<SwitchClusterVpcResponse>(req, "SwitchClusterVpc");
        }

        /// <summary>
        /// 本接口（SwitchClusterVpc）用于更换集群vpc。
        /// </summary>
        /// <param name="req"><see cref="SwitchClusterVpcRequest"/></param>
        /// <returns><see cref="SwitchClusterVpcResponse"/></returns>
        public SwitchClusterVpcResponse SwitchClusterVpcSync(SwitchClusterVpcRequest req)
        {
            return InternalRequestAsync<SwitchClusterVpcResponse>(req, "SwitchClusterVpc")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（SwitchClusterZone）用于切换集群的主备可用区。
        /// </summary>
        /// <param name="req"><see cref="SwitchClusterZoneRequest"/></param>
        /// <returns><see cref="SwitchClusterZoneResponse"/></returns>
        public Task<SwitchClusterZoneResponse> SwitchClusterZone(SwitchClusterZoneRequest req)
        {
            return InternalRequestAsync<SwitchClusterZoneResponse>(req, "SwitchClusterZone");
        }

        /// <summary>
        /// 本接口（SwitchClusterZone）用于切换集群的主备可用区。
        /// </summary>
        /// <param name="req"><see cref="SwitchClusterZoneRequest"/></param>
        /// <returns><see cref="SwitchClusterZoneResponse"/></returns>
        public SwitchClusterZoneResponse SwitchClusterZoneSync(SwitchClusterZoneRequest req)
        {
            return InternalRequestAsync<SwitchClusterZoneResponse>(req, "SwitchClusterZone")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（SwitchProxyVpc）用于更换数据库代理vpc。
        /// </summary>
        /// <param name="req"><see cref="SwitchProxyVpcRequest"/></param>
        /// <returns><see cref="SwitchProxyVpcResponse"/></returns>
        public Task<SwitchProxyVpcResponse> SwitchProxyVpc(SwitchProxyVpcRequest req)
        {
            return InternalRequestAsync<SwitchProxyVpcResponse>(req, "SwitchProxyVpc");
        }

        /// <summary>
        /// 本接口（SwitchProxyVpc）用于更换数据库代理vpc。
        /// </summary>
        /// <param name="req"><see cref="SwitchProxyVpcRequest"/></param>
        /// <returns><see cref="SwitchProxyVpcResponse"/></returns>
        public SwitchProxyVpcResponse SwitchProxyVpcSync(SwitchProxyVpcRequest req)
        {
            return InternalRequestAsync<SwitchProxyVpcResponse>(req, "SwitchProxyVpc")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（TransferClusterPrepayToPostpay）用于将预付费集群转为后付费集群
        /// </summary>
        /// <param name="req"><see cref="TransferClusterPrepayToPostpayRequest"/></param>
        /// <returns><see cref="TransferClusterPrepayToPostpayResponse"/></returns>
        public Task<TransferClusterPrepayToPostpayResponse> TransferClusterPrepayToPostpay(TransferClusterPrepayToPostpayRequest req)
        {
            return InternalRequestAsync<TransferClusterPrepayToPostpayResponse>(req, "TransferClusterPrepayToPostpay");
        }

        /// <summary>
        /// 本接口（TransferClusterPrepayToPostpay）用于将预付费集群转为后付费集群
        /// </summary>
        /// <param name="req"><see cref="TransferClusterPrepayToPostpayRequest"/></param>
        /// <returns><see cref="TransferClusterPrepayToPostpayResponse"/></returns>
        public TransferClusterPrepayToPostpayResponse TransferClusterPrepayToPostpaySync(TransferClusterPrepayToPostpayRequest req)
        {
            return InternalRequestAsync<TransferClusterPrepayToPostpayResponse>(req, "TransferClusterPrepayToPostpay")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（TransferClusterZone）用于发起跨可用区迁移。
        /// </summary>
        /// <param name="req"><see cref="TransferClusterZoneRequest"/></param>
        /// <returns><see cref="TransferClusterZoneResponse"/></returns>
        public Task<TransferClusterZoneResponse> TransferClusterZone(TransferClusterZoneRequest req)
        {
            return InternalRequestAsync<TransferClusterZoneResponse>(req, "TransferClusterZone");
        }

        /// <summary>
        /// 本接口（TransferClusterZone）用于发起跨可用区迁移。
        /// </summary>
        /// <param name="req"><see cref="TransferClusterZoneRequest"/></param>
        /// <returns><see cref="TransferClusterZoneResponse"/></returns>
        public TransferClusterZoneResponse TransferClusterZoneSync(TransferClusterZoneRequest req)
        {
            return InternalRequestAsync<TransferClusterZoneResponse>(req, "TransferClusterZone")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（TransferStoragePrepayToPostpay）用于将预付费存储转为后付费存储
        /// </summary>
        /// <param name="req"><see cref="TransferStoragePrepayToPostpayRequest"/></param>
        /// <returns><see cref="TransferStoragePrepayToPostpayResponse"/></returns>
        public Task<TransferStoragePrepayToPostpayResponse> TransferStoragePrepayToPostpay(TransferStoragePrepayToPostpayRequest req)
        {
            return InternalRequestAsync<TransferStoragePrepayToPostpayResponse>(req, "TransferStoragePrepayToPostpay");
        }

        /// <summary>
        /// 本接口（TransferStoragePrepayToPostpay）用于将预付费存储转为后付费存储
        /// </summary>
        /// <param name="req"><see cref="TransferStoragePrepayToPostpayRequest"/></param>
        /// <returns><see cref="TransferStoragePrepayToPostpayResponse"/></returns>
        public TransferStoragePrepayToPostpayResponse TransferStoragePrepayToPostpaySync(TransferStoragePrepayToPostpayRequest req)
        {
            return InternalRequestAsync<TransferStoragePrepayToPostpayResponse>(req, "TransferStoragePrepayToPostpay")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（UnbindClusterResourcePackages）用于解除资源包与集群之间的绑定关系。
        /// </summary>
        /// <param name="req"><see cref="UnbindClusterResourcePackagesRequest"/></param>
        /// <returns><see cref="UnbindClusterResourcePackagesResponse"/></returns>
        public Task<UnbindClusterResourcePackagesResponse> UnbindClusterResourcePackages(UnbindClusterResourcePackagesRequest req)
        {
            return InternalRequestAsync<UnbindClusterResourcePackagesResponse>(req, "UnbindClusterResourcePackages");
        }

        /// <summary>
        /// 本接口（UnbindClusterResourcePackages）用于解除资源包与集群之间的绑定关系。
        /// </summary>
        /// <param name="req"><see cref="UnbindClusterResourcePackagesRequest"/></param>
        /// <returns><see cref="UnbindClusterResourcePackagesResponse"/></returns>
        public UnbindClusterResourcePackagesResponse UnbindClusterResourcePackagesSync(UnbindClusterResourcePackagesRequest req)
        {
            return InternalRequestAsync<UnbindClusterResourcePackagesResponse>(req, "UnbindClusterResourcePackages")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（UpgradeClusterVersion）用于更新内核小版本。
        /// </summary>
        /// <param name="req"><see cref="UpgradeClusterVersionRequest"/></param>
        /// <returns><see cref="UpgradeClusterVersionResponse"/></returns>
        public Task<UpgradeClusterVersionResponse> UpgradeClusterVersion(UpgradeClusterVersionRequest req)
        {
            return InternalRequestAsync<UpgradeClusterVersionResponse>(req, "UpgradeClusterVersion");
        }

        /// <summary>
        /// 本接口（UpgradeClusterVersion）用于更新内核小版本。
        /// </summary>
        /// <param name="req"><see cref="UpgradeClusterVersionRequest"/></param>
        /// <returns><see cref="UpgradeClusterVersionResponse"/></returns>
        public UpgradeClusterVersionResponse UpgradeClusterVersionSync(UpgradeClusterVersionRequest req)
        {
            return InternalRequestAsync<UpgradeClusterVersionResponse>(req, "UpgradeClusterVersion")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（UpgradeInstance）用于实例变配。
        /// </summary>
        /// <param name="req"><see cref="UpgradeInstanceRequest"/></param>
        /// <returns><see cref="UpgradeInstanceResponse"/></returns>
        public Task<UpgradeInstanceResponse> UpgradeInstance(UpgradeInstanceRequest req)
        {
            return InternalRequestAsync<UpgradeInstanceResponse>(req, "UpgradeInstance");
        }

        /// <summary>
        /// 本接口（UpgradeInstance）用于实例变配。
        /// </summary>
        /// <param name="req"><see cref="UpgradeInstanceRequest"/></param>
        /// <returns><see cref="UpgradeInstanceResponse"/></returns>
        public UpgradeInstanceResponse UpgradeInstanceSync(UpgradeInstanceRequest req)
        {
            return InternalRequestAsync<UpgradeInstanceResponse>(req, "UpgradeInstance")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（UpgradeProxy）用于升级数据库代理配置。
        /// </summary>
        /// <param name="req"><see cref="UpgradeProxyRequest"/></param>
        /// <returns><see cref="UpgradeProxyResponse"/></returns>
        public Task<UpgradeProxyResponse> UpgradeProxy(UpgradeProxyRequest req)
        {
            return InternalRequestAsync<UpgradeProxyResponse>(req, "UpgradeProxy");
        }

        /// <summary>
        /// 本接口（UpgradeProxy）用于升级数据库代理配置。
        /// </summary>
        /// <param name="req"><see cref="UpgradeProxyRequest"/></param>
        /// <returns><see cref="UpgradeProxyResponse"/></returns>
        public UpgradeProxyResponse UpgradeProxySync(UpgradeProxyRequest req)
        {
            return InternalRequestAsync<UpgradeProxyResponse>(req, "UpgradeProxy")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（UpgradeProxyVersion）用于升级数据库代理版本。
        /// </summary>
        /// <param name="req"><see cref="UpgradeProxyVersionRequest"/></param>
        /// <returns><see cref="UpgradeProxyVersionResponse"/></returns>
        public Task<UpgradeProxyVersionResponse> UpgradeProxyVersion(UpgradeProxyVersionRequest req)
        {
            return InternalRequestAsync<UpgradeProxyVersionResponse>(req, "UpgradeProxyVersion");
        }

        /// <summary>
        /// 本接口（UpgradeProxyVersion）用于升级数据库代理版本。
        /// </summary>
        /// <param name="req"><see cref="UpgradeProxyVersionRequest"/></param>
        /// <returns><see cref="UpgradeProxyVersionResponse"/></returns>
        public UpgradeProxyVersionResponse UpgradeProxyVersionSync(UpgradeProxyVersionRequest req)
        {
            return InternalRequestAsync<UpgradeProxyVersionResponse>(req, "UpgradeProxyVersion")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

    }
}
