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

namespace TencentCloud.Bi.V20220105
{

   using System.Threading.Tasks;
   using TencentCloud.Bi.V20220105.Models;

   public class BiClient : TencentCloud.Common.AbstractClient{

       private const string endpoint = "bi.tencentcloudapi.com";
       private const string version = "2022-01-05";
       private const string sdkVersion = "SDK_NET_3.0.1551";

        /// <summary>
        /// Client constructor.
        /// </summary>
        /// <param name="credential">Credentials.</param>
        /// <param name="region">Region name, such as "ap-guangzhou".</param>
        public BiClient(TencentCloud.Common.Credential credential, string region)
            : this(credential, region, new TencentCloud.Common.Profile.ClientProfile { Language = TencentCloud.Common.Profile.Language.ZH_CN })
        {

        }

        /// <summary>
        /// Client Constructor.
        /// </summary>
        /// <param name="credential">Credentials.</param>
        /// <param name="region">Region name, such as "ap-guangzhou".</param>
        /// <param name="profile">Client profiles.</param>
        public BiClient(TencentCloud.Common.Credential credential, string region, TencentCloud.Common.Profile.ClientProfile profile)
            : base(endpoint, version, credential, region, profile)
        {
            SdkVersion = sdkVersion;
        }

        /// <summary>
        /// 申请延长Token可用时间接口-强鉴权
        /// </summary>
        /// <param name="req"><see cref="ApplyEmbedIntervalRequest"/></param>
        /// <returns><see cref="ApplyEmbedIntervalResponse"/></returns>
        public Task<ApplyEmbedIntervalResponse> ApplyEmbedInterval(ApplyEmbedIntervalRequest req)
        {
            return InternalRequestAsync<ApplyEmbedIntervalResponse>(req, "ApplyEmbedInterval");
        }

