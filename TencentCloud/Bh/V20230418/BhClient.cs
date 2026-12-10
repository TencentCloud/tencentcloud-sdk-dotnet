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

namespace TencentCloud.Bh.V20230418
{

   using System.Threading.Tasks;
   using TencentCloud.Bh.V20230418.Models;

   public class BhClient : TencentCloud.Common.AbstractClient{

       private const string endpoint = "bh.tencentcloudapi.com";
       private const string version = "2023-04-18";
       private const string sdkVersion = "SDK_NET_3.0.1551";

        /// <summary>
        /// Client constructor.
        /// </summary>
        /// <param name="credential">Credentials.</param>
        /// <param name="region">Region name, such as "ap-guangzhou".</param>
        public BhClient(TencentCloud.Common.Credential credential, string region)
            : this(credential, region, new TencentCloud.Common.Profile.ClientProfile { Language = TencentCloud.Common.Profile.Language.ZH_CN })
        {

        }

        /// <summary>
        /// Client Constructor.
        /// </summary>
        /// <param name="credential">Credentials.</param>
        /// <param name="region">Region name, such as "ap-guangzhou".</param>
        /// <param name="profile">Client profiles.</param>
        public BhClient(TencentCloud.Common.Credential credential, string region, TencentCloud.Common.Profile.ClientProfile profile)
            : base(endpoint, version, credential, region, profile)
        {
            SdkVersion = sdkVersion;
        }

        /// <summary>
        /// 外部客户访问资产
        /// </summary>
        /// <param name="req"><see cref="AccessDevicesRequest"/></param>
        /// <returns><see cref="AccessDevicesResponse"/></returns>
        public Task<AccessDevicesResponse> AccessDevices(AccessDevicesRequest req)
        {
            return InternalRequestAsync<AccessDevicesResponse>(req, "AccessDevices");
        }