        /// <summary>
        /// 申请延长Token可用时间接口-强鉴权
        /// </summary>
        /// <param name="req"><see cref="ApplyEmbedIntervalRequest"/></param>
        /// <returns><see cref="ApplyEmbedIntervalResponse"/></returns>
        public ApplyEmbedIntervalResponse ApplyEmbedIntervalSync(ApplyEmbedIntervalRequest req)
        {
            return InternalRequestAsync<ApplyEmbedIntervalResponse>(req, "ApplyEmbedInterval")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 强鉴权token 清理，只有企业管理员才能调用该接口
        /// </summary>
        /// <param name="req"><see cref="ClearEmbedTokenRequest"/></param>
        /// <returns><see cref="ClearEmbedTokenResponse"/></returns>
        public Task<ClearEmbedTokenResponse> ClearEmbedToken(ClearEmbedTokenRequest req)
        {
            return InternalRequestAsync<ClearEmbedTokenResponse>(req, "ClearEmbedToken");
        }

        /// <summary>
        /// 强鉴权token 清理，只有企业管理员才能调用该接口
        /// </summary>
        /// <param name="req"><see cref="ClearEmbedTokenRequest"/></param>
        /// <returns><see cref="ClearEmbedTokenResponse"/></returns>
        public ClearEmbedTokenResponse ClearEmbedTokenSync(ClearEmbedTokenRequest req)
        {
            return InternalRequestAsync<ClearEmbedTokenResponse>(req, "ClearEmbedToken")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建ApiKey
        /// </summary>
        /// <param name="req"><see cref="CreateAuthApiKeyRequest"/></param>
        /// <returns><see cref="CreateAuthApiKeyResponse"/></returns>
        public Task<CreateAuthApiKeyResponse> CreateAuthApiKey(CreateAuthApiKeyRequest req)
        {
            return InternalRequestAsync<CreateAuthApiKeyResponse>(req, "CreateAuthApiKey");
        }

        /// <summary>
        /// 创建ApiKey
        /// </summary>
        /// <param name="req"><see cref="CreateAuthApiKeyRequest"/></param>
        /// <returns><see cref="CreateAuthApiKeyResponse"/></returns>
        public CreateAuthApiKeyResponse CreateAuthApiKeySync(CreateAuthApiKeyRequest req)
        {
            return InternalRequestAsync<CreateAuthApiKeyResponse>(req, "CreateAuthApiKey")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建企业标签
        /// </summary>
        /// <param name="req"><see cref="CreateCorpTagRequest"/></param>
        /// <returns><see cref="CreateCorpTagResponse"/></returns>
        public Task<CreateCorpTagResponse> CreateCorpTag(CreateCorpTagRequest req)
        {
            return InternalRequestAsync<CreateCorpTagResponse>(req, "CreateCorpTag");
        }

        /// <summary>
        /// 创建企业标签
        /// </summary>
        /// <param name="req"><see cref="CreateCorpTagRequest"/></param>
        /// <returns><see cref="CreateCorpTagResponse"/></returns>
        public CreateCorpTagResponse CreateCorpTagSync(CreateCorpTagRequest req)
        {
            return InternalRequestAsync<CreateCorpTagResponse>(req, "CreateCorpTag")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 添加数据表
        /// </summary>
        /// <param name="req"><see cref="CreateDataTableRequest"/></param>
        /// <returns><see cref="CreateDataTableResponse"/></returns>
        public Task<CreateDataTableResponse> CreateDataTable(CreateDataTableRequest req)
        {
            return InternalRequestAsync<CreateDataTableResponse>(req, "CreateDataTable");
        }

        /// <summary>
        /// 添加数据表
        /// </summary>
        /// <param name="req"><see cref="CreateDataTableRequest"/></param>
        /// <returns><see cref="CreateDataTableResponse"/></returns>
        public CreateDataTableResponse CreateDataTableSync(CreateDataTableRequest req)
        {
            return InternalRequestAsync<CreateDataTableResponse>(req, "CreateDataTable")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建数据源
        /// </summary>
        /// <param name="req"><see cref="CreateDatasourceRequest"/></param>
        /// <returns><see cref="CreateDatasourceResponse"/></returns>
        public Task<CreateDatasourceResponse> CreateDatasource(CreateDatasourceRequest req)
        {
            return InternalRequestAsync<CreateDatasourceResponse>(req, "CreateDatasource");
        }

        /// <summary>
        /// 创建数据源
        /// </summary>
        /// <param name="req"><see cref="CreateDatasourceRequest"/></param>
        /// <returns><see cref="CreateDatasourceResponse"/></returns>
        public CreateDatasourceResponse CreateDatasourceSync(CreateDatasourceRequest req)
        {
            return InternalRequestAsync<CreateDatasourceResponse>(req, "CreateDatasource")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建云数据库
        /// </summary>
        /// <param name="req"><see cref="CreateDatasourceCloudRequest"/></param>
        /// <returns><see cref="CreateDatasourceCloudResponse"/></returns>
        public Task<CreateDatasourceCloudResponse> CreateDatasourceCloud(CreateDatasourceCloudRequest req)
        {
            return InternalRequestAsync<CreateDatasourceCloudResponse>(req, "CreateDatasourceCloud");
        }

        /// <summary>
        /// 创建云数据库
        /// </summary>
        /// <param name="req"><see cref="CreateDatasourceCloudRequest"/></param>
        /// <returns><see cref="CreateDatasourceCloudResponse"/></returns>
        public CreateDatasourceCloudResponse CreateDatasourceCloudSync(CreateDatasourceCloudRequest req)
        {
            return InternalRequestAsync<CreateDatasourceCloudResponse>(req, "CreateDatasourceCloud")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建嵌出报表-强鉴权
        /// </summary>
        /// <param name="req"><see cref="CreateEmbedTokenRequest"/></param>
        /// <returns><see cref="CreateEmbedTokenResponse"/></returns>
        public Task<CreateEmbedTokenResponse> CreateEmbedToken(CreateEmbedTokenRequest req)
        {
            return InternalRequestAsync<CreateEmbedTokenResponse>(req, "CreateEmbedToken");
        }

        /// <summary>
        /// 创建嵌出报表-强鉴权
        /// </summary>
        /// <param name="req"><see cref="CreateEmbedTokenRequest"/></param>
        /// <returns><see cref="CreateEmbedTokenResponse"/></returns>
        public CreateEmbedTokenResponse CreateEmbedTokenSync(CreateEmbedTokenRequest req)
        {
            return InternalRequestAsync<CreateEmbedTokenResponse>(req, "CreateEmbedToken")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建行列权限
        /// </summary>
        /// <param name="req"><see cref="CreatePermissionRanksRequest"/></param>
        /// <returns><see cref="CreatePermissionRanksResponse"/></returns>
        public Task<CreatePermissionRanksResponse> CreatePermissionRanks(CreatePermissionRanksRequest req)
        {
            return InternalRequestAsync<CreatePermissionRanksResponse>(req, "CreatePermissionRanks");
        }

        /// <summary>
        /// 创建行列权限
        /// </summary>
        /// <param name="req"><see cref="CreatePermissionRanksRequest"/></param>
        /// <returns><see cref="CreatePermissionRanksResponse"/></returns>
        public CreatePermissionRanksResponse CreatePermissionRanksSync(CreatePermissionRanksRequest req)
        {
            return InternalRequestAsync<CreatePermissionRanksResponse>(req, "CreatePermissionRanks")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建项目
        /// </summary>
        /// <param name="req"><see cref="CreateProjectRequest"/></param>
        /// <returns><see cref="CreateProjectResponse"/></returns>
        public Task<CreateProjectResponse> CreateProject(CreateProjectRequest req)
        {
            return InternalRequestAsync<CreateProjectResponse>(req, "CreateProject");
        }

        /// <summary>
        /// 创建项目
        /// </summary>
        /// <param name="req"><see cref="CreateProjectRequest"/></param>
        /// <returns><see cref="CreateProjectResponse"/></returns>
        public CreateProjectResponse CreateProjectSync(CreateProjectRequest req)
        {
            return InternalRequestAsync<CreateProjectResponse>(req, "CreateProject")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建标签表
        /// </summary>
        /// <param name="req"><see cref="CreateTagTableRequest"/></param>
        /// <returns><see cref="CreateTagTableResponse"/></returns>
        public Task<CreateTagTableResponse> CreateTagTable(CreateTagTableRequest req)
        {
            return InternalRequestAsync<CreateTagTableResponse>(req, "CreateTagTable");
        }

        /// <summary>
        /// 创建标签表
        /// </summary>
        /// <param name="req"><see cref="CreateTagTableRequest"/></param>
        /// <returns><see cref="CreateTagTableResponse"/></returns>
        public CreateTagTableResponse CreateTagTableSync(CreateTagTableRequest req)
        {
            return InternalRequestAsync<CreateTagTableResponse>(req, "CreateTagTable")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// CreateUserGroup
        /// </summary>
        /// <param name="req"><see cref="CreateUserGroupRequest"/></param>
        /// <returns><see cref="CreateUserGroupResponse"/></returns>
        public Task<CreateUserGroupResponse> CreateUserGroup(CreateUserGroupRequest req)
        {
            return InternalRequestAsync<CreateUserGroupResponse>(req, "CreateUserGroup");
        }

        /// <summary>
        /// CreateUserGroup
        /// </summary>
        /// <param name="req"><see cref="CreateUserGroupRequest"/></param>
        /// <returns><see cref="CreateUserGroupResponse"/></returns>
        public CreateUserGroupResponse CreateUserGroupSync(CreateUserGroupRequest req)
        {
            return InternalRequestAsync<CreateUserGroupResponse>(req, "CreateUserGroup")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// CreateUserGroupMember
        /// </summary>
        /// <param name="req"><see cref="CreateUserGroupMemberRequest"/></param>
        /// <returns><see cref="CreateUserGroupMemberResponse"/></returns>
        public Task<CreateUserGroupMemberResponse> CreateUserGroupMember(CreateUserGroupMemberRequest req)
        {
            return InternalRequestAsync<CreateUserGroupMemberResponse>(req, "CreateUserGroupMember");
        }

        /// <summary>
        /// CreateUserGroupMember
        /// </summary>
        /// <param name="req"><see cref="CreateUserGroupMemberRequest"/></param>
        /// <returns><see cref="CreateUserGroupMemberResponse"/></returns>
        public CreateUserGroupMemberResponse CreateUserGroupMemberSync(CreateUserGroupMemberRequest req)
        {
            return InternalRequestAsync<CreateUserGroupMemberResponse>(req, "CreateUserGroupMember")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建用户角色
        /// </summary>
        /// <param name="req"><see cref="CreateUserRoleRequest"/></param>
        /// <returns><see cref="CreateUserRoleResponse"/></returns>
        public Task<CreateUserRoleResponse> CreateUserRole(CreateUserRoleRequest req)
        {
            return InternalRequestAsync<CreateUserRoleResponse>(req, "CreateUserRole");
        }

        /// <summary>
        /// 创建用户角色
        /// </summary>
        /// <param name="req"><see cref="CreateUserRoleRequest"/></param>
        /// <returns><see cref="CreateUserRoleResponse"/></returns>
        public CreateUserRoleResponse CreateUserRoleSync(CreateUserRoleRequest req)
        {
            return InternalRequestAsync<CreateUserRoleResponse>(req, "CreateUserRole")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 项目内-创建用户角色
        /// </summary>
        /// <param name="req"><see cref="CreateUserRoleProjectRequest"/></param>
        /// <returns><see cref="CreateUserRoleProjectResponse"/></returns>
        public Task<CreateUserRoleProjectResponse> CreateUserRoleProject(CreateUserRoleProjectRequest req)
        {
            return InternalRequestAsync<CreateUserRoleProjectResponse>(req, "CreateUserRoleProject");
        }

        /// <summary>
        /// 项目内-创建用户角色
        /// </summary>
        /// <param name="req"><see cref="CreateUserRoleProjectRequest"/></param>
        /// <returns><see cref="CreateUserRoleProjectResponse"/></returns>
        public CreateUserRoleProjectResponse CreateUserRoleProjectSync(CreateUserRoleProjectRequest req)
        {
            return InternalRequestAsync<CreateUserRoleProjectResponse>(req, "CreateUserRoleProject")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除ApiKey
        /// </summary>
        /// <param name="req"><see cref="DeleteAuthApiKeyRequest"/></param>
        /// <returns><see cref="DeleteAuthApiKeyResponse"/></returns>
        public Task<DeleteAuthApiKeyResponse> DeleteAuthApiKey(DeleteAuthApiKeyRequest req)
        {
            return InternalRequestAsync<DeleteAuthApiKeyResponse>(req, "DeleteAuthApiKey");
        }

        /// <summary>
        /// 删除ApiKey
        /// </summary>
        /// <param name="req"><see cref="DeleteAuthApiKeyRequest"/></param>
        /// <returns><see cref="DeleteAuthApiKeyResponse"/></returns>
        public DeleteAuthApiKeyResponse DeleteAuthApiKeySync(DeleteAuthApiKeyRequest req)
        {
            return InternalRequestAsync<DeleteAuthApiKeyResponse>(req, "DeleteAuthApiKey")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除数据源
        /// </summary>
        /// <param name="req"><see cref="DeleteDatasourceRequest"/></param>
        /// <returns><see cref="DeleteDatasourceResponse"/></returns>
        public Task<DeleteDatasourceResponse> DeleteDatasource(DeleteDatasourceRequest req)
        {
            return InternalRequestAsync<DeleteDatasourceResponse>(req, "DeleteDatasource");
        }

        /// <summary>
        /// 删除数据源
        /// </summary>
        /// <param name="req"><see cref="DeleteDatasourceRequest"/></param>
        /// <returns><see cref="DeleteDatasourceResponse"/></returns>
        public DeleteDatasourceResponse DeleteDatasourceSync(DeleteDatasourceRequest req)
        {
            return InternalRequestAsync<DeleteDatasourceResponse>(req, "DeleteDatasource")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除项目
        /// </summary>
        /// <param name="req"><see cref="DeleteProjectRequest"/></param>
        /// <returns><see cref="DeleteProjectResponse"/></returns>
        public Task<DeleteProjectResponse> DeleteProject(DeleteProjectRequest req)
        {
            return InternalRequestAsync<DeleteProjectResponse>(req, "DeleteProject");
        }

        /// <summary>
        /// 删除项目
        /// </summary>
        /// <param name="req"><see cref="DeleteProjectRequest"/></param>
        /// <returns><see cref="DeleteProjectResponse"/></returns>
        public DeleteProjectResponse DeleteProjectSync(DeleteProjectRequest req)
        {
            return InternalRequestAsync<DeleteProjectResponse>(req, "DeleteProject")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// DeleteUserGroup
        /// </summary>
        /// <param name="req"><see cref="DeleteUserGroupRequest"/></param>
        /// <returns><see cref="DeleteUserGroupResponse"/></returns>
        public Task<DeleteUserGroupResponse> DeleteUserGroup(DeleteUserGroupRequest req)
        {
            return InternalRequestAsync<DeleteUserGroupResponse>(req, "DeleteUserGroup");
        }

        /// <summary>
        /// DeleteUserGroup
        /// </summary>
        /// <param name="req"><see cref="DeleteUserGroupRequest"/></param>
        /// <returns><see cref="DeleteUserGroupResponse"/></returns>
        public DeleteUserGroupResponse DeleteUserGroupSync(DeleteUserGroupRequest req)
        {
            return InternalRequestAsync<DeleteUserGroupResponse>(req, "DeleteUserGroup")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// DeleteUserGroupMember
        /// </summary>
        /// <param name="req"><see cref="DeleteUserGroupMemberRequest"/></param>
        /// <returns><see cref="DeleteUserGroupMemberResponse"/></returns>
        public Task<DeleteUserGroupMemberResponse> DeleteUserGroupMember(DeleteUserGroupMemberRequest req)
        {
            return InternalRequestAsync<DeleteUserGroupMemberResponse>(req, "DeleteUserGroupMember");
        }

        /// <summary>
        /// DeleteUserGroupMember
        /// </summary>
        /// <param name="req"><see cref="DeleteUserGroupMemberRequest"/></param>
        /// <returns><see cref="DeleteUserGroupMemberResponse"/></returns>
        public DeleteUserGroupMemberResponse DeleteUserGroupMemberSync(DeleteUserGroupMemberRequest req)
        {
            return InternalRequestAsync<DeleteUserGroupMemberResponse>(req, "DeleteUserGroupMember")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除用户角色，会删除用户
        /// </summary>
        /// <param name="req"><see cref="DeleteUserRoleRequest"/></param>
        /// <returns><see cref="DeleteUserRoleResponse"/></returns>
        public Task<DeleteUserRoleResponse> DeleteUserRole(DeleteUserRoleRequest req)
        {
            return InternalRequestAsync<DeleteUserRoleResponse>(req, "DeleteUserRole");
        }

        /// <summary>
        /// 删除用户角色，会删除用户
        /// </summary>
        /// <param name="req"><see cref="DeleteUserRoleRequest"/></param>
        /// <returns><see cref="DeleteUserRoleResponse"/></returns>
        public DeleteUserRoleResponse DeleteUserRoleSync(DeleteUserRoleRequest req)
        {
            return InternalRequestAsync<DeleteUserRoleResponse>(req, "DeleteUserRole")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 项目内-删除用户角色
        /// </summary>
        /// <param name="req"><see cref="DeleteUserRoleProjectRequest"/></param>
        /// <returns><see cref="DeleteUserRoleProjectResponse"/></returns>
        public Task<DeleteUserRoleProjectResponse> DeleteUserRoleProject(DeleteUserRoleProjectRequest req)
        {
            return InternalRequestAsync<DeleteUserRoleProjectResponse>(req, "DeleteUserRoleProject");
        }

        /// <summary>
        /// 项目内-删除用户角色
        /// </summary>
        /// <param name="req"><see cref="DeleteUserRoleProjectRequest"/></param>
        /// <returns><see cref="DeleteUserRoleProjectResponse"/></returns>
        public DeleteUserRoleProjectResponse DeleteUserRoleProjectSync(DeleteUserRoleProjectRequest req)
        {
            return InternalRequestAsync<DeleteUserRoleProjectResponse>(req, "DeleteUserRoleProject")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// ApiKey信息
        /// </summary>
        /// <param name="req"><see cref="DescribeAuthApiKeyInfoRequest"/></param>
        /// <returns><see cref="DescribeAuthApiKeyInfoResponse"/></returns>
        public Task<DescribeAuthApiKeyInfoResponse> DescribeAuthApiKeyInfo(DescribeAuthApiKeyInfoRequest req)
        {
            return InternalRequestAsync<DescribeAuthApiKeyInfoResponse>(req, "DescribeAuthApiKeyInfo");
        }

        /// <summary>
        /// ApiKey信息
        /// </summary>
        /// <param name="req"><see cref="DescribeAuthApiKeyInfoRequest"/></param>
        /// <returns><see cref="DescribeAuthApiKeyInfoResponse"/></returns>
        public DescribeAuthApiKeyInfoResponse DescribeAuthApiKeyInfoSync(DescribeAuthApiKeyInfoRequest req)
        {
            return InternalRequestAsync<DescribeAuthApiKeyInfoResponse>(req, "DescribeAuthApiKeyInfo")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// ApiKey列表
        /// </summary>
        /// <param name="req"><see cref="DescribeAuthApiKeyListRequest"/></param>
        /// <returns><see cref="DescribeAuthApiKeyListResponse"/></returns>
        public Task<DescribeAuthApiKeyListResponse> DescribeAuthApiKeyList(DescribeAuthApiKeyListRequest req)
        {
            return InternalRequestAsync<DescribeAuthApiKeyListResponse>(req, "DescribeAuthApiKeyList");
        }

        /// <summary>
        /// ApiKey列表
        /// </summary>
        /// <param name="req"><see cref="DescribeAuthApiKeyListRequest"/></param>
        /// <returns><see cref="DescribeAuthApiKeyListResponse"/></returns>
        public DescribeAuthApiKeyListResponse DescribeAuthApiKeyListSync(DescribeAuthApiKeyListRequest req)
        {
            return InternalRequestAsync<DescribeAuthApiKeyListResponse>(req, "DescribeAuthApiKeyList")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询数据源列表
        /// </summary>
        /// <param name="req"><see cref="DescribeDatasourceListRequest"/></param>
        /// <returns><see cref="DescribeDatasourceListResponse"/></returns>
        public Task<DescribeDatasourceListResponse> DescribeDatasourceList(DescribeDatasourceListRequest req)
        {
            return InternalRequestAsync<DescribeDatasourceListResponse>(req, "DescribeDatasourceList");
        }

        /// <summary>
        /// 查询数据源列表
        /// </summary>
        /// <param name="req"><see cref="DescribeDatasourceListRequest"/></param>
        /// <returns><see cref="DescribeDatasourceListResponse"/></returns>
        public DescribeDatasourceListResponse DescribeDatasourceListSync(DescribeDatasourceListRequest req)
        {
            return InternalRequestAsync<DescribeDatasourceListResponse>(req, "DescribeDatasourceList")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询页面组件信息
        /// </summary>
        /// <param name="req"><see cref="DescribePageWidgetListRequest"/></param>
        /// <returns><see cref="DescribePageWidgetListResponse"/></returns>
        public Task<DescribePageWidgetListResponse> DescribePageWidgetList(DescribePageWidgetListRequest req)
        {
            return InternalRequestAsync<DescribePageWidgetListResponse>(req, "DescribePageWidgetList");
        }

        /// <summary>
        /// 查询页面组件信息
        /// </summary>
        /// <param name="req"><see cref="DescribePageWidgetListRequest"/></param>
        /// <returns><see cref="DescribePageWidgetListResponse"/></returns>
        public DescribePageWidgetListResponse DescribePageWidgetListSync(DescribePageWidgetListRequest req)
        {
            return InternalRequestAsync<DescribePageWidgetListResponse>(req, "DescribePageWidgetList")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 根据角色或标签查询行列权限配置
        /// </summary>
        /// <param name="req"><see cref="DescribePermissionRanksInfoRequest"/></param>
        /// <returns><see cref="DescribePermissionRanksInfoResponse"/></returns>
        public Task<DescribePermissionRanksInfoResponse> DescribePermissionRanksInfo(DescribePermissionRanksInfoRequest req)
        {
            return InternalRequestAsync<DescribePermissionRanksInfoResponse>(req, "DescribePermissionRanksInfo");
        }

        /// <summary>
        /// 根据角色或标签查询行列权限配置
        /// </summary>
        /// <param name="req"><see cref="DescribePermissionRanksInfoRequest"/></param>
        /// <returns><see cref="DescribePermissionRanksInfoResponse"/></returns>
        public DescribePermissionRanksInfoResponse DescribePermissionRanksInfoSync(DescribePermissionRanksInfoRequest req)
        {
            return InternalRequestAsync<DescribePermissionRanksInfoResponse>(req, "DescribePermissionRanksInfo")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 行列权限项目内角色列表接口1
        /// </summary>
        /// <param name="req"><see cref="DescribePermissionRoleInfoRequest"/></param>
        /// <returns><see cref="DescribePermissionRoleInfoResponse"/></returns>
        public Task<DescribePermissionRoleInfoResponse> DescribePermissionRoleInfo(DescribePermissionRoleInfoRequest req)
        {
            return InternalRequestAsync<DescribePermissionRoleInfoResponse>(req, "DescribePermissionRoleInfo");
        }

        /// <summary>
        /// 行列权限项目内角色列表接口1
        /// </summary>
        /// <param name="req"><see cref="DescribePermissionRoleInfoRequest"/></param>
        /// <returns><see cref="DescribePermissionRoleInfoResponse"/></returns>
        public DescribePermissionRoleInfoResponse DescribePermissionRoleInfoSync(DescribePermissionRoleInfoRequest req)
        {
            return InternalRequestAsync<DescribePermissionRoleInfoResponse>(req, "DescribePermissionRoleInfo")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询行列权限初始状态1
        /// </summary>
        /// <param name="req"><see cref="DescribePermissionStatusInfoRequest"/></param>
        /// <returns><see cref="DescribePermissionStatusInfoResponse"/></returns>
        public Task<DescribePermissionStatusInfoResponse> DescribePermissionStatusInfo(DescribePermissionStatusInfoRequest req)
        {
            return InternalRequestAsync<DescribePermissionStatusInfoResponse>(req, "DescribePermissionStatusInfo");
        }

        /// <summary>
        /// 查询行列权限初始状态1
        /// </summary>
        /// <param name="req"><see cref="DescribePermissionStatusInfoRequest"/></param>
        /// <returns><see cref="DescribePermissionStatusInfoResponse"/></returns>
        public DescribePermissionStatusInfoResponse DescribePermissionStatusInfoSync(DescribePermissionStatusInfoRequest req)
        {
            return InternalRequestAsync<DescribePermissionStatusInfoResponse>(req, "DescribePermissionStatusInfo")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 项目详情接口
        /// </summary>
        /// <param name="req"><see cref="DescribeProjectInfoRequest"/></param>
        /// <returns><see cref="DescribeProjectInfoResponse"/></returns>
        public Task<DescribeProjectInfoResponse> DescribeProjectInfo(DescribeProjectInfoRequest req)
        {
            return InternalRequestAsync<DescribeProjectInfoResponse>(req, "DescribeProjectInfo");
        }

        /// <summary>
        /// 项目详情接口
        /// </summary>
        /// <param name="req"><see cref="DescribeProjectInfoRequest"/></param>
        /// <returns><see cref="DescribeProjectInfoResponse"/></returns>
        public DescribeProjectInfoResponse DescribeProjectInfoSync(DescribeProjectInfoRequest req)
        {
            return InternalRequestAsync<DescribeProjectInfoResponse>(req, "DescribeProjectInfo")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 项目信息
        /// </summary>
        /// <param name="req"><see cref="DescribeProjectListRequest"/></param>
        /// <returns><see cref="DescribeProjectListResponse"/></returns>
        public Task<DescribeProjectListResponse> DescribeProjectList(DescribeProjectListRequest req)
        {
            return InternalRequestAsync<DescribeProjectListResponse>(req, "DescribeProjectList");
        }

        /// <summary>
        /// 项目信息
        /// </summary>
        /// <param name="req"><see cref="DescribeProjectListRequest"/></param>
        /// <returns><see cref="DescribeProjectListResponse"/></returns>
        public DescribeProjectListResponse DescribeProjectListSync(DescribeProjectListRequest req)
        {
            return InternalRequestAsync<DescribeProjectListResponse>(req, "DescribeProjectList")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 用户组资源权限查询接口
        /// </summary>
        /// <param name="req"><see cref="DescribeResourceUserGroupPageListRequest"/></param>
        /// <returns><see cref="DescribeResourceUserGroupPageListResponse"/></returns>
        public Task<DescribeResourceUserGroupPageListResponse> DescribeResourceUserGroupPageList(DescribeResourceUserGroupPageListRequest req)
        {
            return InternalRequestAsync<DescribeResourceUserGroupPageListResponse>(req, "DescribeResourceUserGroupPageList");
        }

        /// <summary>
        /// 用户组资源权限查询接口
        /// </summary>
        /// <param name="req"><see cref="DescribeResourceUserGroupPageListRequest"/></param>
        /// <returns><see cref="DescribeResourceUserGroupPageListResponse"/></returns>
        public DescribeResourceUserGroupPageListResponse DescribeResourceUserGroupPageListSync(DescribeResourceUserGroupPageListRequest req)
        {
            return InternalRequestAsync<DescribeResourceUserGroupPageListResponse>(req, "DescribeResourceUserGroupPageList")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 原始数据表字段接口信息
        /// </summary>
        /// <param name="req"><see cref="DescribeSourceFieldListRequest"/></param>
        /// <returns><see cref="DescribeSourceFieldListResponse"/></returns>
        public Task<DescribeSourceFieldListResponse> DescribeSourceFieldList(DescribeSourceFieldListRequest req)
        {
            return InternalRequestAsync<DescribeSourceFieldListResponse>(req, "DescribeSourceFieldList");
        }

        /// <summary>
        /// 原始数据表字段接口信息
        /// </summary>
        /// <param name="req"><see cref="DescribeSourceFieldListRequest"/></param>
        /// <returns><see cref="DescribeSourceFieldListResponse"/></returns>
        public DescribeSourceFieldListResponse DescribeSourceFieldListSync(DescribeSourceFieldListRequest req)
        {
            return InternalRequestAsync<DescribeSourceFieldListResponse>(req, "DescribeSourceFieldList")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// DescribeUserGroupInfo
        /// </summary>
        /// <param name="req"><see cref="DescribeUserGroupInfoRequest"/></param>
        /// <returns><see cref="DescribeUserGroupInfoResponse"/></returns>
        public Task<DescribeUserGroupInfoResponse> DescribeUserGroupInfo(DescribeUserGroupInfoRequest req)
        {
            return InternalRequestAsync<DescribeUserGroupInfoResponse>(req, "DescribeUserGroupInfo");
        }

        /// <summary>
        /// DescribeUserGroupInfo
        /// </summary>
        /// <param name="req"><see cref="DescribeUserGroupInfoRequest"/></param>
        /// <returns><see cref="DescribeUserGroupInfoResponse"/></returns>
        public DescribeUserGroupInfoResponse DescribeUserGroupInfoSync(DescribeUserGroupInfoRequest req)
        {
            return InternalRequestAsync<DescribeUserGroupInfoResponse>(req, "DescribeUserGroupInfo")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// DescribeUserGroupMemberList
        /// </summary>
        /// <param name="req"><see cref="DescribeUserGroupMemberListRequest"/></param>
        /// <returns><see cref="DescribeUserGroupMemberListResponse"/></returns>
        public Task<DescribeUserGroupMemberListResponse> DescribeUserGroupMemberList(DescribeUserGroupMemberListRequest req)
        {
            return InternalRequestAsync<DescribeUserGroupMemberListResponse>(req, "DescribeUserGroupMemberList");
        }

        /// <summary>
        /// DescribeUserGroupMemberList
        /// </summary>
        /// <param name="req"><see cref="DescribeUserGroupMemberListRequest"/></param>
        /// <returns><see cref="DescribeUserGroupMemberListResponse"/></returns>
        public DescribeUserGroupMemberListResponse DescribeUserGroupMemberListSync(DescribeUserGroupMemberListRequest req)
        {
            return InternalRequestAsync<DescribeUserGroupMemberListResponse>(req, "DescribeUserGroupMemberList")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 用户组数查询接口
        /// </summary>
        /// <param name="req"><see cref="DescribeUserGroupTreeListRequest"/></param>
        /// <returns><see cref="DescribeUserGroupTreeListResponse"/></returns>
        public Task<DescribeUserGroupTreeListResponse> DescribeUserGroupTreeList(DescribeUserGroupTreeListRequest req)
        {
            return InternalRequestAsync<DescribeUserGroupTreeListResponse>(req, "DescribeUserGroupTreeList");
        }

        /// <summary>
        /// 用户组数查询接口
        /// </summary>
        /// <param name="req"><see cref="DescribeUserGroupTreeListRequest"/></param>
        /// <returns><see cref="DescribeUserGroupTreeListResponse"/></returns>
        public DescribeUserGroupTreeListResponse DescribeUserGroupTreeListSync(DescribeUserGroupTreeListRequest req)
        {
            return InternalRequestAsync<DescribeUserGroupTreeListResponse>(req, "DescribeUserGroupTreeList")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 项目内-用户接口
        /// </summary>
        /// <param name="req"><see cref="DescribeUserProjectListRequest"/></param>
        /// <returns><see cref="DescribeUserProjectListResponse"/></returns>
        public Task<DescribeUserProjectListResponse> DescribeUserProjectList(DescribeUserProjectListRequest req)
        {
            return InternalRequestAsync<DescribeUserProjectListResponse>(req, "DescribeUserProjectList");
        }

        /// <summary>
        /// 项目内-用户接口
        /// </summary>
        /// <param name="req"><see cref="DescribeUserProjectListRequest"/></param>
        /// <returns><see cref="DescribeUserProjectListResponse"/></returns>
        public DescribeUserProjectListResponse DescribeUserProjectListSync(DescribeUserProjectListRequest req)
        {
            return InternalRequestAsync<DescribeUserProjectListResponse>(req, "DescribeUserProjectList")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 用户角色列表
        /// </summary>
        /// <param name="req"><see cref="DescribeUserRoleListRequest"/></param>
        /// <returns><see cref="DescribeUserRoleListResponse"/></returns>
        public Task<DescribeUserRoleListResponse> DescribeUserRoleList(DescribeUserRoleListRequest req)
        {
            return InternalRequestAsync<DescribeUserRoleListResponse>(req, "DescribeUserRoleList");
        }

        /// <summary>
        /// 用户角色列表
        /// </summary>
        /// <param name="req"><see cref="DescribeUserRoleListRequest"/></param>
        /// <returns><see cref="DescribeUserRoleListResponse"/></returns>
        public DescribeUserRoleListResponse DescribeUserRoleListSync(DescribeUserRoleListRequest req)
        {
            return InternalRequestAsync<DescribeUserRoleListResponse>(req, "DescribeUserRoleList")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 项目内-用户角色列表
        /// </summary>
        /// <param name="req"><see cref="DescribeUserRoleProjectListRequest"/></param>
        /// <returns><see cref="DescribeUserRoleProjectListResponse"/></returns>
        public Task<DescribeUserRoleProjectListResponse> DescribeUserRoleProjectList(DescribeUserRoleProjectListRequest req)
        {
            return InternalRequestAsync<DescribeUserRoleProjectListResponse>(req, "DescribeUserRoleProjectList");
        }

        /// <summary>
        /// 项目内-用户角色列表
        /// </summary>
        /// <param name="req"><see cref="DescribeUserRoleProjectListRequest"/></param>
        /// <returns><see cref="DescribeUserRoleProjectListResponse"/></returns>
        public DescribeUserRoleProjectListResponse DescribeUserRoleProjectListSync(DescribeUserRoleProjectListRequest req)
        {
            return InternalRequestAsync<DescribeUserRoleProjectListResponse>(req, "DescribeUserRoleProjectList")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 编辑企业标签(异步)
        /// </summary>
        /// <param name="req"><see cref="EditCorpTagRequest"/></param>
        /// <returns><see cref="EditCorpTagResponse"/></returns>
        public Task<EditCorpTagResponse> EditCorpTag(EditCorpTagRequest req)
        {
            return InternalRequestAsync<EditCorpTagResponse>(req, "EditCorpTag");
        }

        /// <summary>
        /// 编辑企业标签(异步)
        /// </summary>
        /// <param name="req"><see cref="EditCorpTagRequest"/></param>
        /// <returns><see cref="EditCorpTagResponse"/></returns>
        public EditCorpTagResponse EditCorpTagSync(EditCorpTagRequest req)
        {
            return InternalRequestAsync<EditCorpTagResponse>(req, "EditCorpTag")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 页面截图导出
        /// </summary>
        /// <param name="req"><see cref="ExportScreenPageRequest"/></param>
        /// <returns><see cref="ExportScreenPageResponse"/></returns>
        public Task<ExportScreenPageResponse> ExportScreenPage(ExportScreenPageRequest req)
        {
            return InternalRequestAsync<ExportScreenPageResponse>(req, "ExportScreenPage");
        }

        /// <summary>
        /// 页面截图导出
        /// </summary>
        /// <param name="req"><see cref="ExportScreenPageRequest"/></param>
        /// <returns><see cref="ExportScreenPageResponse"/></returns>
        public ExportScreenPageResponse ExportScreenPageSync(ExportScreenPageRequest req)
        {
            return InternalRequestAsync<ExportScreenPageResponse>(req, "ExportScreenPage")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 更新ApiKey
        /// </summary>
        /// <param name="req"><see cref="ModifyAuthApiKeyRequest"/></param>
        /// <returns><see cref="ModifyAuthApiKeyResponse"/></returns>
        public Task<ModifyAuthApiKeyResponse> ModifyAuthApiKey(ModifyAuthApiKeyRequest req)
        {
            return InternalRequestAsync<ModifyAuthApiKeyResponse>(req, "ModifyAuthApiKey");
        }

        /// <summary>
        /// 更新ApiKey
        /// </summary>
        /// <param name="req"><see cref="ModifyAuthApiKeyRequest"/></param>
        /// <returns><see cref="ModifyAuthApiKeyResponse"/></returns>
        public ModifyAuthApiKeyResponse ModifyAuthApiKeySync(ModifyAuthApiKeyRequest req)
        {
            return InternalRequestAsync<ModifyAuthApiKeyResponse>(req, "ModifyAuthApiKey")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 更新数据源
        /// </summary>
        /// <param name="req"><see cref="ModifyDatasourceRequest"/></param>
        /// <returns><see cref="ModifyDatasourceResponse"/></returns>
        public Task<ModifyDatasourceResponse> ModifyDatasource(ModifyDatasourceRequest req)
        {
            return InternalRequestAsync<ModifyDatasourceResponse>(req, "ModifyDatasource");
        }

        /// <summary>
        /// 更新数据源
        /// </summary>
        /// <param name="req"><see cref="ModifyDatasourceRequest"/></param>
        /// <returns><see cref="ModifyDatasourceResponse"/></returns>
        public ModifyDatasourceResponse ModifyDatasourceSync(ModifyDatasourceRequest req)
        {
            return InternalRequestAsync<ModifyDatasourceResponse>(req, "ModifyDatasource")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 更新云数据库
        /// </summary>
        /// <param name="req"><see cref="ModifyDatasourceCloudRequest"/></param>
        /// <returns><see cref="ModifyDatasourceCloudResponse"/></returns>
        public Task<ModifyDatasourceCloudResponse> ModifyDatasourceCloud(ModifyDatasourceCloudRequest req)
        {
            return InternalRequestAsync<ModifyDatasourceCloudResponse>(req, "ModifyDatasourceCloud");
        }

        /// <summary>
        /// 更新云数据库
        /// </summary>
        /// <param name="req"><see cref="ModifyDatasourceCloudRequest"/></param>
        /// <returns><see cref="ModifyDatasourceCloudResponse"/></returns>
        public ModifyDatasourceCloudResponse ModifyDatasourceCloudSync(ModifyDatasourceCloudRequest req)
        {
            return InternalRequestAsync<ModifyDatasourceCloudResponse>(req, "ModifyDatasourceCloud")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改项目信息
        /// </summary>
        /// <param name="req"><see cref="ModifyProjectRequest"/></param>
        /// <returns><see cref="ModifyProjectResponse"/></returns>
        public Task<ModifyProjectResponse> ModifyProject(ModifyProjectRequest req)
        {
            return InternalRequestAsync<ModifyProjectResponse>(req, "ModifyProject");
        }

        /// <summary>
        /// 修改项目信息
        /// </summary>
        /// <param name="req"><see cref="ModifyProjectRequest"/></param>
        /// <returns><see cref="ModifyProjectResponse"/></returns>
        public ModifyProjectResponse ModifyProjectSync(ModifyProjectRequest req)
        {
            return InternalRequestAsync<ModifyProjectResponse>(req, "ModifyProject")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 按用户资源修改
        /// </summary>
        /// <param name="req"><see cref="ModifyResourceUserRequest"/></param>
        /// <returns><see cref="ModifyResourceUserResponse"/></returns>
        public Task<ModifyResourceUserResponse> ModifyResourceUser(ModifyResourceUserRequest req)
        {
            return InternalRequestAsync<ModifyResourceUserResponse>(req, "ModifyResourceUser");
        }

        /// <summary>
        /// 按用户资源修改
        /// </summary>
        /// <param name="req"><see cref="ModifyResourceUserRequest"/></param>
        /// <returns><see cref="ModifyResourceUserResponse"/></returns>
        public ModifyResourceUserResponse ModifyResourceUserSync(ModifyResourceUserRequest req)
        {
            return InternalRequestAsync<ModifyResourceUserResponse>(req, "ModifyResourceUser")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 更新用户组权限
        /// </summary>
        /// <param name="req"><see cref="ModifyResourceUserGroupRequest"/></param>
        /// <returns><see cref="ModifyResourceUserGroupResponse"/></returns>
        public Task<ModifyResourceUserGroupResponse> ModifyResourceUserGroup(ModifyResourceUserGroupRequest req)
        {
            return InternalRequestAsync<ModifyResourceUserGroupResponse>(req, "ModifyResourceUserGroup");
        }

        /// <summary>
        /// 更新用户组权限
        /// </summary>
        /// <param name="req"><see cref="ModifyResourceUserGroupRequest"/></param>
        /// <returns><see cref="ModifyResourceUserGroupResponse"/></returns>
        public ModifyResourceUserGroupResponse ModifyResourceUserGroupSync(ModifyResourceUserGroupRequest req)
        {
            return InternalRequestAsync<ModifyResourceUserGroupResponse>(req, "ModifyResourceUserGroup")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 按资源 - 更新用户组权限
        /// </summary>
        /// <param name="req"><see cref="ModifyResourceUserGroupResourceRequest"/></param>
        /// <returns><see cref="ModifyResourceUserGroupResourceResponse"/></returns>
        public Task<ModifyResourceUserGroupResourceResponse> ModifyResourceUserGroupResource(ModifyResourceUserGroupResourceRequest req)
        {
            return InternalRequestAsync<ModifyResourceUserGroupResourceResponse>(req, "ModifyResourceUserGroupResource");
        }

        /// <summary>
        /// 按资源 - 更新用户组权限
        /// </summary>
        /// <param name="req"><see cref="ModifyResourceUserGroupResourceRequest"/></param>
        /// <returns><see cref="ModifyResourceUserGroupResourceResponse"/></returns>
        public ModifyResourceUserGroupResourceResponse ModifyResourceUserGroupResourceSync(ModifyResourceUserGroupResourceRequest req)
        {
            return InternalRequestAsync<ModifyResourceUserGroupResourceResponse>(req, "ModifyResourceUserGroupResource")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 编辑标签表
        /// </summary>
        /// <param name="req"><see cref="ModifyTagTableRequest"/></param>
        /// <returns><see cref="ModifyTagTableResponse"/></returns>
        public Task<ModifyTagTableResponse> ModifyTagTable(ModifyTagTableRequest req)
        {
            return InternalRequestAsync<ModifyTagTableResponse>(req, "ModifyTagTable");
        }

        /// <summary>
        /// 编辑标签表
        /// </summary>
        /// <param name="req"><see cref="ModifyTagTableRequest"/></param>
        /// <returns><see cref="ModifyTagTableResponse"/></returns>
        public ModifyTagTableResponse ModifyTagTableSync(ModifyTagTableRequest req)
        {
            return InternalRequestAsync<ModifyTagTableResponse>(req, "ModifyTagTable")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改用户角色信息
        /// </summary>
        /// <param name="req"><see cref="ModifyUserDetailInfoRequest"/></param>
        /// <returns><see cref="ModifyUserDetailInfoResponse"/></returns>
        public Task<ModifyUserDetailInfoResponse> ModifyUserDetailInfo(ModifyUserDetailInfoRequest req)
        {
            return InternalRequestAsync<ModifyUserDetailInfoResponse>(req, "ModifyUserDetailInfo");
        }

        /// <summary>
        /// 修改用户角色信息
        /// </summary>
        /// <param name="req"><see cref="ModifyUserDetailInfoRequest"/></param>
        /// <returns><see cref="ModifyUserDetailInfoResponse"/></returns>
        public ModifyUserDetailInfoResponse ModifyUserDetailInfoSync(ModifyUserDetailInfoRequest req)
        {
            return InternalRequestAsync<ModifyUserDetailInfoResponse>(req, "ModifyUserDetailInfo")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// ModifyUserGroup
        /// </summary>
        /// <param name="req"><see cref="ModifyUserGroupRequest"/></param>
        /// <returns><see cref="ModifyUserGroupResponse"/></returns>
        public Task<ModifyUserGroupResponse> ModifyUserGroup(ModifyUserGroupRequest req)
        {
            return InternalRequestAsync<ModifyUserGroupResponse>(req, "ModifyUserGroup");
        }

        /// <summary>
        /// ModifyUserGroup
        /// </summary>
        /// <param name="req"><see cref="ModifyUserGroupRequest"/></param>
        /// <returns><see cref="ModifyUserGroupResponse"/></returns>
        public ModifyUserGroupResponse ModifyUserGroupSync(ModifyUserGroupRequest req)
        {
            return InternalRequestAsync<ModifyUserGroupResponse>(req, "ModifyUserGroup")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改用户角色信息
        /// </summary>
        /// <param name="req"><see cref="ModifyUserRoleRequest"/></param>
        /// <returns><see cref="ModifyUserRoleResponse"/></returns>
        public Task<ModifyUserRoleResponse> ModifyUserRole(ModifyUserRoleRequest req)
        {
            return InternalRequestAsync<ModifyUserRoleResponse>(req, "ModifyUserRole");
        }

        /// <summary>
        /// 修改用户角色信息
        /// </summary>
        /// <param name="req"><see cref="ModifyUserRoleRequest"/></param>
        /// <returns><see cref="ModifyUserRoleResponse"/></returns>
        public ModifyUserRoleResponse ModifyUserRoleSync(ModifyUserRoleRequest req)
        {
            return InternalRequestAsync<ModifyUserRoleResponse>(req, "ModifyUserRole")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 项目-修改用户角色信息
        /// </summary>
        /// <param name="req"><see cref="ModifyUserRoleProjectRequest"/></param>
        /// <returns><see cref="ModifyUserRoleProjectResponse"/></returns>
        public Task<ModifyUserRoleProjectResponse> ModifyUserRoleProject(ModifyUserRoleProjectRequest req)
        {
            return InternalRequestAsync<ModifyUserRoleProjectResponse>(req, "ModifyUserRoleProject");
        }

        /// <summary>
        /// 项目-修改用户角色信息
        /// </summary>
        /// <param name="req"><see cref="ModifyUserRoleProjectRequest"/></param>
        /// <returns><see cref="ModifyUserRoleProjectResponse"/></returns>
        public ModifyUserRoleProjectResponse ModifyUserRoleProjectSync(ModifyUserRoleProjectRequest req)
        {
            return InternalRequestAsync<ModifyUserRoleProjectResponse>(req, "ModifyUserRoleProject")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改用户标签值
        /// </summary>
        /// <param name="req"><see cref="ModifyUserTagRequest"/></param>
        /// <returns><see cref="ModifyUserTagResponse"/></returns>
        public Task<ModifyUserTagResponse> ModifyUserTag(ModifyUserTagRequest req)
        {
            return InternalRequestAsync<ModifyUserTagResponse>(req, "ModifyUserTag");
        }

        /// <summary>
        /// 修改用户标签值
        /// </summary>
        /// <param name="req"><see cref="ModifyUserTagRequest"/></param>
        /// <returns><see cref="ModifyUserTagResponse"/></returns>
        public ModifyUserTagResponse ModifyUserTagSync(ModifyUserTagRequest req)
        {
            return InternalRequestAsync<ModifyUserTagResponse>(req, "ModifyUserTag")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// QueryUserGroupMember
        /// </summary>
        /// <param name="req"><see cref="QueryUserGroupMemberRequest"/></param>
        /// <returns><see cref="QueryUserGroupMemberResponse"/></returns>
        public Task<QueryUserGroupMemberResponse> QueryUserGroupMember(QueryUserGroupMemberRequest req)
        {
            return InternalRequestAsync<QueryUserGroupMemberResponse>(req, "QueryUserGroupMember");
        }

        /// <summary>
        /// QueryUserGroupMember
        /// </summary>
        /// <param name="req"><see cref="QueryUserGroupMemberRequest"/></param>
        /// <returns><see cref="QueryUserGroupMemberResponse"/></returns>
        public QueryUserGroupMemberResponse QueryUserGroupMemberSync(QueryUserGroupMemberRequest req)
        {
            return InternalRequestAsync<QueryUserGroupMemberResponse>(req, "QueryUserGroupMember")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

    }
}