        /// <summary>
        /// 外部客户访问资产
        /// </summary>
        /// <param name="req"><see cref="AccessDevicesRequest"/></param>
        /// <returns><see cref="AccessDevicesResponse"/></returns>
        public AccessDevicesResponse AccessDevicesSync(AccessDevicesRequest req)
        {
            return InternalRequestAsync<AccessDevicesResponse>(req, "AccessDevices")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 添加资产组成员
        /// </summary>
        /// <param name="req"><see cref="AddDeviceGroupMembersRequest"/></param>
        /// <returns><see cref="AddDeviceGroupMembersResponse"/></returns>
        public Task<AddDeviceGroupMembersResponse> AddDeviceGroupMembers(AddDeviceGroupMembersRequest req)
        {
            return InternalRequestAsync<AddDeviceGroupMembersResponse>(req, "AddDeviceGroupMembers");
        }

        /// <summary>
        /// 添加资产组成员
        /// </summary>
        /// <param name="req"><see cref="AddDeviceGroupMembersRequest"/></param>
        /// <returns><see cref="AddDeviceGroupMembersResponse"/></returns>
        public AddDeviceGroupMembersResponse AddDeviceGroupMembersSync(AddDeviceGroupMembersRequest req)
        {
            return InternalRequestAsync<AddDeviceGroupMembersResponse>(req, "AddDeviceGroupMembers")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 添加用户组成员
        /// </summary>
        /// <param name="req"><see cref="AddUserGroupMembersRequest"/></param>
        /// <returns><see cref="AddUserGroupMembersResponse"/></returns>
        public Task<AddUserGroupMembersResponse> AddUserGroupMembers(AddUserGroupMembersRequest req)
        {
            return InternalRequestAsync<AddUserGroupMembersResponse>(req, "AddUserGroupMembers");
        }

        /// <summary>
        /// 添加用户组成员
        /// </summary>
        /// <param name="req"><see cref="AddUserGroupMembersRequest"/></param>
        /// <returns><see cref="AddUserGroupMembersResponse"/></returns>
        public AddUserGroupMembersResponse AddUserGroupMembersSync(AddUserGroupMembersRequest req)
        {
            return InternalRequestAsync<AddUserGroupMembersResponse>(req, "AddUserGroupMembers")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 审批工单
        /// </summary>
        /// <param name="req"><see cref="ApproveTicketRequest"/></param>
        /// <returns><see cref="ApproveTicketResponse"/></returns>
        public Task<ApproveTicketResponse> ApproveTicket(ApproveTicketRequest req)
        {
            return InternalRequestAsync<ApproveTicketResponse>(req, "ApproveTicket");
        }

        /// <summary>
        /// 审批工单
        /// </summary>
        /// <param name="req"><see cref="ApproveTicketRequest"/></param>
        /// <returns><see cref="ApproveTicketResponse"/></returns>
        public ApproveTicketResponse ApproveTicketSync(ApproveTicketRequest req)
        {
            return InternalRequestAsync<ApproveTicketResponse>(req, "ApproveTicket")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 绑定容器账号凭据
        /// </summary>
        /// <param name="req"><see cref="BindDeviceAccountKubeconfigRequest"/></param>
        /// <returns><see cref="BindDeviceAccountKubeconfigResponse"/></returns>
        public Task<BindDeviceAccountKubeconfigResponse> BindDeviceAccountKubeconfig(BindDeviceAccountKubeconfigRequest req)
        {
            return InternalRequestAsync<BindDeviceAccountKubeconfigResponse>(req, "BindDeviceAccountKubeconfig");
        }

        /// <summary>
        /// 绑定容器账号凭据
        /// </summary>
        /// <param name="req"><see cref="BindDeviceAccountKubeconfigRequest"/></param>
        /// <returns><see cref="BindDeviceAccountKubeconfigResponse"/></returns>
        public BindDeviceAccountKubeconfigResponse BindDeviceAccountKubeconfigSync(BindDeviceAccountKubeconfigRequest req)
        {
            return InternalRequestAsync<BindDeviceAccountKubeconfigResponse>(req, "BindDeviceAccountKubeconfig")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 绑定主机账号密码
        /// </summary>
        /// <param name="req"><see cref="BindDeviceAccountPasswordRequest"/></param>
        /// <returns><see cref="BindDeviceAccountPasswordResponse"/></returns>
        public Task<BindDeviceAccountPasswordResponse> BindDeviceAccountPassword(BindDeviceAccountPasswordRequest req)
        {
            return InternalRequestAsync<BindDeviceAccountPasswordResponse>(req, "BindDeviceAccountPassword");
        }

        /// <summary>
        /// 绑定主机账号密码
        /// </summary>
        /// <param name="req"><see cref="BindDeviceAccountPasswordRequest"/></param>
        /// <returns><see cref="BindDeviceAccountPasswordResponse"/></returns>
        public BindDeviceAccountPasswordResponse BindDeviceAccountPasswordSync(BindDeviceAccountPasswordRequest req)
        {
            return InternalRequestAsync<BindDeviceAccountPasswordResponse>(req, "BindDeviceAccountPassword")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 绑定主机账号私钥
        /// </summary>
        /// <param name="req"><see cref="BindDeviceAccountPrivateKeyRequest"/></param>
        /// <returns><see cref="BindDeviceAccountPrivateKeyResponse"/></returns>
        public Task<BindDeviceAccountPrivateKeyResponse> BindDeviceAccountPrivateKey(BindDeviceAccountPrivateKeyRequest req)
        {
            return InternalRequestAsync<BindDeviceAccountPrivateKeyResponse>(req, "BindDeviceAccountPrivateKey");
        }

        /// <summary>
        /// 绑定主机账号私钥
        /// </summary>
        /// <param name="req"><see cref="BindDeviceAccountPrivateKeyRequest"/></param>
        /// <returns><see cref="BindDeviceAccountPrivateKeyResponse"/></returns>
        public BindDeviceAccountPrivateKeyResponse BindDeviceAccountPrivateKeySync(BindDeviceAccountPrivateKeyRequest req)
        {
            return InternalRequestAsync<BindDeviceAccountPrivateKeyResponse>(req, "BindDeviceAccountPrivateKey")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改资产绑定的堡垒机服务
        /// </summary>
        /// <param name="req"><see cref="BindDeviceResourceRequest"/></param>
        /// <returns><see cref="BindDeviceResourceResponse"/></returns>
        public Task<BindDeviceResourceResponse> BindDeviceResource(BindDeviceResourceRequest req)
        {
            return InternalRequestAsync<BindDeviceResourceResponse>(req, "BindDeviceResource");
        }

        /// <summary>
        /// 修改资产绑定的堡垒机服务
        /// </summary>
        /// <param name="req"><see cref="BindDeviceResourceRequest"/></param>
        /// <returns><see cref="BindDeviceResourceResponse"/></returns>
        public BindDeviceResourceResponse BindDeviceResourceSync(BindDeviceResourceRequest req)
        {
            return InternalRequestAsync<BindDeviceResourceResponse>(req, "BindDeviceResource")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 测试LDAP连接
        /// </summary>
        /// <param name="req"><see cref="CheckLDAPConnectionRequest"/></param>
        /// <returns><see cref="CheckLDAPConnectionResponse"/></returns>
        public Task<CheckLDAPConnectionResponse> CheckLDAPConnection(CheckLDAPConnectionRequest req)
        {
            return InternalRequestAsync<CheckLDAPConnectionResponse>(req, "CheckLDAPConnection");
        }

        /// <summary>
        /// 测试LDAP连接
        /// </summary>
        /// <param name="req"><see cref="CheckLDAPConnectionRequest"/></param>
        /// <returns><see cref="CheckLDAPConnectionResponse"/></returns>
        public CheckLDAPConnectionResponse CheckLDAPConnectionSync(CheckLDAPConnectionRequest req)
        {
            return InternalRequestAsync<CheckLDAPConnectionResponse>(req, "CheckLDAPConnection")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 添加访问白名单规则
        /// </summary>
        /// <param name="req"><see cref="CreateAccessWhiteListRuleRequest"/></param>
        /// <returns><see cref="CreateAccessWhiteListRuleResponse"/></returns>
        public Task<CreateAccessWhiteListRuleResponse> CreateAccessWhiteListRule(CreateAccessWhiteListRuleRequest req)
        {
            return InternalRequestAsync<CreateAccessWhiteListRuleResponse>(req, "CreateAccessWhiteListRule");
        }

        /// <summary>
        /// 添加访问白名单规则
        /// </summary>
        /// <param name="req"><see cref="CreateAccessWhiteListRuleRequest"/></param>
        /// <returns><see cref="CreateAccessWhiteListRuleResponse"/></returns>
        public CreateAccessWhiteListRuleResponse CreateAccessWhiteListRuleSync(CreateAccessWhiteListRuleRequest req)
        {
            return InternalRequestAsync<CreateAccessWhiteListRuleResponse>(req, "CreateAccessWhiteListRule")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 新建访问权限
        /// </summary>
        /// <param name="req"><see cref="CreateAclRequest"/></param>
        /// <returns><see cref="CreateAclResponse"/></returns>
        public Task<CreateAclResponse> CreateAcl(CreateAclRequest req)
        {
            return InternalRequestAsync<CreateAclResponse>(req, "CreateAcl");
        }

        /// <summary>
        /// 新建访问权限
        /// </summary>
        /// <param name="req"><see cref="CreateAclRequest"/></param>
        /// <returns><see cref="CreateAclResponse"/></returns>
        public CreateAclResponse CreateAclSync(CreateAclRequest req)
        {
            return InternalRequestAsync<CreateAclResponse>(req, "CreateAcl")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建手工资产同步任务
        /// </summary>
        /// <param name="req"><see cref="CreateAssetSyncJobRequest"/></param>
        /// <returns><see cref="CreateAssetSyncJobResponse"/></returns>
        public Task<CreateAssetSyncJobResponse> CreateAssetSyncJob(CreateAssetSyncJobRequest req)
        {
            return InternalRequestAsync<CreateAssetSyncJobResponse>(req, "CreateAssetSyncJob");
        }

        /// <summary>
        /// 创建手工资产同步任务
        /// </summary>
        /// <param name="req"><see cref="CreateAssetSyncJobRequest"/></param>
        /// <returns><see cref="CreateAssetSyncJobResponse"/></returns>
        public CreateAssetSyncJobResponse CreateAssetSyncJobSync(CreateAssetSyncJobRequest req)
        {
            return InternalRequestAsync<CreateAssetSyncJobResponse>(req, "CreateAssetSyncJob")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建修改密码任务
        /// </summary>
        /// <param name="req"><see cref="CreateChangePwdTaskRequest"/></param>
        /// <returns><see cref="CreateChangePwdTaskResponse"/></returns>
        public Task<CreateChangePwdTaskResponse> CreateChangePwdTask(CreateChangePwdTaskRequest req)
        {
            return InternalRequestAsync<CreateChangePwdTaskResponse>(req, "CreateChangePwdTask");
        }

        /// <summary>
        /// 创建修改密码任务
        /// </summary>
        /// <param name="req"><see cref="CreateChangePwdTaskRequest"/></param>
        /// <returns><see cref="CreateChangePwdTaskResponse"/></returns>
        public CreateChangePwdTaskResponse CreateChangePwdTaskSync(CreateChangePwdTaskRequest req)
        {
            return InternalRequestAsync<CreateChangePwdTaskResponse>(req, "CreateChangePwdTask")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 新建高危命令模板
        /// </summary>
        /// <param name="req"><see cref="CreateCmdTemplateRequest"/></param>
        /// <returns><see cref="CreateCmdTemplateResponse"/></returns>
        public Task<CreateCmdTemplateResponse> CreateCmdTemplate(CreateCmdTemplateRequest req)
        {
            return InternalRequestAsync<CreateCmdTemplateResponse>(req, "CreateCmdTemplate");
        }

        /// <summary>
        /// 新建高危命令模板
        /// </summary>
        /// <param name="req"><see cref="CreateCmdTemplateRequest"/></param>
        /// <returns><see cref="CreateCmdTemplateResponse"/></returns>
        public CreateCmdTemplateResponse CreateCmdTemplateSync(CreateCmdTemplateRequest req)
        {
            return InternalRequestAsync<CreateCmdTemplateResponse>(req, "CreateCmdTemplate")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 新建主机账号
        /// </summary>
        /// <param name="req"><see cref="CreateDeviceAccountRequest"/></param>
        /// <returns><see cref="CreateDeviceAccountResponse"/></returns>
        public Task<CreateDeviceAccountResponse> CreateDeviceAccount(CreateDeviceAccountRequest req)
        {
            return InternalRequestAsync<CreateDeviceAccountResponse>(req, "CreateDeviceAccount");
        }

        /// <summary>
        /// 新建主机账号
        /// </summary>
        /// <param name="req"><see cref="CreateDeviceAccountRequest"/></param>
        /// <returns><see cref="CreateDeviceAccountResponse"/></returns>
        public CreateDeviceAccountResponse CreateDeviceAccountSync(CreateDeviceAccountRequest req)
        {
            return InternalRequestAsync<CreateDeviceAccountResponse>(req, "CreateDeviceAccount")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 新建资产组
        /// </summary>
        /// <param name="req"><see cref="CreateDeviceGroupRequest"/></param>
        /// <returns><see cref="CreateDeviceGroupResponse"/></returns>
        public Task<CreateDeviceGroupResponse> CreateDeviceGroup(CreateDeviceGroupRequest req)
        {
            return InternalRequestAsync<CreateDeviceGroupResponse>(req, "CreateDeviceGroup");
        }

        /// <summary>
        /// 新建资产组
        /// </summary>
        /// <param name="req"><see cref="CreateDeviceGroupRequest"/></param>
        /// <returns><see cref="CreateDeviceGroupResponse"/></returns>
        public CreateDeviceGroupResponse CreateDeviceGroupSync(CreateDeviceGroupRequest req)
        {
            return InternalRequestAsync<CreateDeviceGroupResponse>(req, "CreateDeviceGroup")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建运维任务
        /// </summary>
        /// <param name="req"><see cref="CreateOperationTaskRequest"/></param>
        /// <returns><see cref="CreateOperationTaskResponse"/></returns>
        public Task<CreateOperationTaskResponse> CreateOperationTask(CreateOperationTaskRequest req)
        {
            return InternalRequestAsync<CreateOperationTaskResponse>(req, "CreateOperationTask");
        }

        /// <summary>
        /// 创建运维任务
        /// </summary>
        /// <param name="req"><see cref="CreateOperationTaskRequest"/></param>
        /// <returns><see cref="CreateOperationTaskResponse"/></returns>
        public CreateOperationTaskResponse CreateOperationTaskSync(CreateOperationTaskRequest req)
        {
            return InternalRequestAsync<CreateOperationTaskResponse>(req, "CreateOperationTask")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建堡垒机实例
        /// </summary>
        /// <param name="req"><see cref="CreateResourceRequest"/></param>
        /// <returns><see cref="CreateResourceResponse"/></returns>
        public Task<CreateResourceResponse> CreateResource(CreateResourceRequest req)
        {
            return InternalRequestAsync<CreateResourceResponse>(req, "CreateResource");
        }

        /// <summary>
        /// 创建堡垒机实例
        /// </summary>
        /// <param name="req"><see cref="CreateResourceRequest"/></param>
        /// <returns><see cref="CreateResourceResponse"/></returns>
        public CreateResourceResponse CreateResourceSync(CreateResourceRequest req)
        {
            return InternalRequestAsync<CreateResourceResponse>(req, "CreateResource")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建用户同步任务
        /// </summary>
        /// <param name="req"><see cref="CreateSyncUserTaskRequest"/></param>
        /// <returns><see cref="CreateSyncUserTaskResponse"/></returns>
        public Task<CreateSyncUserTaskResponse> CreateSyncUserTask(CreateSyncUserTaskRequest req)
        {
            return InternalRequestAsync<CreateSyncUserTaskResponse>(req, "CreateSyncUserTask");
        }

        /// <summary>
        /// 创建用户同步任务
        /// </summary>
        /// <param name="req"><see cref="CreateSyncUserTaskRequest"/></param>
        /// <returns><see cref="CreateSyncUserTaskResponse"/></returns>
        public CreateSyncUserTaskResponse CreateSyncUserTaskSync(CreateSyncUserTaskRequest req)
        {
            return InternalRequestAsync<CreateSyncUserTaskResponse>(req, "CreateSyncUserTask")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 新建用户
        /// </summary>
        /// <param name="req"><see cref="CreateUserRequest"/></param>
        /// <returns><see cref="CreateUserResponse"/></returns>
        public Task<CreateUserResponse> CreateUser(CreateUserRequest req)
        {
            return InternalRequestAsync<CreateUserResponse>(req, "CreateUser");
        }

        /// <summary>
        /// 新建用户
        /// </summary>
        /// <param name="req"><see cref="CreateUserRequest"/></param>
        /// <returns><see cref="CreateUserResponse"/></returns>
        public CreateUserResponse CreateUserSync(CreateUserRequest req)
        {
            return InternalRequestAsync<CreateUserResponse>(req, "CreateUser")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建用户目录
        /// </summary>
        /// <param name="req"><see cref="CreateUserDirectoryRequest"/></param>
        /// <returns><see cref="CreateUserDirectoryResponse"/></returns>
        public Task<CreateUserDirectoryResponse> CreateUserDirectory(CreateUserDirectoryRequest req)
        {
            return InternalRequestAsync<CreateUserDirectoryResponse>(req, "CreateUserDirectory");
        }

        /// <summary>
        /// 创建用户目录
        /// </summary>
        /// <param name="req"><see cref="CreateUserDirectoryRequest"/></param>
        /// <returns><see cref="CreateUserDirectoryResponse"/></returns>
        public CreateUserDirectoryResponse CreateUserDirectorySync(CreateUserDirectoryRequest req)
        {
            return InternalRequestAsync<CreateUserDirectoryResponse>(req, "CreateUserDirectory")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 新建用户组
        /// </summary>
        /// <param name="req"><see cref="CreateUserGroupRequest"/></param>
        /// <returns><see cref="CreateUserGroupResponse"/></returns>
        public Task<CreateUserGroupResponse> CreateUserGroup(CreateUserGroupRequest req)
        {
            return InternalRequestAsync<CreateUserGroupResponse>(req, "CreateUserGroup");
        }

        /// <summary>
        /// 新建用户组
        /// </summary>
        /// <param name="req"><see cref="CreateUserGroupRequest"/></param>
        /// <returns><see cref="CreateUserGroupResponse"/></returns>
        public CreateUserGroupResponse CreateUserGroupSync(CreateUserGroupRequest req)
        {
            return InternalRequestAsync<CreateUserGroupResponse>(req, "CreateUserGroup")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除访问白名单规则
        /// </summary>
        /// <param name="req"><see cref="DeleteAccessWhiteListRulesRequest"/></param>
        /// <returns><see cref="DeleteAccessWhiteListRulesResponse"/></returns>
        public Task<DeleteAccessWhiteListRulesResponse> DeleteAccessWhiteListRules(DeleteAccessWhiteListRulesRequest req)
        {
            return InternalRequestAsync<DeleteAccessWhiteListRulesResponse>(req, "DeleteAccessWhiteListRules");
        }

        /// <summary>
        /// 删除访问白名单规则
        /// </summary>
        /// <param name="req"><see cref="DeleteAccessWhiteListRulesRequest"/></param>
        /// <returns><see cref="DeleteAccessWhiteListRulesResponse"/></returns>
        public DeleteAccessWhiteListRulesResponse DeleteAccessWhiteListRulesSync(DeleteAccessWhiteListRulesRequest req)
        {
            return InternalRequestAsync<DeleteAccessWhiteListRulesResponse>(req, "DeleteAccessWhiteListRules")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除访问权限
        /// </summary>
        /// <param name="req"><see cref="DeleteAclsRequest"/></param>
        /// <returns><see cref="DeleteAclsResponse"/></returns>
        public Task<DeleteAclsResponse> DeleteAcls(DeleteAclsRequest req)
        {
            return InternalRequestAsync<DeleteAclsResponse>(req, "DeleteAcls");
        }

        /// <summary>
        /// 删除访问权限
        /// </summary>
        /// <param name="req"><see cref="DeleteAclsRequest"/></param>
        /// <returns><see cref="DeleteAclsResponse"/></returns>
        public DeleteAclsResponse DeleteAclsSync(DeleteAclsRequest req)
        {
            return InternalRequestAsync<DeleteAclsResponse>(req, "DeleteAcls")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除改密任务
        /// </summary>
        /// <param name="req"><see cref="DeleteChangePwdTaskRequest"/></param>
        /// <returns><see cref="DeleteChangePwdTaskResponse"/></returns>
        public Task<DeleteChangePwdTaskResponse> DeleteChangePwdTask(DeleteChangePwdTaskRequest req)
        {
            return InternalRequestAsync<DeleteChangePwdTaskResponse>(req, "DeleteChangePwdTask");
        }

        /// <summary>
        /// 删除改密任务
        /// </summary>
        /// <param name="req"><see cref="DeleteChangePwdTaskRequest"/></param>
        /// <returns><see cref="DeleteChangePwdTaskResponse"/></returns>
        public DeleteChangePwdTaskResponse DeleteChangePwdTaskSync(DeleteChangePwdTaskRequest req)
        {
            return InternalRequestAsync<DeleteChangePwdTaskResponse>(req, "DeleteChangePwdTask")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除高危命令模板
        /// </summary>
        /// <param name="req"><see cref="DeleteCmdTemplatesRequest"/></param>
        /// <returns><see cref="DeleteCmdTemplatesResponse"/></returns>
        public Task<DeleteCmdTemplatesResponse> DeleteCmdTemplates(DeleteCmdTemplatesRequest req)
        {
            return InternalRequestAsync<DeleteCmdTemplatesResponse>(req, "DeleteCmdTemplates");
        }

        /// <summary>
        /// 删除高危命令模板
        /// </summary>
        /// <param name="req"><see cref="DeleteCmdTemplatesRequest"/></param>
        /// <returns><see cref="DeleteCmdTemplatesResponse"/></returns>
        public DeleteCmdTemplatesResponse DeleteCmdTemplatesSync(DeleteCmdTemplatesRequest req)
        {
            return InternalRequestAsync<DeleteCmdTemplatesResponse>(req, "DeleteCmdTemplates")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除主机账号
        /// </summary>
        /// <param name="req"><see cref="DeleteDeviceAccountsRequest"/></param>
        /// <returns><see cref="DeleteDeviceAccountsResponse"/></returns>
        public Task<DeleteDeviceAccountsResponse> DeleteDeviceAccounts(DeleteDeviceAccountsRequest req)
        {
            return InternalRequestAsync<DeleteDeviceAccountsResponse>(req, "DeleteDeviceAccounts");
        }

        /// <summary>
        /// 删除主机账号
        /// </summary>
        /// <param name="req"><see cref="DeleteDeviceAccountsRequest"/></param>
        /// <returns><see cref="DeleteDeviceAccountsResponse"/></returns>
        public DeleteDeviceAccountsResponse DeleteDeviceAccountsSync(DeleteDeviceAccountsRequest req)
        {
            return InternalRequestAsync<DeleteDeviceAccountsResponse>(req, "DeleteDeviceAccounts")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除资产组成员
        /// </summary>
        /// <param name="req"><see cref="DeleteDeviceGroupMembersRequest"/></param>
        /// <returns><see cref="DeleteDeviceGroupMembersResponse"/></returns>
        public Task<DeleteDeviceGroupMembersResponse> DeleteDeviceGroupMembers(DeleteDeviceGroupMembersRequest req)
        {
            return InternalRequestAsync<DeleteDeviceGroupMembersResponse>(req, "DeleteDeviceGroupMembers");
        }

        /// <summary>
        /// 删除资产组成员
        /// </summary>
        /// <param name="req"><see cref="DeleteDeviceGroupMembersRequest"/></param>
        /// <returns><see cref="DeleteDeviceGroupMembersResponse"/></returns>
        public DeleteDeviceGroupMembersResponse DeleteDeviceGroupMembersSync(DeleteDeviceGroupMembersRequest req)
        {
            return InternalRequestAsync<DeleteDeviceGroupMembersResponse>(req, "DeleteDeviceGroupMembers")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除资产组
        /// </summary>
        /// <param name="req"><see cref="DeleteDeviceGroupsRequest"/></param>
        /// <returns><see cref="DeleteDeviceGroupsResponse"/></returns>
        public Task<DeleteDeviceGroupsResponse> DeleteDeviceGroups(DeleteDeviceGroupsRequest req)
        {
            return InternalRequestAsync<DeleteDeviceGroupsResponse>(req, "DeleteDeviceGroups");
        }

        /// <summary>
        /// 删除资产组
        /// </summary>
        /// <param name="req"><see cref="DeleteDeviceGroupsRequest"/></param>
        /// <returns><see cref="DeleteDeviceGroupsResponse"/></returns>
        public DeleteDeviceGroupsResponse DeleteDeviceGroupsSync(DeleteDeviceGroupsRequest req)
        {
            return InternalRequestAsync<DeleteDeviceGroupsResponse>(req, "DeleteDeviceGroups")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除主机
        /// </summary>
        /// <param name="req"><see cref="DeleteDevicesRequest"/></param>
        /// <returns><see cref="DeleteDevicesResponse"/></returns>
        public Task<DeleteDevicesResponse> DeleteDevices(DeleteDevicesRequest req)
        {
            return InternalRequestAsync<DeleteDevicesResponse>(req, "DeleteDevices");
        }

        /// <summary>
        /// 删除主机
        /// </summary>
        /// <param name="req"><see cref="DeleteDevicesRequest"/></param>
        /// <returns><see cref="DeleteDevicesResponse"/></returns>
        public DeleteDevicesResponse DeleteDevicesSync(DeleteDevicesRequest req)
        {
            return InternalRequestAsync<DeleteDevicesResponse>(req, "DeleteDevices")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除运维任务
        /// </summary>
        /// <param name="req"><see cref="DeleteOperationTasksRequest"/></param>
        /// <returns><see cref="DeleteOperationTasksResponse"/></returns>
        public Task<DeleteOperationTasksResponse> DeleteOperationTasks(DeleteOperationTasksRequest req)
        {
            return InternalRequestAsync<DeleteOperationTasksResponse>(req, "DeleteOperationTasks");
        }

        /// <summary>
        /// 删除运维任务
        /// </summary>
        /// <param name="req"><see cref="DeleteOperationTasksRequest"/></param>
        /// <returns><see cref="DeleteOperationTasksResponse"/></returns>
        public DeleteOperationTasksResponse DeleteOperationTasksSync(DeleteOperationTasksRequest req)
        {
            return InternalRequestAsync<DeleteOperationTasksResponse>(req, "DeleteOperationTasks")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除用户目录
        /// </summary>
        /// <param name="req"><see cref="DeleteUserDirectoryRequest"/></param>
        /// <returns><see cref="DeleteUserDirectoryResponse"/></returns>
        public Task<DeleteUserDirectoryResponse> DeleteUserDirectory(DeleteUserDirectoryRequest req)
        {
            return InternalRequestAsync<DeleteUserDirectoryResponse>(req, "DeleteUserDirectory");
        }

        /// <summary>
        /// 删除用户目录
        /// </summary>
        /// <param name="req"><see cref="DeleteUserDirectoryRequest"/></param>
        /// <returns><see cref="DeleteUserDirectoryResponse"/></returns>
        public DeleteUserDirectoryResponse DeleteUserDirectorySync(DeleteUserDirectoryRequest req)
        {
            return InternalRequestAsync<DeleteUserDirectoryResponse>(req, "DeleteUserDirectory")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除用户组成员
        /// </summary>
        /// <param name="req"><see cref="DeleteUserGroupMembersRequest"/></param>
        /// <returns><see cref="DeleteUserGroupMembersResponse"/></returns>
        public Task<DeleteUserGroupMembersResponse> DeleteUserGroupMembers(DeleteUserGroupMembersRequest req)
        {
            return InternalRequestAsync<DeleteUserGroupMembersResponse>(req, "DeleteUserGroupMembers");
        }

        /// <summary>
        /// 删除用户组成员
        /// </summary>
        /// <param name="req"><see cref="DeleteUserGroupMembersRequest"/></param>
        /// <returns><see cref="DeleteUserGroupMembersResponse"/></returns>
        public DeleteUserGroupMembersResponse DeleteUserGroupMembersSync(DeleteUserGroupMembersRequest req)
        {
            return InternalRequestAsync<DeleteUserGroupMembersResponse>(req, "DeleteUserGroupMembers")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除用户组
        /// </summary>
        /// <param name="req"><see cref="DeleteUserGroupsRequest"/></param>
        /// <returns><see cref="DeleteUserGroupsResponse"/></returns>
        public Task<DeleteUserGroupsResponse> DeleteUserGroups(DeleteUserGroupsRequest req)
        {
            return InternalRequestAsync<DeleteUserGroupsResponse>(req, "DeleteUserGroups");
        }

        /// <summary>
        /// 删除用户组
        /// </summary>
        /// <param name="req"><see cref="DeleteUserGroupsRequest"/></param>
        /// <returns><see cref="DeleteUserGroupsResponse"/></returns>
        public DeleteUserGroupsResponse DeleteUserGroupsSync(DeleteUserGroupsRequest req)
        {
            return InternalRequestAsync<DeleteUserGroupsResponse>(req, "DeleteUserGroups")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除用户
        /// </summary>
        /// <param name="req"><see cref="DeleteUsersRequest"/></param>
        /// <returns><see cref="DeleteUsersResponse"/></returns>
        public Task<DeleteUsersResponse> DeleteUsers(DeleteUsersRequest req)
        {
            return InternalRequestAsync<DeleteUsersResponse>(req, "DeleteUsers");
        }

        /// <summary>
        /// 删除用户
        /// </summary>
        /// <param name="req"><see cref="DeleteUsersRequest"/></param>
        /// <returns><see cref="DeleteUsersResponse"/></returns>
        public DeleteUsersResponse DeleteUsersSync(DeleteUsersRequest req)
        {
            return InternalRequestAsync<DeleteUsersResponse>(req, "DeleteUsers")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 开通服务，初始化资源，只针对新购资源
        /// </summary>
        /// <param name="req"><see cref="DeployResourceRequest"/></param>
        /// <returns><see cref="DeployResourceResponse"/></returns>
        public Task<DeployResourceResponse> DeployResource(DeployResourceRequest req)
        {
            return InternalRequestAsync<DeployResourceResponse>(req, "DeployResource");
        }

        /// <summary>
        /// 开通服务，初始化资源，只针对新购资源
        /// </summary>
        /// <param name="req"><see cref="DeployResourceRequest"/></param>
        /// <returns><see cref="DeployResourceResponse"/></returns>
        public DeployResourceResponse DeployResourceSync(DeployResourceRequest req)
        {
            return InternalRequestAsync<DeployResourceResponse>(req, "DeployResource")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询访问白名单规则列表
        /// </summary>
        /// <param name="req"><see cref="DescribeAccessWhiteListRulesRequest"/></param>
        /// <returns><see cref="DescribeAccessWhiteListRulesResponse"/></returns>
        public Task<DescribeAccessWhiteListRulesResponse> DescribeAccessWhiteListRules(DescribeAccessWhiteListRulesRequest req)
        {
            return InternalRequestAsync<DescribeAccessWhiteListRulesResponse>(req, "DescribeAccessWhiteListRules");
        }

        /// <summary>
        /// 查询访问白名单规则列表
        /// </summary>
        /// <param name="req"><see cref="DescribeAccessWhiteListRulesRequest"/></param>
        /// <returns><see cref="DescribeAccessWhiteListRulesResponse"/></returns>
        public DescribeAccessWhiteListRulesResponse DescribeAccessWhiteListRulesSync(DescribeAccessWhiteListRulesRequest req)
        {
            return InternalRequestAsync<DescribeAccessWhiteListRulesResponse>(req, "DescribeAccessWhiteListRules")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取账号组信息
        /// </summary>
        /// <param name="req"><see cref="DescribeAccountGroupsRequest"/></param>
        /// <returns><see cref="DescribeAccountGroupsResponse"/></returns>
        public Task<DescribeAccountGroupsResponse> DescribeAccountGroups(DescribeAccountGroupsRequest req)
        {
            return InternalRequestAsync<DescribeAccountGroupsResponse>(req, "DescribeAccountGroups");
        }

        /// <summary>
        /// 获取账号组信息
        /// </summary>
        /// <param name="req"><see cref="DescribeAccountGroupsRequest"/></param>
        /// <returns><see cref="DescribeAccountGroupsResponse"/></returns>
        public DescribeAccountGroupsResponse DescribeAccountGroupsSync(DescribeAccountGroupsRequest req)
        {
            return InternalRequestAsync<DescribeAccountGroupsResponse>(req, "DescribeAccountGroups")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询访问权限列表
        /// </summary>
        /// <param name="req"><see cref="DescribeAclsRequest"/></param>
        /// <returns><see cref="DescribeAclsResponse"/></returns>
        public Task<DescribeAclsResponse> DescribeAcls(DescribeAclsRequest req)
        {
            return InternalRequestAsync<DescribeAclsResponse>(req, "DescribeAcls");
        }

        /// <summary>
        /// 查询访问权限列表
        /// </summary>
        /// <param name="req"><see cref="DescribeAclsRequest"/></param>
        /// <returns><see cref="DescribeAclsResponse"/></returns>
        public DescribeAclsResponse DescribeAclsSync(DescribeAclsRequest req)
        {
            return InternalRequestAsync<DescribeAclsResponse>(req, "DescribeAcls")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询资产自动同步开关
        /// </summary>
        /// <param name="req"><see cref="DescribeAssetSyncFlagRequest"/></param>
        /// <returns><see cref="DescribeAssetSyncFlagResponse"/></returns>
        public Task<DescribeAssetSyncFlagResponse> DescribeAssetSyncFlag(DescribeAssetSyncFlagRequest req)
        {
            return InternalRequestAsync<DescribeAssetSyncFlagResponse>(req, "DescribeAssetSyncFlag");
        }

        /// <summary>
        /// 查询资产自动同步开关
        /// </summary>
        /// <param name="req"><see cref="DescribeAssetSyncFlagRequest"/></param>
        /// <returns><see cref="DescribeAssetSyncFlagResponse"/></returns>
        public DescribeAssetSyncFlagResponse DescribeAssetSyncFlagSync(DescribeAssetSyncFlagRequest req)
        {
            return InternalRequestAsync<DescribeAssetSyncFlagResponse>(req, "DescribeAssetSyncFlag")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询资产同步状态
        /// </summary>
        /// <param name="req"><see cref="DescribeAssetSyncStatusRequest"/></param>
        /// <returns><see cref="DescribeAssetSyncStatusResponse"/></returns>
        public Task<DescribeAssetSyncStatusResponse> DescribeAssetSyncStatus(DescribeAssetSyncStatusRequest req)
        {
            return InternalRequestAsync<DescribeAssetSyncStatusResponse>(req, "DescribeAssetSyncStatus");
        }

        /// <summary>
        /// 查询资产同步状态
        /// </summary>
        /// <param name="req"><see cref="DescribeAssetSyncStatusRequest"/></param>
        /// <returns><see cref="DescribeAssetSyncStatusResponse"/></returns>
        public DescribeAssetSyncStatusResponse DescribeAssetSyncStatusSync(DescribeAssetSyncStatusRequest req)
        {
            return InternalRequestAsync<DescribeAssetSyncStatusResponse>(req, "DescribeAssetSyncStatus")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询改密任务列表
        /// </summary>
        /// <param name="req"><see cref="DescribeChangePwdTaskRequest"/></param>
        /// <returns><see cref="DescribeChangePwdTaskResponse"/></returns>
        public Task<DescribeChangePwdTaskResponse> DescribeChangePwdTask(DescribeChangePwdTaskRequest req)
        {
            return InternalRequestAsync<DescribeChangePwdTaskResponse>(req, "DescribeChangePwdTask");
        }

        /// <summary>
        /// 查询改密任务列表
        /// </summary>
        /// <param name="req"><see cref="DescribeChangePwdTaskRequest"/></param>
        /// <returns><see cref="DescribeChangePwdTaskResponse"/></returns>
        public DescribeChangePwdTaskResponse DescribeChangePwdTaskSync(DescribeChangePwdTaskRequest req)
        {
            return InternalRequestAsync<DescribeChangePwdTaskResponse>(req, "DescribeChangePwdTask")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询改密任务详情
        /// </summary>
        /// <param name="req"><see cref="DescribeChangePwdTaskDetailRequest"/></param>
        /// <returns><see cref="DescribeChangePwdTaskDetailResponse"/></returns>
        public Task<DescribeChangePwdTaskDetailResponse> DescribeChangePwdTaskDetail(DescribeChangePwdTaskDetailRequest req)
        {
            return InternalRequestAsync<DescribeChangePwdTaskDetailResponse>(req, "DescribeChangePwdTaskDetail");
        }

        /// <summary>
        /// 查询改密任务详情
        /// </summary>
        /// <param name="req"><see cref="DescribeChangePwdTaskDetailRequest"/></param>
        /// <returns><see cref="DescribeChangePwdTaskDetailResponse"/></returns>
        public DescribeChangePwdTaskDetailResponse DescribeChangePwdTaskDetailSync(DescribeChangePwdTaskDetailRequest req)
        {
            return InternalRequestAsync<DescribeChangePwdTaskDetailResponse>(req, "DescribeChangePwdTaskDetail")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询命令模板列表
        /// </summary>
        /// <param name="req"><see cref="DescribeCmdTemplatesRequest"/></param>
        /// <returns><see cref="DescribeCmdTemplatesResponse"/></returns>
        public Task<DescribeCmdTemplatesResponse> DescribeCmdTemplates(DescribeCmdTemplatesRequest req)
        {
            return InternalRequestAsync<DescribeCmdTemplatesResponse>(req, "DescribeCmdTemplates");
        }

        /// <summary>
        /// 查询命令模板列表
        /// </summary>
        /// <param name="req"><see cref="DescribeCmdTemplatesRequest"/></param>
        /// <returns><see cref="DescribeCmdTemplatesResponse"/></returns>
        public DescribeCmdTemplatesResponse DescribeCmdTemplatesSync(DescribeCmdTemplatesRequest req)
        {
            return InternalRequestAsync<DescribeCmdTemplatesResponse>(req, "DescribeCmdTemplates")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询部门信息
        /// </summary>
        /// <param name="req"><see cref="DescribeDepartmentsRequest"/></param>
        /// <returns><see cref="DescribeDepartmentsResponse"/></returns>
        public Task<DescribeDepartmentsResponse> DescribeDepartments(DescribeDepartmentsRequest req)
        {
            return InternalRequestAsync<DescribeDepartmentsResponse>(req, "DescribeDepartments");
        }

        /// <summary>
        /// 查询部门信息
        /// </summary>
        /// <param name="req"><see cref="DescribeDepartmentsRequest"/></param>
        /// <returns><see cref="DescribeDepartmentsResponse"/></returns>
        public DescribeDepartmentsResponse DescribeDepartmentsSync(DescribeDepartmentsRequest req)
        {
            return InternalRequestAsync<DescribeDepartmentsResponse>(req, "DescribeDepartments")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询主机账号列表
        /// </summary>
        /// <param name="req"><see cref="DescribeDeviceAccountsRequest"/></param>
        /// <returns><see cref="DescribeDeviceAccountsResponse"/></returns>
        public Task<DescribeDeviceAccountsResponse> DescribeDeviceAccounts(DescribeDeviceAccountsRequest req)
        {
            return InternalRequestAsync<DescribeDeviceAccountsResponse>(req, "DescribeDeviceAccounts");
        }

        /// <summary>
        /// 查询主机账号列表
        /// </summary>
        /// <param name="req"><see cref="DescribeDeviceAccountsRequest"/></param>
        /// <returns><see cref="DescribeDeviceAccountsResponse"/></returns>
        public DescribeDeviceAccountsResponse DescribeDeviceAccountsSync(DescribeDeviceAccountsRequest req)
        {
            return InternalRequestAsync<DescribeDeviceAccountsResponse>(req, "DescribeDeviceAccounts")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询用户导入的主机数
        /// </summary>
        /// <param name="req"><see cref="DescribeDeviceCountRequest"/></param>
        /// <returns><see cref="DescribeDeviceCountResponse"/></returns>
        public Task<DescribeDeviceCountResponse> DescribeDeviceCount(DescribeDeviceCountRequest req)
        {
            return InternalRequestAsync<DescribeDeviceCountResponse>(req, "DescribeDeviceCount");
        }

        /// <summary>
        /// 查询用户导入的主机数
        /// </summary>
        /// <param name="req"><see cref="DescribeDeviceCountRequest"/></param>
        /// <returns><see cref="DescribeDeviceCountResponse"/></returns>
        public DescribeDeviceCountResponse DescribeDeviceCountSync(DescribeDeviceCountRequest req)
        {
            return InternalRequestAsync<DescribeDeviceCountResponse>(req, "DescribeDeviceCount")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询用户导入的主机数
        /// </summary>
        /// <param name="req"><see cref="DescribeDeviceCountSummaryRequest"/></param>
        /// <returns><see cref="DescribeDeviceCountSummaryResponse"/></returns>
        public Task<DescribeDeviceCountSummaryResponse> DescribeDeviceCountSummary(DescribeDeviceCountSummaryRequest req)
        {
            return InternalRequestAsync<DescribeDeviceCountSummaryResponse>(req, "DescribeDeviceCountSummary");
        }

        /// <summary>
        /// 查询用户导入的主机数
        /// </summary>
        /// <param name="req"><see cref="DescribeDeviceCountSummaryRequest"/></param>
        /// <returns><see cref="DescribeDeviceCountSummaryResponse"/></returns>
        public DescribeDeviceCountSummaryResponse DescribeDeviceCountSummarySync(DescribeDeviceCountSummaryRequest req)
        {
            return InternalRequestAsync<DescribeDeviceCountSummaryResponse>(req, "DescribeDeviceCountSummary")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询资产组成员列表
        /// </summary>
        /// <param name="req"><see cref="DescribeDeviceGroupMembersRequest"/></param>
        /// <returns><see cref="DescribeDeviceGroupMembersResponse"/></returns>
        public Task<DescribeDeviceGroupMembersResponse> DescribeDeviceGroupMembers(DescribeDeviceGroupMembersRequest req)
        {
            return InternalRequestAsync<DescribeDeviceGroupMembersResponse>(req, "DescribeDeviceGroupMembers");
        }

        /// <summary>
        /// 查询资产组成员列表
        /// </summary>
        /// <param name="req"><see cref="DescribeDeviceGroupMembersRequest"/></param>
        /// <returns><see cref="DescribeDeviceGroupMembersResponse"/></returns>
        public DescribeDeviceGroupMembersResponse DescribeDeviceGroupMembersSync(DescribeDeviceGroupMembersRequest req)
        {
            return InternalRequestAsync<DescribeDeviceGroupMembersResponse>(req, "DescribeDeviceGroupMembers")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询资产组列表
        /// </summary>
        /// <param name="req"><see cref="DescribeDeviceGroupsRequest"/></param>
        /// <returns><see cref="DescribeDeviceGroupsResponse"/></returns>
        public Task<DescribeDeviceGroupsResponse> DescribeDeviceGroups(DescribeDeviceGroupsRequest req)
        {
            return InternalRequestAsync<DescribeDeviceGroupsResponse>(req, "DescribeDeviceGroups");
        }

        /// <summary>
        /// 查询资产组列表
        /// </summary>
        /// <param name="req"><see cref="DescribeDeviceGroupsRequest"/></param>
        /// <returns><see cref="DescribeDeviceGroupsResponse"/></returns>
        public DescribeDeviceGroupsResponse DescribeDeviceGroupsSync(DescribeDeviceGroupsRequest req)
        {
            return InternalRequestAsync<DescribeDeviceGroupsResponse>(req, "DescribeDeviceGroups")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询资产列表
        /// </summary>
        /// <param name="req"><see cref="DescribeDevicesRequest"/></param>
        /// <returns><see cref="DescribeDevicesResponse"/></returns>
        public Task<DescribeDevicesResponse> DescribeDevices(DescribeDevicesRequest req)
        {
            return InternalRequestAsync<DescribeDevicesResponse>(req, "DescribeDevices");
        }

        /// <summary>
        /// 查询资产列表
        /// </summary>
        /// <param name="req"><see cref="DescribeDevicesRequest"/></param>
        /// <returns><see cref="DescribeDevicesResponse"/></returns>
        public DescribeDevicesResponse DescribeDevicesSync(DescribeDevicesRequest req)
        {
            return InternalRequestAsync<DescribeDevicesResponse>(req, "DescribeDevices")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询网络域
        /// </summary>
        /// <param name="req"><see cref="DescribeDomainsRequest"/></param>
        /// <returns><see cref="DescribeDomainsResponse"/></returns>
        public Task<DescribeDomainsResponse> DescribeDomains(DescribeDomainsRequest req)
        {
            return InternalRequestAsync<DescribeDomainsResponse>(req, "DescribeDomains");
        }

        /// <summary>
        /// 查询网络域
        /// </summary>
        /// <param name="req"><see cref="DescribeDomainsRequest"/></param>
        /// <returns><see cref="DescribeDomainsResponse"/></returns>
        public DescribeDomainsResponse DescribeDomainsSync(DescribeDomainsRequest req)
        {
            return InternalRequestAsync<DescribeDomainsResponse>(req, "DescribeDomains")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取LDAP ou 列表
        /// </summary>
        /// <param name="req"><see cref="DescribeLDAPUnitSetRequest"/></param>
        /// <returns><see cref="DescribeLDAPUnitSetResponse"/></returns>
        public Task<DescribeLDAPUnitSetResponse> DescribeLDAPUnitSet(DescribeLDAPUnitSetRequest req)
        {
            return InternalRequestAsync<DescribeLDAPUnitSetResponse>(req, "DescribeLDAPUnitSet");
        }

        /// <summary>
        /// 获取LDAP ou 列表
        /// </summary>
        /// <param name="req"><see cref="DescribeLDAPUnitSetRequest"/></param>
        /// <returns><see cref="DescribeLDAPUnitSetResponse"/></returns>
        public DescribeLDAPUnitSetResponse DescribeLDAPUnitSetSync(DescribeLDAPUnitSetRequest req)
        {
            return InternalRequestAsync<DescribeLDAPUnitSetResponse>(req, "DescribeLDAPUnitSet")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询登录日志
        /// </summary>
        /// <param name="req"><see cref="DescribeLoginEventRequest"/></param>
        /// <returns><see cref="DescribeLoginEventResponse"/></returns>
        public Task<DescribeLoginEventResponse> DescribeLoginEvent(DescribeLoginEventRequest req)
        {
            return InternalRequestAsync<DescribeLoginEventResponse>(req, "DescribeLoginEvent");
        }

        /// <summary>
        /// 查询登录日志
        /// </summary>
        /// <param name="req"><see cref="DescribeLoginEventRequest"/></param>
        /// <returns><see cref="DescribeLoginEventResponse"/></returns>
        public DescribeLoginEventResponse DescribeLoginEventSync(DescribeLoginEventRequest req)
        {
            return InternalRequestAsync<DescribeLoginEventResponse>(req, "DescribeLoginEvent")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询操作日志
        /// </summary>
        /// <param name="req"><see cref="DescribeOperationEventRequest"/></param>
        /// <returns><see cref="DescribeOperationEventResponse"/></returns>
        public Task<DescribeOperationEventResponse> DescribeOperationEvent(DescribeOperationEventRequest req)
        {
            return InternalRequestAsync<DescribeOperationEventResponse>(req, "DescribeOperationEvent");
        }

        /// <summary>
        /// 查询操作日志
        /// </summary>
        /// <param name="req"><see cref="DescribeOperationEventRequest"/></param>
        /// <returns><see cref="DescribeOperationEventResponse"/></returns>
        public DescribeOperationEventResponse DescribeOperationEventSync(DescribeOperationEventRequest req)
        {
            return InternalRequestAsync<DescribeOperationEventResponse>(req, "DescribeOperationEvent")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取运维任务列表
        /// </summary>
        /// <param name="req"><see cref="DescribeOperationTaskRequest"/></param>
        /// <returns><see cref="DescribeOperationTaskResponse"/></returns>
        public Task<DescribeOperationTaskResponse> DescribeOperationTask(DescribeOperationTaskRequest req)
        {
            return InternalRequestAsync<DescribeOperationTaskResponse>(req, "DescribeOperationTask");
        }

        /// <summary>
        /// 获取运维任务列表
        /// </summary>
        /// <param name="req"><see cref="DescribeOperationTaskRequest"/></param>
        /// <returns><see cref="DescribeOperationTaskResponse"/></returns>
        public DescribeOperationTaskResponse DescribeOperationTaskSync(DescribeOperationTaskRequest req)
        {
            return InternalRequestAsync<DescribeOperationTaskResponse>(req, "DescribeOperationTask")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询用户购买的堡垒机服务信息，包括资源ID、授权点数、VPC、过期时间等。
        /// </summary>
        /// <param name="req"><see cref="DescribeResourcesRequest"/></param>
        /// <returns><see cref="DescribeResourcesResponse"/></returns>
        public Task<DescribeResourcesResponse> DescribeResources(DescribeResourcesRequest req)
        {
            return InternalRequestAsync<DescribeResourcesResponse>(req, "DescribeResources");
        }

        /// <summary>
        /// 查询用户购买的堡垒机服务信息，包括资源ID、授权点数、VPC、过期时间等。
        /// </summary>
        /// <param name="req"><see cref="DescribeResourcesRequest"/></param>
        /// <returns><see cref="DescribeResourcesResponse"/></returns>
        public DescribeResourcesResponse DescribeResourcesSync(DescribeResourcesRequest req)
        {
            return InternalRequestAsync<DescribeResourcesResponse>(req, "DescribeResources")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询安全配置信息
        /// </summary>
        /// <param name="req"><see cref="DescribeSecuritySettingRequest"/></param>
        /// <returns><see cref="DescribeSecuritySettingResponse"/></returns>
        public Task<DescribeSecuritySettingResponse> DescribeSecuritySetting(DescribeSecuritySettingRequest req)
        {
            return InternalRequestAsync<DescribeSecuritySettingResponse>(req, "DescribeSecuritySetting");
        }

        /// <summary>
        /// 查询安全配置信息
        /// </summary>
        /// <param name="req"><see cref="DescribeSecuritySettingRequest"/></param>
        /// <returns><see cref="DescribeSecuritySettingResponse"/></returns>
        public DescribeSecuritySettingResponse DescribeSecuritySettingSync(DescribeSecuritySettingRequest req)
        {
            return InternalRequestAsync<DescribeSecuritySettingResponse>(req, "DescribeSecuritySetting")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取认证源信息
        /// </summary>
        /// <param name="req"><see cref="DescribeSourceTypesRequest"/></param>
        /// <returns><see cref="DescribeSourceTypesResponse"/></returns>
        public Task<DescribeSourceTypesResponse> DescribeSourceTypes(DescribeSourceTypesRequest req)
        {
            return InternalRequestAsync<DescribeSourceTypesResponse>(req, "DescribeSourceTypes");
        }

        /// <summary>
        /// 获取认证源信息
        /// </summary>
        /// <param name="req"><see cref="DescribeSourceTypesRequest"/></param>
        /// <returns><see cref="DescribeSourceTypesResponse"/></returns>
        public DescribeSourceTypesResponse DescribeSourceTypesSync(DescribeSourceTypesRequest req)
        {
            return InternalRequestAsync<DescribeSourceTypesResponse>(req, "DescribeSourceTypes")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询运维工单列表
        /// </summary>
        /// <param name="req"><see cref="DescribeTicketsRequest"/></param>
        /// <returns><see cref="DescribeTicketsResponse"/></returns>
        public Task<DescribeTicketsResponse> DescribeTickets(DescribeTicketsRequest req)
        {
            return InternalRequestAsync<DescribeTicketsResponse>(req, "DescribeTickets");
        }

        /// <summary>
        /// 查询运维工单列表
        /// </summary>
        /// <param name="req"><see cref="DescribeTicketsRequest"/></param>
        /// <returns><see cref="DescribeTicketsResponse"/></returns>
        public DescribeTicketsResponse DescribeTicketsSync(DescribeTicketsRequest req)
        {
            return InternalRequestAsync<DescribeTicketsResponse>(req, "DescribeTickets")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取用户目录
        /// </summary>
        /// <param name="req"><see cref="DescribeUserDirectoryRequest"/></param>
        /// <returns><see cref="DescribeUserDirectoryResponse"/></returns>
        public Task<DescribeUserDirectoryResponse> DescribeUserDirectory(DescribeUserDirectoryRequest req)
        {
            return InternalRequestAsync<DescribeUserDirectoryResponse>(req, "DescribeUserDirectory");
        }

        /// <summary>
        /// 获取用户目录
        /// </summary>
        /// <param name="req"><see cref="DescribeUserDirectoryRequest"/></param>
        /// <returns><see cref="DescribeUserDirectoryResponse"/></returns>
        public DescribeUserDirectoryResponse DescribeUserDirectorySync(DescribeUserDirectoryRequest req)
        {
            return InternalRequestAsync<DescribeUserDirectoryResponse>(req, "DescribeUserDirectory")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询用户组成员列表
        /// </summary>
        /// <param name="req"><see cref="DescribeUserGroupMembersRequest"/></param>
        /// <returns><see cref="DescribeUserGroupMembersResponse"/></returns>
        public Task<DescribeUserGroupMembersResponse> DescribeUserGroupMembers(DescribeUserGroupMembersRequest req)
        {
            return InternalRequestAsync<DescribeUserGroupMembersResponse>(req, "DescribeUserGroupMembers");
        }

        /// <summary>
        /// 查询用户组成员列表
        /// </summary>
        /// <param name="req"><see cref="DescribeUserGroupMembersRequest"/></param>
        /// <returns><see cref="DescribeUserGroupMembersResponse"/></returns>
        public DescribeUserGroupMembersResponse DescribeUserGroupMembersSync(DescribeUserGroupMembersRequest req)
        {
            return InternalRequestAsync<DescribeUserGroupMembersResponse>(req, "DescribeUserGroupMembers")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询用户组列表
        /// </summary>
        /// <param name="req"><see cref="DescribeUserGroupsRequest"/></param>
        /// <returns><see cref="DescribeUserGroupsResponse"/></returns>
        public Task<DescribeUserGroupsResponse> DescribeUserGroups(DescribeUserGroupsRequest req)
        {
            return InternalRequestAsync<DescribeUserGroupsResponse>(req, "DescribeUserGroups");
        }

        /// <summary>
        /// 查询用户组列表
        /// </summary>
        /// <param name="req"><see cref="DescribeUserGroupsRequest"/></param>
        /// <returns><see cref="DescribeUserGroupsResponse"/></returns>
        public DescribeUserGroupsResponse DescribeUserGroupsSync(DescribeUserGroupsRequest req)
        {
            return InternalRequestAsync<DescribeUserGroupsResponse>(req, "DescribeUserGroups")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取用户同步状态
        /// </summary>
        /// <param name="req"><see cref="DescribeUserSyncStatusRequest"/></param>
        /// <returns><see cref="DescribeUserSyncStatusResponse"/></returns>
        public Task<DescribeUserSyncStatusResponse> DescribeUserSyncStatus(DescribeUserSyncStatusRequest req)
        {
            return InternalRequestAsync<DescribeUserSyncStatusResponse>(req, "DescribeUserSyncStatus");
        }

        /// <summary>
        /// 获取用户同步状态
        /// </summary>
        /// <param name="req"><see cref="DescribeUserSyncStatusRequest"/></param>
        /// <returns><see cref="DescribeUserSyncStatusResponse"/></returns>
        public DescribeUserSyncStatusResponse DescribeUserSyncStatusSync(DescribeUserSyncStatusRequest req)
        {
            return InternalRequestAsync<DescribeUserSyncStatusResponse>(req, "DescribeUserSyncStatus")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询用户列表
        /// </summary>
        /// <param name="req"><see cref="DescribeUsersRequest"/></param>
        /// <returns><see cref="DescribeUsersResponse"/></returns>
        public Task<DescribeUsersResponse> DescribeUsers(DescribeUsersRequest req)
        {
            return InternalRequestAsync<DescribeUsersResponse>(req, "DescribeUsers");
        }

        /// <summary>
        /// 查询用户列表
        /// </summary>
        /// <param name="req"><see cref="DescribeUsersRequest"/></param>
        /// <returns><see cref="DescribeUsersResponse"/></returns>
        public DescribeUsersResponse DescribeUsersSync(DescribeUsersRequest req)
        {
            return InternalRequestAsync<DescribeUsersResponse>(req, "DescribeUsers")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 关闭客户端TCP访问堡垒机
        /// </summary>
        /// <param name="req"><see cref="DisableClientTcpAccessRequest"/></param>
        /// <returns><see cref="DisableClientTcpAccessResponse"/></returns>
        public Task<DisableClientTcpAccessResponse> DisableClientTcpAccess(DisableClientTcpAccessRequest req)
        {
            return InternalRequestAsync<DisableClientTcpAccessResponse>(req, "DisableClientTcpAccess");
        }

        /// <summary>
        /// 关闭客户端TCP访问堡垒机
        /// </summary>
        /// <param name="req"><see cref="DisableClientTcpAccessRequest"/></param>
        /// <returns><see cref="DisableClientTcpAccessResponse"/></returns>
        public DisableClientTcpAccessResponse DisableClientTcpAccessSync(DisableClientTcpAccessRequest req)
        {
            return InternalRequestAsync<DisableClientTcpAccessResponse>(req, "DisableClientTcpAccess")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 关闭公网访问堡垒机
        /// </summary>
        /// <param name="req"><see cref="DisableExternalAccessRequest"/></param>
        /// <returns><see cref="DisableExternalAccessResponse"/></returns>
        public Task<DisableExternalAccessResponse> DisableExternalAccess(DisableExternalAccessRequest req)
        {
            return InternalRequestAsync<DisableExternalAccessResponse>(req, "DisableExternalAccess");
        }

        /// <summary>
        /// 关闭公网访问堡垒机
        /// </summary>
        /// <param name="req"><see cref="DisableExternalAccessRequest"/></param>
        /// <returns><see cref="DisableExternalAccessResponse"/></returns>
        public DisableExternalAccessResponse DisableExternalAccessSync(DisableExternalAccessRequest req)
        {
            return InternalRequestAsync<DisableExternalAccessResponse>(req, "DisableExternalAccess")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 关闭内网访问
        /// </summary>
        /// <param name="req"><see cref="DisableIntranetAccessRequest"/></param>
        /// <returns><see cref="DisableIntranetAccessResponse"/></returns>
        public Task<DisableIntranetAccessResponse> DisableIntranetAccess(DisableIntranetAccessRequest req)
        {
            return InternalRequestAsync<DisableIntranetAccessResponse>(req, "DisableIntranetAccess");
        }

        /// <summary>
        /// 关闭内网访问
        /// </summary>
        /// <param name="req"><see cref="DisableIntranetAccessRequest"/></param>
        /// <returns><see cref="DisableIntranetAccessResponse"/></returns>
        public DisableIntranetAccessResponse DisableIntranetAccessSync(DisableIntranetAccessRequest req)
        {
            return InternalRequestAsync<DisableIntranetAccessResponse>(req, "DisableIntranetAccess")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 关闭web访问堡垒机
        /// </summary>
        /// <param name="req"><see cref="DisableWebAccessRequest"/></param>
        /// <returns><see cref="DisableWebAccessResponse"/></returns>
        public Task<DisableWebAccessResponse> DisableWebAccess(DisableWebAccessRequest req)
        {
            return InternalRequestAsync<DisableWebAccessResponse>(req, "DisableWebAccess");
        }

        /// <summary>
        /// 关闭web访问堡垒机
        /// </summary>
        /// <param name="req"><see cref="DisableWebAccessRequest"/></param>
        /// <returns><see cref="DisableWebAccessResponse"/></returns>
        public DisableWebAccessResponse DisableWebAccessSync(DisableWebAccessRequest req)
        {
            return InternalRequestAsync<DisableWebAccessResponse>(req, "DisableWebAccess")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 开启客户端TCP访问堡垒机
        /// </summary>
        /// <param name="req"><see cref="EnableClientTcpAccessRequest"/></param>
        /// <returns><see cref="EnableClientTcpAccessResponse"/></returns>
        public Task<EnableClientTcpAccessResponse> EnableClientTcpAccess(EnableClientTcpAccessRequest req)
        {
            return InternalRequestAsync<EnableClientTcpAccessResponse>(req, "EnableClientTcpAccess");
        }

        /// <summary>
        /// 开启客户端TCP访问堡垒机
        /// </summary>
        /// <param name="req"><see cref="EnableClientTcpAccessRequest"/></param>
        /// <returns><see cref="EnableClientTcpAccessResponse"/></returns>
        public EnableClientTcpAccessResponse EnableClientTcpAccessSync(EnableClientTcpAccessRequest req)
        {
            return InternalRequestAsync<EnableClientTcpAccessResponse>(req, "EnableClientTcpAccess")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 开启公网访问堡垒机
        /// </summary>
        /// <param name="req"><see cref="EnableExternalAccessRequest"/></param>
        /// <returns><see cref="EnableExternalAccessResponse"/></returns>
        public Task<EnableExternalAccessResponse> EnableExternalAccess(EnableExternalAccessRequest req)
        {
            return InternalRequestAsync<EnableExternalAccessResponse>(req, "EnableExternalAccess");
        }

        /// <summary>
        /// 开启公网访问堡垒机
        /// </summary>
        /// <param name="req"><see cref="EnableExternalAccessRequest"/></param>
        /// <returns><see cref="EnableExternalAccessResponse"/></returns>
        public EnableExternalAccessResponse EnableExternalAccessSync(EnableExternalAccessRequest req)
        {
            return InternalRequestAsync<EnableExternalAccessResponse>(req, "EnableExternalAccess")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 开通内网访问
        /// </summary>
        /// <param name="req"><see cref="EnableIntranetAccessRequest"/></param>
        /// <returns><see cref="EnableIntranetAccessResponse"/></returns>
        public Task<EnableIntranetAccessResponse> EnableIntranetAccess(EnableIntranetAccessRequest req)
        {
            return InternalRequestAsync<EnableIntranetAccessResponse>(req, "EnableIntranetAccess");
        }

        /// <summary>
        /// 开通内网访问
        /// </summary>
        /// <param name="req"><see cref="EnableIntranetAccessRequest"/></param>
        /// <returns><see cref="EnableIntranetAccessResponse"/></returns>
        public EnableIntranetAccessResponse EnableIntranetAccessSync(EnableIntranetAccessRequest req)
        {
            return InternalRequestAsync<EnableIntranetAccessResponse>(req, "EnableIntranetAccess")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 开启web访问堡垒机
        /// </summary>
        /// <param name="req"><see cref="EnableWebAccessRequest"/></param>
        /// <returns><see cref="EnableWebAccessResponse"/></returns>
        public Task<EnableWebAccessResponse> EnableWebAccess(EnableWebAccessRequest req)
        {
            return InternalRequestAsync<EnableWebAccessResponse>(req, "EnableWebAccess");
        }

        /// <summary>
        /// 开启web访问堡垒机
        /// </summary>
        /// <param name="req"><see cref="EnableWebAccessRequest"/></param>
        /// <returns><see cref="EnableWebAccessResponse"/></returns>
        public EnableWebAccessResponse EnableWebAccessSync(EnableWebAccessRequest req)
        {
            return InternalRequestAsync<EnableWebAccessResponse>(req, "EnableWebAccess")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 导入外部资产信息
        /// </summary>
        /// <param name="req"><see cref="ImportExternalDeviceRequest"/></param>
        /// <returns><see cref="ImportExternalDeviceResponse"/></returns>
        public Task<ImportExternalDeviceResponse> ImportExternalDevice(ImportExternalDeviceRequest req)
        {
            return InternalRequestAsync<ImportExternalDeviceResponse>(req, "ImportExternalDevice");
        }

        /// <summary>
        /// 导入外部资产信息
        /// </summary>
        /// <param name="req"><see cref="ImportExternalDeviceRequest"/></param>
        /// <returns><see cref="ImportExternalDeviceResponse"/></returns>
        public ImportExternalDeviceResponse ImportExternalDeviceSync(ImportExternalDeviceRequest req)
        {
            return InternalRequestAsync<ImportExternalDeviceResponse>(req, "ImportExternalDevice")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改访问白名单自动添加IP状态：开启或关闭自动添加IP
        /// </summary>
        /// <param name="req"><see cref="ModifyAccessWhiteListAutoStatusRequest"/></param>
        /// <returns><see cref="ModifyAccessWhiteListAutoStatusResponse"/></returns>
        public Task<ModifyAccessWhiteListAutoStatusResponse> ModifyAccessWhiteListAutoStatus(ModifyAccessWhiteListAutoStatusRequest req)
        {
            return InternalRequestAsync<ModifyAccessWhiteListAutoStatusResponse>(req, "ModifyAccessWhiteListAutoStatus");
        }

        /// <summary>
        /// 修改访问白名单自动添加IP状态：开启或关闭自动添加IP
        /// </summary>
        /// <param name="req"><see cref="ModifyAccessWhiteListAutoStatusRequest"/></param>
        /// <returns><see cref="ModifyAccessWhiteListAutoStatusResponse"/></returns>
        public ModifyAccessWhiteListAutoStatusResponse ModifyAccessWhiteListAutoStatusSync(ModifyAccessWhiteListAutoStatusRequest req)
        {
            return InternalRequestAsync<ModifyAccessWhiteListAutoStatusResponse>(req, "ModifyAccessWhiteListAutoStatus")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改访问白名单规则
        /// </summary>
        /// <param name="req"><see cref="ModifyAccessWhiteListRuleRequest"/></param>
        /// <returns><see cref="ModifyAccessWhiteListRuleResponse"/></returns>
        public Task<ModifyAccessWhiteListRuleResponse> ModifyAccessWhiteListRule(ModifyAccessWhiteListRuleRequest req)
        {
            return InternalRequestAsync<ModifyAccessWhiteListRuleResponse>(req, "ModifyAccessWhiteListRule");
        }

        /// <summary>
        /// 修改访问白名单规则
        /// </summary>
        /// <param name="req"><see cref="ModifyAccessWhiteListRuleRequest"/></param>
        /// <returns><see cref="ModifyAccessWhiteListRuleResponse"/></returns>
        public ModifyAccessWhiteListRuleResponse ModifyAccessWhiteListRuleSync(ModifyAccessWhiteListRuleRequest req)
        {
            return InternalRequestAsync<ModifyAccessWhiteListRuleResponse>(req, "ModifyAccessWhiteListRule")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改访问白名单状态：开启或关闭放开全部来源IP。
        /// </summary>
        /// <param name="req"><see cref="ModifyAccessWhiteListStatusRequest"/></param>
        /// <returns><see cref="ModifyAccessWhiteListStatusResponse"/></returns>
        public Task<ModifyAccessWhiteListStatusResponse> ModifyAccessWhiteListStatus(ModifyAccessWhiteListStatusRequest req)
        {
            return InternalRequestAsync<ModifyAccessWhiteListStatusResponse>(req, "ModifyAccessWhiteListStatus");
        }

        /// <summary>
        /// 修改访问白名单状态：开启或关闭放开全部来源IP。
        /// </summary>
        /// <param name="req"><see cref="ModifyAccessWhiteListStatusRequest"/></param>
        /// <returns><see cref="ModifyAccessWhiteListStatusResponse"/></returns>
        public ModifyAccessWhiteListStatusResponse ModifyAccessWhiteListStatusSync(ModifyAccessWhiteListStatusRequest req)
        {
            return InternalRequestAsync<ModifyAccessWhiteListStatusResponse>(req, "ModifyAccessWhiteListStatus")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改访问权限
        /// </summary>
        /// <param name="req"><see cref="ModifyAclRequest"/></param>
        /// <returns><see cref="ModifyAclResponse"/></returns>
        public Task<ModifyAclResponse> ModifyAcl(ModifyAclRequest req)
        {
            return InternalRequestAsync<ModifyAclResponse>(req, "ModifyAcl");
        }

        /// <summary>
        /// 修改访问权限
        /// </summary>
        /// <param name="req"><see cref="ModifyAclRequest"/></param>
        /// <returns><see cref="ModifyAclResponse"/></returns>
        public ModifyAclResponse ModifyAclSync(ModifyAclRequest req)
        {
            return InternalRequestAsync<ModifyAclResponse>(req, "ModifyAcl")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改资产自动同步开关
        /// </summary>
        /// <param name="req"><see cref="ModifyAssetSyncFlagRequest"/></param>
        /// <returns><see cref="ModifyAssetSyncFlagResponse"/></returns>
        public Task<ModifyAssetSyncFlagResponse> ModifyAssetSyncFlag(ModifyAssetSyncFlagRequest req)
        {
            return InternalRequestAsync<ModifyAssetSyncFlagResponse>(req, "ModifyAssetSyncFlag");
        }

        /// <summary>
        /// 修改资产自动同步开关
        /// </summary>
        /// <param name="req"><see cref="ModifyAssetSyncFlagRequest"/></param>
        /// <returns><see cref="ModifyAssetSyncFlagResponse"/></returns>
        public ModifyAssetSyncFlagResponse ModifyAssetSyncFlagSync(ModifyAssetSyncFlagRequest req)
        {
            return InternalRequestAsync<ModifyAssetSyncFlagResponse>(req, "ModifyAssetSyncFlag")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改认证方式配置信息
        /// </summary>
        /// <param name="req"><see cref="ModifyAuthModeSettingRequest"/></param>
        /// <returns><see cref="ModifyAuthModeSettingResponse"/></returns>
        public Task<ModifyAuthModeSettingResponse> ModifyAuthModeSetting(ModifyAuthModeSettingRequest req)
        {
            return InternalRequestAsync<ModifyAuthModeSettingResponse>(req, "ModifyAuthModeSetting");
        }

        /// <summary>
        /// 修改认证方式配置信息
        /// </summary>
        /// <param name="req"><see cref="ModifyAuthModeSettingRequest"/></param>
        /// <returns><see cref="ModifyAuthModeSettingResponse"/></returns>
        public ModifyAuthModeSettingResponse ModifyAuthModeSettingSync(ModifyAuthModeSettingRequest req)
        {
            return InternalRequestAsync<ModifyAuthModeSettingResponse>(req, "ModifyAuthModeSetting")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 更新修改密码任务
        /// </summary>
        /// <param name="req"><see cref="ModifyChangePwdTaskRequest"/></param>
        /// <returns><see cref="ModifyChangePwdTaskResponse"/></returns>
        public Task<ModifyChangePwdTaskResponse> ModifyChangePwdTask(ModifyChangePwdTaskRequest req)
        {
            return InternalRequestAsync<ModifyChangePwdTaskResponse>(req, "ModifyChangePwdTask");
        }

        /// <summary>
        /// 更新修改密码任务
        /// </summary>
        /// <param name="req"><see cref="ModifyChangePwdTaskRequest"/></param>
        /// <returns><see cref="ModifyChangePwdTaskResponse"/></returns>
        public ModifyChangePwdTaskResponse ModifyChangePwdTaskSync(ModifyChangePwdTaskRequest req)
        {
            return InternalRequestAsync<ModifyChangePwdTaskResponse>(req, "ModifyChangePwdTask")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改高危命令模板
        /// </summary>
        /// <param name="req"><see cref="ModifyCmdTemplateRequest"/></param>
        /// <returns><see cref="ModifyCmdTemplateResponse"/></returns>
        public Task<ModifyCmdTemplateResponse> ModifyCmdTemplate(ModifyCmdTemplateRequest req)
        {
            return InternalRequestAsync<ModifyCmdTemplateResponse>(req, "ModifyCmdTemplate");
        }

        /// <summary>
        /// 修改高危命令模板
        /// </summary>
        /// <param name="req"><see cref="ModifyCmdTemplateRequest"/></param>
        /// <returns><see cref="ModifyCmdTemplateResponse"/></returns>
        public ModifyCmdTemplateResponse ModifyCmdTemplateSync(ModifyCmdTemplateRequest req)
        {
            return InternalRequestAsync<ModifyCmdTemplateResponse>(req, "ModifyCmdTemplate")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改资产信息
        /// </summary>
        /// <param name="req"><see cref="ModifyDeviceRequest"/></param>
        /// <returns><see cref="ModifyDeviceResponse"/></returns>
        public Task<ModifyDeviceResponse> ModifyDevice(ModifyDeviceRequest req)
        {
            return InternalRequestAsync<ModifyDeviceResponse>(req, "ModifyDevice");
        }

        /// <summary>
        /// 修改资产信息
        /// </summary>
        /// <param name="req"><see cref="ModifyDeviceRequest"/></param>
        /// <returns><see cref="ModifyDeviceResponse"/></returns>
        public ModifyDeviceResponse ModifyDeviceSync(ModifyDeviceRequest req)
        {
            return InternalRequestAsync<ModifyDeviceResponse>(req, "ModifyDevice")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改资产组
        /// </summary>
        /// <param name="req"><see cref="ModifyDeviceGroupRequest"/></param>
        /// <returns><see cref="ModifyDeviceGroupResponse"/></returns>
        public Task<ModifyDeviceGroupResponse> ModifyDeviceGroup(ModifyDeviceGroupRequest req)
        {
            return InternalRequestAsync<ModifyDeviceGroupResponse>(req, "ModifyDeviceGroup");
        }

        /// <summary>
        /// 修改资产组
        /// </summary>
        /// <param name="req"><see cref="ModifyDeviceGroupRequest"/></param>
        /// <returns><see cref="ModifyDeviceGroupResponse"/></returns>
        public ModifyDeviceGroupResponse ModifyDeviceGroupSync(ModifyDeviceGroupRequest req)
        {
            return InternalRequestAsync<ModifyDeviceGroupResponse>(req, "ModifyDeviceGroup")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改LDAP配置信息
        /// </summary>
        /// <param name="req"><see cref="ModifyLDAPSettingRequest"/></param>
        /// <returns><see cref="ModifyLDAPSettingResponse"/></returns>
        public Task<ModifyLDAPSettingResponse> ModifyLDAPSetting(ModifyLDAPSettingRequest req)
        {
            return InternalRequestAsync<ModifyLDAPSettingResponse>(req, "ModifyLDAPSetting");
        }

        /// <summary>
        /// 修改LDAP配置信息
        /// </summary>
        /// <param name="req"><see cref="ModifyLDAPSettingRequest"/></param>
        /// <returns><see cref="ModifyLDAPSettingResponse"/></returns>
        public ModifyLDAPSettingResponse ModifyLDAPSettingSync(ModifyLDAPSettingRequest req)
        {
            return InternalRequestAsync<ModifyLDAPSettingResponse>(req, "ModifyLDAPSetting")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 设置OAuth认证参数
        /// </summary>
        /// <param name="req"><see cref="ModifyOAuthSettingRequest"/></param>
        /// <returns><see cref="ModifyOAuthSettingResponse"/></returns>
        public Task<ModifyOAuthSettingResponse> ModifyOAuthSetting(ModifyOAuthSettingRequest req)
        {
            return InternalRequestAsync<ModifyOAuthSettingResponse>(req, "ModifyOAuthSetting");
        }

        /// <summary>
        /// 设置OAuth认证参数
        /// </summary>
        /// <param name="req"><see cref="ModifyOAuthSettingRequest"/></param>
        /// <returns><see cref="ModifyOAuthSettingResponse"/></returns>
        public ModifyOAuthSettingResponse ModifyOAuthSettingSync(ModifyOAuthSettingRequest req)
        {
            return InternalRequestAsync<ModifyOAuthSettingResponse>(req, "ModifyOAuthSetting")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改运维任务
        /// </summary>
        /// <param name="req"><see cref="ModifyOperationTaskRequest"/></param>
        /// <returns><see cref="ModifyOperationTaskResponse"/></returns>
        public Task<ModifyOperationTaskResponse> ModifyOperationTask(ModifyOperationTaskRequest req)
        {
            return InternalRequestAsync<ModifyOperationTaskResponse>(req, "ModifyOperationTask");
        }

        /// <summary>
        /// 修改运维任务
        /// </summary>
        /// <param name="req"><see cref="ModifyOperationTaskRequest"/></param>
        /// <returns><see cref="ModifyOperationTaskResponse"/></returns>
        public ModifyOperationTaskResponse ModifyOperationTaskSync(ModifyOperationTaskRequest req)
        {
            return InternalRequestAsync<ModifyOperationTaskResponse>(req, "ModifyOperationTask")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改运维资产连接重连次数
        /// </summary>
        /// <param name="req"><see cref="ModifyReconnectionSettingRequest"/></param>
        /// <returns><see cref="ModifyReconnectionSettingResponse"/></returns>
        public Task<ModifyReconnectionSettingResponse> ModifyReconnectionSetting(ModifyReconnectionSettingRequest req)
        {
            return InternalRequestAsync<ModifyReconnectionSettingResponse>(req, "ModifyReconnectionSetting");
        }

        /// <summary>
        /// 修改运维资产连接重连次数
        /// </summary>
        /// <param name="req"><see cref="ModifyReconnectionSettingRequest"/></param>
        /// <returns><see cref="ModifyReconnectionSettingResponse"/></returns>
        public ModifyReconnectionSettingResponse ModifyReconnectionSettingSync(ModifyReconnectionSettingRequest req)
        {
            return InternalRequestAsync<ModifyReconnectionSettingResponse>(req, "ModifyReconnectionSetting")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 资源变配
        /// </summary>
        /// <param name="req"><see cref="ModifyResourceRequest"/></param>
        /// <returns><see cref="ModifyResourceResponse"/></returns>
        public Task<ModifyResourceResponse> ModifyResource(ModifyResourceRequest req)
        {
            return InternalRequestAsync<ModifyResourceResponse>(req, "ModifyResource");
        }

        /// <summary>
        /// 资源变配
        /// </summary>
        /// <param name="req"><see cref="ModifyResourceRequest"/></param>
        /// <returns><see cref="ModifyResourceResponse"/></returns>
        public ModifyResourceResponse ModifyResourceSync(ModifyResourceRequest req)
        {
            return InternalRequestAsync<ModifyResourceResponse>(req, "ModifyResource")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改用户信息
        /// </summary>
        /// <param name="req"><see cref="ModifyUserRequest"/></param>
        /// <returns><see cref="ModifyUserResponse"/></returns>
        public Task<ModifyUserResponse> ModifyUser(ModifyUserRequest req)
        {
            return InternalRequestAsync<ModifyUserResponse>(req, "ModifyUser");
        }

        /// <summary>
        /// 修改用户信息
        /// </summary>
        /// <param name="req"><see cref="ModifyUserRequest"/></param>
        /// <returns><see cref="ModifyUserResponse"/></returns>
        public ModifyUserResponse ModifyUserSync(ModifyUserRequest req)
        {
            return InternalRequestAsync<ModifyUserResponse>(req, "ModifyUser")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改用户目录信息
        /// </summary>
        /// <param name="req"><see cref="ModifyUserDirectoryRequest"/></param>
        /// <returns><see cref="ModifyUserDirectoryResponse"/></returns>
        public Task<ModifyUserDirectoryResponse> ModifyUserDirectory(ModifyUserDirectoryRequest req)
        {
            return InternalRequestAsync<ModifyUserDirectoryResponse>(req, "ModifyUserDirectory");
        }

        /// <summary>
        /// 修改用户目录信息
        /// </summary>
        /// <param name="req"><see cref="ModifyUserDirectoryRequest"/></param>
        /// <returns><see cref="ModifyUserDirectoryResponse"/></returns>
        public ModifyUserDirectoryResponse ModifyUserDirectorySync(ModifyUserDirectoryRequest req)
        {
            return InternalRequestAsync<ModifyUserDirectoryResponse>(req, "ModifyUserDirectory")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改用户组
        /// </summary>
        /// <param name="req"><see cref="ModifyUserGroupRequest"/></param>
        /// <returns><see cref="ModifyUserGroupResponse"/></returns>
        public Task<ModifyUserGroupResponse> ModifyUserGroup(ModifyUserGroupRequest req)
        {
            return InternalRequestAsync<ModifyUserGroupResponse>(req, "ModifyUserGroup");
        }

        /// <summary>
        /// 修改用户组
        /// </summary>
        /// <param name="req"><see cref="ModifyUserGroupRequest"/></param>
        /// <returns><see cref="ModifyUserGroupResponse"/></returns>
        public ModifyUserGroupResponse ModifyUserGroupSync(ModifyUserGroupRequest req)
        {
            return InternalRequestAsync<ModifyUserGroupResponse>(req, "ModifyUserGroup")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 会话回放
        /// </summary>
        /// <param name="req"><see cref="ReplaySessionRequest"/></param>
        /// <returns><see cref="ReplaySessionResponse"/></returns>
        public Task<ReplaySessionResponse> ReplaySession(ReplaySessionRequest req)
        {
            return InternalRequestAsync<ReplaySessionResponse>(req, "ReplaySession");
        }

        /// <summary>
        /// 会话回放
        /// </summary>
        /// <param name="req"><see cref="ReplaySessionRequest"/></param>
        /// <returns><see cref="ReplaySessionResponse"/></returns>
        public ReplaySessionResponse ReplaySessionSync(ReplaySessionRequest req)
        {
            return InternalRequestAsync<ReplaySessionResponse>(req, "ReplaySession")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 清除设备账号绑定密码
        /// </summary>
        /// <param name="req"><see cref="ResetDeviceAccountPasswordRequest"/></param>
        /// <returns><see cref="ResetDeviceAccountPasswordResponse"/></returns>
        public Task<ResetDeviceAccountPasswordResponse> ResetDeviceAccountPassword(ResetDeviceAccountPasswordRequest req)
        {
            return InternalRequestAsync<ResetDeviceAccountPasswordResponse>(req, "ResetDeviceAccountPassword");
        }

        /// <summary>
        /// 清除设备账号绑定密码
        /// </summary>
        /// <param name="req"><see cref="ResetDeviceAccountPasswordRequest"/></param>
        /// <returns><see cref="ResetDeviceAccountPasswordResponse"/></returns>
        public ResetDeviceAccountPasswordResponse ResetDeviceAccountPasswordSync(ResetDeviceAccountPasswordRequest req)
        {
            return InternalRequestAsync<ResetDeviceAccountPasswordResponse>(req, "ResetDeviceAccountPassword")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 清除设备账号绑定的密钥
        /// </summary>
        /// <param name="req"><see cref="ResetDeviceAccountPrivateKeyRequest"/></param>
        /// <returns><see cref="ResetDeviceAccountPrivateKeyResponse"/></returns>
        public Task<ResetDeviceAccountPrivateKeyResponse> ResetDeviceAccountPrivateKey(ResetDeviceAccountPrivateKeyRequest req)
        {
            return InternalRequestAsync<ResetDeviceAccountPrivateKeyResponse>(req, "ResetDeviceAccountPrivateKey");
        }

        /// <summary>
        /// 清除设备账号绑定的密钥
        /// </summary>
        /// <param name="req"><see cref="ResetDeviceAccountPrivateKeyRequest"/></param>
        /// <returns><see cref="ResetDeviceAccountPrivateKeyResponse"/></returns>
        public ResetDeviceAccountPrivateKeyResponse ResetDeviceAccountPrivateKeySync(ResetDeviceAccountPrivateKeyRequest req)
        {
            return InternalRequestAsync<ResetDeviceAccountPrivateKeyResponse>(req, "ResetDeviceAccountPrivateKey")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 重置用户
        /// </summary>
        /// <param name="req"><see cref="ResetUserRequest"/></param>
        /// <returns><see cref="ResetUserResponse"/></returns>
        public Task<ResetUserResponse> ResetUser(ResetUserRequest req)
        {
            return InternalRequestAsync<ResetUserResponse>(req, "ResetUser");
        }

        /// <summary>
        /// 重置用户
        /// </summary>
        /// <param name="req"><see cref="ResetUserRequest"/></param>
        /// <returns><see cref="ResetUserResponse"/></returns>
        public ResetUserResponse ResetUserSync(ResetUserRequest req)
        {
            return InternalRequestAsync<ResetUserResponse>(req, "ResetUser")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 执行改密任务
        /// </summary>
        /// <param name="req"><see cref="RunChangePwdTaskRequest"/></param>
        /// <returns><see cref="RunChangePwdTaskResponse"/></returns>
        public Task<RunChangePwdTaskResponse> RunChangePwdTask(RunChangePwdTaskRequest req)
        {
            return InternalRequestAsync<RunChangePwdTaskResponse>(req, "RunChangePwdTask");
        }

        /// <summary>
        /// 执行改密任务
        /// </summary>
        /// <param name="req"><see cref="RunChangePwdTaskRequest"/></param>
        /// <returns><see cref="RunChangePwdTaskResponse"/></returns>
        public RunChangePwdTaskResponse RunChangePwdTaskSync(RunChangePwdTaskRequest req)
        {
            return InternalRequestAsync<RunChangePwdTaskResponse>(req, "RunChangePwdTask")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 执行运维任务
        /// </summary>
        /// <param name="req"><see cref="RunOperationTaskRequest"/></param>
        /// <returns><see cref="RunOperationTaskResponse"/></returns>
        public Task<RunOperationTaskResponse> RunOperationTask(RunOperationTaskRequest req)
        {
            return InternalRequestAsync<RunOperationTaskResponse>(req, "RunOperationTask");
        }

        /// <summary>
        /// 执行运维任务
        /// </summary>
        /// <param name="req"><see cref="RunOperationTaskRequest"/></param>
        /// <returns><see cref="RunOperationTaskResponse"/></returns>
        public RunOperationTaskResponse RunOperationTaskSync(RunOperationTaskRequest req)
        {
            return InternalRequestAsync<RunOperationTaskResponse>(req, "RunOperationTask")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 搜索审计日志
        /// </summary>
        /// <param name="req"><see cref="SearchAuditLogRequest"/></param>
        /// <returns><see cref="SearchAuditLogResponse"/></returns>
        public Task<SearchAuditLogResponse> SearchAuditLog(SearchAuditLogRequest req)
        {
            return InternalRequestAsync<SearchAuditLogResponse>(req, "SearchAuditLog");
        }

        /// <summary>
        /// 搜索审计日志
        /// </summary>
        /// <param name="req"><see cref="SearchAuditLogRequest"/></param>
        /// <returns><see cref="SearchAuditLogResponse"/></returns>
        public SearchAuditLogResponse SearchAuditLogSync(SearchAuditLogRequest req)
        {
            return InternalRequestAsync<SearchAuditLogResponse>(req, "SearchAuditLog")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 命令执行检索
        /// </summary>
        /// <param name="req"><see cref="SearchCommandRequest"/></param>
        /// <returns><see cref="SearchCommandResponse"/></returns>
        public Task<SearchCommandResponse> SearchCommand(SearchCommandRequest req)
        {
            return InternalRequestAsync<SearchCommandResponse>(req, "SearchCommand");
        }

        /// <summary>
        /// 命令执行检索
        /// </summary>
        /// <param name="req"><see cref="SearchCommandRequest"/></param>
        /// <returns><see cref="SearchCommandResponse"/></returns>
        public SearchCommandResponse SearchCommandSync(SearchCommandRequest req)
        {
            return InternalRequestAsync<SearchCommandResponse>(req, "SearchCommand")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 根据会话Id搜索Command
        /// </summary>
        /// <param name="req"><see cref="SearchCommandBySidRequest"/></param>
        /// <returns><see cref="SearchCommandBySidResponse"/></returns>
        public Task<SearchCommandBySidResponse> SearchCommandBySid(SearchCommandBySidRequest req)
        {
            return InternalRequestAsync<SearchCommandBySidResponse>(req, "SearchCommandBySid");
        }

        /// <summary>
        /// 根据会话Id搜索Command
        /// </summary>
        /// <param name="req"><see cref="SearchCommandBySidRequest"/></param>
        /// <returns><see cref="SearchCommandBySidResponse"/></returns>
        public SearchCommandBySidResponse SearchCommandBySidSync(SearchCommandBySidRequest req)
        {
            return InternalRequestAsync<SearchCommandBySidResponse>(req, "SearchCommandBySid")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 文件传输检索
        /// </summary>
        /// <param name="req"><see cref="SearchFileRequest"/></param>
        /// <returns><see cref="SearchFileResponse"/></returns>
        public Task<SearchFileResponse> SearchFile(SearchFileRequest req)
        {
            return InternalRequestAsync<SearchFileResponse>(req, "SearchFile");
        }

        /// <summary>
        /// 文件传输检索
        /// </summary>
        /// <param name="req"><see cref="SearchFileRequest"/></param>
        /// <returns><see cref="SearchFileResponse"/></returns>
        public SearchFileResponse SearchFileSync(SearchFileRequest req)
        {
            return InternalRequestAsync<SearchFileResponse>(req, "SearchFile")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 搜索文件传输会话下文件操作列表
        /// </summary>
        /// <param name="req"><see cref="SearchFileBySidRequest"/></param>
        /// <returns><see cref="SearchFileBySidResponse"/></returns>
        public Task<SearchFileBySidResponse> SearchFileBySid(SearchFileBySidRequest req)
        {
            return InternalRequestAsync<SearchFileBySidResponse>(req, "SearchFileBySid");
        }

        /// <summary>
        /// 搜索文件传输会话下文件操作列表
        /// </summary>
        /// <param name="req"><see cref="SearchFileBySidRequest"/></param>
        /// <returns><see cref="SearchFileBySidResponse"/></returns>
        public SearchFileBySidResponse SearchFileBySidSync(SearchFileBySidRequest req)
        {
            return InternalRequestAsync<SearchFileBySidResponse>(req, "SearchFileBySid")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 搜索会话
        /// </summary>
        /// <param name="req"><see cref="SearchSessionRequest"/></param>
        /// <returns><see cref="SearchSessionResponse"/></returns>
        public Task<SearchSessionResponse> SearchSession(SearchSessionRequest req)
        {
            return InternalRequestAsync<SearchSessionResponse>(req, "SearchSession");
        }

        /// <summary>
        /// 搜索会话
        /// </summary>
        /// <param name="req"><see cref="SearchSessionRequest"/></param>
        /// <returns><see cref="SearchSessionResponse"/></returns>
        public SearchSessionResponse SearchSessionSync(SearchSessionRequest req)
        {
            return InternalRequestAsync<SearchSessionResponse>(req, "SearchSession")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 命令检索
        /// </summary>
        /// <param name="req"><see cref="SearchSessionCommandRequest"/></param>
        /// <returns><see cref="SearchSessionCommandResponse"/></returns>
        public Task<SearchSessionCommandResponse> SearchSessionCommand(SearchSessionCommandRequest req)
        {
            return InternalRequestAsync<SearchSessionCommandResponse>(req, "SearchSessionCommand");
        }

        /// <summary>
        /// 命令检索
        /// </summary>
        /// <param name="req"><see cref="SearchSessionCommandRequest"/></param>
        /// <returns><see cref="SearchSessionCommandResponse"/></returns>
        public SearchSessionCommandResponse SearchSessionCommandSync(SearchSessionCommandRequest req)
        {
            return InternalRequestAsync<SearchSessionCommandResponse>(req, "SearchSessionCommand")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询运维子任务执行结果
        /// </summary>
        /// <param name="req"><see cref="SearchSubtaskResultByIdRequest"/></param>
        /// <returns><see cref="SearchSubtaskResultByIdResponse"/></returns>
        public Task<SearchSubtaskResultByIdResponse> SearchSubtaskResultById(SearchSubtaskResultByIdRequest req)
        {
            return InternalRequestAsync<SearchSubtaskResultByIdResponse>(req, "SearchSubtaskResultById");
        }

        /// <summary>
        /// 查询运维子任务执行结果
        /// </summary>
        /// <param name="req"><see cref="SearchSubtaskResultByIdRequest"/></param>
        /// <returns><see cref="SearchSubtaskResultByIdResponse"/></returns>
        public SearchSubtaskResultByIdResponse SearchSubtaskResultByIdSync(SearchSubtaskResultByIdRequest req)
        {
            return InternalRequestAsync<SearchSubtaskResultByIdResponse>(req, "SearchSubtaskResultById")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 搜索运维任务执行结果
        /// </summary>
        /// <param name="req"><see cref="SearchTaskResultRequest"/></param>
        /// <returns><see cref="SearchTaskResultResponse"/></returns>
        public Task<SearchTaskResultResponse> SearchTaskResult(SearchTaskResultRequest req)
        {
            return InternalRequestAsync<SearchTaskResultResponse>(req, "SearchTaskResult");
        }

        /// <summary>
        /// 搜索运维任务执行结果
        /// </summary>
        /// <param name="req"><see cref="SearchTaskResultRequest"/></param>
        /// <returns><see cref="SearchTaskResultResponse"/></returns>
        public SearchTaskResultResponse SearchTaskResultSync(SearchTaskResultRequest req)
        {
            return InternalRequestAsync<SearchTaskResultResponse>(req, "SearchTaskResult")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 设置LDAP 立即同步标记
        /// </summary>
        /// <param name="req"><see cref="SetLDAPSyncFlagRequest"/></param>
        /// <returns><see cref="SetLDAPSyncFlagResponse"/></returns>
        public Task<SetLDAPSyncFlagResponse> SetLDAPSyncFlag(SetLDAPSyncFlagRequest req)
        {
            return InternalRequestAsync<SetLDAPSyncFlagResponse>(req, "SetLDAPSyncFlag");
        }

        /// <summary>
        /// 设置LDAP 立即同步标记
        /// </summary>
        /// <param name="req"><see cref="SetLDAPSyncFlagRequest"/></param>
        /// <returns><see cref="SetLDAPSyncFlagResponse"/></returns>
        public SetLDAPSyncFlagResponse SetLDAPSyncFlagSync(SetLDAPSyncFlagRequest req)
        {
            return InternalRequestAsync<SetLDAPSyncFlagResponse>(req, "SetLDAPSyncFlag")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 同步资产到IOA
        /// </summary>
        /// <param name="req"><see cref="SyncDevicesToIOARequest"/></param>
        /// <returns><see cref="SyncDevicesToIOAResponse"/></returns>
        public Task<SyncDevicesToIOAResponse> SyncDevicesToIOA(SyncDevicesToIOARequest req)
        {
            return InternalRequestAsync<SyncDevicesToIOAResponse>(req, "SyncDevicesToIOA");
        }

        /// <summary>
        /// 同步资产到IOA
        /// </summary>
        /// <param name="req"><see cref="SyncDevicesToIOARequest"/></param>
        /// <returns><see cref="SyncDevicesToIOAResponse"/></returns>
        public SyncDevicesToIOAResponse SyncDevicesToIOASync(SyncDevicesToIOARequest req)
        {
            return InternalRequestAsync<SyncDevicesToIOAResponse>(req, "SyncDevicesToIOA")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 同步堡垒机本地用户到IOA
        /// </summary>
        /// <param name="req"><see cref="SyncUserToIOARequest"/></param>
        /// <returns><see cref="SyncUserToIOAResponse"/></returns>
        public Task<SyncUserToIOAResponse> SyncUserToIOA(SyncUserToIOARequest req)
        {
            return InternalRequestAsync<SyncUserToIOAResponse>(req, "SyncUserToIOA");
        }

        /// <summary>
        /// 同步堡垒机本地用户到IOA
        /// </summary>
        /// <param name="req"><see cref="SyncUserToIOARequest"/></param>
        /// <returns><see cref="SyncUserToIOAResponse"/></returns>
        public SyncUserToIOAResponse SyncUserToIOASync(SyncUserToIOARequest req)
        {
            return InternalRequestAsync<SyncUserToIOAResponse>(req, "SyncUserToIOA")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 解锁用户
        /// </summary>
        /// <param name="req"><see cref="UnlockUserRequest"/></param>
        /// <returns><see cref="UnlockUserResponse"/></returns>
        public Task<UnlockUserResponse> UnlockUser(UnlockUserRequest req)
        {
            return InternalRequestAsync<UnlockUserResponse>(req, "UnlockUser");
        }

        /// <summary>
        /// 解锁用户
        /// </summary>
        /// <param name="req"><see cref="UnlockUserRequest"/></param>
        /// <returns><see cref="UnlockUserResponse"/></returns>
        public UnlockUserResponse UnlockUserSync(UnlockUserRequest req)
        {
            return InternalRequestAsync<UnlockUserResponse>(req, "UnlockUser")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

    }
}
