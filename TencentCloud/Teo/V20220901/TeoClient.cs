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

namespace TencentCloud.Teo.V20220901
{

   using System.Threading.Tasks;
   using TencentCloud.Teo.V20220901.Models;

   public class TeoClient : TencentCloud.Common.AbstractClient{

       private const string endpoint = "teo.tencentcloudapi.com";
       private const string version = "2022-09-01";
       private const string sdkVersion = "SDK_NET_3.0.1561";

        /// <summary>
        /// Client constructor.
        /// </summary>
        /// <param name="credential">Credentials.</param>
        /// <param name="region">Region name, such as "ap-guangzhou".</param>
        public TeoClient(TencentCloud.Common.Credential credential, string region)
            : this(credential, region, new TencentCloud.Common.Profile.ClientProfile { Language = TencentCloud.Common.Profile.Language.ZH_CN })
        {

        }

        /// <summary>
        /// Client Constructor.
        /// </summary>
        /// <param name="credential">Credentials.</param>
        /// <param name="region">Region name, such as "ap-guangzhou".</param>
        /// <param name="profile">Client profiles.</param>
        public TeoClient(TencentCloud.Common.Credential credential, string region, TencentCloud.Common.Profile.ClientProfile profile)
            : base(endpoint, version, credential, region, profile)
        {
            SdkVersion = sdkVersion;
        }

        /// <summary>
        /// 申请免费证书时，如果您需要通过使用 DNS 委派验证或者文件验证进行申请，您可以调用该接口来进行发起证书申请并根据申请方式来获取对应的验证内容。调用接口的顺序如下：
        /// 第一步：调用 ApplyFreeCertificate，指定申请免费证书的校验方式，获取验证内容；
        /// 第二步：为相应域名按照验证内容配置；
        /// 第三步：调用CheckFreeCertificateVerification 验证，验证通过后即完成免费证书申请；
        /// 第四步：调用ModifyHostsCertificate，下发域名证书为使用 EdgeOne 免费证书配置。
        /// 
        /// 申请方式的介绍可参考文档：[免费证书申请说明](https://cloud.tencent.com/document/product/1552/90437) 
        /// 说明：
        /// - 仅 CNAME 接入模式可调用该接口来指定免费证书申请方式。NS/DNSPod 托管接入模式都是使用自动验证来申请免费证书，无需调用该接口。
        /// - 如果您需要切换免费证书验证方式，您可以重新调用本接口通过修改 VerificationMethod 字段来进行变更。
        /// - 同个域名只能申请一本免费证书，在调用本接口后，后台会触发申请免费证书相关任务，您需要在2 天内，完成域名验证信息的相关配置，然后完成证书验证。
        /// </summary>
        /// <param name="req"><see cref="ApplyFreeCertificateRequest"/></param>
        /// <returns><see cref="ApplyFreeCertificateResponse"/></returns>
        public Task<ApplyFreeCertificateResponse> ApplyFreeCertificate(ApplyFreeCertificateRequest req)
        {
            return InternalRequestAsync<ApplyFreeCertificateResponse>(req, "ApplyFreeCertificate");
        }

        /// <summary>
        /// 申请免费证书时，如果您需要通过使用 DNS 委派验证或者文件验证进行申请，您可以调用该接口来进行发起证书申请并根据申请方式来获取对应的验证内容。调用接口的顺序如下：
        /// 第一步：调用 ApplyFreeCertificate，指定申请免费证书的校验方式，获取验证内容；
        /// 第二步：为相应域名按照验证内容配置；
        /// 第三步：调用CheckFreeCertificateVerification 验证，验证通过后即完成免费证书申请；
        /// 第四步：调用ModifyHostsCertificate，下发域名证书为使用 EdgeOne 免费证书配置。
        /// 
        /// 申请方式的介绍可参考文档：[免费证书申请说明](https://cloud.tencent.com/document/product/1552/90437) 
        /// 说明：
        /// - 仅 CNAME 接入模式可调用该接口来指定免费证书申请方式。NS/DNSPod 托管接入模式都是使用自动验证来申请免费证书，无需调用该接口。
        /// - 如果您需要切换免费证书验证方式，您可以重新调用本接口通过修改 VerificationMethod 字段来进行变更。
        /// - 同个域名只能申请一本免费证书，在调用本接口后，后台会触发申请免费证书相关任务，您需要在2 天内，完成域名验证信息的相关配置，然后完成证书验证。
        /// </summary>
        /// <param name="req"><see cref="ApplyFreeCertificateRequest"/></param>
        /// <returns><see cref="ApplyFreeCertificateResponse"/></returns>
        public ApplyFreeCertificateResponse ApplyFreeCertificateSync(ApplyFreeCertificateRequest req)
        {
            return InternalRequestAsync<ApplyFreeCertificateResponse>(req, "ApplyFreeCertificate")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 操作安全策略模板，支持将域名绑定或换绑到指定的策略模板，或者从指定的策略模板解绑。
        /// </summary>
        /// <param name="req"><see cref="BindSecurityTemplateToEntityRequest"/></param>
        /// <returns><see cref="BindSecurityTemplateToEntityResponse"/></returns>
        public Task<BindSecurityTemplateToEntityResponse> BindSecurityTemplateToEntity(BindSecurityTemplateToEntityRequest req)
        {
            return InternalRequestAsync<BindSecurityTemplateToEntityResponse>(req, "BindSecurityTemplateToEntity");
        }

        /// <summary>
        /// 操作安全策略模板，支持将域名绑定或换绑到指定的策略模板，或者从指定的策略模板解绑。
        /// </summary>
        /// <param name="req"><see cref="BindSecurityTemplateToEntityRequest"/></param>
        /// <returns><see cref="BindSecurityTemplateToEntityResponse"/></returns>
        public BindSecurityTemplateToEntityResponse BindSecurityTemplateToEntitySync(BindSecurityTemplateToEntityRequest req)
        {
            return InternalRequestAsync<BindSecurityTemplateToEntityResponse>(req, "BindSecurityTemplateToEntity")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 用于加速域名绑定或解绑共享 CNAME，该功能白名单内测中。
        /// </summary>
        /// <param name="req"><see cref="BindSharedCNAMERequest"/></param>
        /// <returns><see cref="BindSharedCNAMEResponse"/></returns>
        public Task<BindSharedCNAMEResponse> BindSharedCNAME(BindSharedCNAMERequest req)
        {
            return InternalRequestAsync<BindSharedCNAMEResponse>(req, "BindSharedCNAME");
        }

        /// <summary>
        /// 用于加速域名绑定或解绑共享 CNAME，该功能白名单内测中。
        /// </summary>
        /// <param name="req"><see cref="BindSharedCNAMERequest"/></param>
        /// <returns><see cref="BindSharedCNAMEResponse"/></returns>
        public BindSharedCNAMEResponse BindSharedCNAMESync(BindSharedCNAMERequest req)
        {
            return InternalRequestAsync<BindSharedCNAMEResponse>(req, "BindSharedCNAME")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 将未绑定套餐的站点绑定到已有套餐
        /// </summary>
        /// <param name="req"><see cref="BindZoneToPlanRequest"/></param>
        /// <returns><see cref="BindZoneToPlanResponse"/></returns>
        public Task<BindZoneToPlanResponse> BindZoneToPlan(BindZoneToPlanRequest req)
        {
            return InternalRequestAsync<BindZoneToPlanResponse>(req, "BindZoneToPlan");
        }

        /// <summary>
        /// 将未绑定套餐的站点绑定到已有套餐
        /// </summary>
        /// <param name="req"><see cref="BindZoneToPlanRequest"/></param>
        /// <returns><see cref="BindZoneToPlanResponse"/></returns>
        public BindZoneToPlanResponse BindZoneToPlanSync(BindZoneToPlanRequest req)
        {
            return InternalRequestAsync<BindZoneToPlanResponse>(req, "BindZoneToPlan")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 当站点接入类型为 CNAME 接入类型时，要求该站点下的所有接入域名必须按照 EdgeOne 分配的指定 CNAME 域名完成 CNAME 记录配置。
        /// 您可以通过本接口获取 EdgeOne 为接入域名分配的指定 CNAME 域名，并且可以通过本接口完成对接入域名的 CNAME 配置状态的校验。
        /// </summary>
        /// <param name="req"><see cref="CheckCnameStatusRequest"/></param>
        /// <returns><see cref="CheckCnameStatusResponse"/></returns>
        public Task<CheckCnameStatusResponse> CheckCnameStatus(CheckCnameStatusRequest req)
        {
            return InternalRequestAsync<CheckCnameStatusResponse>(req, "CheckCnameStatus");
        }

        /// <summary>
        /// 当站点接入类型为 CNAME 接入类型时，要求该站点下的所有接入域名必须按照 EdgeOne 分配的指定 CNAME 域名完成 CNAME 记录配置。
        /// 您可以通过本接口获取 EdgeOne 为接入域名分配的指定 CNAME 域名，并且可以通过本接口完成对接入域名的 CNAME 配置状态的校验。
        /// </summary>
        /// <param name="req"><see cref="CheckCnameStatusRequest"/></param>
        /// <returns><see cref="CheckCnameStatusResponse"/></returns>
        public CheckCnameStatusResponse CheckCnameStatusSync(CheckCnameStatusRequest req)
        {
            return InternalRequestAsync<CheckCnameStatusResponse>(req, "CheckCnameStatus")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 该接口用于验证免费证书并获取免费证书申请结果。如果验证通过，可通过该接口查询到对应域名申请的免费证书信息，如果申请失败，该接口将返回对应的验证失败信息。
        /// 在触发[申请免费证书接口](https://cloud.tencent.com/document/product/1552/90437)后，您可以通过本接口检查免费证书申请结果。在免费证书申请成功后， 还需要通过[配置域名证书](https://cloud.tencent.com/document/product/1552/80764)接口配置，才能将免费证书部署至加速域上。
        /// </summary>
        /// <param name="req"><see cref="CheckFreeCertificateVerificationRequest"/></param>
        /// <returns><see cref="CheckFreeCertificateVerificationResponse"/></returns>
        public Task<CheckFreeCertificateVerificationResponse> CheckFreeCertificateVerification(CheckFreeCertificateVerificationRequest req)
        {
            return InternalRequestAsync<CheckFreeCertificateVerificationResponse>(req, "CheckFreeCertificateVerification");
        }

        /// <summary>
        /// 该接口用于验证免费证书并获取免费证书申请结果。如果验证通过，可通过该接口查询到对应域名申请的免费证书信息，如果申请失败，该接口将返回对应的验证失败信息。
        /// 在触发[申请免费证书接口](https://cloud.tencent.com/document/product/1552/90437)后，您可以通过本接口检查免费证书申请结果。在免费证书申请成功后， 还需要通过[配置域名证书](https://cloud.tencent.com/document/product/1552/80764)接口配置，才能将免费证书部署至加速域上。
        /// </summary>
        /// <param name="req"><see cref="CheckFreeCertificateVerificationRequest"/></param>
        /// <returns><see cref="CheckFreeCertificateVerificationResponse"/></returns>
        public CheckFreeCertificateVerificationResponse CheckFreeCertificateVerificationSync(CheckFreeCertificateVerificationRequest req)
        {
            return InternalRequestAsync<CheckFreeCertificateVerificationResponse>(req, "CheckFreeCertificateVerification")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 检查资源是否存在
        /// </summary>
        /// <param name="req"><see cref="CheckResourceRequest"/></param>
        /// <returns><see cref="CheckResourceResponse"/></returns>
        public Task<CheckResourceResponse> CheckResource(CheckResourceRequest req)
        {
            return InternalRequestAsync<CheckResourceResponse>(req, "CheckResource");
        }

        /// <summary>
        /// 检查资源是否存在
        /// </summary>
        /// <param name="req"><see cref="CheckResourceRequest"/></param>
        /// <returns><see cref="CheckResourceResponse"/></returns>
        public CheckResourceResponse CheckResourceSync(CheckResourceRequest req)
        {
            return InternalRequestAsync<CheckResourceResponse>(req, "CheckResource")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口用于多通道安全加速网关回源 IP 网段发生变更时，确认已将最新回源 IP 网段更新至源站防火墙。
        /// </summary>
        /// <param name="req"><see cref="ConfirmMultiPathGatewayOriginACLRequest"/></param>
        /// <returns><see cref="ConfirmMultiPathGatewayOriginACLResponse"/></returns>
        public Task<ConfirmMultiPathGatewayOriginACLResponse> ConfirmMultiPathGatewayOriginACL(ConfirmMultiPathGatewayOriginACLRequest req)
        {
            return InternalRequestAsync<ConfirmMultiPathGatewayOriginACLResponse>(req, "ConfirmMultiPathGatewayOriginACL");
        }

        /// <summary>
        /// 本接口用于多通道安全加速网关回源 IP 网段发生变更时，确认已将最新回源 IP 网段更新至源站防火墙。
        /// </summary>
        /// <param name="req"><see cref="ConfirmMultiPathGatewayOriginACLRequest"/></param>
        /// <returns><see cref="ConfirmMultiPathGatewayOriginACLResponse"/></returns>
        public ConfirmMultiPathGatewayOriginACLResponse ConfirmMultiPathGatewayOriginACLSync(ConfirmMultiPathGatewayOriginACLRequest req)
        {
            return InternalRequestAsync<ConfirmMultiPathGatewayOriginACLResponse>(req, "ConfirmMultiPathGatewayOriginACL")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口用于回源 IP 网段发生变更时，确认已将最新回源 IP 网段更新至源站防火墙。确认已更新至最新的回源 IP 网段后，相关变更通知将会停止推送。
        /// </summary>
        /// <param name="req"><see cref="ConfirmOriginACLUpdateRequest"/></param>
        /// <returns><see cref="ConfirmOriginACLUpdateResponse"/></returns>
        public Task<ConfirmOriginACLUpdateResponse> ConfirmOriginACLUpdate(ConfirmOriginACLUpdateRequest req)
        {
            return InternalRequestAsync<ConfirmOriginACLUpdateResponse>(req, "ConfirmOriginACLUpdate");
        }

        /// <summary>
        /// 本接口用于回源 IP 网段发生变更时，确认已将最新回源 IP 网段更新至源站防火墙。确认已更新至最新的回源 IP 网段后，相关变更通知将会停止推送。
        /// </summary>
        /// <param name="req"><see cref="ConfirmOriginACLUpdateRequest"/></param>
        /// <returns><see cref="ConfirmOriginACLUpdateResponse"/></returns>
        public ConfirmOriginACLUpdateResponse ConfirmOriginACLUpdateSync(ConfirmOriginACLUpdateRequest req)
        {
            return InternalRequestAsync<ConfirmOriginACLUpdateResponse>(req, "ConfirmOriginACLUpdate")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 在创建完站点之后，您可以通过本接口创建加速域名。 
        /// 
        /// CNAME 模式接入时，若您未完成站点归属权校验，本接口将为您返回域名归属权验证信息，您可以单独对域名进行归属权验证，详情参考 [站点/域名归属权验证](https://cloud.tencent.com/document/product/1552/70789)。
        /// </summary>
        /// <param name="req"><see cref="CreateAccelerationDomainRequest"/></param>
        /// <returns><see cref="CreateAccelerationDomainResponse"/></returns>
        public Task<CreateAccelerationDomainResponse> CreateAccelerationDomain(CreateAccelerationDomainRequest req)
        {
            return InternalRequestAsync<CreateAccelerationDomainResponse>(req, "CreateAccelerationDomain");
        }

        /// <summary>
        /// 在创建完站点之后，您可以通过本接口创建加速域名。 
        /// 
        /// CNAME 模式接入时，若您未完成站点归属权校验，本接口将为您返回域名归属权验证信息，您可以单独对域名进行归属权验证，详情参考 [站点/域名归属权验证](https://cloud.tencent.com/document/product/1552/70789)。
        /// </summary>
        /// <param name="req"><see cref="CreateAccelerationDomainRequest"/></param>
        /// <returns><see cref="CreateAccelerationDomainResponse"/></returns>
        public CreateAccelerationDomainResponse CreateAccelerationDomainSync(CreateAccelerationDomainRequest req)
        {
            return InternalRequestAsync<CreateAccelerationDomainResponse>(req, "CreateAccelerationDomain")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建别称域名。
        /// 该功能仅企业版套餐支持，并且该功能当前仍在内测中，如需使用，请[联系我们](https://cloud.tencent.com/online-service?from=connect-us)。
        /// </summary>
        /// <param name="req"><see cref="CreateAliasDomainRequest"/></param>
        /// <returns><see cref="CreateAliasDomainResponse"/></returns>
        public Task<CreateAliasDomainResponse> CreateAliasDomain(CreateAliasDomainRequest req)
        {
            return InternalRequestAsync<CreateAliasDomainResponse>(req, "CreateAliasDomain");
        }

        /// <summary>
        /// 创建别称域名。
        /// 该功能仅企业版套餐支持，并且该功能当前仍在内测中，如需使用，请[联系我们](https://cloud.tencent.com/online-service?from=connect-us)。
        /// </summary>
        /// <param name="req"><see cref="CreateAliasDomainRequest"/></param>
        /// <returns><see cref="CreateAliasDomainResponse"/></returns>
        public CreateAliasDomainResponse CreateAliasDomainSync(CreateAliasDomainRequest req)
        {
            return InternalRequestAsync<CreateAliasDomainResponse>(req, "CreateAliasDomain")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口为旧版，如需调用请尽快迁移至新版 [创建四层代理实例](https://cloud.tencent.com/document/product/1552/103417) 。
        /// </summary>
        /// <param name="req"><see cref="CreateApplicationProxyRequest"/></param>
        /// <returns><see cref="CreateApplicationProxyResponse"/></returns>
        public Task<CreateApplicationProxyResponse> CreateApplicationProxy(CreateApplicationProxyRequest req)
        {
            return InternalRequestAsync<CreateApplicationProxyResponse>(req, "CreateApplicationProxy");
        }

        /// <summary>
        /// 本接口为旧版，如需调用请尽快迁移至新版 [创建四层代理实例](https://cloud.tencent.com/document/product/1552/103417) 。
        /// </summary>
        /// <param name="req"><see cref="CreateApplicationProxyRequest"/></param>
        /// <returns><see cref="CreateApplicationProxyResponse"/></returns>
        public CreateApplicationProxyResponse CreateApplicationProxySync(CreateApplicationProxyRequest req)
        {
            return InternalRequestAsync<CreateApplicationProxyResponse>(req, "CreateApplicationProxy")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口为旧版，如需调用请尽快迁移至新版，详情请参考 [创建四层代理转发规则
        /// ](https://cloud.tencent.com/document/product/1552/103416) 。
        /// </summary>
        /// <param name="req"><see cref="CreateApplicationProxyRuleRequest"/></param>
        /// <returns><see cref="CreateApplicationProxyRuleResponse"/></returns>
        public Task<CreateApplicationProxyRuleResponse> CreateApplicationProxyRule(CreateApplicationProxyRuleRequest req)
        {
            return InternalRequestAsync<CreateApplicationProxyRuleResponse>(req, "CreateApplicationProxyRule");
        }

        /// <summary>
        /// 本接口为旧版，如需调用请尽快迁移至新版，详情请参考 [创建四层代理转发规则
        /// ](https://cloud.tencent.com/document/product/1552/103416) 。
        /// </summary>
        /// <param name="req"><see cref="CreateApplicationProxyRuleRequest"/></param>
        /// <returns><see cref="CreateApplicationProxyRuleResponse"/></returns>
        public CreateApplicationProxyRuleResponse CreateApplicationProxyRuleSync(CreateApplicationProxyRuleRequest req)
        {
            return InternalRequestAsync<CreateApplicationProxyRuleResponse>(req, "CreateApplicationProxyRule")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 针对指定实时日志投递任务（task-id），在对应的腾讯云 CLS 日志主题中创建投递日志字段对应的键值索引。如果您在腾讯云 CLS 已经创建索引，本接口将采用合并的方式追加索引。
        /// </summary>
        /// <param name="req"><see cref="CreateCLSIndexRequest"/></param>
        /// <returns><see cref="CreateCLSIndexResponse"/></returns>
        public Task<CreateCLSIndexResponse> CreateCLSIndex(CreateCLSIndexRequest req)
        {
            return InternalRequestAsync<CreateCLSIndexResponse>(req, "CreateCLSIndex");
        }

        /// <summary>
        /// 针对指定实时日志投递任务（task-id），在对应的腾讯云 CLS 日志主题中创建投递日志字段对应的键值索引。如果您在腾讯云 CLS 已经创建索引，本接口将采用合并的方式追加索引。
        /// </summary>
        /// <param name="req"><see cref="CreateCLSIndexRequest"/></param>
        /// <returns><see cref="CreateCLSIndexResponse"/></returns>
        public CreateCLSIndexResponse CreateCLSIndexSync(CreateCLSIndexRequest req)
        {
            return InternalRequestAsync<CreateCLSIndexResponse>(req, "CreateCLSIndex")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 在版本管理模式下，用于创建指定配置组的新版本。
        /// 
        /// 配置内容有两种提交方式，请根据待提交版本配置的大小通过 InputType 参数指定：
        /// 
        /// - InputType 为 Content（或不传）：仅适用于不超过 10 MB 的配置，通过本接口的 Content 参数直接提交版本配置。
        /// - InputType 为 UploadId：适用于不超过 20 MB 的配置，一般在配置文件大小超过 10 MB 时使用。需先调用创建站点大配置文件上传链接接口（CreateLargeContentUpload）获取临时上传链接（UploadUrl）和上传编号（UploadId），并参考该接口出参 UploadUrl 的上传指引完成配置文件上传；上传完成后，将该接口返回的 UploadId 传入本接口的 UploadId 参数以完成创建指定配置组的新版本。
        /// </summary>
        /// <param name="req"><see cref="CreateConfigGroupVersionRequest"/></param>
        /// <returns><see cref="CreateConfigGroupVersionResponse"/></returns>
        public Task<CreateConfigGroupVersionResponse> CreateConfigGroupVersion(CreateConfigGroupVersionRequest req)
        {
            return InternalRequestAsync<CreateConfigGroupVersionResponse>(req, "CreateConfigGroupVersion");
        }

        /// <summary>
        /// 在版本管理模式下，用于创建指定配置组的新版本。
        /// 
        /// 配置内容有两种提交方式，请根据待提交版本配置的大小通过 InputType 参数指定：
        /// 
        /// - InputType 为 Content（或不传）：仅适用于不超过 10 MB 的配置，通过本接口的 Content 参数直接提交版本配置。
        /// - InputType 为 UploadId：适用于不超过 20 MB 的配置，一般在配置文件大小超过 10 MB 时使用。需先调用创建站点大配置文件上传链接接口（CreateLargeContentUpload）获取临时上传链接（UploadUrl）和上传编号（UploadId），并参考该接口出参 UploadUrl 的上传指引完成配置文件上传；上传完成后，将该接口返回的 UploadId 传入本接口的 UploadId 参数以完成创建指定配置组的新版本。
        /// </summary>
        /// <param name="req"><see cref="CreateConfigGroupVersionRequest"/></param>
        /// <returns><see cref="CreateConfigGroupVersionResponse"/></returns>
        public CreateConfigGroupVersionResponse CreateConfigGroupVersionSync(CreateConfigGroupVersionRequest req)
        {
            return InternalRequestAsync<CreateConfigGroupVersionResponse>(req, "CreateConfigGroupVersion")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建内容标识符，可以设置描述、标签等信息，同时需要绑定企业版套餐用于统计计费数据；一个内容标识符只能绑定一个计费套餐，一个计费套餐可以绑定多个内容标识符。该功能仅限白名单开放。
        /// </summary>
        /// <param name="req"><see cref="CreateContentIdentifierRequest"/></param>
        /// <returns><see cref="CreateContentIdentifierResponse"/></returns>
        public Task<CreateContentIdentifierResponse> CreateContentIdentifier(CreateContentIdentifierRequest req)
        {
            return InternalRequestAsync<CreateContentIdentifierResponse>(req, "CreateContentIdentifier");
        }

        /// <summary>
        /// 创建内容标识符，可以设置描述、标签等信息，同时需要绑定企业版套餐用于统计计费数据；一个内容标识符只能绑定一个计费套餐，一个计费套餐可以绑定多个内容标识符。该功能仅限白名单开放。
        /// </summary>
        /// <param name="req"><see cref="CreateContentIdentifierRequest"/></param>
        /// <returns><see cref="CreateContentIdentifierResponse"/></returns>
        public CreateContentIdentifierResponse CreateContentIdentifierSync(CreateContentIdentifierRequest req)
        {
            return InternalRequestAsync<CreateContentIdentifierResponse>(req, "CreateContentIdentifier")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建自定义组。自定义组用于集中管理一组可复用的匹配条目，例如可以将多个 JA3/JA4 TLS 指纹保存为一个 TLS 指纹组，并在安全规则中直接引用该组，从而避免在多条规则中重复维护相同的指纹列表。
        /// </summary>
        /// <param name="req"><see cref="CreateCustomGroupRequest"/></param>
        /// <returns><see cref="CreateCustomGroupResponse"/></returns>
        public Task<CreateCustomGroupResponse> CreateCustomGroup(CreateCustomGroupRequest req)
        {
            return InternalRequestAsync<CreateCustomGroupResponse>(req, "CreateCustomGroup");
        }

        /// <summary>
        /// 创建自定义组。自定义组用于集中管理一组可复用的匹配条目，例如可以将多个 JA3/JA4 TLS 指纹保存为一个 TLS 指纹组，并在安全规则中直接引用该组，从而避免在多条规则中重复维护相同的指纹列表。
        /// </summary>
        /// <param name="req"><see cref="CreateCustomGroupRequest"/></param>
        /// <returns><see cref="CreateCustomGroupResponse"/></returns>
        public CreateCustomGroupResponse CreateCustomGroupSync(CreateCustomGroupRequest req)
        {
            return InternalRequestAsync<CreateCustomGroupResponse>(req, "CreateCustomGroup")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建自定义响应页面。
        /// </summary>
        /// <param name="req"><see cref="CreateCustomizeErrorPageRequest"/></param>
        /// <returns><see cref="CreateCustomizeErrorPageResponse"/></returns>
        public Task<CreateCustomizeErrorPageResponse> CreateCustomizeErrorPage(CreateCustomizeErrorPageRequest req)
        {
            return InternalRequestAsync<CreateCustomizeErrorPageResponse>(req, "CreateCustomizeErrorPage");
        }

        /// <summary>
        /// 创建自定义响应页面。
        /// </summary>
        /// <param name="req"><see cref="CreateCustomizeErrorPageRequest"/></param>
        /// <returns><see cref="CreateCustomizeErrorPageResponse"/></returns>
        public CreateCustomizeErrorPageResponse CreateCustomizeErrorPageSync(CreateCustomizeErrorPageRequest req)
        {
            return InternalRequestAsync<CreateCustomizeErrorPageResponse>(req, "CreateCustomizeErrorPage")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 在创建完站点后，并且站点为 NS 模式接入时，您可以通过本接口创建 DNS 记录。
        /// </summary>
        /// <param name="req"><see cref="CreateDnsRecordRequest"/></param>
        /// <returns><see cref="CreateDnsRecordResponse"/></returns>
        public Task<CreateDnsRecordResponse> CreateDnsRecord(CreateDnsRecordRequest req)
        {
            return InternalRequestAsync<CreateDnsRecordResponse>(req, "CreateDnsRecord");
        }

        /// <summary>
        /// 在创建完站点后，并且站点为 NS 模式接入时，您可以通过本接口创建 DNS 记录。
        /// </summary>
        /// <param name="req"><see cref="CreateDnsRecordRequest"/></param>
        /// <returns><see cref="CreateDnsRecordResponse"/></returns>
        public CreateDnsRecordResponse CreateDnsRecordSync(CreateDnsRecordRequest req)
        {
            return InternalRequestAsync<CreateDnsRecordResponse>(req, "CreateDnsRecord")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口用于在指定站点下创建 KV 命名空间。
        /// </summary>
        /// <param name="req"><see cref="CreateEdgeKVNamespaceRequest"/></param>
        /// <returns><see cref="CreateEdgeKVNamespaceResponse"/></returns>
        public Task<CreateEdgeKVNamespaceResponse> CreateEdgeKVNamespace(CreateEdgeKVNamespaceRequest req)
        {
            return InternalRequestAsync<CreateEdgeKVNamespaceResponse>(req, "CreateEdgeKVNamespace");
        }

        /// <summary>
        /// 本接口用于在指定站点下创建 KV 命名空间。
        /// </summary>
        /// <param name="req"><see cref="CreateEdgeKVNamespaceRequest"/></param>
        /// <returns><see cref="CreateEdgeKVNamespaceResponse"/></returns>
        public CreateEdgeKVNamespaceResponse CreateEdgeKVNamespaceSync(CreateEdgeKVNamespaceRequest req)
        {
            return InternalRequestAsync<CreateEdgeKVNamespaceResponse>(req, "CreateEdgeKVNamespace")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建并部署边缘函数至 EdgeOne 的边缘节点。
        /// </summary>
        /// <param name="req"><see cref="CreateFunctionRequest"/></param>
        /// <returns><see cref="CreateFunctionResponse"/></returns>
        public Task<CreateFunctionResponse> CreateFunction(CreateFunctionRequest req)
        {
            return InternalRequestAsync<CreateFunctionResponse>(req, "CreateFunction");
        }

        /// <summary>
        /// 创建并部署边缘函数至 EdgeOne 的边缘节点。
        /// </summary>
        /// <param name="req"><see cref="CreateFunctionRequest"/></param>
        /// <returns><see cref="CreateFunctionResponse"/></returns>
        public CreateFunctionResponse CreateFunctionSync(CreateFunctionRequest req)
        {
            return InternalRequestAsync<CreateFunctionResponse>(req, "CreateFunction")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口用于创建指定边缘函数的副本。创建副本后，当客户端请求匹配已配置的触发规则或默认域名时，您可以通过在请求头中添加 EO-Function-Replica-Name:[副本名称] 来访问特定的函数副本。每个函数默认支持创建两个副本。
        /// </summary>
        /// <param name="req"><see cref="CreateFunctionReplicaRequest"/></param>
        /// <returns><see cref="CreateFunctionReplicaResponse"/></returns>
        public Task<CreateFunctionReplicaResponse> CreateFunctionReplica(CreateFunctionReplicaRequest req)
        {
            return InternalRequestAsync<CreateFunctionReplicaResponse>(req, "CreateFunctionReplica");
        }

        /// <summary>
        /// 本接口用于创建指定边缘函数的副本。创建副本后，当客户端请求匹配已配置的触发规则或默认域名时，您可以通过在请求头中添加 EO-Function-Replica-Name:[副本名称] 来访问特定的函数副本。每个函数默认支持创建两个副本。
        /// </summary>
        /// <param name="req"><see cref="CreateFunctionReplicaRequest"/></param>
        /// <returns><see cref="CreateFunctionReplicaResponse"/></returns>
        public CreateFunctionReplicaResponse CreateFunctionReplicaSync(CreateFunctionReplicaRequest req)
        {
            return InternalRequestAsync<CreateFunctionReplicaResponse>(req, "CreateFunctionReplica")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建边缘函数的触发规则。支持通过自定义过滤条件来决定是否需要执行函数，当需要执行函数时，提供了多种选择目标函数的方式，包括：直接指定，基于客户端归属地区选择和基于权重选择。
        /// </summary>
        /// <param name="req"><see cref="CreateFunctionRuleRequest"/></param>
        /// <returns><see cref="CreateFunctionRuleResponse"/></returns>
        public Task<CreateFunctionRuleResponse> CreateFunctionRule(CreateFunctionRuleRequest req)
        {
            return InternalRequestAsync<CreateFunctionRuleResponse>(req, "CreateFunctionRule");
        }

        /// <summary>
        /// 创建边缘函数的触发规则。支持通过自定义过滤条件来决定是否需要执行函数，当需要执行函数时，提供了多种选择目标函数的方式，包括：直接指定，基于客户端归属地区选择和基于权重选择。
        /// </summary>
        /// <param name="req"><see cref="CreateFunctionRuleRequest"/></param>
        /// <returns><see cref="CreateFunctionRuleResponse"/></returns>
        public CreateFunctionRuleResponse CreateFunctionRuleSync(CreateFunctionRuleRequest req)
        {
            return InternalRequestAsync<CreateFunctionRuleResponse>(req, "CreateFunctionRule")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建推理 API Token，用于访问推理服务时进行鉴权，Token 内容仅在创建时返回一次，每个站点最多创建 100 个。
        /// </summary>
        /// <param name="req"><see cref="CreateInferenceAPITokenRequest"/></param>
        /// <returns><see cref="CreateInferenceAPITokenResponse"/></returns>
        public Task<CreateInferenceAPITokenResponse> CreateInferenceAPIToken(CreateInferenceAPITokenRequest req)
        {
            return InternalRequestAsync<CreateInferenceAPITokenResponse>(req, "CreateInferenceAPIToken");
        }

        /// <summary>
        /// 创建推理 API Token，用于访问推理服务时进行鉴权，Token 内容仅在创建时返回一次，每个站点最多创建 100 个。
        /// </summary>
        /// <param name="req"><see cref="CreateInferenceAPITokenRequest"/></param>
        /// <returns><see cref="CreateInferenceAPITokenResponse"/></returns>
        public CreateInferenceAPITokenResponse CreateInferenceAPITokenSync(CreateInferenceAPITokenRequest req)
        {
            return InternalRequestAsync<CreateInferenceAPITokenResponse>(req, "CreateInferenceAPIToken")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建推理服务域名，用于通过自定义域名访问推理服务，一个推理服务下最多支持创建 5 个自定义域名。
        /// 创建成功后，还需完成以下步骤，域名才能正常对外提供访问：
        /// 1. 校验域名 CNAME 配置状态，请参考 [CheckCnameStatus](https://cloud.tencent.com/document/api/1552/94491) 接口；
        /// 2. 验证归属权，请参考 [VerifyOwnership](https://cloud.tencent.com/document/api/1552/98879) 接口；
        /// 3. 配置域名证书，请参考 [ModifyHostsCertificate](https://cloud.tencent.com/document/api/1552/80764) 接口。
        /// </summary>
        /// <param name="req"><see cref="CreateInferenceDomainRequest"/></param>
        /// <returns><see cref="CreateInferenceDomainResponse"/></returns>
        public Task<CreateInferenceDomainResponse> CreateInferenceDomain(CreateInferenceDomainRequest req)
        {
            return InternalRequestAsync<CreateInferenceDomainResponse>(req, "CreateInferenceDomain");
        }

        /// <summary>
        /// 创建推理服务域名，用于通过自定义域名访问推理服务，一个推理服务下最多支持创建 5 个自定义域名。
        /// 创建成功后，还需完成以下步骤，域名才能正常对外提供访问：
        /// 1. 校验域名 CNAME 配置状态，请参考 [CheckCnameStatus](https://cloud.tencent.com/document/api/1552/94491) 接口；
        /// 2. 验证归属权，请参考 [VerifyOwnership](https://cloud.tencent.com/document/api/1552/98879) 接口；
        /// 3. 配置域名证书，请参考 [ModifyHostsCertificate](https://cloud.tencent.com/document/api/1552/80764) 接口。
        /// </summary>
        /// <param name="req"><see cref="CreateInferenceDomainRequest"/></param>
        /// <returns><see cref="CreateInferenceDomainResponse"/></returns>
        public CreateInferenceDomainResponse CreateInferenceDomainSync(CreateInferenceDomainRequest req)
        {
            return InternalRequestAsync<CreateInferenceDomainResponse>(req, "CreateInferenceDomain")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建推理服务，支持设置服务名称、监听端口、容器镜像配置和资源配置，创建成功后提供推理访问地址。
        /// </summary>
        /// <param name="req"><see cref="CreateInferenceServiceRequest"/></param>
        /// <returns><see cref="CreateInferenceServiceResponse"/></returns>
        public Task<CreateInferenceServiceResponse> CreateInferenceService(CreateInferenceServiceRequest req)
        {
            return InternalRequestAsync<CreateInferenceServiceResponse>(req, "CreateInferenceService");
        }

        /// <summary>
        /// 创建推理服务，支持设置服务名称、监听端口、容器镜像配置和资源配置，创建成功后提供推理访问地址。
        /// </summary>
        /// <param name="req"><see cref="CreateInferenceServiceRequest"/></param>
        /// <returns><see cref="CreateInferenceServiceResponse"/></returns>
        public CreateInferenceServiceResponse CreateInferenceServiceSync(CreateInferenceServiceRequest req)
        {
            return InternalRequestAsync<CreateInferenceServiceResponse>(req, "CreateInferenceService")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 即时转码已经提供了预置转码模板，满足大部分的需求。如果有个性化的转码需求，可以通过本接口创建自定义的转码模板，最多可创建100个自定义转码模板。
        /// 为了确保即时转码效果的一致性，避免因 EO 缓存或 M3U8 分片处理过程中的模板变更导致视频输出异常，模板在创建后不可进行修改。
        /// 即时转码详细能力了解：[EdgeOne视频即时处理功能介绍](https://cloud.tencent.com/document/product/1552/111927)。
        /// </summary>
        /// <param name="req"><see cref="CreateJustInTimeTranscodeTemplateRequest"/></param>
        /// <returns><see cref="CreateJustInTimeTranscodeTemplateResponse"/></returns>
        public Task<CreateJustInTimeTranscodeTemplateResponse> CreateJustInTimeTranscodeTemplate(CreateJustInTimeTranscodeTemplateRequest req)
        {
            return InternalRequestAsync<CreateJustInTimeTranscodeTemplateResponse>(req, "CreateJustInTimeTranscodeTemplate");
        }

        /// <summary>
        /// 即时转码已经提供了预置转码模板，满足大部分的需求。如果有个性化的转码需求，可以通过本接口创建自定义的转码模板，最多可创建100个自定义转码模板。
        /// 为了确保即时转码效果的一致性，避免因 EO 缓存或 M3U8 分片处理过程中的模板变更导致视频输出异常，模板在创建后不可进行修改。
        /// 即时转码详细能力了解：[EdgeOne视频即时处理功能介绍](https://cloud.tencent.com/document/product/1552/111927)。
        /// </summary>
        /// <param name="req"><see cref="CreateJustInTimeTranscodeTemplateRequest"/></param>
        /// <returns><see cref="CreateJustInTimeTranscodeTemplateResponse"/></returns>
        public CreateJustInTimeTranscodeTemplateResponse CreateJustInTimeTranscodeTemplateSync(CreateJustInTimeTranscodeTemplateRequest req)
        {
            return InternalRequestAsync<CreateJustInTimeTranscodeTemplateResponse>(req, "CreateJustInTimeTranscodeTemplate")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 用于创建四层代理实例。
        /// </summary>
        /// <param name="req"><see cref="CreateL4ProxyRequest"/></param>
        /// <returns><see cref="CreateL4ProxyResponse"/></returns>
        public Task<CreateL4ProxyResponse> CreateL4Proxy(CreateL4ProxyRequest req)
        {
            return InternalRequestAsync<CreateL4ProxyResponse>(req, "CreateL4Proxy");
        }

        /// <summary>
        /// 用于创建四层代理实例。
        /// </summary>
        /// <param name="req"><see cref="CreateL4ProxyRequest"/></param>
        /// <returns><see cref="CreateL4ProxyResponse"/></returns>
        public CreateL4ProxyResponse CreateL4ProxySync(CreateL4ProxyRequest req)
        {
            return InternalRequestAsync<CreateL4ProxyResponse>(req, "CreateL4Proxy")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 用于创建四层代理实例规则，支持单条或者批量创建。
        /// </summary>
        /// <param name="req"><see cref="CreateL4ProxyRulesRequest"/></param>
        /// <returns><see cref="CreateL4ProxyRulesResponse"/></returns>
        public Task<CreateL4ProxyRulesResponse> CreateL4ProxyRules(CreateL4ProxyRulesRequest req)
        {
            return InternalRequestAsync<CreateL4ProxyRulesResponse>(req, "CreateL4ProxyRules");
        }

        /// <summary>
        /// 用于创建四层代理实例规则，支持单条或者批量创建。
        /// </summary>
        /// <param name="req"><see cref="CreateL4ProxyRulesRequest"/></param>
        /// <returns><see cref="CreateL4ProxyRulesResponse"/></returns>
        public CreateL4ProxyRulesResponse CreateL4ProxyRulesSync(CreateL4ProxyRulesRequest req)
        {
            return InternalRequestAsync<CreateL4ProxyRulesResponse>(req, "CreateL4ProxyRules")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口用于在[规则引擎](https://cloud.tencent.com/document/product/1552/70901)中创建规则，支持批量创建。
        /// </summary>
        /// <param name="req"><see cref="CreateL7AccRulesRequest"/></param>
        /// <returns><see cref="CreateL7AccRulesResponse"/></returns>
        public Task<CreateL7AccRulesResponse> CreateL7AccRules(CreateL7AccRulesRequest req)
        {
            return InternalRequestAsync<CreateL7AccRulesResponse>(req, "CreateL7AccRules");
        }

        /// <summary>
        /// 本接口用于在[规则引擎](https://cloud.tencent.com/document/product/1552/70901)中创建规则，支持批量创建。
        /// </summary>
        /// <param name="req"><see cref="CreateL7AccRulesRequest"/></param>
        /// <returns><see cref="CreateL7AccRulesResponse"/></returns>
        public CreateL7AccRulesResponse CreateL7AccRulesSync(CreateL7AccRulesRequest req)
        {
            return InternalRequestAsync<CreateL7AccRulesResponse>(req, "CreateL7AccRules")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建负载均衡实例。详情请参考 [快速创建负载均衡实例](https://cloud.tencent.com/document/product/1552/104223)。负载均衡功能内测中，如您需要使用请 [联系我们](https://cloud.tencent.com/online-service)。
        /// </summary>
        /// <param name="req"><see cref="CreateLoadBalancerRequest"/></param>
        /// <returns><see cref="CreateLoadBalancerResponse"/></returns>
        public Task<CreateLoadBalancerResponse> CreateLoadBalancer(CreateLoadBalancerRequest req)
        {
            return InternalRequestAsync<CreateLoadBalancerResponse>(req, "CreateLoadBalancer");
        }

        /// <summary>
        /// 创建负载均衡实例。详情请参考 [快速创建负载均衡实例](https://cloud.tencent.com/document/product/1552/104223)。负载均衡功能内测中，如您需要使用请 [联系我们](https://cloud.tencent.com/online-service)。
        /// </summary>
        /// <param name="req"><see cref="CreateLoadBalancerRequest"/></param>
        /// <returns><see cref="CreateLoadBalancerResponse"/></returns>
        public CreateLoadBalancerResponse CreateLoadBalancerSync(CreateLoadBalancerRequest req)
        {
            return InternalRequestAsync<CreateLoadBalancerResponse>(req, "CreateLoadBalancer")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口用以创建日志分析下载任务，创建完成后可通过 DescribeLogAnalysisDownloadTasks 接口查询下载任务。
        /// 注意：
        /// 1.单次最多支持下载 5000万条日志。
        /// 2.日志文件将保留 3 天。
        /// 3.同时存在多个任务时将按照任务创建时间依次处理。
        /// </summary>
        /// <param name="req"><see cref="CreateLogAnalysisDownloadTaskRequest"/></param>
        /// <returns><see cref="CreateLogAnalysisDownloadTaskResponse"/></returns>
        public Task<CreateLogAnalysisDownloadTaskResponse> CreateLogAnalysisDownloadTask(CreateLogAnalysisDownloadTaskRequest req)
        {
            return InternalRequestAsync<CreateLogAnalysisDownloadTaskResponse>(req, "CreateLogAnalysisDownloadTask");
        }

        /// <summary>
        /// 本接口用以创建日志分析下载任务，创建完成后可通过 DescribeLogAnalysisDownloadTasks 接口查询下载任务。
        /// 注意：
        /// 1.单次最多支持下载 5000万条日志。
        /// 2.日志文件将保留 3 天。
        /// 3.同时存在多个任务时将按照任务创建时间依次处理。
        /// </summary>
        /// <param name="req"><see cref="CreateLogAnalysisDownloadTaskRequest"/></param>
        /// <returns><see cref="CreateLogAnalysisDownloadTaskResponse"/></returns>
        public CreateLogAnalysisDownloadTaskResponse CreateLogAnalysisDownloadTaskSync(CreateLogAnalysisDownloadTaskRequest req)
        {
            return InternalRequestAsync<CreateLogAnalysisDownloadTaskResponse>(req, "CreateLogAnalysisDownloadTask")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 通过本接口创建 EdgeOne 日志库，创建时需要指定站点（`ZoneId`）、数据地区（`Area`）、日志类型（`LogType`）和日志留存时长（`RetentionDays`），创建成功会返回日志集 ID（`LogStoreId`）。
        /// 同一 `ZoneId` 在同一 `LogType` + `Area` 组合下，只允许创建一个日志库。
        /// </summary>
        /// <param name="req"><see cref="CreateLogStoreRequest"/></param>
        /// <returns><see cref="CreateLogStoreResponse"/></returns>
        public Task<CreateLogStoreResponse> CreateLogStore(CreateLogStoreRequest req)
        {
            return InternalRequestAsync<CreateLogStoreResponse>(req, "CreateLogStore");
        }

        /// <summary>
        /// 通过本接口创建 EdgeOne 日志库，创建时需要指定站点（`ZoneId`）、数据地区（`Area`）、日志类型（`LogType`）和日志留存时长（`RetentionDays`），创建成功会返回日志集 ID（`LogStoreId`）。
        /// 同一 `ZoneId` 在同一 `LogType` + `Area` 组合下，只允许创建一个日志库。
        /// </summary>
        /// <param name="req"><see cref="CreateLogStoreRequest"/></param>
        /// <returns><see cref="CreateLogStoreResponse"/></returns>
        public CreateLogStoreResponse CreateLogStoreSync(CreateLogStoreRequest req)
        {
            return InternalRequestAsync<CreateLogStoreResponse>(req, "CreateLogStore")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 通过本接口创建多通道安全加速网关，包括云上网关（腾讯云创建和管理的网关）和自有网关（用户部署的私有网关），需要通过接口 DescribeMultiPathGateway，查询状态为 online 即创建成功。
        /// </summary>
        /// <param name="req"><see cref="CreateMultiPathGatewayRequest"/></param>
        /// <returns><see cref="CreateMultiPathGatewayResponse"/></returns>
        public Task<CreateMultiPathGatewayResponse> CreateMultiPathGateway(CreateMultiPathGatewayRequest req)
        {
            return InternalRequestAsync<CreateMultiPathGatewayResponse>(req, "CreateMultiPathGateway");
        }

        /// <summary>
        /// 通过本接口创建多通道安全加速网关，包括云上网关（腾讯云创建和管理的网关）和自有网关（用户部署的私有网关），需要通过接口 DescribeMultiPathGateway，查询状态为 online 即创建成功。
        /// </summary>
        /// <param name="req"><see cref="CreateMultiPathGatewayRequest"/></param>
        /// <returns><see cref="CreateMultiPathGatewayResponse"/></returns>
        public CreateMultiPathGatewayResponse CreateMultiPathGatewaySync(CreateMultiPathGatewayRequest req)
        {
            return InternalRequestAsync<CreateMultiPathGatewayResponse>(req, "CreateMultiPathGateway")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 通过本接口创建接入多通道安全加速网关的线路。包括 EdgeOne 四层代理线路、自定义线路。
        /// </summary>
        /// <param name="req"><see cref="CreateMultiPathGatewayLineRequest"/></param>
        /// <returns><see cref="CreateMultiPathGatewayLineResponse"/></returns>
        public Task<CreateMultiPathGatewayLineResponse> CreateMultiPathGatewayLine(CreateMultiPathGatewayLineRequest req)
        {
            return InternalRequestAsync<CreateMultiPathGatewayLineResponse>(req, "CreateMultiPathGatewayLine");
        }

        /// <summary>
        /// 通过本接口创建接入多通道安全加速网关的线路。包括 EdgeOne 四层代理线路、自定义线路。
        /// </summary>
        /// <param name="req"><see cref="CreateMultiPathGatewayLineRequest"/></param>
        /// <returns><see cref="CreateMultiPathGatewayLineResponse"/></returns>
        public CreateMultiPathGatewayLineResponse CreateMultiPathGatewayLineSync(CreateMultiPathGatewayLineRequest req)
        {
            return InternalRequestAsync<CreateMultiPathGatewayLineResponse>(req, "CreateMultiPathGatewayLine")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 通过本接口创建接入多通道安全加速网关的密钥，客户基于接入密钥签名接入多通道安全加速网关。每个站点下只有一个密钥，可用于接入该站点下的所有网关，可通过接口 DescribeMultiPathGatewaySecretKey 查询。
        /// </summary>
        /// <param name="req"><see cref="CreateMultiPathGatewaySecretKeyRequest"/></param>
        /// <returns><see cref="CreateMultiPathGatewaySecretKeyResponse"/></returns>
        public Task<CreateMultiPathGatewaySecretKeyResponse> CreateMultiPathGatewaySecretKey(CreateMultiPathGatewaySecretKeyRequest req)
        {
            return InternalRequestAsync<CreateMultiPathGatewaySecretKeyResponse>(req, "CreateMultiPathGatewaySecretKey");
        }

        /// <summary>
        /// 通过本接口创建接入多通道安全加速网关的密钥，客户基于接入密钥签名接入多通道安全加速网关。每个站点下只有一个密钥，可用于接入该站点下的所有网关，可通过接口 DescribeMultiPathGatewaySecretKey 查询。
        /// </summary>
        /// <param name="req"><see cref="CreateMultiPathGatewaySecretKeyRequest"/></param>
        /// <returns><see cref="CreateMultiPathGatewaySecretKeyResponse"/></returns>
        public CreateMultiPathGatewaySecretKeyResponse CreateMultiPathGatewaySecretKeySync(CreateMultiPathGatewaySecretKeyRequest req)
        {
            return InternalRequestAsync<CreateMultiPathGatewaySecretKeyResponse>(req, "CreateMultiPathGatewaySecretKey")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建源站组，以源站组的方式管理业务源站。此处配置的源站组可于**添加加速域名**和**四层代理**等功能中引用。
        /// </summary>
        /// <param name="req"><see cref="CreateOriginGroupRequest"/></param>
        /// <returns><see cref="CreateOriginGroupResponse"/></returns>
        public Task<CreateOriginGroupResponse> CreateOriginGroup(CreateOriginGroupRequest req)
        {
            return InternalRequestAsync<CreateOriginGroupResponse>(req, "CreateOriginGroup");
        }

        /// <summary>
        /// 创建源站组，以源站组的方式管理业务源站。此处配置的源站组可于**添加加速域名**和**四层代理**等功能中引用。
        /// </summary>
        /// <param name="req"><see cref="CreateOriginGroupRequest"/></param>
        /// <returns><see cref="CreateOriginGroupResponse"/></returns>
        public CreateOriginGroupResponse CreateOriginGroupSync(CreateOriginGroupRequest req)
        {
            return InternalRequestAsync<CreateOriginGroupResponse>(req, "CreateOriginGroup")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 若您需要使用 Edgeone 产品，您需要通过此接口创建计费套餐。
        /// > 创建套餐后，您需要通过 [CreateZone](https://cloud.tencent.com/document/product/1552/80719) 完成创建站点，绑定套餐的流程，Edgeone 才能正常提供服务。
        /// </summary>
        /// <param name="req"><see cref="CreatePlanRequest"/></param>
        /// <returns><see cref="CreatePlanResponse"/></returns>
        public Task<CreatePlanResponse> CreatePlan(CreatePlanRequest req)
        {
            return InternalRequestAsync<CreatePlanResponse>(req, "CreatePlan");
        }

        /// <summary>
        /// 若您需要使用 Edgeone 产品，您需要通过此接口创建计费套餐。
        /// > 创建套餐后，您需要通过 [CreateZone](https://cloud.tencent.com/document/product/1552/80719) 完成创建站点，绑定套餐的流程，Edgeone 才能正常提供服务。
        /// </summary>
        /// <param name="req"><see cref="CreatePlanRequest"/></param>
        /// <returns><see cref="CreatePlanResponse"/></returns>
        public CreatePlanResponse CreatePlanSync(CreatePlanRequest req)
        {
            return InternalRequestAsync<CreatePlanResponse>(req, "CreatePlan")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 为未购买套餐的站点购买套餐
        /// </summary>
        /// <param name="req"><see cref="CreatePlanForZoneRequest"/></param>
        /// <returns><see cref="CreatePlanForZoneResponse"/></returns>
        public Task<CreatePlanForZoneResponse> CreatePlanForZone(CreatePlanForZoneRequest req)
        {
            return InternalRequestAsync<CreatePlanForZoneResponse>(req, "CreatePlanForZone");
        }

        /// <summary>
        /// 为未购买套餐的站点购买套餐
        /// </summary>
        /// <param name="req"><see cref="CreatePlanForZoneRequest"/></param>
        /// <returns><see cref="CreatePlanForZoneResponse"/></returns>
        public CreatePlanForZoneResponse CreatePlanForZoneSync(CreatePlanForZoneRequest req)
        {
            return InternalRequestAsync<CreatePlanForZoneResponse>(req, "CreatePlanForZone")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建预热任务
        /// </summary>
        /// <param name="req"><see cref="CreatePrefetchTaskRequest"/></param>
        /// <returns><see cref="CreatePrefetchTaskResponse"/></returns>
        public Task<CreatePrefetchTaskResponse> CreatePrefetchTask(CreatePrefetchTaskRequest req)
        {
            return InternalRequestAsync<CreatePrefetchTaskResponse>(req, "CreatePrefetchTask");
        }

        /// <summary>
        /// 创建预热任务
        /// </summary>
        /// <param name="req"><see cref="CreatePrefetchTaskRequest"/></param>
        /// <returns><see cref="CreatePrefetchTaskResponse"/></returns>
        public CreatePrefetchTaskResponse CreatePrefetchTaskSync(CreatePrefetchTaskRequest req)
        {
            return InternalRequestAsync<CreatePrefetchTaskResponse>(req, "CreatePrefetchTask")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 当源站资源更新，但节点缓存 TTL 未过期时，用户仍会访问到旧的资源，此时可以通过该接口实现节点资源更新。触发更新的方法有以下两种：<li>直接删除：不做任何校验，直接删除节点缓存，用户请求时触发回源拉取；</li><li>标记过期：将节点资源置为过期，用户请求时触发回源校验，即发送带有 If-None-Match 和 If-Modified-Since 头部的 HTTP 条件请求。若源站响应 200，则节点会回源拉取新的资源并更新缓存；若源站响应 304，则节点不会更新缓存；</li>
        /// 
        /// 清除缓存任务详情请查看[清除缓存](https://cloud.tencent.com/document/product/1552/70759)。
        /// </summary>
        /// <param name="req"><see cref="CreatePurgeTaskRequest"/></param>
        /// <returns><see cref="CreatePurgeTaskResponse"/></returns>
        public Task<CreatePurgeTaskResponse> CreatePurgeTask(CreatePurgeTaskRequest req)
        {
            return InternalRequestAsync<CreatePurgeTaskResponse>(req, "CreatePurgeTask");
        }

        /// <summary>
        /// 当源站资源更新，但节点缓存 TTL 未过期时，用户仍会访问到旧的资源，此时可以通过该接口实现节点资源更新。触发更新的方法有以下两种：<li>直接删除：不做任何校验，直接删除节点缓存，用户请求时触发回源拉取；</li><li>标记过期：将节点资源置为过期，用户请求时触发回源校验，即发送带有 If-None-Match 和 If-Modified-Since 头部的 HTTP 条件请求。若源站响应 200，则节点会回源拉取新的资源并更新缓存；若源站响应 304，则节点不会更新缓存；</li>
        /// 
        /// 清除缓存任务详情请查看[清除缓存](https://cloud.tencent.com/document/product/1552/70759)。
        /// </summary>
        /// <param name="req"><see cref="CreatePurgeTaskRequest"/></param>
        /// <returns><see cref="CreatePurgeTaskResponse"/></returns>
        public CreatePurgeTaskResponse CreatePurgeTaskSync(CreatePurgeTaskRequest req)
        {
            return InternalRequestAsync<CreatePurgeTaskResponse>(req, "CreatePurgeTask")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口用于创建实时日志投递任务。
        /// 
        /// **限制规则**
        /// 
        /// 同一实体（七层域名、四层代理实例、边缘函数实例）在同一 `LogType` + `Area` 组合下，每种 `TaskType` 仅允许创建一个任务。不同 `LogType` 的互斥规则如下：
        /// 
        /// | LogType | 互斥的 TaskType |
        /// | --- | --- |
        /// | 四层代理日志、边缘函数运行日志 | `custom_endpoint`、`s3`、`aws_s3` 三选一 |
        /// 
        /// 当 `TaskType` 为 `log_analysis` 或 `edgeone_logstore` 时：
        /// 
        /// - 仅支持 `LogType` 为 `l7-access-logs` 或 `web-attack`。
        /// - 同一 `ZoneId` + `Area` 下，每种 `LogType` 仅允许创建一个任务，`log_analysis`  与 `edgeone_logstore` 两种类型互斥。
        /// 
        /// **建议**：创建前先通过 [DescribeRealtimeLogDeliveryTasks](https://cloud.tencent.com/document/product/1552/104110) 接口查询已有任务，避免重复添加。
        /// </summary>
        /// <param name="req"><see cref="CreateRealtimeLogDeliveryTaskRequest"/></param>
        /// <returns><see cref="CreateRealtimeLogDeliveryTaskResponse"/></returns>
        public Task<CreateRealtimeLogDeliveryTaskResponse> CreateRealtimeLogDeliveryTask(CreateRealtimeLogDeliveryTaskRequest req)
        {
            return InternalRequestAsync<CreateRealtimeLogDeliveryTaskResponse>(req, "CreateRealtimeLogDeliveryTask");
        }

        /// <summary>
        /// 本接口用于创建实时日志投递任务。
        /// 
        /// **限制规则**
        /// 
        /// 同一实体（七层域名、四层代理实例、边缘函数实例）在同一 `LogType` + `Area` 组合下，每种 `TaskType` 仅允许创建一个任务。不同 `LogType` 的互斥规则如下：
        /// 
        /// | LogType | 互斥的 TaskType |
        /// | --- | --- |
        /// | 四层代理日志、边缘函数运行日志 | `custom_endpoint`、`s3`、`aws_s3` 三选一 |
        /// 
        /// 当 `TaskType` 为 `log_analysis` 或 `edgeone_logstore` 时：
        /// 
        /// - 仅支持 `LogType` 为 `l7-access-logs` 或 `web-attack`。
        /// - 同一 `ZoneId` + `Area` 下，每种 `LogType` 仅允许创建一个任务，`log_analysis`  与 `edgeone_logstore` 两种类型互斥。
        /// 
        /// **建议**：创建前先通过 [DescribeRealtimeLogDeliveryTasks](https://cloud.tencent.com/document/product/1552/104110) 接口查询已有任务，避免重复添加。
        /// </summary>
        /// <param name="req"><see cref="CreateRealtimeLogDeliveryTaskRequest"/></param>
        /// <returns><see cref="CreateRealtimeLogDeliveryTaskResponse"/></returns>
        public CreateRealtimeLogDeliveryTaskResponse CreateRealtimeLogDeliveryTaskSync(CreateRealtimeLogDeliveryTaskRequest req)
        {
            return InternalRequestAsync<CreateRealtimeLogDeliveryTaskResponse>(req, "CreateRealtimeLogDeliveryTask")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口为旧版本创建规则引擎接口，EdgeOne 于 2025 年 1 月 21 日已对规则引擎相关接口全面升级，新版本创建七层加速规则接口详情请参考 [CreateL7AccRules](https://cloud.tencent.com/document/product/1552/115822)。
        /// <p style="color: red;">注意：自 2025 年 1 月 21 日起，旧版接口停止更新迭代，后续新增功能将仅在新版接口中提供，旧版接口支持的原有能力将不受影响。为避免在使用旧版接口时出现数据字段冲突，建议您尽早迁移到新版规则引擎接口。</p>
        /// </summary>
        /// <param name="req"><see cref="CreateRuleRequest"/></param>
        /// <returns><see cref="CreateRuleResponse"/></returns>
        public Task<CreateRuleResponse> CreateRule(CreateRuleRequest req)
        {
            return InternalRequestAsync<CreateRuleResponse>(req, "CreateRule");
        }

        /// <summary>
        /// 本接口为旧版本创建规则引擎接口，EdgeOne 于 2025 年 1 月 21 日已对规则引擎相关接口全面升级，新版本创建七层加速规则接口详情请参考 [CreateL7AccRules](https://cloud.tencent.com/document/product/1552/115822)。
        /// <p style="color: red;">注意：自 2025 年 1 月 21 日起，旧版接口停止更新迭代，后续新增功能将仅在新版接口中提供，旧版接口支持的原有能力将不受影响。为避免在使用旧版接口时出现数据字段冲突，建议您尽早迁移到新版规则引擎接口。</p>
        /// </summary>
        /// <param name="req"><see cref="CreateRuleRequest"/></param>
        /// <returns><see cref="CreateRuleResponse"/></returns>
        public CreateRuleResponse CreateRuleSync(CreateRuleRequest req)
        {
            return InternalRequestAsync<CreateRuleResponse>(req, "CreateRule")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 用于创建 API 资源。
        /// </summary>
        /// <param name="req"><see cref="CreateSecurityAPIResourceRequest"/></param>
        /// <returns><see cref="CreateSecurityAPIResourceResponse"/></returns>
        public Task<CreateSecurityAPIResourceResponse> CreateSecurityAPIResource(CreateSecurityAPIResourceRequest req)
        {
            return InternalRequestAsync<CreateSecurityAPIResourceResponse>(req, "CreateSecurityAPIResource");
        }

        /// <summary>
        /// 用于创建 API 资源。
        /// </summary>
        /// <param name="req"><see cref="CreateSecurityAPIResourceRequest"/></param>
        /// <returns><see cref="CreateSecurityAPIResourceResponse"/></returns>
        public CreateSecurityAPIResourceResponse CreateSecurityAPIResourceSync(CreateSecurityAPIResourceRequest req)
        {
            return InternalRequestAsync<CreateSecurityAPIResourceResponse>(req, "CreateSecurityAPIResource")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 用于创建 API 服务。
        /// </summary>
        /// <param name="req"><see cref="CreateSecurityAPIServiceRequest"/></param>
        /// <returns><see cref="CreateSecurityAPIServiceResponse"/></returns>
        public Task<CreateSecurityAPIServiceResponse> CreateSecurityAPIService(CreateSecurityAPIServiceRequest req)
        {
            return InternalRequestAsync<CreateSecurityAPIServiceResponse>(req, "CreateSecurityAPIService");
        }

        /// <summary>
        /// 用于创建 API 服务。
        /// </summary>
        /// <param name="req"><see cref="CreateSecurityAPIServiceRequest"/></param>
        /// <returns><see cref="CreateSecurityAPIServiceResponse"/></returns>
        public CreateSecurityAPIServiceResponse CreateSecurityAPIServiceSync(CreateSecurityAPIServiceRequest req)
        {
            return InternalRequestAsync<CreateSecurityAPIServiceResponse>(req, "CreateSecurityAPIService")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建客户端认证选项。
        /// </summary>
        /// <param name="req"><see cref="CreateSecurityClientAttesterRequest"/></param>
        /// <returns><see cref="CreateSecurityClientAttesterResponse"/></returns>
        public Task<CreateSecurityClientAttesterResponse> CreateSecurityClientAttester(CreateSecurityClientAttesterRequest req)
        {
            return InternalRequestAsync<CreateSecurityClientAttesterResponse>(req, "CreateSecurityClientAttester");
        }

        /// <summary>
        /// 创建客户端认证选项。
        /// </summary>
        /// <param name="req"><see cref="CreateSecurityClientAttesterRequest"/></param>
        /// <returns><see cref="CreateSecurityClientAttesterResponse"/></returns>
        public CreateSecurityClientAttesterResponse CreateSecurityClientAttesterSync(CreateSecurityClientAttesterRequest req)
        {
            return InternalRequestAsync<CreateSecurityClientAttesterResponse>(req, "CreateSecurityClientAttester")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建安全 IP 组
        /// </summary>
        /// <param name="req"><see cref="CreateSecurityIPGroupRequest"/></param>
        /// <returns><see cref="CreateSecurityIPGroupResponse"/></returns>
        public Task<CreateSecurityIPGroupResponse> CreateSecurityIPGroup(CreateSecurityIPGroupRequest req)
        {
            return InternalRequestAsync<CreateSecurityIPGroupResponse>(req, "CreateSecurityIPGroup");
        }

        /// <summary>
        /// 创建安全 IP 组
        /// </summary>
        /// <param name="req"><see cref="CreateSecurityIPGroupRequest"/></param>
        /// <returns><see cref="CreateSecurityIPGroupResponse"/></returns>
        public CreateSecurityIPGroupResponse CreateSecurityIPGroupSync(CreateSecurityIPGroupRequest req)
        {
            return InternalRequestAsync<CreateSecurityIPGroupResponse>(req, "CreateSecurityIPGroup")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建 JavaScript 注入规则。
        /// </summary>
        /// <param name="req"><see cref="CreateSecurityJSInjectionRuleRequest"/></param>
        /// <returns><see cref="CreateSecurityJSInjectionRuleResponse"/></returns>
        public Task<CreateSecurityJSInjectionRuleResponse> CreateSecurityJSInjectionRule(CreateSecurityJSInjectionRuleRequest req)
        {
            return InternalRequestAsync<CreateSecurityJSInjectionRuleResponse>(req, "CreateSecurityJSInjectionRule");
        }

        /// <summary>
        /// 创建 JavaScript 注入规则。
        /// </summary>
        /// <param name="req"><see cref="CreateSecurityJSInjectionRuleRequest"/></param>
        /// <returns><see cref="CreateSecurityJSInjectionRuleResponse"/></returns>
        public CreateSecurityJSInjectionRuleResponse CreateSecurityJSInjectionRuleSync(CreateSecurityJSInjectionRuleRequest req)
        {
            return InternalRequestAsync<CreateSecurityJSInjectionRuleResponse>(req, "CreateSecurityJSInjectionRule")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 用于创建共享 CNAME，该功能白名单内测中。
        /// </summary>
        /// <param name="req"><see cref="CreateSharedCNAMERequest"/></param>
        /// <returns><see cref="CreateSharedCNAMEResponse"/></returns>
        public Task<CreateSharedCNAMEResponse> CreateSharedCNAME(CreateSharedCNAMERequest req)
        {
            return InternalRequestAsync<CreateSharedCNAMEResponse>(req, "CreateSharedCNAME");
        }

        /// <summary>
        /// 用于创建共享 CNAME，该功能白名单内测中。
        /// </summary>
        /// <param name="req"><see cref="CreateSharedCNAMERequest"/></param>
        /// <returns><see cref="CreateSharedCNAMEResponse"/></returns>
        public CreateSharedCNAMEResponse CreateSharedCNAMESync(CreateSharedCNAMERequest req)
        {
            return InternalRequestAsync<CreateSharedCNAMEResponse>(req, "CreateSharedCNAME")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 创建安全策略配置模板
        /// </summary>
        /// <param name="req"><see cref="CreateWebSecurityTemplateRequest"/></param>
        /// <returns><see cref="CreateWebSecurityTemplateResponse"/></returns>
        public Task<CreateWebSecurityTemplateResponse> CreateWebSecurityTemplate(CreateWebSecurityTemplateRequest req)
        {
            return InternalRequestAsync<CreateWebSecurityTemplateResponse>(req, "CreateWebSecurityTemplate");
        }

        /// <summary>
        /// 创建安全策略配置模板
        /// </summary>
        /// <param name="req"><see cref="CreateWebSecurityTemplateRequest"/></param>
        /// <returns><see cref="CreateWebSecurityTemplateResponse"/></returns>
        public CreateWebSecurityTemplateResponse CreateWebSecurityTemplateSync(CreateWebSecurityTemplateRequest req)
        {
            return InternalRequestAsync<CreateWebSecurityTemplateResponse>(req, "CreateWebSecurityTemplate")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// EdgeOne 为您提供 CNAME、NS 和无域名接入三种接入方式，您需要先通过此接口完成站点创建。CNAME 和 NS 接入站点的场景可参考 [从零开始快速接入 EdgeOne](https://cloud.tencent.com/document/product/1552/87601); 无域名接入的场景可参考 [快速启用四层代理服务](https://cloud.tencent.com/document/product/1552/96051)。
        /// 
        /// > 建议您在账号下已存在套餐时调用本接口创建站点，请在入参时传入 PlanId ，直接将站点绑定至该套餐；不传入 PlanId 时，创建出来的站点会处于未激活状态，无法正常服务，您需要通过 [BindZoneToPlan](https://cloud.tencent.com/document/product/1552/83042) 完成套餐绑定之后，站点才可正常提供服务 。若您当前没有可绑定的套餐时，请前往控制台购买套餐完成站点创建。
        /// </summary>
        /// <param name="req"><see cref="CreateZoneRequest"/></param>
        /// <returns><see cref="CreateZoneResponse"/></returns>
        public Task<CreateZoneResponse> CreateZone(CreateZoneRequest req)
        {
            return InternalRequestAsync<CreateZoneResponse>(req, "CreateZone");
        }

        /// <summary>
        /// EdgeOne 为您提供 CNAME、NS 和无域名接入三种接入方式，您需要先通过此接口完成站点创建。CNAME 和 NS 接入站点的场景可参考 [从零开始快速接入 EdgeOne](https://cloud.tencent.com/document/product/1552/87601); 无域名接入的场景可参考 [快速启用四层代理服务](https://cloud.tencent.com/document/product/1552/96051)。
        /// 
        /// > 建议您在账号下已存在套餐时调用本接口创建站点，请在入参时传入 PlanId ，直接将站点绑定至该套餐；不传入 PlanId 时，创建出来的站点会处于未激活状态，无法正常服务，您需要通过 [BindZoneToPlan](https://cloud.tencent.com/document/product/1552/83042) 完成套餐绑定之后，站点才可正常提供服务 。若您当前没有可绑定的套餐时，请前往控制台购买套餐完成站点创建。
        /// </summary>
        /// <param name="req"><see cref="CreateZoneRequest"/></param>
        /// <returns><see cref="CreateZoneResponse"/></returns>
        public CreateZoneResponse CreateZoneSync(CreateZoneRequest req)
        {
            return InternalRequestAsync<CreateZoneResponse>(req, "CreateZone")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 批量删除加速域名
        /// </summary>
        /// <param name="req"><see cref="DeleteAccelerationDomainsRequest"/></param>
        /// <returns><see cref="DeleteAccelerationDomainsResponse"/></returns>
        public Task<DeleteAccelerationDomainsResponse> DeleteAccelerationDomains(DeleteAccelerationDomainsRequest req)
        {
            return InternalRequestAsync<DeleteAccelerationDomainsResponse>(req, "DeleteAccelerationDomains");
        }

        /// <summary>
        /// 批量删除加速域名
        /// </summary>
        /// <param name="req"><see cref="DeleteAccelerationDomainsRequest"/></param>
        /// <returns><see cref="DeleteAccelerationDomainsResponse"/></returns>
        public DeleteAccelerationDomainsResponse DeleteAccelerationDomainsSync(DeleteAccelerationDomainsRequest req)
        {
            return InternalRequestAsync<DeleteAccelerationDomainsResponse>(req, "DeleteAccelerationDomains")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除别称域名。
        /// 该功能仅企业版套餐支持，并且该功能当前仍在内测中，如需使用，请[联系我们](https://cloud.tencent.com/online-service?from=connect-us)。
        /// </summary>
        /// <param name="req"><see cref="DeleteAliasDomainRequest"/></param>
        /// <returns><see cref="DeleteAliasDomainResponse"/></returns>
        public Task<DeleteAliasDomainResponse> DeleteAliasDomain(DeleteAliasDomainRequest req)
        {
            return InternalRequestAsync<DeleteAliasDomainResponse>(req, "DeleteAliasDomain");
        }

        /// <summary>
        /// 删除别称域名。
        /// 该功能仅企业版套餐支持，并且该功能当前仍在内测中，如需使用，请[联系我们](https://cloud.tencent.com/online-service?from=connect-us)。
        /// </summary>
        /// <param name="req"><see cref="DeleteAliasDomainRequest"/></param>
        /// <returns><see cref="DeleteAliasDomainResponse"/></returns>
        public DeleteAliasDomainResponse DeleteAliasDomainSync(DeleteAliasDomainRequest req)
        {
            return InternalRequestAsync<DeleteAliasDomainResponse>(req, "DeleteAliasDomain")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口为旧版，如需调用请尽快迁移至新版，详情请参考 [删除四层代理实例
        /// ](https://cloud.tencent.com/document/product/1552/103415) 。
        /// </summary>
        /// <param name="req"><see cref="DeleteApplicationProxyRequest"/></param>
        /// <returns><see cref="DeleteApplicationProxyResponse"/></returns>
        public Task<DeleteApplicationProxyResponse> DeleteApplicationProxy(DeleteApplicationProxyRequest req)
        {
            return InternalRequestAsync<DeleteApplicationProxyResponse>(req, "DeleteApplicationProxy");
        }

        /// <summary>
        /// 本接口为旧版，如需调用请尽快迁移至新版，详情请参考 [删除四层代理实例
        /// ](https://cloud.tencent.com/document/product/1552/103415) 。
        /// </summary>
        /// <param name="req"><see cref="DeleteApplicationProxyRequest"/></param>
        /// <returns><see cref="DeleteApplicationProxyResponse"/></returns>
        public DeleteApplicationProxyResponse DeleteApplicationProxySync(DeleteApplicationProxyRequest req)
        {
            return InternalRequestAsync<DeleteApplicationProxyResponse>(req, "DeleteApplicationProxy")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口为旧版，如需调用请尽快迁移至新版，详情请参考 [删除四层代理转发规则](https://cloud.tencent.com/document/product/1552/103414) 。
        /// </summary>
        /// <param name="req"><see cref="DeleteApplicationProxyRuleRequest"/></param>
        /// <returns><see cref="DeleteApplicationProxyRuleResponse"/></returns>
        public Task<DeleteApplicationProxyRuleResponse> DeleteApplicationProxyRule(DeleteApplicationProxyRuleRequest req)
        {
            return InternalRequestAsync<DeleteApplicationProxyRuleResponse>(req, "DeleteApplicationProxyRule");
        }

        /// <summary>
        /// 本接口为旧版，如需调用请尽快迁移至新版，详情请参考 [删除四层代理转发规则](https://cloud.tencent.com/document/product/1552/103414) 。
        /// </summary>
        /// <param name="req"><see cref="DeleteApplicationProxyRuleRequest"/></param>
        /// <returns><see cref="DeleteApplicationProxyRuleResponse"/></returns>
        public DeleteApplicationProxyRuleResponse DeleteApplicationProxyRuleSync(DeleteApplicationProxyRuleRequest req)
        {
            return InternalRequestAsync<DeleteApplicationProxyRuleResponse>(req, "DeleteApplicationProxyRule")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除指定的内容标识符。该功能仅白名单开放。
        /// </summary>
        /// <param name="req"><see cref="DeleteContentIdentifierRequest"/></param>
        /// <returns><see cref="DeleteContentIdentifierResponse"/></returns>
        public Task<DeleteContentIdentifierResponse> DeleteContentIdentifier(DeleteContentIdentifierRequest req)
        {
            return InternalRequestAsync<DeleteContentIdentifierResponse>(req, "DeleteContentIdentifier");
        }

        /// <summary>
        /// 删除指定的内容标识符。该功能仅白名单开放。
        /// </summary>
        /// <param name="req"><see cref="DeleteContentIdentifierRequest"/></param>
        /// <returns><see cref="DeleteContentIdentifierResponse"/></returns>
        public DeleteContentIdentifierResponse DeleteContentIdentifierSync(DeleteContentIdentifierRequest req)
        {
            return InternalRequestAsync<DeleteContentIdentifierResponse>(req, "DeleteContentIdentifier")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除自定义响应页面。
        /// </summary>
        /// <param name="req"><see cref="DeleteCustomErrorPageRequest"/></param>
        /// <returns><see cref="DeleteCustomErrorPageResponse"/></returns>
        public Task<DeleteCustomErrorPageResponse> DeleteCustomErrorPage(DeleteCustomErrorPageRequest req)
        {
            return InternalRequestAsync<DeleteCustomErrorPageResponse>(req, "DeleteCustomErrorPage");
        }

        /// <summary>
        /// 删除自定义响应页面。
        /// </summary>
        /// <param name="req"><see cref="DeleteCustomErrorPageRequest"/></param>
        /// <returns><see cref="DeleteCustomErrorPageResponse"/></returns>
        public DeleteCustomErrorPageResponse DeleteCustomErrorPageSync(DeleteCustomErrorPageRequest req)
        {
            return InternalRequestAsync<DeleteCustomErrorPageResponse>(req, "DeleteCustomErrorPage")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除指定自定义组。若该组已被规则引用，则不允许删除，请先解除引用关系。
        /// </summary>
        /// <param name="req"><see cref="DeleteCustomGroupRequest"/></param>
        /// <returns><see cref="DeleteCustomGroupResponse"/></returns>
        public Task<DeleteCustomGroupResponse> DeleteCustomGroup(DeleteCustomGroupRequest req)
        {
            return InternalRequestAsync<DeleteCustomGroupResponse>(req, "DeleteCustomGroup");
        }

        /// <summary>
        /// 删除指定自定义组。若该组已被规则引用，则不允许删除，请先解除引用关系。
        /// </summary>
        /// <param name="req"><see cref="DeleteCustomGroupRequest"/></param>
        /// <returns><see cref="DeleteCustomGroupResponse"/></returns>
        public DeleteCustomGroupResponse DeleteCustomGroupSync(DeleteCustomGroupRequest req)
        {
            return InternalRequestAsync<DeleteCustomGroupResponse>(req, "DeleteCustomGroup")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 您可以用本接口批量删除 DNS 记录。
        /// </summary>
        /// <param name="req"><see cref="DeleteDnsRecordsRequest"/></param>
        /// <returns><see cref="DeleteDnsRecordsResponse"/></returns>
        public Task<DeleteDnsRecordsResponse> DeleteDnsRecords(DeleteDnsRecordsRequest req)
        {
            return InternalRequestAsync<DeleteDnsRecordsResponse>(req, "DeleteDnsRecords");
        }

        /// <summary>
        /// 您可以用本接口批量删除 DNS 记录。
        /// </summary>
        /// <param name="req"><see cref="DeleteDnsRecordsRequest"/></param>
        /// <returns><see cref="DeleteDnsRecordsResponse"/></returns>
        public DeleteDnsRecordsResponse DeleteDnsRecordsSync(DeleteDnsRecordsRequest req)
        {
            return InternalRequestAsync<DeleteDnsRecordsResponse>(req, "DeleteDnsRecords")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口用于删除指定的 KV 命名空间。删除后命名空间内的所有键值对数据将被清空且不可恢复。若命名空间正被边缘函数引用，需先解除绑定关系后方可删除。
        /// </summary>
        /// <param name="req"><see cref="DeleteEdgeKVNamespaceRequest"/></param>
        /// <returns><see cref="DeleteEdgeKVNamespaceResponse"/></returns>
        public Task<DeleteEdgeKVNamespaceResponse> DeleteEdgeKVNamespace(DeleteEdgeKVNamespaceRequest req)
        {
            return InternalRequestAsync<DeleteEdgeKVNamespaceResponse>(req, "DeleteEdgeKVNamespace");
        }

        /// <summary>
        /// 本接口用于删除指定的 KV 命名空间。删除后命名空间内的所有键值对数据将被清空且不可恢复。若命名空间正被边缘函数引用，需先解除绑定关系后方可删除。
        /// </summary>
        /// <param name="req"><see cref="DeleteEdgeKVNamespaceRequest"/></param>
        /// <returns><see cref="DeleteEdgeKVNamespaceResponse"/></returns>
        public DeleteEdgeKVNamespaceResponse DeleteEdgeKVNamespaceSync(DeleteEdgeKVNamespaceRequest req)
        {
            return InternalRequestAsync<DeleteEdgeKVNamespaceResponse>(req, "DeleteEdgeKVNamespace")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除边缘函数，删除后函数无法恢复，关联的触发规则，环境变量和副本会一并删除。
        /// </summary>
        /// <param name="req"><see cref="DeleteFunctionRequest"/></param>
        /// <returns><see cref="DeleteFunctionResponse"/></returns>
        public Task<DeleteFunctionResponse> DeleteFunction(DeleteFunctionRequest req)
        {
            return InternalRequestAsync<DeleteFunctionResponse>(req, "DeleteFunction");
        }

        /// <summary>
        /// 删除边缘函数，删除后函数无法恢复，关联的触发规则，环境变量和副本会一并删除。
        /// </summary>
        /// <param name="req"><see cref="DeleteFunctionRequest"/></param>
        /// <returns><see cref="DeleteFunctionResponse"/></returns>
        public DeleteFunctionResponse DeleteFunctionSync(DeleteFunctionRequest req)
        {
            return InternalRequestAsync<DeleteFunctionResponse>(req, "DeleteFunction")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口用于删除指定的边缘函数副本。
        /// </summary>
        /// <param name="req"><see cref="DeleteFunctionReplicaRequest"/></param>
        /// <returns><see cref="DeleteFunctionReplicaResponse"/></returns>
        public Task<DeleteFunctionReplicaResponse> DeleteFunctionReplica(DeleteFunctionReplicaRequest req)
        {
            return InternalRequestAsync<DeleteFunctionReplicaResponse>(req, "DeleteFunctionReplica");
        }

        /// <summary>
        /// 本接口用于删除指定的边缘函数副本。
        /// </summary>
        /// <param name="req"><see cref="DeleteFunctionReplicaRequest"/></param>
        /// <returns><see cref="DeleteFunctionReplicaResponse"/></returns>
        public DeleteFunctionReplicaResponse DeleteFunctionReplicaSync(DeleteFunctionReplicaRequest req)
        {
            return InternalRequestAsync<DeleteFunctionReplicaResponse>(req, "DeleteFunctionReplica")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除边缘函数触发规则。
        /// </summary>
        /// <param name="req"><see cref="DeleteFunctionRulesRequest"/></param>
        /// <returns><see cref="DeleteFunctionRulesResponse"/></returns>
        public Task<DeleteFunctionRulesResponse> DeleteFunctionRules(DeleteFunctionRulesRequest req)
        {
            return InternalRequestAsync<DeleteFunctionRulesResponse>(req, "DeleteFunctionRules");
        }

        /// <summary>
        /// 删除边缘函数触发规则。
        /// </summary>
        /// <param name="req"><see cref="DeleteFunctionRulesRequest"/></param>
        /// <returns><see cref="DeleteFunctionRulesResponse"/></returns>
        public DeleteFunctionRulesResponse DeleteFunctionRulesSync(DeleteFunctionRulesRequest req)
        {
            return InternalRequestAsync<DeleteFunctionRulesResponse>(req, "DeleteFunctionRules")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除推理 API Token，删除后该 Token 立即失效，使用其访问推理服务的请求将无法通过鉴权。
        /// </summary>
        /// <param name="req"><see cref="DeleteInferenceAPITokenRequest"/></param>
        /// <returns><see cref="DeleteInferenceAPITokenResponse"/></returns>
        public Task<DeleteInferenceAPITokenResponse> DeleteInferenceAPIToken(DeleteInferenceAPITokenRequest req)
        {
            return InternalRequestAsync<DeleteInferenceAPITokenResponse>(req, "DeleteInferenceAPIToken");
        }

        /// <summary>
        /// 删除推理 API Token，删除后该 Token 立即失效，使用其访问推理服务的请求将无法通过鉴权。
        /// </summary>
        /// <param name="req"><see cref="DeleteInferenceAPITokenRequest"/></param>
        /// <returns><see cref="DeleteInferenceAPITokenResponse"/></returns>
        public DeleteInferenceAPITokenResponse DeleteInferenceAPITokenSync(DeleteInferenceAPITokenRequest req)
        {
            return InternalRequestAsync<DeleteInferenceAPITokenResponse>(req, "DeleteInferenceAPIToken")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 根据站点 id 下唯一的模板标识，删除相应的即时转码模板。
        /// </summary>
        /// <param name="req"><see cref="DeleteJustInTimeTranscodeTemplatesRequest"/></param>
        /// <returns><see cref="DeleteJustInTimeTranscodeTemplatesResponse"/></returns>
        public Task<DeleteJustInTimeTranscodeTemplatesResponse> DeleteJustInTimeTranscodeTemplates(DeleteJustInTimeTranscodeTemplatesRequest req)
        {
            return InternalRequestAsync<DeleteJustInTimeTranscodeTemplatesResponse>(req, "DeleteJustInTimeTranscodeTemplates");
        }

        /// <summary>
        /// 根据站点 id 下唯一的模板标识，删除相应的即时转码模板。
        /// </summary>
        /// <param name="req"><see cref="DeleteJustInTimeTranscodeTemplatesRequest"/></param>
        /// <returns><see cref="DeleteJustInTimeTranscodeTemplatesResponse"/></returns>
        public DeleteJustInTimeTranscodeTemplatesResponse DeleteJustInTimeTranscodeTemplatesSync(DeleteJustInTimeTranscodeTemplatesRequest req)
        {
            return InternalRequestAsync<DeleteJustInTimeTranscodeTemplatesResponse>(req, "DeleteJustInTimeTranscodeTemplates")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 用于删除四层代理实例。
        /// </summary>
        /// <param name="req"><see cref="DeleteL4ProxyRequest"/></param>
        /// <returns><see cref="DeleteL4ProxyResponse"/></returns>
        public Task<DeleteL4ProxyResponse> DeleteL4Proxy(DeleteL4ProxyRequest req)
        {
            return InternalRequestAsync<DeleteL4ProxyResponse>(req, "DeleteL4Proxy");
        }

        /// <summary>
        /// 用于删除四层代理实例。
        /// </summary>
        /// <param name="req"><see cref="DeleteL4ProxyRequest"/></param>
        /// <returns><see cref="DeleteL4ProxyResponse"/></returns>
        public DeleteL4ProxyResponse DeleteL4ProxySync(DeleteL4ProxyRequest req)
        {
            return InternalRequestAsync<DeleteL4ProxyResponse>(req, "DeleteL4Proxy")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 用于删除四层代理转发规则，支持单条或者批量操作。
        /// </summary>
        /// <param name="req"><see cref="DeleteL4ProxyRulesRequest"/></param>
        /// <returns><see cref="DeleteL4ProxyRulesResponse"/></returns>
        public Task<DeleteL4ProxyRulesResponse> DeleteL4ProxyRules(DeleteL4ProxyRulesRequest req)
        {
            return InternalRequestAsync<DeleteL4ProxyRulesResponse>(req, "DeleteL4ProxyRules");
        }

        /// <summary>
        /// 用于删除四层代理转发规则，支持单条或者批量操作。
        /// </summary>
        /// <param name="req"><see cref="DeleteL4ProxyRulesRequest"/></param>
        /// <returns><see cref="DeleteL4ProxyRulesResponse"/></returns>
        public DeleteL4ProxyRulesResponse DeleteL4ProxyRulesSync(DeleteL4ProxyRulesRequest req)
        {
            return InternalRequestAsync<DeleteL4ProxyRulesResponse>(req, "DeleteL4ProxyRules")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口用于删除[规则引擎](https://cloud.tencent.com/document/product/1552/70901)的规则，支持批量删除。
        /// </summary>
        /// <param name="req"><see cref="DeleteL7AccRulesRequest"/></param>
        /// <returns><see cref="DeleteL7AccRulesResponse"/></returns>
        public Task<DeleteL7AccRulesResponse> DeleteL7AccRules(DeleteL7AccRulesRequest req)
        {
            return InternalRequestAsync<DeleteL7AccRulesResponse>(req, "DeleteL7AccRules");
        }

        /// <summary>
        /// 本接口用于删除[规则引擎](https://cloud.tencent.com/document/product/1552/70901)的规则，支持批量删除。
        /// </summary>
        /// <param name="req"><see cref="DeleteL7AccRulesRequest"/></param>
        /// <returns><see cref="DeleteL7AccRulesResponse"/></returns>
        public DeleteL7AccRulesResponse DeleteL7AccRulesSync(DeleteL7AccRulesRequest req)
        {
            return InternalRequestAsync<DeleteL7AccRulesResponse>(req, "DeleteL7AccRules")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除负载均衡实例，若负载均衡示例被其他服务（例如：四层代理等）引用的时候，示例无法被删除，需要先解除引用关系。负载均衡功能内测中，如您需要使用请 [联系我们](https://cloud.tencent.com/online-service)。
        /// </summary>
        /// <param name="req"><see cref="DeleteLoadBalancerRequest"/></param>
        /// <returns><see cref="DeleteLoadBalancerResponse"/></returns>
        public Task<DeleteLoadBalancerResponse> DeleteLoadBalancer(DeleteLoadBalancerRequest req)
        {
            return InternalRequestAsync<DeleteLoadBalancerResponse>(req, "DeleteLoadBalancer");
        }

        /// <summary>
        /// 删除负载均衡实例，若负载均衡示例被其他服务（例如：四层代理等）引用的时候，示例无法被删除，需要先解除引用关系。负载均衡功能内测中，如您需要使用请 [联系我们](https://cloud.tencent.com/online-service)。
        /// </summary>
        /// <param name="req"><see cref="DeleteLoadBalancerRequest"/></param>
        /// <returns><see cref="DeleteLoadBalancerResponse"/></returns>
        public DeleteLoadBalancerResponse DeleteLoadBalancerSync(DeleteLoadBalancerRequest req)
        {
            return InternalRequestAsync<DeleteLoadBalancerResponse>(req, "DeleteLoadBalancer")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 通过本接口删除 EdgeOne 日志库。通过传入  `ZoneId + LogStoreId` 删除指定日志库。
        /// 删除时会检查待删除的日志库  `LogStore.DataSources` 中是否还存在数据来源，若存在会拒绝删除并返回 `ResourceInUse.LogStoreInUse` 。
        /// 若需要删除存在数据来源的日志库，需要先进行数据来源清理，可根据 `LogStore.DataSources` 中的信息，通过 `DescribeRealtimeLogDeliveryTasks` 接口找到对应的实时日志推送任务，删除推送任务或者修改推送任务目的地。
        /// </summary>
        /// <param name="req"><see cref="DeleteLogStoreRequest"/></param>
        /// <returns><see cref="DeleteLogStoreResponse"/></returns>
        public Task<DeleteLogStoreResponse> DeleteLogStore(DeleteLogStoreRequest req)
        {
            return InternalRequestAsync<DeleteLogStoreResponse>(req, "DeleteLogStore");
        }

        /// <summary>
        /// 通过本接口删除 EdgeOne 日志库。通过传入  `ZoneId + LogStoreId` 删除指定日志库。
        /// 删除时会检查待删除的日志库  `LogStore.DataSources` 中是否还存在数据来源，若存在会拒绝删除并返回 `ResourceInUse.LogStoreInUse` 。
        /// 若需要删除存在数据来源的日志库，需要先进行数据来源清理，可根据 `LogStore.DataSources` 中的信息，通过 `DescribeRealtimeLogDeliveryTasks` 接口找到对应的实时日志推送任务，删除推送任务或者修改推送任务目的地。
        /// </summary>
        /// <param name="req"><see cref="DeleteLogStoreRequest"/></param>
        /// <returns><see cref="DeleteLogStoreResponse"/></returns>
        public DeleteLogStoreResponse DeleteLogStoreSync(DeleteLogStoreRequest req)
        {
            return InternalRequestAsync<DeleteLogStoreResponse>(req, "DeleteLogStore")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 通过本接口删除多通道安全加速网关，包括自有网关和云上网关。
        /// </summary>
        /// <param name="req"><see cref="DeleteMultiPathGatewayRequest"/></param>
        /// <returns><see cref="DeleteMultiPathGatewayResponse"/></returns>
        public Task<DeleteMultiPathGatewayResponse> DeleteMultiPathGateway(DeleteMultiPathGatewayRequest req)
        {
            return InternalRequestAsync<DeleteMultiPathGatewayResponse>(req, "DeleteMultiPathGateway");
        }

        /// <summary>
        /// 通过本接口删除多通道安全加速网关，包括自有网关和云上网关。
        /// </summary>
        /// <param name="req"><see cref="DeleteMultiPathGatewayRequest"/></param>
        /// <returns><see cref="DeleteMultiPathGatewayResponse"/></returns>
        public DeleteMultiPathGatewayResponse DeleteMultiPathGatewaySync(DeleteMultiPathGatewayRequest req)
        {
            return InternalRequestAsync<DeleteMultiPathGatewayResponse>(req, "DeleteMultiPathGateway")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 通过本接口删除接入多通道安全加速网关的线路，仅自定义线路支持删除。
        /// </summary>
        /// <param name="req"><see cref="DeleteMultiPathGatewayLineRequest"/></param>
        /// <returns><see cref="DeleteMultiPathGatewayLineResponse"/></returns>
        public Task<DeleteMultiPathGatewayLineResponse> DeleteMultiPathGatewayLine(DeleteMultiPathGatewayLineRequest req)
        {
            return InternalRequestAsync<DeleteMultiPathGatewayLineResponse>(req, "DeleteMultiPathGatewayLine");
        }

        /// <summary>
        /// 通过本接口删除接入多通道安全加速网关的线路，仅自定义线路支持删除。
        /// </summary>
        /// <param name="req"><see cref="DeleteMultiPathGatewayLineRequest"/></param>
        /// <returns><see cref="DeleteMultiPathGatewayLineResponse"/></returns>
        public DeleteMultiPathGatewayLineResponse DeleteMultiPathGatewayLineSync(DeleteMultiPathGatewayLineRequest req)
        {
            return InternalRequestAsync<DeleteMultiPathGatewayLineResponse>(req, "DeleteMultiPathGatewayLine")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除源站组，若源站组仍然被服务（例如：四层代理，域名服务，负载均衡，规则引起）引用，将不允许删除。
        /// </summary>
        /// <param name="req"><see cref="DeleteOriginGroupRequest"/></param>
        /// <returns><see cref="DeleteOriginGroupResponse"/></returns>
        public Task<DeleteOriginGroupResponse> DeleteOriginGroup(DeleteOriginGroupRequest req)
        {
            return InternalRequestAsync<DeleteOriginGroupResponse>(req, "DeleteOriginGroup");
        }

        /// <summary>
        /// 删除源站组，若源站组仍然被服务（例如：四层代理，域名服务，负载均衡，规则引起）引用，将不允许删除。
        /// </summary>
        /// <param name="req"><see cref="DeleteOriginGroupRequest"/></param>
        /// <returns><see cref="DeleteOriginGroupResponse"/></returns>
        public DeleteOriginGroupResponse DeleteOriginGroupSync(DeleteOriginGroupRequest req)
        {
            return InternalRequestAsync<DeleteOriginGroupResponse>(req, "DeleteOriginGroup")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 通过本接口删除实时日志投递任务。
        /// </summary>
        /// <param name="req"><see cref="DeleteRealtimeLogDeliveryTaskRequest"/></param>
        /// <returns><see cref="DeleteRealtimeLogDeliveryTaskResponse"/></returns>
        public Task<DeleteRealtimeLogDeliveryTaskResponse> DeleteRealtimeLogDeliveryTask(DeleteRealtimeLogDeliveryTaskRequest req)
        {
            return InternalRequestAsync<DeleteRealtimeLogDeliveryTaskResponse>(req, "DeleteRealtimeLogDeliveryTask");
        }

        /// <summary>
        /// 通过本接口删除实时日志投递任务。
        /// </summary>
        /// <param name="req"><see cref="DeleteRealtimeLogDeliveryTaskRequest"/></param>
        /// <returns><see cref="DeleteRealtimeLogDeliveryTaskResponse"/></returns>
        public DeleteRealtimeLogDeliveryTaskResponse DeleteRealtimeLogDeliveryTaskSync(DeleteRealtimeLogDeliveryTaskRequest req)
        {
            return InternalRequestAsync<DeleteRealtimeLogDeliveryTaskResponse>(req, "DeleteRealtimeLogDeliveryTask")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口为旧版本删除规则引擎接口，EdgeOne 于 2025 年 1 月 21 日已对规则引擎相关接口全面升级，新版本删除七层加速规则接口详情请参考 [DeleteL7AccRules](https://cloud.tencent.com/document/product/1552/115821)。
        /// <p style="color: red;">注意：自 2025 年 1 月 21 日起，旧版接口停止更新迭代，后续新增功能将仅在新版接口中提供，旧版接口支持的原有能力将不受影响。为避免在使用旧版接口时出现数据字段冲突，建议您尽早迁移到新版规则引擎接口。</p>
        /// </summary>
        /// <param name="req"><see cref="DeleteRulesRequest"/></param>
        /// <returns><see cref="DeleteRulesResponse"/></returns>
        public Task<DeleteRulesResponse> DeleteRules(DeleteRulesRequest req)
        {
            return InternalRequestAsync<DeleteRulesResponse>(req, "DeleteRules");
        }

        /// <summary>
        /// 本接口为旧版本删除规则引擎接口，EdgeOne 于 2025 年 1 月 21 日已对规则引擎相关接口全面升级，新版本删除七层加速规则接口详情请参考 [DeleteL7AccRules](https://cloud.tencent.com/document/product/1552/115821)。
        /// <p style="color: red;">注意：自 2025 年 1 月 21 日起，旧版接口停止更新迭代，后续新增功能将仅在新版接口中提供，旧版接口支持的原有能力将不受影响。为避免在使用旧版接口时出现数据字段冲突，建议您尽早迁移到新版规则引擎接口。</p>
        /// </summary>
        /// <param name="req"><see cref="DeleteRulesRequest"/></param>
        /// <returns><see cref="DeleteRulesResponse"/></returns>
        public DeleteRulesResponse DeleteRulesSync(DeleteRulesRequest req)
        {
            return InternalRequestAsync<DeleteRulesResponse>(req, "DeleteRules")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 用于删除 API 资源。
        /// </summary>
        /// <param name="req"><see cref="DeleteSecurityAPIResourceRequest"/></param>
        /// <returns><see cref="DeleteSecurityAPIResourceResponse"/></returns>
        public Task<DeleteSecurityAPIResourceResponse> DeleteSecurityAPIResource(DeleteSecurityAPIResourceRequest req)
        {
            return InternalRequestAsync<DeleteSecurityAPIResourceResponse>(req, "DeleteSecurityAPIResource");
        }

        /// <summary>
        /// 用于删除 API 资源。
        /// </summary>
        /// <param name="req"><see cref="DeleteSecurityAPIResourceRequest"/></param>
        /// <returns><see cref="DeleteSecurityAPIResourceResponse"/></returns>
        public DeleteSecurityAPIResourceResponse DeleteSecurityAPIResourceSync(DeleteSecurityAPIResourceRequest req)
        {
            return InternalRequestAsync<DeleteSecurityAPIResourceResponse>(req, "DeleteSecurityAPIResource")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 用于删除 API 服务。
        /// </summary>
        /// <param name="req"><see cref="DeleteSecurityAPIServiceRequest"/></param>
        /// <returns><see cref="DeleteSecurityAPIServiceResponse"/></returns>
        public Task<DeleteSecurityAPIServiceResponse> DeleteSecurityAPIService(DeleteSecurityAPIServiceRequest req)
        {
            return InternalRequestAsync<DeleteSecurityAPIServiceResponse>(req, "DeleteSecurityAPIService");
        }

        /// <summary>
        /// 用于删除 API 服务。
        /// </summary>
        /// <param name="req"><see cref="DeleteSecurityAPIServiceRequest"/></param>
        /// <returns><see cref="DeleteSecurityAPIServiceResponse"/></returns>
        public DeleteSecurityAPIServiceResponse DeleteSecurityAPIServiceSync(DeleteSecurityAPIServiceRequest req)
        {
            return InternalRequestAsync<DeleteSecurityAPIServiceResponse>(req, "DeleteSecurityAPIService")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除客户端认证选项。
        /// </summary>
        /// <param name="req"><see cref="DeleteSecurityClientAttesterRequest"/></param>
        /// <returns><see cref="DeleteSecurityClientAttesterResponse"/></returns>
        public Task<DeleteSecurityClientAttesterResponse> DeleteSecurityClientAttester(DeleteSecurityClientAttesterRequest req)
        {
            return InternalRequestAsync<DeleteSecurityClientAttesterResponse>(req, "DeleteSecurityClientAttester");
        }

        /// <summary>
        /// 删除客户端认证选项。
        /// </summary>
        /// <param name="req"><see cref="DeleteSecurityClientAttesterRequest"/></param>
        /// <returns><see cref="DeleteSecurityClientAttesterResponse"/></returns>
        public DeleteSecurityClientAttesterResponse DeleteSecurityClientAttesterSync(DeleteSecurityClientAttesterRequest req)
        {
            return InternalRequestAsync<DeleteSecurityClientAttesterResponse>(req, "DeleteSecurityClientAttester")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除指定 IP 组，如果有规则引用了 IP 组情况，则不允许删除。
        /// </summary>
        /// <param name="req"><see cref="DeleteSecurityIPGroupRequest"/></param>
        /// <returns><see cref="DeleteSecurityIPGroupResponse"/></returns>
        public Task<DeleteSecurityIPGroupResponse> DeleteSecurityIPGroup(DeleteSecurityIPGroupRequest req)
        {
            return InternalRequestAsync<DeleteSecurityIPGroupResponse>(req, "DeleteSecurityIPGroup");
        }

        /// <summary>
        /// 删除指定 IP 组，如果有规则引用了 IP 组情况，则不允许删除。
        /// </summary>
        /// <param name="req"><see cref="DeleteSecurityIPGroupRequest"/></param>
        /// <returns><see cref="DeleteSecurityIPGroupResponse"/></returns>
        public DeleteSecurityIPGroupResponse DeleteSecurityIPGroupSync(DeleteSecurityIPGroupRequest req)
        {
            return InternalRequestAsync<DeleteSecurityIPGroupResponse>(req, "DeleteSecurityIPGroup")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除 JavaScript 注入规则。
        /// </summary>
        /// <param name="req"><see cref="DeleteSecurityJSInjectionRuleRequest"/></param>
        /// <returns><see cref="DeleteSecurityJSInjectionRuleResponse"/></returns>
        public Task<DeleteSecurityJSInjectionRuleResponse> DeleteSecurityJSInjectionRule(DeleteSecurityJSInjectionRuleRequest req)
        {
            return InternalRequestAsync<DeleteSecurityJSInjectionRuleResponse>(req, "DeleteSecurityJSInjectionRule");
        }

        /// <summary>
        /// 删除 JavaScript 注入规则。
        /// </summary>
        /// <param name="req"><see cref="DeleteSecurityJSInjectionRuleRequest"/></param>
        /// <returns><see cref="DeleteSecurityJSInjectionRuleResponse"/></returns>
        public DeleteSecurityJSInjectionRuleResponse DeleteSecurityJSInjectionRuleSync(DeleteSecurityJSInjectionRuleRequest req)
        {
            return InternalRequestAsync<DeleteSecurityJSInjectionRuleResponse>(req, "DeleteSecurityJSInjectionRule")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 用于删除共享 CNAME，该功能白名单内测中。
        /// </summary>
        /// <param name="req"><see cref="DeleteSharedCNAMERequest"/></param>
        /// <returns><see cref="DeleteSharedCNAMEResponse"/></returns>
        public Task<DeleteSharedCNAMEResponse> DeleteSharedCNAME(DeleteSharedCNAMERequest req)
        {
            return InternalRequestAsync<DeleteSharedCNAMEResponse>(req, "DeleteSharedCNAME");
        }

        /// <summary>
        /// 用于删除共享 CNAME，该功能白名单内测中。
        /// </summary>
        /// <param name="req"><see cref="DeleteSharedCNAMERequest"/></param>
        /// <returns><see cref="DeleteSharedCNAMEResponse"/></returns>
        public DeleteSharedCNAMEResponse DeleteSharedCNAMESync(DeleteSharedCNAMERequest req)
        {
            return InternalRequestAsync<DeleteSharedCNAMEResponse>(req, "DeleteSharedCNAME")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除安全策略配置模板
        /// </summary>
        /// <param name="req"><see cref="DeleteWebSecurityTemplateRequest"/></param>
        /// <returns><see cref="DeleteWebSecurityTemplateResponse"/></returns>
        public Task<DeleteWebSecurityTemplateResponse> DeleteWebSecurityTemplate(DeleteWebSecurityTemplateRequest req)
        {
            return InternalRequestAsync<DeleteWebSecurityTemplateResponse>(req, "DeleteWebSecurityTemplate");
        }

        /// <summary>
        /// 删除安全策略配置模板
        /// </summary>
        /// <param name="req"><see cref="DeleteWebSecurityTemplateRequest"/></param>
        /// <returns><see cref="DeleteWebSecurityTemplateResponse"/></returns>
        public DeleteWebSecurityTemplateResponse DeleteWebSecurityTemplateSync(DeleteWebSecurityTemplateRequest req)
        {
            return InternalRequestAsync<DeleteWebSecurityTemplateResponse>(req, "DeleteWebSecurityTemplate")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 删除站点。
        /// </summary>
        /// <param name="req"><see cref="DeleteZoneRequest"/></param>
        /// <returns><see cref="DeleteZoneResponse"/></returns>
        public Task<DeleteZoneResponse> DeleteZone(DeleteZoneRequest req)
        {
            return InternalRequestAsync<DeleteZoneResponse>(req, "DeleteZone");
        }

        /// <summary>
        /// 删除站点。
        /// </summary>
        /// <param name="req"><see cref="DeleteZoneRequest"/></param>
        /// <returns><see cref="DeleteZoneResponse"/></returns>
        public DeleteZoneResponse DeleteZoneSync(DeleteZoneRequest req)
        {
            return InternalRequestAsync<DeleteZoneResponse>(req, "DeleteZone")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 在版本管理模式下，用于版本发布，可通过 EnvId 将版本发布至测试环境或生产环境。版本管理功能内测中，当前仅白名单开放。
        /// </summary>
        /// <param name="req"><see cref="DeployConfigGroupVersionRequest"/></param>
        /// <returns><see cref="DeployConfigGroupVersionResponse"/></returns>
        public Task<DeployConfigGroupVersionResponse> DeployConfigGroupVersion(DeployConfigGroupVersionRequest req)
        {
            return InternalRequestAsync<DeployConfigGroupVersionResponse>(req, "DeployConfigGroupVersion");
        }

        /// <summary>
        /// 在版本管理模式下，用于版本发布，可通过 EnvId 将版本发布至测试环境或生产环境。版本管理功能内测中，当前仅白名单开放。
        /// </summary>
        /// <param name="req"><see cref="DeployConfigGroupVersionRequest"/></param>
        /// <returns><see cref="DeployConfigGroupVersionResponse"/></returns>
        public DeployConfigGroupVersionResponse DeployConfigGroupVersionSync(DeployConfigGroupVersionRequest req)
        {
            return InternalRequestAsync<DeployConfigGroupVersionResponse>(req, "DeployConfigGroupVersion")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 您可以通过本接口查看站点下的域名信息，包括加速域名、源站以及域名状态等信息。您可以查看站点下全部域名的信息，也可以指定过滤条件查询对应的域名信息。
        /// </summary>
        /// <param name="req"><see cref="DescribeAccelerationDomainsRequest"/></param>
        /// <returns><see cref="DescribeAccelerationDomainsResponse"/></returns>
        public Task<DescribeAccelerationDomainsResponse> DescribeAccelerationDomains(DescribeAccelerationDomainsRequest req)
        {
            return InternalRequestAsync<DescribeAccelerationDomainsResponse>(req, "DescribeAccelerationDomains");
        }

        /// <summary>
        /// 您可以通过本接口查看站点下的域名信息，包括加速域名、源站以及域名状态等信息。您可以查看站点下全部域名的信息，也可以指定过滤条件查询对应的域名信息。
        /// </summary>
        /// <param name="req"><see cref="DescribeAccelerationDomainsRequest"/></param>
        /// <returns><see cref="DescribeAccelerationDomainsResponse"/></returns>
        public DescribeAccelerationDomainsResponse DescribeAccelerationDomainsSync(DescribeAccelerationDomainsRequest req)
        {
            return InternalRequestAsync<DescribeAccelerationDomainsResponse>(req, "DescribeAccelerationDomains")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询别称域名信息列表。
        /// 该功能仅企业版套餐支持，并且该功能当前仍在内测中，如需使用，请[联系我们](https://cloud.tencent.com/online-service?from=connect-us)。
        /// </summary>
        /// <param name="req"><see cref="DescribeAliasDomainsRequest"/></param>
        /// <returns><see cref="DescribeAliasDomainsResponse"/></returns>
        public Task<DescribeAliasDomainsResponse> DescribeAliasDomains(DescribeAliasDomainsRequest req)
        {
            return InternalRequestAsync<DescribeAliasDomainsResponse>(req, "DescribeAliasDomains");
        }

        /// <summary>
        /// 查询别称域名信息列表。
        /// 该功能仅企业版套餐支持，并且该功能当前仍在内测中，如需使用，请[联系我们](https://cloud.tencent.com/online-service?from=connect-us)。
        /// </summary>
        /// <param name="req"><see cref="DescribeAliasDomainsRequest"/></param>
        /// <returns><see cref="DescribeAliasDomainsResponse"/></returns>
        public DescribeAliasDomainsResponse DescribeAliasDomainsSync(DescribeAliasDomainsRequest req)
        {
            return InternalRequestAsync<DescribeAliasDomainsResponse>(req, "DescribeAliasDomains")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口为旧版，如需调用请尽快迁移至新版，新版接口中将四层代理实例列表的查询和四层转发规则的查询拆分成两个接口，详情请参考 [查询四层代理实例列表](https://cloud.tencent.com/document/product/1552/103413) 和 [查询四层代理转发规则列表](https://cloud.tencent.com/document/product/1552/103412)。
        /// </summary>
        /// <param name="req"><see cref="DescribeApplicationProxiesRequest"/></param>
        /// <returns><see cref="DescribeApplicationProxiesResponse"/></returns>
        public Task<DescribeApplicationProxiesResponse> DescribeApplicationProxies(DescribeApplicationProxiesRequest req)
        {
            return InternalRequestAsync<DescribeApplicationProxiesResponse>(req, "DescribeApplicationProxies");
        }

        /// <summary>
        /// 本接口为旧版，如需调用请尽快迁移至新版，新版接口中将四层代理实例列表的查询和四层转发规则的查询拆分成两个接口，详情请参考 [查询四层代理实例列表](https://cloud.tencent.com/document/product/1552/103413) 和 [查询四层代理转发规则列表](https://cloud.tencent.com/document/product/1552/103412)。
        /// </summary>
        /// <param name="req"><see cref="DescribeApplicationProxiesRequest"/></param>
        /// <returns><see cref="DescribeApplicationProxiesResponse"/></returns>
        public DescribeApplicationProxiesResponse DescribeApplicationProxiesSync(DescribeApplicationProxiesRequest req)
        {
            return InternalRequestAsync<DescribeApplicationProxiesResponse>(req, "DescribeApplicationProxies")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询站点规则引擎操作可用的定制配置列表。
        /// </summary>
        /// <param name="req"><see cref="DescribeAvailableCustomActionsForRuleEngineRequest"/></param>
        /// <returns><see cref="DescribeAvailableCustomActionsForRuleEngineResponse"/></returns>
        public Task<DescribeAvailableCustomActionsForRuleEngineResponse> DescribeAvailableCustomActionsForRuleEngine(DescribeAvailableCustomActionsForRuleEngineRequest req)
        {
            return InternalRequestAsync<DescribeAvailableCustomActionsForRuleEngineResponse>(req, "DescribeAvailableCustomActionsForRuleEngine");
        }

        /// <summary>
        /// 查询站点规则引擎操作可用的定制配置列表。
        /// </summary>
        /// <param name="req"><see cref="DescribeAvailableCustomActionsForRuleEngineRequest"/></param>
        /// <returns><see cref="DescribeAvailableCustomActionsForRuleEngineResponse"/></returns>
        public DescribeAvailableCustomActionsForRuleEngineResponse DescribeAvailableCustomActionsForRuleEngineSync(DescribeAvailableCustomActionsForRuleEngineRequest req)
        {
            return InternalRequestAsync<DescribeAvailableCustomActionsForRuleEngineResponse>(req, "DescribeAvailableCustomActionsForRuleEngine")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询源站防护 IP 段控制域详细信息，包含版本号和具体IP网段信息等。
        /// 标准控制域和精简控制域主要区别在于提供的 IP 段数量差异，后者数量更少,但是使用上有些限制，具体限制请咨询产品。具体格式说明如下：
        /// 标准控制域：
        /// <li>gaz：标准全球控制域；</li>
        /// <li>mlc：标准中国控制域；</li>
        /// <li>emc：标准海外(全球不含中国)控制域；</li>
        /// 精简控制域控制域：
        /// <li>plat-gaz：精简全球控制域；</li>
        /// <li>plat-mlc：精简中国控制域；</li>
        /// <li>plat-emc：精简海外(全球不含中国)控制域；</li>
        /// <li>plat-specific-gaz：定制版控全球可用区制域；</li>
        /// <li>plat-specific-mlc：定制版控中国大陆可用区控制域；</li>
        /// <li>plat-specific-emc：定制版控全球（不含中国大陆）可用区控制域；</li>
        /// 缩写说明：
        /// <li>gaz：Global AZ Availability Zone;</li>
        /// <li>mlc：mainlandChina;</li>
        /// <li>emc：Exclude mainlandChina.</li>
        /// </summary>
        /// <param name="req"><see cref="DescribeAvailableOriginACLFamilyRequest"/></param>
        /// <returns><see cref="DescribeAvailableOriginACLFamilyResponse"/></returns>
        public Task<DescribeAvailableOriginACLFamilyResponse> DescribeAvailableOriginACLFamily(DescribeAvailableOriginACLFamilyRequest req)
        {
            return InternalRequestAsync<DescribeAvailableOriginACLFamilyResponse>(req, "DescribeAvailableOriginACLFamily");
        }

        /// <summary>
        /// 查询源站防护 IP 段控制域详细信息，包含版本号和具体IP网段信息等。
        /// 标准控制域和精简控制域主要区别在于提供的 IP 段数量差异，后者数量更少,但是使用上有些限制，具体限制请咨询产品。具体格式说明如下：
        /// 标准控制域：
        /// <li>gaz：标准全球控制域；</li>
        /// <li>mlc：标准中国控制域；</li>
        /// <li>emc：标准海外(全球不含中国)控制域；</li>
        /// 精简控制域控制域：
        /// <li>plat-gaz：精简全球控制域；</li>
        /// <li>plat-mlc：精简中国控制域；</li>
        /// <li>plat-emc：精简海外(全球不含中国)控制域；</li>
        /// <li>plat-specific-gaz：定制版控全球可用区制域；</li>
        /// <li>plat-specific-mlc：定制版控中国大陆可用区控制域；</li>
        /// <li>plat-specific-emc：定制版控全球（不含中国大陆）可用区控制域；</li>
        /// 缩写说明：
        /// <li>gaz：Global AZ Availability Zone;</li>
        /// <li>mlc：mainlandChina;</li>
        /// <li>emc：Exclude mainlandChina.</li>
        /// </summary>
        /// <param name="req"><see cref="DescribeAvailableOriginACLFamilyRequest"/></param>
        /// <returns><see cref="DescribeAvailableOriginACLFamilyResponse"/></returns>
        public DescribeAvailableOriginACLFamilyResponse DescribeAvailableOriginACLFamilySync(DescribeAvailableOriginACLFamilyRequest req)
        {
            return InternalRequestAsync<DescribeAvailableOriginACLFamilyResponse>(req, "DescribeAvailableOriginACLFamily")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询当前账户可用套餐信息列表
        /// </summary>
        /// <param name="req"><see cref="DescribeAvailablePlansRequest"/></param>
        /// <returns><see cref="DescribeAvailablePlansResponse"/></returns>
        public Task<DescribeAvailablePlansResponse> DescribeAvailablePlans(DescribeAvailablePlansRequest req)
        {
            return InternalRequestAsync<DescribeAvailablePlansResponse>(req, "DescribeAvailablePlans");
        }

        /// <summary>
        /// 查询当前账户可用套餐信息列表
        /// </summary>
        /// <param name="req"><see cref="DescribeAvailablePlansRequest"/></param>
        /// <returns><see cref="DescribeAvailablePlansResponse"/></returns>
        public DescribeAvailablePlansResponse DescribeAvailablePlansSync(DescribeAvailablePlansRequest req)
        {
            return InternalRequestAsync<DescribeAvailablePlansResponse>(req, "DescribeAvailablePlans")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 通过本接口查询计费数据。
        /// </summary>
        /// <param name="req"><see cref="DescribeBillingDataRequest"/></param>
        /// <returns><see cref="DescribeBillingDataResponse"/></returns>
        public Task<DescribeBillingDataResponse> DescribeBillingData(DescribeBillingDataRequest req)
        {
            return InternalRequestAsync<DescribeBillingDataResponse>(req, "DescribeBillingData");
        }

        /// <summary>
        /// 通过本接口查询计费数据。
        /// </summary>
        /// <param name="req"><see cref="DescribeBillingDataRequest"/></param>
        /// <returns><see cref="DescribeBillingDataResponse"/></returns>
        public DescribeBillingDataResponse DescribeBillingDataSync(DescribeBillingDataRequest req)
        {
            return InternalRequestAsync<DescribeBillingDataResponse>(req, "DescribeBillingData")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 在版本管理模式下，用于获取版本的详细信息，包括版本 ID、描述、状态、创建时间、所属配置组信息以及版本配置文件的内容。
        /// 
        /// 版本配置文件的内容根据文件大小采用以下两种返回方式：
        /// 
        /// - 不超过 10 MB：同时返回 Content（版本文件的内容）和 ContentDownloadUrl（版本文件的下载链接）参数，您可以通过任一参数获取版本配置文件的内容。
        /// - 超过 10 MB：仅返回 ContentDownloadUrl 参数，Content 为空。您可以通过 ContentDownloadUrl 返回的下载链接获取版本配置文件，具体下载方式请参考出参 ContentDownloadUrl 的参数描述。
        /// </summary>
        /// <param name="req"><see cref="DescribeConfigGroupVersionDetailRequest"/></param>
        /// <returns><see cref="DescribeConfigGroupVersionDetailResponse"/></returns>
        public Task<DescribeConfigGroupVersionDetailResponse> DescribeConfigGroupVersionDetail(DescribeConfigGroupVersionDetailRequest req)
        {
            return InternalRequestAsync<DescribeConfigGroupVersionDetailResponse>(req, "DescribeConfigGroupVersionDetail");
        }

        /// <summary>
        /// 在版本管理模式下，用于获取版本的详细信息，包括版本 ID、描述、状态、创建时间、所属配置组信息以及版本配置文件的内容。
        /// 
        /// 版本配置文件的内容根据文件大小采用以下两种返回方式：
        /// 
        /// - 不超过 10 MB：同时返回 Content（版本文件的内容）和 ContentDownloadUrl（版本文件的下载链接）参数，您可以通过任一参数获取版本配置文件的内容。
        /// - 超过 10 MB：仅返回 ContentDownloadUrl 参数，Content 为空。您可以通过 ContentDownloadUrl 返回的下载链接获取版本配置文件，具体下载方式请参考出参 ContentDownloadUrl 的参数描述。
        /// </summary>
        /// <param name="req"><see cref="DescribeConfigGroupVersionDetailRequest"/></param>
        /// <returns><see cref="DescribeConfigGroupVersionDetailResponse"/></returns>
        public DescribeConfigGroupVersionDetailResponse DescribeConfigGroupVersionDetailSync(DescribeConfigGroupVersionDetailRequest req)
        {
            return InternalRequestAsync<DescribeConfigGroupVersionDetailResponse>(req, "DescribeConfigGroupVersionDetail")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 在版本管理模式下，用于查询指定配置组的版本列表。版本管理功能内测中，当前仅白名单开放。
        /// </summary>
        /// <param name="req"><see cref="DescribeConfigGroupVersionsRequest"/></param>
        /// <returns><see cref="DescribeConfigGroupVersionsResponse"/></returns>
        public Task<DescribeConfigGroupVersionsResponse> DescribeConfigGroupVersions(DescribeConfigGroupVersionsRequest req)
        {
            return InternalRequestAsync<DescribeConfigGroupVersionsResponse>(req, "DescribeConfigGroupVersions");
        }

        /// <summary>
        /// 在版本管理模式下，用于查询指定配置组的版本列表。版本管理功能内测中，当前仅白名单开放。
        /// </summary>
        /// <param name="req"><see cref="DescribeConfigGroupVersionsRequest"/></param>
        /// <returns><see cref="DescribeConfigGroupVersionsResponse"/></returns>
        public DescribeConfigGroupVersionsResponse DescribeConfigGroupVersionsSync(DescribeConfigGroupVersionsRequest req)
        {
            return InternalRequestAsync<DescribeConfigGroupVersionsResponse>(req, "DescribeConfigGroupVersions")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 批量查询内容标识符，可以根据 ID、描述、状态或者标签过滤。按照状态查询被删除的内容标识符仅保留三个月。该功能仅白名单开放。
        /// </summary>
        /// <param name="req"><see cref="DescribeContentIdentifiersRequest"/></param>
        /// <returns><see cref="DescribeContentIdentifiersResponse"/></returns>
        public Task<DescribeContentIdentifiersResponse> DescribeContentIdentifiers(DescribeContentIdentifiersRequest req)
        {
            return InternalRequestAsync<DescribeContentIdentifiersResponse>(req, "DescribeContentIdentifiers");
        }

        /// <summary>
        /// 批量查询内容标识符，可以根据 ID、描述、状态或者标签过滤。按照状态查询被删除的内容标识符仅保留三个月。该功能仅白名单开放。
        /// </summary>
        /// <param name="req"><see cref="DescribeContentIdentifiersRequest"/></param>
        /// <returns><see cref="DescribeContentIdentifiersResponse"/></returns>
        public DescribeContentIdentifiersResponse DescribeContentIdentifiersSync(DescribeContentIdentifiersRequest req)
        {
            return InternalRequestAsync<DescribeContentIdentifiersResponse>(req, "DescribeContentIdentifiers")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询内容管理接口配额
        /// </summary>
        /// <param name="req"><see cref="DescribeContentQuotaRequest"/></param>
        /// <returns><see cref="DescribeContentQuotaResponse"/></returns>
        public Task<DescribeContentQuotaResponse> DescribeContentQuota(DescribeContentQuotaRequest req)
        {
            return InternalRequestAsync<DescribeContentQuotaResponse>(req, "DescribeContentQuota");
        }

        /// <summary>
        /// 查询内容管理接口配额
        /// </summary>
        /// <param name="req"><see cref="DescribeContentQuotaRequest"/></param>
        /// <returns><see cref="DescribeContentQuotaResponse"/></returns>
        public DescribeContentQuotaResponse DescribeContentQuotaSync(DescribeContentQuotaRequest req)
        {
            return InternalRequestAsync<DescribeContentQuotaResponse>(req, "DescribeContentQuota")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询自定义错误页列表。
        /// </summary>
        /// <param name="req"><see cref="DescribeCustomErrorPagesRequest"/></param>
        /// <returns><see cref="DescribeCustomErrorPagesResponse"/></returns>
        public Task<DescribeCustomErrorPagesResponse> DescribeCustomErrorPages(DescribeCustomErrorPagesRequest req)
        {
            return InternalRequestAsync<DescribeCustomErrorPagesResponse>(req, "DescribeCustomErrorPages");
        }

        /// <summary>
        /// 查询自定义错误页列表。
        /// </summary>
        /// <param name="req"><see cref="DescribeCustomErrorPagesRequest"/></param>
        /// <returns><see cref="DescribeCustomErrorPagesResponse"/></returns>
        public DescribeCustomErrorPagesResponse DescribeCustomErrorPagesSync(DescribeCustomErrorPagesRequest req)
        {
            return InternalRequestAsync<DescribeCustomErrorPagesResponse>(req, "DescribeCustomErrorPages")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询单个自定义组的详细信息，包含组内全量条目（通过 Limit/Offset 分页返回）。DescribeCustomGroups 列表接口每组最多返回前 500 个条目，如需获取全量条目，请使用本接口。GroupId 可通过 CreateCustomGroup 创建时返回或 DescribeCustomGroups 查询获取。
        /// </summary>
        /// <param name="req"><see cref="DescribeCustomGroupRequest"/></param>
        /// <returns><see cref="DescribeCustomGroupResponse"/></returns>
        public Task<DescribeCustomGroupResponse> DescribeCustomGroup(DescribeCustomGroupRequest req)
        {
            return InternalRequestAsync<DescribeCustomGroupResponse>(req, "DescribeCustomGroup");
        }

        /// <summary>
        /// 查询单个自定义组的详细信息，包含组内全量条目（通过 Limit/Offset 分页返回）。DescribeCustomGroups 列表接口每组最多返回前 500 个条目，如需获取全量条目，请使用本接口。GroupId 可通过 CreateCustomGroup 创建时返回或 DescribeCustomGroups 查询获取。
        /// </summary>
        /// <param name="req"><see cref="DescribeCustomGroupRequest"/></param>
        /// <returns><see cref="DescribeCustomGroupResponse"/></returns>
        public DescribeCustomGroupResponse DescribeCustomGroupSync(DescribeCustomGroupRequest req)
        {
            return InternalRequestAsync<DescribeCustomGroupResponse>(req, "DescribeCustomGroup")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取使用自定义组的安全策略配置。
        /// </summary>
        /// <param name="req"><see cref="DescribeCustomGroupReferencesRequest"/></param>
        /// <returns><see cref="DescribeCustomGroupReferencesResponse"/></returns>
        public Task<DescribeCustomGroupReferencesResponse> DescribeCustomGroupReferences(DescribeCustomGroupReferencesRequest req)
        {
            return InternalRequestAsync<DescribeCustomGroupReferencesResponse>(req, "DescribeCustomGroupReferences");
        }

        /// <summary>
        /// 获取使用自定义组的安全策略配置。
        /// </summary>
        /// <param name="req"><see cref="DescribeCustomGroupReferencesRequest"/></param>
        /// <returns><see cref="DescribeCustomGroupReferencesResponse"/></returns>
        public DescribeCustomGroupReferencesResponse DescribeCustomGroupReferencesSync(DescribeCustomGroupReferencesRequest req)
        {
            return InternalRequestAsync<DescribeCustomGroupReferencesResponse>(req, "DescribeCustomGroupReferences")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询指定站点下的自定义组列表。本接口只返回每个自定义组前 500 个条目，如需查询组内完整条目请使用 DescribeSecurityCustomGroup 接口查询。
        /// </summary>
        /// <param name="req"><see cref="DescribeCustomGroupsRequest"/></param>
        /// <returns><see cref="DescribeCustomGroupsResponse"/></returns>
        public Task<DescribeCustomGroupsResponse> DescribeCustomGroups(DescribeCustomGroupsRequest req)
        {
            return InternalRequestAsync<DescribeCustomGroupsResponse>(req, "DescribeCustomGroups");
        }

        /// <summary>
        /// 查询指定站点下的自定义组列表。本接口只返回每个自定义组前 500 个条目，如需查询组内完整条目请使用 DescribeSecurityCustomGroup 接口查询。
        /// </summary>
        /// <param name="req"><see cref="DescribeCustomGroupsRequest"/></param>
        /// <returns><see cref="DescribeCustomGroupsResponse"/></returns>
        public DescribeCustomGroupsResponse DescribeCustomGroupsSync(DescribeCustomGroupsRequest req)
        {
            return InternalRequestAsync<DescribeCustomGroupsResponse>(req, "DescribeCustomGroups")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（DescribeDDoSAttackData）用于查询DDoS攻击时序数据。
        /// </summary>
        /// <param name="req"><see cref="DescribeDDoSAttackDataRequest"/></param>
        /// <returns><see cref="DescribeDDoSAttackDataResponse"/></returns>
        public Task<DescribeDDoSAttackDataResponse> DescribeDDoSAttackData(DescribeDDoSAttackDataRequest req)
        {
            return InternalRequestAsync<DescribeDDoSAttackDataResponse>(req, "DescribeDDoSAttackData");
        }

        /// <summary>
        /// 本接口（DescribeDDoSAttackData）用于查询DDoS攻击时序数据。
        /// </summary>
        /// <param name="req"><see cref="DescribeDDoSAttackDataRequest"/></param>
        /// <returns><see cref="DescribeDDoSAttackDataResponse"/></returns>
        public DescribeDDoSAttackDataResponse DescribeDDoSAttackDataSync(DescribeDDoSAttackDataRequest req)
        {
            return InternalRequestAsync<DescribeDDoSAttackDataResponse>(req, "DescribeDDoSAttackData")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（DescribeDDoSAttackEvent）用于查询DDoS攻击事件列表。
        /// </summary>
        /// <param name="req"><see cref="DescribeDDoSAttackEventRequest"/></param>
        /// <returns><see cref="DescribeDDoSAttackEventResponse"/></returns>
        public Task<DescribeDDoSAttackEventResponse> DescribeDDoSAttackEvent(DescribeDDoSAttackEventRequest req)
        {
            return InternalRequestAsync<DescribeDDoSAttackEventResponse>(req, "DescribeDDoSAttackEvent");
        }

        /// <summary>
        /// 本接口（DescribeDDoSAttackEvent）用于查询DDoS攻击事件列表。
        /// </summary>
        /// <param name="req"><see cref="DescribeDDoSAttackEventRequest"/></param>
        /// <returns><see cref="DescribeDDoSAttackEventResponse"/></returns>
        public DescribeDDoSAttackEventResponse DescribeDDoSAttackEventSync(DescribeDDoSAttackEventRequest req)
        {
            return InternalRequestAsync<DescribeDDoSAttackEventResponse>(req, "DescribeDDoSAttackEvent")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（DescribeDDoSAttackTopData）用于查询DDoS攻击Top数据。
        /// </summary>
        /// <param name="req"><see cref="DescribeDDoSAttackTopDataRequest"/></param>
        /// <returns><see cref="DescribeDDoSAttackTopDataResponse"/></returns>
        public Task<DescribeDDoSAttackTopDataResponse> DescribeDDoSAttackTopData(DescribeDDoSAttackTopDataRequest req)
        {
            return InternalRequestAsync<DescribeDDoSAttackTopDataResponse>(req, "DescribeDDoSAttackTopData");
        }

        /// <summary>
        /// 本接口（DescribeDDoSAttackTopData）用于查询DDoS攻击Top数据。
        /// </summary>
        /// <param name="req"><see cref="DescribeDDoSAttackTopDataRequest"/></param>
        /// <returns><see cref="DescribeDDoSAttackTopDataResponse"/></returns>
        public DescribeDDoSAttackTopDataResponse DescribeDDoSAttackTopDataSync(DescribeDDoSAttackTopDataRequest req)
        {
            return InternalRequestAsync<DescribeDDoSAttackTopDataResponse>(req, "DescribeDDoSAttackTopData")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取站点的独立 DDoS 防护信息。
        /// </summary>
        /// <param name="req"><see cref="DescribeDDoSProtectionRequest"/></param>
        /// <returns><see cref="DescribeDDoSProtectionResponse"/></returns>
        public Task<DescribeDDoSProtectionResponse> DescribeDDoSProtection(DescribeDDoSProtectionRequest req)
        {
            return InternalRequestAsync<DescribeDDoSProtectionResponse>(req, "DescribeDDoSProtection");
        }

        /// <summary>
        /// 获取站点的独立 DDoS 防护信息。
        /// </summary>
        /// <param name="req"><see cref="DescribeDDoSProtectionRequest"/></param>
        /// <returns><see cref="DescribeDDoSProtectionResponse"/></returns>
        public DescribeDDoSProtectionResponse DescribeDDoSProtectionSync(DescribeDDoSProtectionRequest req)
        {
            return InternalRequestAsync<DescribeDDoSProtectionResponse>(req, "DescribeDDoSProtection")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询默认证书列表
        /// <p style="color: red;">注意：该旧版接口已停止更新迭代，后续新增功能将仅在新版接口中提供，旧版接口支持的原有能力将不受影响。如需查询域名配置的证书，请使用DescribeAccelerationDomains。</p>
        /// </summary>
        /// <param name="req"><see cref="DescribeDefaultCertificatesRequest"/></param>
        /// <returns><see cref="DescribeDefaultCertificatesResponse"/></returns>
        public Task<DescribeDefaultCertificatesResponse> DescribeDefaultCertificates(DescribeDefaultCertificatesRequest req)
        {
            return InternalRequestAsync<DescribeDefaultCertificatesResponse>(req, "DescribeDefaultCertificates");
        }

        /// <summary>
        /// 查询默认证书列表
        /// <p style="color: red;">注意：该旧版接口已停止更新迭代，后续新增功能将仅在新版接口中提供，旧版接口支持的原有能力将不受影响。如需查询域名配置的证书，请使用DescribeAccelerationDomains。</p>
        /// </summary>
        /// <param name="req"><see cref="DescribeDefaultCertificatesRequest"/></param>
        /// <returns><see cref="DescribeDefaultCertificatesResponse"/></returns>
        public DescribeDefaultCertificatesResponse DescribeDefaultCertificatesSync(DescribeDefaultCertificatesRequest req)
        {
            return InternalRequestAsync<DescribeDefaultCertificatesResponse>(req, "DescribeDefaultCertificates")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 在版本管理模式下，用于查询生产/测试环境的版本发布历史。版本管理功能内测中，当前仅白名单开放。
        /// </summary>
        /// <param name="req"><see cref="DescribeDeployHistoryRequest"/></param>
        /// <returns><see cref="DescribeDeployHistoryResponse"/></returns>
        public Task<DescribeDeployHistoryResponse> DescribeDeployHistory(DescribeDeployHistoryRequest req)
        {
            return InternalRequestAsync<DescribeDeployHistoryResponse>(req, "DescribeDeployHistory");
        }

        /// <summary>
        /// 在版本管理模式下，用于查询生产/测试环境的版本发布历史。版本管理功能内测中，当前仅白名单开放。
        /// </summary>
        /// <param name="req"><see cref="DescribeDeployHistoryRequest"/></param>
        /// <returns><see cref="DescribeDeployHistoryResponse"/></returns>
        public DescribeDeployHistoryResponse DescribeDeployHistorySync(DescribeDeployHistoryRequest req)
        {
            return InternalRequestAsync<DescribeDeployHistoryResponse>(req, "DescribeDeployHistory")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 您可以用过本接口查看站点下的 DNS 记录信息，包括 DNS 记录名、记录类型以及记录内容等信息，支持指定过滤条件查询对应的 DNS 记录信息。
        /// </summary>
        /// <param name="req"><see cref="DescribeDnsRecordsRequest"/></param>
        /// <returns><see cref="DescribeDnsRecordsResponse"/></returns>
        public Task<DescribeDnsRecordsResponse> DescribeDnsRecords(DescribeDnsRecordsRequest req)
        {
            return InternalRequestAsync<DescribeDnsRecordsResponse>(req, "DescribeDnsRecords");
        }

        /// <summary>
        /// 您可以用过本接口查看站点下的 DNS 记录信息，包括 DNS 记录名、记录类型以及记录内容等信息，支持指定过滤条件查询对应的 DNS 记录信息。
        /// </summary>
        /// <param name="req"><see cref="DescribeDnsRecordsRequest"/></param>
        /// <returns><see cref="DescribeDnsRecordsResponse"/></returns>
        public DescribeDnsRecordsResponse DescribeDnsRecordsSync(DescribeDnsRecordsRequest req)
        {
            return InternalRequestAsync<DescribeDnsRecordsResponse>(req, "DescribeDnsRecords")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询指定站点下的 KV 命名空间列表，支持分页、排序和条件过滤。返回命名空间的基本信息、存储容量使用情况以及被引用关系。若查询不到数据，则返回空数组。
        /// </summary>
        /// <param name="req"><see cref="DescribeEdgeKVNamespacesRequest"/></param>
        /// <returns><see cref="DescribeEdgeKVNamespacesResponse"/></returns>
        public Task<DescribeEdgeKVNamespacesResponse> DescribeEdgeKVNamespaces(DescribeEdgeKVNamespacesRequest req)
        {
            return InternalRequestAsync<DescribeEdgeKVNamespacesResponse>(req, "DescribeEdgeKVNamespaces");
        }

        /// <summary>
        /// 查询指定站点下的 KV 命名空间列表，支持分页、排序和条件过滤。返回命名空间的基本信息、存储容量使用情况以及被引用关系。若查询不到数据，则返回空数组。
        /// </summary>
        /// <param name="req"><see cref="DescribeEdgeKVNamespacesRequest"/></param>
        /// <returns><see cref="DescribeEdgeKVNamespacesResponse"/></returns>
        public DescribeEdgeKVNamespacesResponse DescribeEdgeKVNamespacesSync(DescribeEdgeKVNamespacesRequest req)
        {
            return InternalRequestAsync<DescribeEdgeKVNamespacesResponse>(req, "DescribeEdgeKVNamespaces")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 在版本管理模式下，用于查询环境信息，可获取环境 ID、类型、当前生效版本等。版本管理功能内测中，当前仅白名单开放。
        /// </summary>
        /// <param name="req"><see cref="DescribeEnvironmentsRequest"/></param>
        /// <returns><see cref="DescribeEnvironmentsResponse"/></returns>
        public Task<DescribeEnvironmentsResponse> DescribeEnvironments(DescribeEnvironmentsRequest req)
        {
            return InternalRequestAsync<DescribeEnvironmentsResponse>(req, "DescribeEnvironments");
        }

        /// <summary>
        /// 在版本管理模式下，用于查询环境信息，可获取环境 ID、类型、当前生效版本等。版本管理功能内测中，当前仅白名单开放。
        /// </summary>
        /// <param name="req"><see cref="DescribeEnvironmentsRequest"/></param>
        /// <returns><see cref="DescribeEnvironmentsResponse"/></returns>
        public DescribeEnvironmentsResponse DescribeEnvironmentsSync(DescribeEnvironmentsRequest req)
        {
            return InternalRequestAsync<DescribeEnvironmentsResponse>(req, "DescribeEnvironments")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口用于查询指定边缘函数的组件绑定列表，支持分页和条件过滤，返回绑定的组件类型、变量名及配置参数等详细信息。当前支持的绑定组件类型为 KV 命名空间（kv_namespace）。
        /// </summary>
        /// <param name="req"><see cref="DescribeFunctionComponentBindingsRequest"/></param>
        /// <returns><see cref="DescribeFunctionComponentBindingsResponse"/></returns>
        public Task<DescribeFunctionComponentBindingsResponse> DescribeFunctionComponentBindings(DescribeFunctionComponentBindingsRequest req)
        {
            return InternalRequestAsync<DescribeFunctionComponentBindingsResponse>(req, "DescribeFunctionComponentBindings");
        }

        /// <summary>
        /// 本接口用于查询指定边缘函数的组件绑定列表，支持分页和条件过滤，返回绑定的组件类型、变量名及配置参数等详细信息。当前支持的绑定组件类型为 KV 命名空间（kv_namespace）。
        /// </summary>
        /// <param name="req"><see cref="DescribeFunctionComponentBindingsRequest"/></param>
        /// <returns><see cref="DescribeFunctionComponentBindingsResponse"/></returns>
        public DescribeFunctionComponentBindingsResponse DescribeFunctionComponentBindingsSync(DescribeFunctionComponentBindingsRequest req)
        {
            return InternalRequestAsync<DescribeFunctionComponentBindingsResponse>(req, "DescribeFunctionComponentBindings")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口用于查询边缘函数的副本列表。
        /// </summary>
        /// <param name="req"><see cref="DescribeFunctionReplicasRequest"/></param>
        /// <returns><see cref="DescribeFunctionReplicasResponse"/></returns>
        public Task<DescribeFunctionReplicasResponse> DescribeFunctionReplicas(DescribeFunctionReplicasRequest req)
        {
            return InternalRequestAsync<DescribeFunctionReplicasResponse>(req, "DescribeFunctionReplicas");
        }

        /// <summary>
        /// 本接口用于查询边缘函数的副本列表。
        /// </summary>
        /// <param name="req"><see cref="DescribeFunctionReplicasRequest"/></param>
        /// <returns><see cref="DescribeFunctionReplicasResponse"/></returns>
        public DescribeFunctionReplicasResponse DescribeFunctionReplicasSync(DescribeFunctionReplicasRequest req)
        {
            return InternalRequestAsync<DescribeFunctionReplicasResponse>(req, "DescribeFunctionReplicas")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询边缘函数触发规则列表，支持按照规则 ID、函数 ID、规则描述等条件进行过滤。
        /// </summary>
        /// <param name="req"><see cref="DescribeFunctionRulesRequest"/></param>
        /// <returns><see cref="DescribeFunctionRulesResponse"/></returns>
        public Task<DescribeFunctionRulesResponse> DescribeFunctionRules(DescribeFunctionRulesRequest req)
        {
            return InternalRequestAsync<DescribeFunctionRulesResponse>(req, "DescribeFunctionRules");
        }

        /// <summary>
        /// 查询边缘函数触发规则列表，支持按照规则 ID、函数 ID、规则描述等条件进行过滤。
        /// </summary>
        /// <param name="req"><see cref="DescribeFunctionRulesRequest"/></param>
        /// <returns><see cref="DescribeFunctionRulesResponse"/></returns>
        public DescribeFunctionRulesResponse DescribeFunctionRulesSync(DescribeFunctionRulesRequest req)
        {
            return InternalRequestAsync<DescribeFunctionRulesResponse>(req, "DescribeFunctionRules")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询边缘函数运行环境，包括环境变量。
        /// </summary>
        /// <param name="req"><see cref="DescribeFunctionRuntimeEnvironmentRequest"/></param>
        /// <returns><see cref="DescribeFunctionRuntimeEnvironmentResponse"/></returns>
        public Task<DescribeFunctionRuntimeEnvironmentResponse> DescribeFunctionRuntimeEnvironment(DescribeFunctionRuntimeEnvironmentRequest req)
        {
            return InternalRequestAsync<DescribeFunctionRuntimeEnvironmentResponse>(req, "DescribeFunctionRuntimeEnvironment");
        }

        /// <summary>
        /// 查询边缘函数运行环境，包括环境变量。
        /// </summary>
        /// <param name="req"><see cref="DescribeFunctionRuntimeEnvironmentRequest"/></param>
        /// <returns><see cref="DescribeFunctionRuntimeEnvironmentResponse"/></returns>
        public DescribeFunctionRuntimeEnvironmentResponse DescribeFunctionRuntimeEnvironmentSync(DescribeFunctionRuntimeEnvironmentRequest req)
        {
            return InternalRequestAsync<DescribeFunctionRuntimeEnvironmentResponse>(req, "DescribeFunctionRuntimeEnvironment")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询边缘函数列表，支持函数 ID、函数名称、描述等条件的过滤。
        /// </summary>
        /// <param name="req"><see cref="DescribeFunctionsRequest"/></param>
        /// <returns><see cref="DescribeFunctionsResponse"/></returns>
        public Task<DescribeFunctionsResponse> DescribeFunctions(DescribeFunctionsRequest req)
        {
            return InternalRequestAsync<DescribeFunctionsResponse>(req, "DescribeFunctions");
        }

        /// <summary>
        /// 查询边缘函数列表，支持函数 ID、函数名称、描述等条件的过滤。
        /// </summary>
        /// <param name="req"><see cref="DescribeFunctionsRequest"/></param>
        /// <returns><see cref="DescribeFunctionsResponse"/></returns>
        public DescribeFunctionsResponse DescribeFunctionsSync(DescribeFunctionsRequest req)
        {
            return InternalRequestAsync<DescribeFunctionsResponse>(req, "DescribeFunctions")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口为旧版，EdgeOne 已对规则引擎相关接口全面升级，可通过 [DescribeL7AccSetting](https://cloud.tencent.com/document/product/1552/115819) 和 [DescribeL7AccRules](https://cloud.tencent.com/document/product/1552/115820) 来获取域名的详细配置。
        /// </summary>
        /// <param name="req"><see cref="DescribeHostsSettingRequest"/></param>
        /// <returns><see cref="DescribeHostsSettingResponse"/></returns>
        public Task<DescribeHostsSettingResponse> DescribeHostsSetting(DescribeHostsSettingRequest req)
        {
            return InternalRequestAsync<DescribeHostsSettingResponse>(req, "DescribeHostsSetting");
        }

        /// <summary>
        /// 本接口为旧版，EdgeOne 已对规则引擎相关接口全面升级，可通过 [DescribeL7AccSetting](https://cloud.tencent.com/document/product/1552/115819) 和 [DescribeL7AccRules](https://cloud.tencent.com/document/product/1552/115820) 来获取域名的详细配置。
        /// </summary>
        /// <param name="req"><see cref="DescribeHostsSettingRequest"/></param>
        /// <returns><see cref="DescribeHostsSettingResponse"/></returns>
        public DescribeHostsSettingResponse DescribeHostsSettingSync(DescribeHostsSettingRequest req)
        {
            return InternalRequestAsync<DescribeHostsSettingResponse>(req, "DescribeHostsSetting")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取使用 IP 分组的策略配置。
        /// </summary>
        /// <param name="req"><see cref="DescribeIPGroupReferencesRequest"/></param>
        /// <returns><see cref="DescribeIPGroupReferencesResponse"/></returns>
        public Task<DescribeIPGroupReferencesResponse> DescribeIPGroupReferences(DescribeIPGroupReferencesRequest req)
        {
            return InternalRequestAsync<DescribeIPGroupReferencesResponse>(req, "DescribeIPGroupReferences");
        }

        /// <summary>
        /// 获取使用 IP 分组的策略配置。
        /// </summary>
        /// <param name="req"><see cref="DescribeIPGroupReferencesRequest"/></param>
        /// <returns><see cref="DescribeIPGroupReferencesResponse"/></returns>
        public DescribeIPGroupReferencesResponse DescribeIPGroupReferencesSync(DescribeIPGroupReferencesRequest req)
        {
            return InternalRequestAsync<DescribeIPGroupReferencesResponse>(req, "DescribeIPGroupReferences")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 该接口可用于查询 IP 是否为 EdgeOne IP。
        /// </summary>
        /// <param name="req"><see cref="DescribeIPRegionRequest"/></param>
        /// <returns><see cref="DescribeIPRegionResponse"/></returns>
        public Task<DescribeIPRegionResponse> DescribeIPRegion(DescribeIPRegionRequest req)
        {
            return InternalRequestAsync<DescribeIPRegionResponse>(req, "DescribeIPRegion");
        }

        /// <summary>
        /// 该接口可用于查询 IP 是否为 EdgeOne IP。
        /// </summary>
        /// <param name="req"><see cref="DescribeIPRegionRequest"/></param>
        /// <returns><see cref="DescribeIPRegionResponse"/></returns>
        public DescribeIPRegionResponse DescribeIPRegionSync(DescribeIPRegionRequest req)
        {
            return InternalRequestAsync<DescribeIPRegionResponse>(req, "DescribeIPRegion")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询站点的验证信息。
        /// </summary>
        /// <param name="req"><see cref="DescribeIdentificationsRequest"/></param>
        /// <returns><see cref="DescribeIdentificationsResponse"/></returns>
        public Task<DescribeIdentificationsResponse> DescribeIdentifications(DescribeIdentificationsRequest req)
        {
            return InternalRequestAsync<DescribeIdentificationsResponse>(req, "DescribeIdentifications");
        }

        /// <summary>
        /// 查询站点的验证信息。
        /// </summary>
        /// <param name="req"><see cref="DescribeIdentificationsRequest"/></param>
        /// <returns><see cref="DescribeIdentificationsResponse"/></returns>
        public DescribeIdentificationsResponse DescribeIdentificationsSync(DescribeIdentificationsRequest req)
        {
            return InternalRequestAsync<DescribeIdentificationsResponse>(req, "DescribeIdentifications")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询推理 API Token 列表，返回 Token 的 ID、名称、内容和创建时间，支持分页查询。
        /// </summary>
        /// <param name="req"><see cref="DescribeInferenceAPITokensRequest"/></param>
        /// <returns><see cref="DescribeInferenceAPITokensResponse"/></returns>
        public Task<DescribeInferenceAPITokensResponse> DescribeInferenceAPITokens(DescribeInferenceAPITokensRequest req)
        {
            return InternalRequestAsync<DescribeInferenceAPITokensResponse>(req, "DescribeInferenceAPITokens");
        }

        /// <summary>
        /// 查询推理 API Token 列表，返回 Token 的 ID、名称、内容和创建时间，支持分页查询。
        /// </summary>
        /// <param name="req"><see cref="DescribeInferenceAPITokensRequest"/></param>
        /// <returns><see cref="DescribeInferenceAPITokensResponse"/></returns>
        public DescribeInferenceAPITokensResponse DescribeInferenceAPITokensSync(DescribeInferenceAPITokensRequest req)
        {
            return InternalRequestAsync<DescribeInferenceAPITokensResponse>(req, "DescribeInferenceAPITokens")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询推理服务域名列表，返回域名的Cname地址、归属权验证和证书等相关信息。
        /// </summary>
        /// <param name="req"><see cref="DescribeInferenceDomainsRequest"/></param>
        /// <returns><see cref="DescribeInferenceDomainsResponse"/></returns>
        public Task<DescribeInferenceDomainsResponse> DescribeInferenceDomains(DescribeInferenceDomainsRequest req)
        {
            return InternalRequestAsync<DescribeInferenceDomainsResponse>(req, "DescribeInferenceDomains");
        }

        /// <summary>
        /// 查询推理服务域名列表，返回域名的Cname地址、归属权验证和证书等相关信息。
        /// </summary>
        /// <param name="req"><see cref="DescribeInferenceDomainsRequest"/></param>
        /// <returns><see cref="DescribeInferenceDomainsResponse"/></returns>
        public DescribeInferenceDomainsResponse DescribeInferenceDomainsSync(DescribeInferenceDomainsRequest req)
        {
            return InternalRequestAsync<DescribeInferenceDomainsResponse>(req, "DescribeInferenceDomains")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询推理硬件规格列表，返回各规格的 CPU、内存、GPU 和显存等配置，创建服务时可从中选择所需规格。
        /// </summary>
        /// <param name="req"><see cref="DescribeInferenceHardwareSpecificationsRequest"/></param>
        /// <returns><see cref="DescribeInferenceHardwareSpecificationsResponse"/></returns>
        public Task<DescribeInferenceHardwareSpecificationsResponse> DescribeInferenceHardwareSpecifications(DescribeInferenceHardwareSpecificationsRequest req)
        {
            return InternalRequestAsync<DescribeInferenceHardwareSpecificationsResponse>(req, "DescribeInferenceHardwareSpecifications");
        }

        /// <summary>
        /// 查询推理硬件规格列表，返回各规格的 CPU、内存、GPU 和显存等配置，创建服务时可从中选择所需规格。
        /// </summary>
        /// <param name="req"><see cref="DescribeInferenceHardwareSpecificationsRequest"/></param>
        /// <returns><see cref="DescribeInferenceHardwareSpecificationsResponse"/></returns>
        public DescribeInferenceHardwareSpecificationsResponse DescribeInferenceHardwareSpecificationsSync(DescribeInferenceHardwareSpecificationsRequest req)
        {
            return InternalRequestAsync<DescribeInferenceHardwareSpecificationsResponse>(req, "DescribeInferenceHardwareSpecifications")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询推理服务指定一次部署的日志，返回日志内容和产生时间，支持按时间范围检索、分页和排序。
        /// </summary>
        /// <param name="req"><see cref="DescribeInferenceServiceDeploymentLogsRequest"/></param>
        /// <returns><see cref="DescribeInferenceServiceDeploymentLogsResponse"/></returns>
        public Task<DescribeInferenceServiceDeploymentLogsResponse> DescribeInferenceServiceDeploymentLogs(DescribeInferenceServiceDeploymentLogsRequest req)
        {
            return InternalRequestAsync<DescribeInferenceServiceDeploymentLogsResponse>(req, "DescribeInferenceServiceDeploymentLogs");
        }

        /// <summary>
        /// 查询推理服务指定一次部署的日志，返回日志内容和产生时间，支持按时间范围检索、分页和排序。
        /// </summary>
        /// <param name="req"><see cref="DescribeInferenceServiceDeploymentLogsRequest"/></param>
        /// <returns><see cref="DescribeInferenceServiceDeploymentLogsResponse"/></returns>
        public DescribeInferenceServiceDeploymentLogsResponse DescribeInferenceServiceDeploymentLogsSync(DescribeInferenceServiceDeploymentLogsRequest req)
        {
            return InternalRequestAsync<DescribeInferenceServiceDeploymentLogsResponse>(req, "DescribeInferenceServiceDeploymentLogs")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询推理服务部署历史列表，返回每次部署的操作类型、状态、耗时、配置快照和是否为当前生效配置，支持分页和排序。
        /// </summary>
        /// <param name="req"><see cref="DescribeInferenceServiceDeploymentRecordsRequest"/></param>
        /// <returns><see cref="DescribeInferenceServiceDeploymentRecordsResponse"/></returns>
        public Task<DescribeInferenceServiceDeploymentRecordsResponse> DescribeInferenceServiceDeploymentRecords(DescribeInferenceServiceDeploymentRecordsRequest req)
        {
            return InternalRequestAsync<DescribeInferenceServiceDeploymentRecordsResponse>(req, "DescribeInferenceServiceDeploymentRecords");
        }

        /// <summary>
        /// 查询推理服务部署历史列表，返回每次部署的操作类型、状态、耗时、配置快照和是否为当前生效配置，支持分页和排序。
        /// </summary>
        /// <param name="req"><see cref="DescribeInferenceServiceDeploymentRecordsRequest"/></param>
        /// <returns><see cref="DescribeInferenceServiceDeploymentRecordsResponse"/></returns>
        public DescribeInferenceServiceDeploymentRecordsResponse DescribeInferenceServiceDeploymentRecordsSync(DescribeInferenceServiceDeploymentRecordsRequest req)
        {
            return InternalRequestAsync<DescribeInferenceServiceDeploymentRecordsResponse>(req, "DescribeInferenceServiceDeploymentRecords")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 用于查询指定推理服务的实例列表，常用于查看推理服务的部署实例及其运行状态。
        /// </summary>
        /// <param name="req"><see cref="DescribeInferenceServiceInstancesRequest"/></param>
        /// <returns><see cref="DescribeInferenceServiceInstancesResponse"/></returns>
        public Task<DescribeInferenceServiceInstancesResponse> DescribeInferenceServiceInstances(DescribeInferenceServiceInstancesRequest req)
        {
            return InternalRequestAsync<DescribeInferenceServiceInstancesResponse>(req, "DescribeInferenceServiceInstances");
        }

        /// <summary>
        /// 用于查询指定推理服务的实例列表，常用于查看推理服务的部署实例及其运行状态。
        /// </summary>
        /// <param name="req"><see cref="DescribeInferenceServiceInstancesRequest"/></param>
        /// <returns><see cref="DescribeInferenceServiceInstancesResponse"/></returns>
        public DescribeInferenceServiceInstancesResponse DescribeInferenceServiceInstancesSync(DescribeInferenceServiceInstancesRequest req)
        {
            return InternalRequestAsync<DescribeInferenceServiceInstancesResponse>(req, "DescribeInferenceServiceInstances")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询推理服务监控数据，支持 CPU、内存、GPU、显存使用率和实例数量等指标，可指定时间范围和聚合粒度，最多查询最近 30 天的数据。
        /// </summary>
        /// <param name="req"><see cref="DescribeInferenceServiceMonitorDataRequest"/></param>
        /// <returns><see cref="DescribeInferenceServiceMonitorDataResponse"/></returns>
        public Task<DescribeInferenceServiceMonitorDataResponse> DescribeInferenceServiceMonitorData(DescribeInferenceServiceMonitorDataRequest req)
        {
            return InternalRequestAsync<DescribeInferenceServiceMonitorDataResponse>(req, "DescribeInferenceServiceMonitorData");
        }

        /// <summary>
        /// 查询推理服务监控数据，支持 CPU、内存、GPU、显存使用率和实例数量等指标，可指定时间范围和聚合粒度，最多查询最近 30 天的数据。
        /// </summary>
        /// <param name="req"><see cref="DescribeInferenceServiceMonitorDataRequest"/></param>
        /// <returns><see cref="DescribeInferenceServiceMonitorDataResponse"/></returns>
        public DescribeInferenceServiceMonitorDataResponse DescribeInferenceServiceMonitorDataSync(DescribeInferenceServiceMonitorDataRequest req)
        {
            return InternalRequestAsync<DescribeInferenceServiceMonitorDataResponse>(req, "DescribeInferenceServiceMonitorData")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询推理服务列表，支持按服务名称、服务 ID、状态过滤，返回服务的配置、运行状态、实例数和推理访问地址等信息。
        /// </summary>
        /// <param name="req"><see cref="DescribeInferenceServicesRequest"/></param>
        /// <returns><see cref="DescribeInferenceServicesResponse"/></returns>
        public Task<DescribeInferenceServicesResponse> DescribeInferenceServices(DescribeInferenceServicesRequest req)
        {
            return InternalRequestAsync<DescribeInferenceServicesResponse>(req, "DescribeInferenceServices");
        }

        /// <summary>
        /// 查询推理服务列表，支持按服务名称、服务 ID、状态过滤，返回服务的配置、运行状态、实例数和推理访问地址等信息。
        /// </summary>
        /// <param name="req"><see cref="DescribeInferenceServicesRequest"/></param>
        /// <returns><see cref="DescribeInferenceServicesResponse"/></returns>
        public DescribeInferenceServicesResponse DescribeInferenceServicesSync(DescribeInferenceServicesRequest req)
        {
            return InternalRequestAsync<DescribeInferenceServicesResponse>(req, "DescribeInferenceServices")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 根据即时转码模板名字、模板类型或唯一标识，获取即时转码模板详情列表。返回结果包含符合条件的所有用户自定义模板及预置模板。
        /// </summary>
        /// <param name="req"><see cref="DescribeJustInTimeTranscodeTemplatesRequest"/></param>
        /// <returns><see cref="DescribeJustInTimeTranscodeTemplatesResponse"/></returns>
        public Task<DescribeJustInTimeTranscodeTemplatesResponse> DescribeJustInTimeTranscodeTemplates(DescribeJustInTimeTranscodeTemplatesRequest req)
        {
            return InternalRequestAsync<DescribeJustInTimeTranscodeTemplatesResponse>(req, "DescribeJustInTimeTranscodeTemplates");
        }

        /// <summary>
        /// 根据即时转码模板名字、模板类型或唯一标识，获取即时转码模板详情列表。返回结果包含符合条件的所有用户自定义模板及预置模板。
        /// </summary>
        /// <param name="req"><see cref="DescribeJustInTimeTranscodeTemplatesRequest"/></param>
        /// <returns><see cref="DescribeJustInTimeTranscodeTemplatesResponse"/></returns>
        public DescribeJustInTimeTranscodeTemplatesResponse DescribeJustInTimeTranscodeTemplatesSync(DescribeJustInTimeTranscodeTemplatesRequest req)
        {
            return InternalRequestAsync<DescribeJustInTimeTranscodeTemplatesResponse>(req, "DescribeJustInTimeTranscodeTemplates")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 用于查询四层代理实例列表。
        /// </summary>
        /// <param name="req"><see cref="DescribeL4ProxyRequest"/></param>
        /// <returns><see cref="DescribeL4ProxyResponse"/></returns>
        public Task<DescribeL4ProxyResponse> DescribeL4Proxy(DescribeL4ProxyRequest req)
        {
            return InternalRequestAsync<DescribeL4ProxyResponse>(req, "DescribeL4Proxy");
        }

        /// <summary>
        /// 用于查询四层代理实例列表。
        /// </summary>
        /// <param name="req"><see cref="DescribeL4ProxyRequest"/></param>
        /// <returns><see cref="DescribeL4ProxyResponse"/></returns>
        public DescribeL4ProxyResponse DescribeL4ProxySync(DescribeL4ProxyRequest req)
        {
            return InternalRequestAsync<DescribeL4ProxyResponse>(req, "DescribeL4Proxy")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询四层代理实例下的转发规则列表。
        /// </summary>
        /// <param name="req"><see cref="DescribeL4ProxyRulesRequest"/></param>
        /// <returns><see cref="DescribeL4ProxyRulesResponse"/></returns>
        public Task<DescribeL4ProxyRulesResponse> DescribeL4ProxyRules(DescribeL4ProxyRulesRequest req)
        {
            return InternalRequestAsync<DescribeL4ProxyRulesResponse>(req, "DescribeL4ProxyRules");
        }

        /// <summary>
        /// 查询四层代理实例下的转发规则列表。
        /// </summary>
        /// <param name="req"><see cref="DescribeL4ProxyRulesRequest"/></param>
        /// <returns><see cref="DescribeL4ProxyRulesResponse"/></returns>
        public DescribeL4ProxyRulesResponse DescribeL4ProxyRulesSync(DescribeL4ProxyRulesRequest req)
        {
            return InternalRequestAsync<DescribeL4ProxyRulesResponse>(req, "DescribeL4ProxyRules")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口用于查询[规则引擎](https://cloud.tencent.com/document/product/1552/70901)的规则列表。
        /// </summary>
        /// <param name="req"><see cref="DescribeL7AccRulesRequest"/></param>
        /// <returns><see cref="DescribeL7AccRulesResponse"/></returns>
        public Task<DescribeL7AccRulesResponse> DescribeL7AccRules(DescribeL7AccRulesRequest req)
        {
            return InternalRequestAsync<DescribeL7AccRulesResponse>(req, "DescribeL7AccRules");
        }

        /// <summary>
        /// 本接口用于查询[规则引擎](https://cloud.tencent.com/document/product/1552/70901)的规则列表。
        /// </summary>
        /// <param name="req"><see cref="DescribeL7AccRulesRequest"/></param>
        /// <returns><see cref="DescribeL7AccRulesResponse"/></returns>
        public DescribeL7AccRulesResponse DescribeL7AccRulesSync(DescribeL7AccRulesRequest req)
        {
            return InternalRequestAsync<DescribeL7AccRulesResponse>(req, "DescribeL7AccRules")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口用于查询[站点加速](https://cloud.tencent.com/document/product/1552/96193)全局配置。
        /// </summary>
        /// <param name="req"><see cref="DescribeL7AccSettingRequest"/></param>
        /// <returns><see cref="DescribeL7AccSettingResponse"/></returns>
        public Task<DescribeL7AccSettingResponse> DescribeL7AccSetting(DescribeL7AccSettingRequest req)
        {
            return InternalRequestAsync<DescribeL7AccSettingResponse>(req, "DescribeL7AccSetting");
        }

        /// <summary>
        /// 本接口用于查询[站点加速](https://cloud.tencent.com/document/product/1552/96193)全局配置。
        /// </summary>
        /// <param name="req"><see cref="DescribeL7AccSettingRequest"/></param>
        /// <returns><see cref="DescribeL7AccSettingResponse"/></returns>
        public DescribeL7AccSettingResponse DescribeL7AccSettingSync(DescribeL7AccSettingRequest req)
        {
            return InternalRequestAsync<DescribeL7AccSettingResponse>(req, "DescribeL7AccSetting")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询负载均衡实例列表。负载均衡功能内测中，如您需要使用请 [联系我们](https://cloud.tencent.com/online-service)。
        /// </summary>
        /// <param name="req"><see cref="DescribeLoadBalancerListRequest"/></param>
        /// <returns><see cref="DescribeLoadBalancerListResponse"/></returns>
        public Task<DescribeLoadBalancerListResponse> DescribeLoadBalancerList(DescribeLoadBalancerListRequest req)
        {
            return InternalRequestAsync<DescribeLoadBalancerListResponse>(req, "DescribeLoadBalancerList");
        }

        /// <summary>
        /// 查询负载均衡实例列表。负载均衡功能内测中，如您需要使用请 [联系我们](https://cloud.tencent.com/online-service)。
        /// </summary>
        /// <param name="req"><see cref="DescribeLoadBalancerListRequest"/></param>
        /// <returns><see cref="DescribeLoadBalancerListResponse"/></returns>
        public DescribeLoadBalancerListResponse DescribeLoadBalancerListSync(DescribeLoadBalancerListRequest req)
        {
            return InternalRequestAsync<DescribeLoadBalancerListResponse>(req, "DescribeLoadBalancerList")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口用以查询日志分析日志详情，数据来自站点下实时日志推送任务目的地为 "log-analysis" 的任务推送的日志数据。
        /// </summary>
        /// <param name="req"><see cref="DescribeLogAnalysisDetailRequest"/></param>
        /// <returns><see cref="DescribeLogAnalysisDetailResponse"/></returns>
        public Task<DescribeLogAnalysisDetailResponse> DescribeLogAnalysisDetail(DescribeLogAnalysisDetailRequest req)
        {
            return InternalRequestAsync<DescribeLogAnalysisDetailResponse>(req, "DescribeLogAnalysisDetail");
        }

        /// <summary>
        /// 本接口用以查询日志分析日志详情，数据来自站点下实时日志推送任务目的地为 "log-analysis" 的任务推送的日志数据。
        /// </summary>
        /// <param name="req"><see cref="DescribeLogAnalysisDetailRequest"/></param>
        /// <returns><see cref="DescribeLogAnalysisDetailResponse"/></returns>
        public DescribeLogAnalysisDetailResponse DescribeLogAnalysisDetailSync(DescribeLogAnalysisDetailRequest req)
        {
            return InternalRequestAsync<DescribeLogAnalysisDetailResponse>(req, "DescribeLogAnalysisDetail")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口用以查询日志分析日志下载任务列表。注意：只保留最近三天的下载任务记录。
        /// </summary>
        /// <param name="req"><see cref="DescribeLogAnalysisDownloadTasksRequest"/></param>
        /// <returns><see cref="DescribeLogAnalysisDownloadTasksResponse"/></returns>
        public Task<DescribeLogAnalysisDownloadTasksResponse> DescribeLogAnalysisDownloadTasks(DescribeLogAnalysisDownloadTasksRequest req)
        {
            return InternalRequestAsync<DescribeLogAnalysisDownloadTasksResponse>(req, "DescribeLogAnalysisDownloadTasks");
        }

        /// <summary>
        /// 本接口用以查询日志分析日志下载任务列表。注意：只保留最近三天的下载任务记录。
        /// </summary>
        /// <param name="req"><see cref="DescribeLogAnalysisDownloadTasksRequest"/></param>
        /// <returns><see cref="DescribeLogAnalysisDownloadTasksResponse"/></returns>
        public DescribeLogAnalysisDownloadTasksResponse DescribeLogAnalysisDownloadTasksSync(DescribeLogAnalysisDownloadTasksRequest req)
        {
            return InternalRequestAsync<DescribeLogAnalysisDownloadTasksResponse>(req, "DescribeLogAnalysisDownloadTasks")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口用于日志分析统计结果查询。用户在检索语句后追加 SQL 聚合语句（[检索条件] | [SQL语句]），后端执行聚合并返回列式统计结果（列定义 + 数据行）。
        /// </summary>
        /// <param name="req"><see cref="DescribeLogAnalysisStatisticsRequest"/></param>
        /// <returns><see cref="DescribeLogAnalysisStatisticsResponse"/></returns>
        public Task<DescribeLogAnalysisStatisticsResponse> DescribeLogAnalysisStatistics(DescribeLogAnalysisStatisticsRequest req)
        {
            return InternalRequestAsync<DescribeLogAnalysisStatisticsResponse>(req, "DescribeLogAnalysisStatistics");
        }

        /// <summary>
        /// 本接口用于日志分析统计结果查询。用户在检索语句后追加 SQL 聚合语句（[检索条件] | [SQL语句]），后端执行聚合并返回列式统计结果（列定义 + 数据行）。
        /// </summary>
        /// <param name="req"><see cref="DescribeLogAnalysisStatisticsRequest"/></param>
        /// <returns><see cref="DescribeLogAnalysisStatisticsResponse"/></returns>
        public DescribeLogAnalysisStatisticsResponse DescribeLogAnalysisStatisticsSync(DescribeLogAnalysisStatisticsRequest req)
        {
            return InternalRequestAsync<DescribeLogAnalysisStatisticsResponse>(req, "DescribeLogAnalysisStatistics")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 通过本接口查询 EdgeOne 日志库列表，支持通过日志库 ID（log-store-id）, 日志类型（log-type）， 数据区域（area）等多个查询条件进行数据过滤，查询支持分页。
        /// </summary>
        /// <param name="req"><see cref="DescribeLogStoresRequest"/></param>
        /// <returns><see cref="DescribeLogStoresResponse"/></returns>
        public Task<DescribeLogStoresResponse> DescribeLogStores(DescribeLogStoresRequest req)
        {
            return InternalRequestAsync<DescribeLogStoresResponse>(req, "DescribeLogStores");
        }

        /// <summary>
        /// 通过本接口查询 EdgeOne 日志库列表，支持通过日志库 ID（log-store-id）, 日志类型（log-type）， 数据区域（area）等多个查询条件进行数据过滤，查询支持分页。
        /// </summary>
        /// <param name="req"><see cref="DescribeLogStoresRequest"/></param>
        /// <returns><see cref="DescribeLogStoresResponse"/></returns>
        public DescribeLogStoresResponse DescribeLogStoresSync(DescribeLogStoresRequest req)
        {
            return InternalRequestAsync<DescribeLogStoresResponse>(req, "DescribeLogStores")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 通过本接口查询多通道安全加速网关详情。如名称、网关 ID、IP、端口、类型等。
        /// </summary>
        /// <param name="req"><see cref="DescribeMultiPathGatewayRequest"/></param>
        /// <returns><see cref="DescribeMultiPathGatewayResponse"/></returns>
        public Task<DescribeMultiPathGatewayResponse> DescribeMultiPathGateway(DescribeMultiPathGatewayRequest req)
        {
            return InternalRequestAsync<DescribeMultiPathGatewayResponse>(req, "DescribeMultiPathGateway");
        }

        /// <summary>
        /// 通过本接口查询多通道安全加速网关详情。如名称、网关 ID、IP、端口、类型等。
        /// </summary>
        /// <param name="req"><see cref="DescribeMultiPathGatewayRequest"/></param>
        /// <returns><see cref="DescribeMultiPathGatewayResponse"/></returns>
        public DescribeMultiPathGatewayResponse DescribeMultiPathGatewaySync(DescribeMultiPathGatewayRequest req)
        {
            return InternalRequestAsync<DescribeMultiPathGatewayResponse>(req, "DescribeMultiPathGateway")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 通过本接口查询接入多通道安全加速网关的线路。包括直连、EdgeOne 四层代理线路、自定义线路。
        /// </summary>
        /// <param name="req"><see cref="DescribeMultiPathGatewayLineRequest"/></param>
        /// <returns><see cref="DescribeMultiPathGatewayLineResponse"/></returns>
        public Task<DescribeMultiPathGatewayLineResponse> DescribeMultiPathGatewayLine(DescribeMultiPathGatewayLineRequest req)
        {
            return InternalRequestAsync<DescribeMultiPathGatewayLineResponse>(req, "DescribeMultiPathGatewayLine");
        }

        /// <summary>
        /// 通过本接口查询接入多通道安全加速网关的线路。包括直连、EdgeOne 四层代理线路、自定义线路。
        /// </summary>
        /// <param name="req"><see cref="DescribeMultiPathGatewayLineRequest"/></param>
        /// <returns><see cref="DescribeMultiPathGatewayLineResponse"/></returns>
        public DescribeMultiPathGatewayLineResponse DescribeMultiPathGatewayLineSync(DescribeMultiPathGatewayLineRequest req)
        {
            return InternalRequestAsync<DescribeMultiPathGatewayLineResponse>(req, "DescribeMultiPathGatewayLine")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口用于查询多通道安全加速网关实例与回源 IP 网段的绑定关系，以及回源 IP 网段详情。若 MultiPathGatewayNextOriginACL 字段有返回值，则需要将最新的回源 IP 网段同步到源站防火墙配置中。
        /// </summary>
        /// <param name="req"><see cref="DescribeMultiPathGatewayOriginACLRequest"/></param>
        /// <returns><see cref="DescribeMultiPathGatewayOriginACLResponse"/></returns>
        public Task<DescribeMultiPathGatewayOriginACLResponse> DescribeMultiPathGatewayOriginACL(DescribeMultiPathGatewayOriginACLRequest req)
        {
            return InternalRequestAsync<DescribeMultiPathGatewayOriginACLResponse>(req, "DescribeMultiPathGatewayOriginACL");
        }

        /// <summary>
        /// 本接口用于查询多通道安全加速网关实例与回源 IP 网段的绑定关系，以及回源 IP 网段详情。若 MultiPathGatewayNextOriginACL 字段有返回值，则需要将最新的回源 IP 网段同步到源站防火墙配置中。
        /// </summary>
        /// <param name="req"><see cref="DescribeMultiPathGatewayOriginACLRequest"/></param>
        /// <returns><see cref="DescribeMultiPathGatewayOriginACLResponse"/></returns>
        public DescribeMultiPathGatewayOriginACLResponse DescribeMultiPathGatewayOriginACLSync(DescribeMultiPathGatewayOriginACLRequest req)
        {
            return InternalRequestAsync<DescribeMultiPathGatewayOriginACLResponse>(req, "DescribeMultiPathGatewayOriginACL")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 通过本接口查询用户创建的多通道安全加速网关（云上网关）的可用地域列表。
        /// </summary>
        /// <param name="req"><see cref="DescribeMultiPathGatewayRegionsRequest"/></param>
        /// <returns><see cref="DescribeMultiPathGatewayRegionsResponse"/></returns>
        public Task<DescribeMultiPathGatewayRegionsResponse> DescribeMultiPathGatewayRegions(DescribeMultiPathGatewayRegionsRequest req)
        {
            return InternalRequestAsync<DescribeMultiPathGatewayRegionsResponse>(req, "DescribeMultiPathGatewayRegions");
        }

        /// <summary>
        /// 通过本接口查询用户创建的多通道安全加速网关（云上网关）的可用地域列表。
        /// </summary>
        /// <param name="req"><see cref="DescribeMultiPathGatewayRegionsRequest"/></param>
        /// <returns><see cref="DescribeMultiPathGatewayRegionsResponse"/></returns>
        public DescribeMultiPathGatewayRegionsResponse DescribeMultiPathGatewayRegionsSync(DescribeMultiPathGatewayRegionsRequest req)
        {
            return InternalRequestAsync<DescribeMultiPathGatewayRegionsResponse>(req, "DescribeMultiPathGatewayRegions")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 通过本接口查询接入多通道安全加速网关的密钥，客户基于接入密钥签名接入多通道安全加速网关。
        /// </summary>
        /// <param name="req"><see cref="DescribeMultiPathGatewaySecretKeyRequest"/></param>
        /// <returns><see cref="DescribeMultiPathGatewaySecretKeyResponse"/></returns>
        public Task<DescribeMultiPathGatewaySecretKeyResponse> DescribeMultiPathGatewaySecretKey(DescribeMultiPathGatewaySecretKeyRequest req)
        {
            return InternalRequestAsync<DescribeMultiPathGatewaySecretKeyResponse>(req, "DescribeMultiPathGatewaySecretKey");
        }

        /// <summary>
        /// 通过本接口查询接入多通道安全加速网关的密钥，客户基于接入密钥签名接入多通道安全加速网关。
        /// </summary>
        /// <param name="req"><see cref="DescribeMultiPathGatewaySecretKeyRequest"/></param>
        /// <returns><see cref="DescribeMultiPathGatewaySecretKeyResponse"/></returns>
        public DescribeMultiPathGatewaySecretKeyResponse DescribeMultiPathGatewaySecretKeySync(DescribeMultiPathGatewaySecretKeyRequest req)
        {
            return InternalRequestAsync<DescribeMultiPathGatewaySecretKeyResponse>(req, "DescribeMultiPathGatewaySecretKey")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 通过本接口查询用户创建的多通道安全加速网关列表。支持翻页。
        /// </summary>
        /// <param name="req"><see cref="DescribeMultiPathGatewaysRequest"/></param>
        /// <returns><see cref="DescribeMultiPathGatewaysResponse"/></returns>
        public Task<DescribeMultiPathGatewaysResponse> DescribeMultiPathGateways(DescribeMultiPathGatewaysRequest req)
        {
            return InternalRequestAsync<DescribeMultiPathGatewaysResponse>(req, "DescribeMultiPathGateways");
        }

        /// <summary>
        /// 通过本接口查询用户创建的多通道安全加速网关列表。支持翻页。
        /// </summary>
        /// <param name="req"><see cref="DescribeMultiPathGatewaysRequest"/></param>
        /// <returns><see cref="DescribeMultiPathGatewaysResponse"/></returns>
        public DescribeMultiPathGatewaysResponse DescribeMultiPathGatewaysSync(DescribeMultiPathGatewaysRequest req)
        {
            return InternalRequestAsync<DescribeMultiPathGatewaysResponse>(req, "DescribeMultiPathGateways")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口用于查询站点下的七层加速域名/四层代理实例与回源 IP 网段的绑定关系，以及回源 IP 网段详情。如果您想通过自动化脚本定期获取回源 IP 网段的最新版本，可以较低频率（建议每三天一次）轮询本接口，若 NextOriginACL 字段有返回值，则将最新的回源 IP 网段同步到源站防火墙配置中。
        /// </summary>
        /// <param name="req"><see cref="DescribeOriginACLRequest"/></param>
        /// <returns><see cref="DescribeOriginACLResponse"/></returns>
        public Task<DescribeOriginACLResponse> DescribeOriginACL(DescribeOriginACLRequest req)
        {
            return InternalRequestAsync<DescribeOriginACLResponse>(req, "DescribeOriginACL");
        }

        /// <summary>
        /// 本接口用于查询站点下的七层加速域名/四层代理实例与回源 IP 网段的绑定关系，以及回源 IP 网段详情。如果您想通过自动化脚本定期获取回源 IP 网段的最新版本，可以较低频率（建议每三天一次）轮询本接口，若 NextOriginACL 字段有返回值，则将最新的回源 IP 网段同步到源站防火墙配置中。
        /// </summary>
        /// <param name="req"><see cref="DescribeOriginACLRequest"/></param>
        /// <returns><see cref="DescribeOriginACLResponse"/></returns>
        public DescribeOriginACLResponse DescribeOriginACLSync(DescribeOriginACLRequest req)
        {
            return InternalRequestAsync<DescribeOriginACLResponse>(req, "DescribeOriginACL")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 获取源站组列表
        /// </summary>
        /// <param name="req"><see cref="DescribeOriginGroupRequest"/></param>
        /// <returns><see cref="DescribeOriginGroupResponse"/></returns>
        public Task<DescribeOriginGroupResponse> DescribeOriginGroup(DescribeOriginGroupRequest req)
        {
            return InternalRequestAsync<DescribeOriginGroupResponse>(req, "DescribeOriginGroup");
        }

        /// <summary>
        /// 获取源站组列表
        /// </summary>
        /// <param name="req"><see cref="DescribeOriginGroupRequest"/></param>
        /// <returns><see cref="DescribeOriginGroupResponse"/></returns>
        public DescribeOriginGroupResponse DescribeOriginGroupSync(DescribeOriginGroupRequest req)
        {
            return InternalRequestAsync<DescribeOriginGroupResponse>(req, "DescribeOriginGroup")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询负载均衡实例下源站组健康状态。负载均衡功能内测中，如您需要使用请 [联系我们](https://cloud.tencent.com/online-service)。
        /// </summary>
        /// <param name="req"><see cref="DescribeOriginGroupHealthStatusRequest"/></param>
        /// <returns><see cref="DescribeOriginGroupHealthStatusResponse"/></returns>
        public Task<DescribeOriginGroupHealthStatusResponse> DescribeOriginGroupHealthStatus(DescribeOriginGroupHealthStatusRequest req)
        {
            return InternalRequestAsync<DescribeOriginGroupHealthStatusResponse>(req, "DescribeOriginGroupHealthStatus");
        }

        /// <summary>
        /// 查询负载均衡实例下源站组健康状态。负载均衡功能内测中，如您需要使用请 [联系我们](https://cloud.tencent.com/online-service)。
        /// </summary>
        /// <param name="req"><see cref="DescribeOriginGroupHealthStatusRequest"/></param>
        /// <returns><see cref="DescribeOriginGroupHealthStatusResponse"/></returns>
        public DescribeOriginGroupHealthStatusResponse DescribeOriginGroupHealthStatusSync(DescribeOriginGroupHealthStatusRequest req)
        {
            return InternalRequestAsync<DescribeOriginGroupHealthStatusResponse>(req, "DescribeOriginGroupHealthStatus")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口为旧版本查询源站防护接口，EdgeOne 于 2025 年 6 月 27 日已对源站防护相关接口全面升级，新版本查询源站防护接口详情请参考 [DescribeOriginACL](https://cloud.tencent.com/document/product/1552/120408)。
        /// 
        /// <p style="color: red;">注意：自 2025 年 6 月 27 日起，旧版接口停止更新迭代，后续新增功能将仅在新版接口中提供。为避免在使用旧版接口时出现数据字段冲突，建议您尽早迁移到新版源站防护接口。</p>
        /// </summary>
        /// <param name="req"><see cref="DescribeOriginProtectionRequest"/></param>
        /// <returns><see cref="DescribeOriginProtectionResponse"/></returns>
        public Task<DescribeOriginProtectionResponse> DescribeOriginProtection(DescribeOriginProtectionRequest req)
        {
            return InternalRequestAsync<DescribeOriginProtectionResponse>(req, "DescribeOriginProtection");
        }

        /// <summary>
        /// 本接口为旧版本查询源站防护接口，EdgeOne 于 2025 年 6 月 27 日已对源站防护相关接口全面升级，新版本查询源站防护接口详情请参考 [DescribeOriginACL](https://cloud.tencent.com/document/product/1552/120408)。
        /// 
        /// <p style="color: red;">注意：自 2025 年 6 月 27 日起，旧版接口停止更新迭代，后续新增功能将仅在新版接口中提供。为避免在使用旧版接口时出现数据字段冲突，建议您尽早迁移到新版源站防护接口。</p>
        /// </summary>
        /// <param name="req"><see cref="DescribeOriginProtectionRequest"/></param>
        /// <returns><see cref="DescribeOriginProtectionResponse"/></returns>
        public DescribeOriginProtectionResponse DescribeOriginProtectionSync(DescribeOriginProtectionRequest req)
        {
            return InternalRequestAsync<DescribeOriginProtectionResponse>(req, "DescribeOriginProtection")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（DescribeOverviewL7Data）用于查询七层监控类时序流量数据。此接口待废弃，请使用 <a href="https://cloud.tencent.com/document/product/1552/80648">DescribeTimingL7AnalysisData</a> 接口。
        /// </summary>
        /// <param name="req"><see cref="DescribeOverviewL7DataRequest"/></param>
        /// <returns><see cref="DescribeOverviewL7DataResponse"/></returns>
        public Task<DescribeOverviewL7DataResponse> DescribeOverviewL7Data(DescribeOverviewL7DataRequest req)
        {
            return InternalRequestAsync<DescribeOverviewL7DataResponse>(req, "DescribeOverviewL7Data");
        }

        /// <summary>
        /// 本接口（DescribeOverviewL7Data）用于查询七层监控类时序流量数据。此接口待废弃，请使用 <a href="https://cloud.tencent.com/document/product/1552/80648">DescribeTimingL7AnalysisData</a> 接口。
        /// </summary>
        /// <param name="req"><see cref="DescribeOverviewL7DataRequest"/></param>
        /// <returns><see cref="DescribeOverviewL7DataResponse"/></returns>
        public DescribeOverviewL7DataResponse DescribeOverviewL7DataSync(DescribeOverviewL7DataRequest req)
        {
            return InternalRequestAsync<DescribeOverviewL7DataResponse>(req, "DescribeOverviewL7Data")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询套餐信息列表，支持分页。
        /// </summary>
        /// <param name="req"><see cref="DescribePlansRequest"/></param>
        /// <returns><see cref="DescribePlansResponse"/></returns>
        public Task<DescribePlansResponse> DescribePlans(DescribePlansRequest req)
        {
            return InternalRequestAsync<DescribePlansResponse>(req, "DescribePlans");
        }

        /// <summary>
        /// 查询套餐信息列表，支持分页。
        /// </summary>
        /// <param name="req"><see cref="DescribePlansRequest"/></param>
        /// <returns><see cref="DescribePlansResponse"/></returns>
        public DescribePlansResponse DescribePlansSync(DescribePlansRequest req)
        {
            return InternalRequestAsync<DescribePlansResponse>(req, "DescribePlans")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口用于查询回源限速限制，该功能白名单内测中。
        /// </summary>
        /// <param name="req"><see cref="DescribePrefetchOriginLimitRequest"/></param>
        /// <returns><see cref="DescribePrefetchOriginLimitResponse"/></returns>
        public Task<DescribePrefetchOriginLimitResponse> DescribePrefetchOriginLimit(DescribePrefetchOriginLimitRequest req)
        {
            return InternalRequestAsync<DescribePrefetchOriginLimitResponse>(req, "DescribePrefetchOriginLimit");
        }

        /// <summary>
        /// 本接口用于查询回源限速限制，该功能白名单内测中。
        /// </summary>
        /// <param name="req"><see cref="DescribePrefetchOriginLimitRequest"/></param>
        /// <returns><see cref="DescribePrefetchOriginLimitResponse"/></returns>
        public DescribePrefetchOriginLimitResponse DescribePrefetchOriginLimitSync(DescribePrefetchOriginLimitRequest req)
        {
            return InternalRequestAsync<DescribePrefetchOriginLimitResponse>(req, "DescribePrefetchOriginLimit")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// DescribePrefetchTasks 用于查询预热任务提交历史记录及执行进度，通过 CreatePrefetchTasks 接口提交的任务可通过此接口进行查询。
        /// </summary>
        /// <param name="req"><see cref="DescribePrefetchTasksRequest"/></param>
        /// <returns><see cref="DescribePrefetchTasksResponse"/></returns>
        public Task<DescribePrefetchTasksResponse> DescribePrefetchTasks(DescribePrefetchTasksRequest req)
        {
            return InternalRequestAsync<DescribePrefetchTasksResponse>(req, "DescribePrefetchTasks");
        }

        /// <summary>
        /// DescribePrefetchTasks 用于查询预热任务提交历史记录及执行进度，通过 CreatePrefetchTasks 接口提交的任务可通过此接口进行查询。
        /// </summary>
        /// <param name="req"><see cref="DescribePrefetchTasksRequest"/></param>
        /// <returns><see cref="DescribePrefetchTasksResponse"/></returns>
        public DescribePrefetchTasksResponse DescribePrefetchTasksSync(DescribePrefetchTasksRequest req)
        {
            return InternalRequestAsync<DescribePrefetchTasksResponse>(req, "DescribePrefetchTasks")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// DescribePurgeTasks 用于查询提交的 URL 刷新、目录刷新记录及执行进度，通过 CreatePurgeTasks 接口提交的任务均可通过此接口进行查询。
        /// </summary>
        /// <param name="req"><see cref="DescribePurgeTasksRequest"/></param>
        /// <returns><see cref="DescribePurgeTasksResponse"/></returns>
        public Task<DescribePurgeTasksResponse> DescribePurgeTasks(DescribePurgeTasksRequest req)
        {
            return InternalRequestAsync<DescribePurgeTasksResponse>(req, "DescribePurgeTasks");
        }

        /// <summary>
        /// DescribePurgeTasks 用于查询提交的 URL 刷新、目录刷新记录及执行进度，通过 CreatePurgeTasks 接口提交的任务均可通过此接口进行查询。
        /// </summary>
        /// <param name="req"><see cref="DescribePurgeTasksRequest"/></param>
        /// <returns><see cref="DescribePurgeTasksResponse"/></returns>
        public DescribePurgeTasksResponse DescribePurgeTasksSync(DescribePurgeTasksRequest req)
        {
            return InternalRequestAsync<DescribePurgeTasksResponse>(req, "DescribePurgeTasks")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 通过本接口查询实时日志投递任务列表。
        /// </summary>
        /// <param name="req"><see cref="DescribeRealtimeLogDeliveryTasksRequest"/></param>
        /// <returns><see cref="DescribeRealtimeLogDeliveryTasksResponse"/></returns>
        public Task<DescribeRealtimeLogDeliveryTasksResponse> DescribeRealtimeLogDeliveryTasks(DescribeRealtimeLogDeliveryTasksRequest req)
        {
            return InternalRequestAsync<DescribeRealtimeLogDeliveryTasksResponse>(req, "DescribeRealtimeLogDeliveryTasks");
        }

        /// <summary>
        /// 通过本接口查询实时日志投递任务列表。
        /// </summary>
        /// <param name="req"><see cref="DescribeRealtimeLogDeliveryTasksRequest"/></param>
        /// <returns><see cref="DescribeRealtimeLogDeliveryTasksResponse"/></returns>
        public DescribeRealtimeLogDeliveryTasksResponse DescribeRealtimeLogDeliveryTasksSync(DescribeRealtimeLogDeliveryTasksRequest req)
        {
            return InternalRequestAsync<DescribeRealtimeLogDeliveryTasksResponse>(req, "DescribeRealtimeLogDeliveryTasks")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口为旧版本查询规则引擎规则接口，EdgeOne 于 2025 年 1 月 21 日已对规则引擎相关接口全面升级，新版本查询七层加速规则接口详情请参考  [DescribeL7AccRules](https://cloud.tencent.com/document/product/1552/115820)。
        /// <p style="color: red;">注意：自 2025 年 1 月 21 日起，旧版接口停止更新迭代，后续新增功能将仅在新版接口中提供，旧版接口支持的原有能力将不受影响。为避免在使用旧版接口时出现数据字段冲突，建议您尽早迁移到新版规则引擎接口。</p>
        /// </summary>
        /// <param name="req"><see cref="DescribeRulesRequest"/></param>
        /// <returns><see cref="DescribeRulesResponse"/></returns>
        public Task<DescribeRulesResponse> DescribeRules(DescribeRulesRequest req)
        {
            return InternalRequestAsync<DescribeRulesResponse>(req, "DescribeRules");
        }

        /// <summary>
        /// 本接口为旧版本查询规则引擎规则接口，EdgeOne 于 2025 年 1 月 21 日已对规则引擎相关接口全面升级，新版本查询七层加速规则接口详情请参考  [DescribeL7AccRules](https://cloud.tencent.com/document/product/1552/115820)。
        /// <p style="color: red;">注意：自 2025 年 1 月 21 日起，旧版接口停止更新迭代，后续新增功能将仅在新版接口中提供，旧版接口支持的原有能力将不受影响。为避免在使用旧版接口时出现数据字段冲突，建议您尽早迁移到新版规则引擎接口。</p>
        /// </summary>
        /// <param name="req"><see cref="DescribeRulesRequest"/></param>
        /// <returns><see cref="DescribeRulesResponse"/></returns>
        public DescribeRulesResponse DescribeRulesSync(DescribeRulesRequest req)
        {
            return InternalRequestAsync<DescribeRulesResponse>(req, "DescribeRules")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口为旧版，EdgeOne 已对规则引擎相关接口全面升级，详情请参考 [RuleEngineAction](https://cloud.tencent.com/document/product/1552/80721#RuleEngineAction)。
        /// </summary>
        /// <param name="req"><see cref="DescribeRulesSettingRequest"/></param>
        /// <returns><see cref="DescribeRulesSettingResponse"/></returns>
        public Task<DescribeRulesSettingResponse> DescribeRulesSetting(DescribeRulesSettingRequest req)
        {
            return InternalRequestAsync<DescribeRulesSettingResponse>(req, "DescribeRulesSetting");
        }

        /// <summary>
        /// 本接口为旧版，EdgeOne 已对规则引擎相关接口全面升级，详情请参考 [RuleEngineAction](https://cloud.tencent.com/document/product/1552/80721#RuleEngineAction)。
        /// </summary>
        /// <param name="req"><see cref="DescribeRulesSettingRequest"/></param>
        /// <returns><see cref="DescribeRulesSettingResponse"/></returns>
        public DescribeRulesSettingResponse DescribeRulesSettingSync(DescribeRulesSettingRequest req)
        {
            return InternalRequestAsync<DescribeRulesSettingResponse>(req, "DescribeRulesSetting")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询站点下的 API 资源。
        /// </summary>
        /// <param name="req"><see cref="DescribeSecurityAPIResourceRequest"/></param>
        /// <returns><see cref="DescribeSecurityAPIResourceResponse"/></returns>
        public Task<DescribeSecurityAPIResourceResponse> DescribeSecurityAPIResource(DescribeSecurityAPIResourceRequest req)
        {
            return InternalRequestAsync<DescribeSecurityAPIResourceResponse>(req, "DescribeSecurityAPIResource");
        }

        /// <summary>
        /// 查询站点下的 API 资源。
        /// </summary>
        /// <param name="req"><see cref="DescribeSecurityAPIResourceRequest"/></param>
        /// <returns><see cref="DescribeSecurityAPIResourceResponse"/></returns>
        public DescribeSecurityAPIResourceResponse DescribeSecurityAPIResourceSync(DescribeSecurityAPIResourceRequest req)
        {
            return InternalRequestAsync<DescribeSecurityAPIResourceResponse>(req, "DescribeSecurityAPIResource")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询站点下的 API 服务。
        /// </summary>
        /// <param name="req"><see cref="DescribeSecurityAPIServiceRequest"/></param>
        /// <returns><see cref="DescribeSecurityAPIServiceResponse"/></returns>
        public Task<DescribeSecurityAPIServiceResponse> DescribeSecurityAPIService(DescribeSecurityAPIServiceRequest req)
        {
            return InternalRequestAsync<DescribeSecurityAPIServiceResponse>(req, "DescribeSecurityAPIService");
        }

        /// <summary>
        /// 查询站点下的 API 服务。
        /// </summary>
        /// <param name="req"><see cref="DescribeSecurityAPIServiceRequest"/></param>
        /// <returns><see cref="DescribeSecurityAPIServiceResponse"/></returns>
        public DescribeSecurityAPIServiceResponse DescribeSecurityAPIServiceSync(DescribeSecurityAPIServiceRequest req)
        {
            return InternalRequestAsync<DescribeSecurityAPIServiceResponse>(req, "DescribeSecurityAPIService")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询客户端认证选项配置。
        /// </summary>
        /// <param name="req"><see cref="DescribeSecurityClientAttesterRequest"/></param>
        /// <returns><see cref="DescribeSecurityClientAttesterResponse"/></returns>
        public Task<DescribeSecurityClientAttesterResponse> DescribeSecurityClientAttester(DescribeSecurityClientAttesterRequest req)
        {
            return InternalRequestAsync<DescribeSecurityClientAttesterResponse>(req, "DescribeSecurityClientAttester");
        }

        /// <summary>
        /// 查询客户端认证选项配置。
        /// </summary>
        /// <param name="req"><see cref="DescribeSecurityClientAttesterRequest"/></param>
        /// <returns><see cref="DescribeSecurityClientAttesterResponse"/></returns>
        public DescribeSecurityClientAttesterResponse DescribeSecurityClientAttesterSync(DescribeSecurityClientAttesterRequest req)
        {
            return InternalRequestAsync<DescribeSecurityClientAttesterResponse>(req, "DescribeSecurityClientAttester")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询安全 IP 组的配置信息，包括安全 IP 组的 ID、名称和内容。本接口的查询结果中，每个 IP 组最多只返回 2000 个 IP / 网段。如果存在超过 2000 个 IP / 网段的超大 IP 组，请调用 DescribeSecurityIPGroupContent 进行分页查询。
        /// </summary>
        /// <param name="req"><see cref="DescribeSecurityIPGroupRequest"/></param>
        /// <returns><see cref="DescribeSecurityIPGroupResponse"/></returns>
        public Task<DescribeSecurityIPGroupResponse> DescribeSecurityIPGroup(DescribeSecurityIPGroupRequest req)
        {
            return InternalRequestAsync<DescribeSecurityIPGroupResponse>(req, "DescribeSecurityIPGroup");
        }

        /// <summary>
        /// 查询安全 IP 组的配置信息，包括安全 IP 组的 ID、名称和内容。本接口的查询结果中，每个 IP 组最多只返回 2000 个 IP / 网段。如果存在超过 2000 个 IP / 网段的超大 IP 组，请调用 DescribeSecurityIPGroupContent 进行分页查询。
        /// </summary>
        /// <param name="req"><see cref="DescribeSecurityIPGroupRequest"/></param>
        /// <returns><see cref="DescribeSecurityIPGroupResponse"/></returns>
        public DescribeSecurityIPGroupResponse DescribeSecurityIPGroupSync(DescribeSecurityIPGroupRequest req)
        {
            return InternalRequestAsync<DescribeSecurityIPGroupResponse>(req, "DescribeSecurityIPGroup")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 该接口用于分页查询指定 IP 组中的 IP 地址列表。当 IP 组中的 IP 地址数量超过 2000 个时，可以使用此接口进行分页查询，以获取完整的 IP 地址列表。
        /// </summary>
        /// <param name="req"><see cref="DescribeSecurityIPGroupContentRequest"/></param>
        /// <returns><see cref="DescribeSecurityIPGroupContentResponse"/></returns>
        public Task<DescribeSecurityIPGroupContentResponse> DescribeSecurityIPGroupContent(DescribeSecurityIPGroupContentRequest req)
        {
            return InternalRequestAsync<DescribeSecurityIPGroupContentResponse>(req, "DescribeSecurityIPGroupContent");
        }

        /// <summary>
        /// 该接口用于分页查询指定 IP 组中的 IP 地址列表。当 IP 组中的 IP 地址数量超过 2000 个时，可以使用此接口进行分页查询，以获取完整的 IP 地址列表。
        /// </summary>
        /// <param name="req"><see cref="DescribeSecurityIPGroupContentRequest"/></param>
        /// <returns><see cref="DescribeSecurityIPGroupContentResponse"/></returns>
        public DescribeSecurityIPGroupContentResponse DescribeSecurityIPGroupContentSync(DescribeSecurityIPGroupContentRequest req)
        {
            return InternalRequestAsync<DescribeSecurityIPGroupContentResponse>(req, "DescribeSecurityIPGroupContent")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 接口已废弃，将于 2024 年 6 月 30 日停止服务。请使用 [查询安全 IP 组
        /// ](https://cloud.tencent.com/document/product/1552/105866) 接口。
        /// 
        /// 查询 IP 组的配置信息，包括 IP 组名称、 IP 组内容、 IP 组归属站点。
        /// </summary>
        /// <param name="req"><see cref="DescribeSecurityIPGroupInfoRequest"/></param>
        /// <returns><see cref="DescribeSecurityIPGroupInfoResponse"/></returns>
        public Task<DescribeSecurityIPGroupInfoResponse> DescribeSecurityIPGroupInfo(DescribeSecurityIPGroupInfoRequest req)
        {
            return InternalRequestAsync<DescribeSecurityIPGroupInfoResponse>(req, "DescribeSecurityIPGroupInfo");
        }

        /// <summary>
        /// 接口已废弃，将于 2024 年 6 月 30 日停止服务。请使用 [查询安全 IP 组
        /// ](https://cloud.tencent.com/document/product/1552/105866) 接口。
        /// 
        /// 查询 IP 组的配置信息，包括 IP 组名称、 IP 组内容、 IP 组归属站点。
        /// </summary>
        /// <param name="req"><see cref="DescribeSecurityIPGroupInfoRequest"/></param>
        /// <returns><see cref="DescribeSecurityIPGroupInfoResponse"/></returns>
        public DescribeSecurityIPGroupInfoResponse DescribeSecurityIPGroupInfoSync(DescribeSecurityIPGroupInfoRequest req)
        {
            return InternalRequestAsync<DescribeSecurityIPGroupInfoResponse>(req, "DescribeSecurityIPGroupInfo")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询 JavaScript 注入规则。
        /// </summary>
        /// <param name="req"><see cref="DescribeSecurityJSInjectionRuleRequest"/></param>
        /// <returns><see cref="DescribeSecurityJSInjectionRuleResponse"/></returns>
        public Task<DescribeSecurityJSInjectionRuleResponse> DescribeSecurityJSInjectionRule(DescribeSecurityJSInjectionRuleRequest req)
        {
            return InternalRequestAsync<DescribeSecurityJSInjectionRuleResponse>(req, "DescribeSecurityJSInjectionRule");
        }

        /// <summary>
        /// 查询 JavaScript 注入规则。
        /// </summary>
        /// <param name="req"><see cref="DescribeSecurityJSInjectionRuleRequest"/></param>
        /// <returns><see cref="DescribeSecurityJSInjectionRuleResponse"/></returns>
        public DescribeSecurityJSInjectionRuleResponse DescribeSecurityJSInjectionRuleSync(DescribeSecurityJSInjectionRuleRequest req)
        {
            return InternalRequestAsync<DescribeSecurityJSInjectionRuleResponse>(req, "DescribeSecurityJSInjectionRule")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询安全防护配置详情。
        /// </summary>
        /// <param name="req"><see cref="DescribeSecurityPolicyRequest"/></param>
        /// <returns><see cref="DescribeSecurityPolicyResponse"/></returns>
        public Task<DescribeSecurityPolicyResponse> DescribeSecurityPolicy(DescribeSecurityPolicyRequest req)
        {
            return InternalRequestAsync<DescribeSecurityPolicyResponse>(req, "DescribeSecurityPolicy");
        }

        /// <summary>
        /// 查询安全防护配置详情。
        /// </summary>
        /// <param name="req"><see cref="DescribeSecurityPolicyRequest"/></param>
        /// <returns><see cref="DescribeSecurityPolicyResponse"/></returns>
        public DescribeSecurityPolicyResponse DescribeSecurityPolicySync(DescribeSecurityPolicyRequest req)
        {
            return InternalRequestAsync<DescribeSecurityPolicyResponse>(req, "DescribeSecurityPolicy")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询指定策略模板的绑定关系列表。
        /// </summary>
        /// <param name="req"><see cref="DescribeSecurityTemplateBindingsRequest"/></param>
        /// <returns><see cref="DescribeSecurityTemplateBindingsResponse"/></returns>
        public Task<DescribeSecurityTemplateBindingsResponse> DescribeSecurityTemplateBindings(DescribeSecurityTemplateBindingsRequest req)
        {
            return InternalRequestAsync<DescribeSecurityTemplateBindingsResponse>(req, "DescribeSecurityTemplateBindings");
        }

        /// <summary>
        /// 查询指定策略模板的绑定关系列表。
        /// </summary>
        /// <param name="req"><see cref="DescribeSecurityTemplateBindingsRequest"/></param>
        /// <returns><see cref="DescribeSecurityTemplateBindingsResponse"/></returns>
        public DescribeSecurityTemplateBindingsResponse DescribeSecurityTemplateBindingsSync(DescribeSecurityTemplateBindingsRequest req)
        {
            return InternalRequestAsync<DescribeSecurityTemplateBindingsResponse>(req, "DescribeSecurityTemplateBindings")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询共享CNAME列表，支持模糊搜索、分页、排序等。
        /// </summary>
        /// <param name="req"><see cref="DescribeSharedCNAMERequest"/></param>
        /// <returns><see cref="DescribeSharedCNAMEResponse"/></returns>
        public Task<DescribeSharedCNAMEResponse> DescribeSharedCNAME(DescribeSharedCNAMERequest req)
        {
            return InternalRequestAsync<DescribeSharedCNAMEResponse>(req, "DescribeSharedCNAME");
        }

        /// <summary>
        /// 查询共享CNAME列表，支持模糊搜索、分页、排序等。
        /// </summary>
        /// <param name="req"><see cref="DescribeSharedCNAMERequest"/></param>
        /// <returns><see cref="DescribeSharedCNAMEResponse"/></returns>
        public DescribeSharedCNAMEResponse DescribeSharedCNAMESync(DescribeSharedCNAMERequest req)
        {
            return InternalRequestAsync<DescribeSharedCNAMEResponse>(req, "DescribeSharedCNAME")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口查询边缘函数分析的时序数据。请注意本接口查询数据有 10 分钟左右延迟，建议拉取当前时间 10 分钟以前的数据。
        /// </summary>
        /// <param name="req"><see cref="DescribeTimingFunctionAnalysisDataRequest"/></param>
        /// <returns><see cref="DescribeTimingFunctionAnalysisDataResponse"/></returns>
        public Task<DescribeTimingFunctionAnalysisDataResponse> DescribeTimingFunctionAnalysisData(DescribeTimingFunctionAnalysisDataRequest req)
        {
            return InternalRequestAsync<DescribeTimingFunctionAnalysisDataResponse>(req, "DescribeTimingFunctionAnalysisData");
        }

        /// <summary>
        /// 本接口查询边缘函数分析的时序数据。请注意本接口查询数据有 10 分钟左右延迟，建议拉取当前时间 10 分钟以前的数据。
        /// </summary>
        /// <param name="req"><see cref="DescribeTimingFunctionAnalysisDataRequest"/></param>
        /// <returns><see cref="DescribeTimingFunctionAnalysisDataResponse"/></returns>
        public DescribeTimingFunctionAnalysisDataResponse DescribeTimingFunctionAnalysisDataSync(DescribeTimingFunctionAnalysisDataRequest req)
        {
            return InternalRequestAsync<DescribeTimingFunctionAnalysisDataResponse>(req, "DescribeTimingFunctionAnalysisData")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// <p>本接口（<code>DescribeTimingL4Data</code>）用于查询四层时序数据列表。</p>
        /// </summary>
        /// <param name="req"><see cref="DescribeTimingL4DataRequest"/></param>
        /// <returns><see cref="DescribeTimingL4DataResponse"/></returns>
        public Task<DescribeTimingL4DataResponse> DescribeTimingL4Data(DescribeTimingL4DataRequest req)
        {
            return InternalRequestAsync<DescribeTimingL4DataResponse>(req, "DescribeTimingL4Data");
        }

        /// <summary>
        /// <p>本接口（<code>DescribeTimingL4Data</code>）用于查询四层时序数据列表。</p>
        /// </summary>
        /// <param name="req"><see cref="DescribeTimingL4DataRequest"/></param>
        /// <returns><see cref="DescribeTimingL4DataResponse"/></returns>
        public DescribeTimingL4DataResponse DescribeTimingL4DataSync(DescribeTimingL4DataRequest req)
        {
            return InternalRequestAsync<DescribeTimingL4DataResponse>(req, "DescribeTimingL4Data")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口用于查询七层域名业务的时序数据。
        /// 注意：
        /// 1. 本接口查询数据有 10 分钟左右延迟，建议拉取当前时间 10 分钟以前的数据。
        /// 2. 本接口默认返回防护后的流量请求数据，用户可在 `Filters.mitigatedByWebSecurity` 中自定义查询已防护缓释的数据。
        /// </summary>
        /// <param name="req"><see cref="DescribeTimingL7AnalysisDataRequest"/></param>
        /// <returns><see cref="DescribeTimingL7AnalysisDataResponse"/></returns>
        public Task<DescribeTimingL7AnalysisDataResponse> DescribeTimingL7AnalysisData(DescribeTimingL7AnalysisDataRequest req)
        {
            return InternalRequestAsync<DescribeTimingL7AnalysisDataResponse>(req, "DescribeTimingL7AnalysisData");
        }

        /// <summary>
        /// 本接口用于查询七层域名业务的时序数据。
        /// 注意：
        /// 1. 本接口查询数据有 10 分钟左右延迟，建议拉取当前时间 10 分钟以前的数据。
        /// 2. 本接口默认返回防护后的流量请求数据，用户可在 `Filters.mitigatedByWebSecurity` 中自定义查询已防护缓释的数据。
        /// </summary>
        /// <param name="req"><see cref="DescribeTimingL7AnalysisDataRequest"/></param>
        /// <returns><see cref="DescribeTimingL7AnalysisDataResponse"/></returns>
        public DescribeTimingL7AnalysisDataResponse DescribeTimingL7AnalysisDataSync(DescribeTimingL7AnalysisDataRequest req)
        {
            return InternalRequestAsync<DescribeTimingL7AnalysisDataResponse>(req, "DescribeTimingL7AnalysisData")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口用于查询七层缓存分析时序类流量数据。此接口待废弃，请使用 <a href="https://cloud.tencent.com/document/product/1552/80648">DescribeTimingL7AnalysisData</a> 接口。
        /// </summary>
        /// <param name="req"><see cref="DescribeTimingL7CacheDataRequest"/></param>
        /// <returns><see cref="DescribeTimingL7CacheDataResponse"/></returns>
        public Task<DescribeTimingL7CacheDataResponse> DescribeTimingL7CacheData(DescribeTimingL7CacheDataRequest req)
        {
            return InternalRequestAsync<DescribeTimingL7CacheDataResponse>(req, "DescribeTimingL7CacheData");
        }

        /// <summary>
        /// 本接口用于查询七层缓存分析时序类流量数据。此接口待废弃，请使用 <a href="https://cloud.tencent.com/document/product/1552/80648">DescribeTimingL7AnalysisData</a> 接口。
        /// </summary>
        /// <param name="req"><see cref="DescribeTimingL7CacheDataRequest"/></param>
        /// <returns><see cref="DescribeTimingL7CacheDataResponse"/></returns>
        public DescribeTimingL7CacheDataResponse DescribeTimingL7CacheDataSync(DescribeTimingL7CacheDataRequest req)
        {
            return InternalRequestAsync<DescribeTimingL7CacheDataResponse>(req, "DescribeTimingL7CacheData")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口用以查询七层域名业务的回源时序数据。
        /// 您可以选择通过指定查询维度 <code>DimensionName</code> 进行分组查询，返回多组时序数据，详细指引与使用限制请参考 [如何使用 API 实现单次调用中的分组查询](https://cloud.tencent.com/document/product/1552/127501)。
        /// </summary>
        /// <param name="req"><see cref="DescribeTimingL7OriginPullDataRequest"/></param>
        /// <returns><see cref="DescribeTimingL7OriginPullDataResponse"/></returns>
        public Task<DescribeTimingL7OriginPullDataResponse> DescribeTimingL7OriginPullData(DescribeTimingL7OriginPullDataRequest req)
        {
            return InternalRequestAsync<DescribeTimingL7OriginPullDataResponse>(req, "DescribeTimingL7OriginPullData");
        }

        /// <summary>
        /// 本接口用以查询七层域名业务的回源时序数据。
        /// 您可以选择通过指定查询维度 <code>DimensionName</code> 进行分组查询，返回多组时序数据，详细指引与使用限制请参考 [如何使用 API 实现单次调用中的分组查询](https://cloud.tencent.com/document/product/1552/127501)。
        /// </summary>
        /// <param name="req"><see cref="DescribeTimingL7OriginPullDataRequest"/></param>
        /// <returns><see cref="DescribeTimingL7OriginPullDataResponse"/></returns>
        public DescribeTimingL7OriginPullDataResponse DescribeTimingL7OriginPullDataSync(DescribeTimingL7OriginPullDataRequest req)
        {
            return InternalRequestAsync<DescribeTimingL7OriginPullDataResponse>(req, "DescribeTimingL7OriginPullData")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口用于查询边缘函数按照指定维度的 topN 数据。请注意本接口查询数据有 10 分钟左右延迟，建议拉取当前时间 10 分钟以前的数据。
        /// </summary>
        /// <param name="req"><see cref="DescribeTopFunctionAnalysisDataRequest"/></param>
        /// <returns><see cref="DescribeTopFunctionAnalysisDataResponse"/></returns>
        public Task<DescribeTopFunctionAnalysisDataResponse> DescribeTopFunctionAnalysisData(DescribeTopFunctionAnalysisDataRequest req)
        {
            return InternalRequestAsync<DescribeTopFunctionAnalysisDataResponse>(req, "DescribeTopFunctionAnalysisData");
        }

        /// <summary>
        /// 本接口用于查询边缘函数按照指定维度的 topN 数据。请注意本接口查询数据有 10 分钟左右延迟，建议拉取当前时间 10 分钟以前的数据。
        /// </summary>
        /// <param name="req"><see cref="DescribeTopFunctionAnalysisDataRequest"/></param>
        /// <returns><see cref="DescribeTopFunctionAnalysisDataResponse"/></returns>
        public DescribeTopFunctionAnalysisDataResponse DescribeTopFunctionAnalysisDataSync(DescribeTopFunctionAnalysisDataRequest req)
        {
            return InternalRequestAsync<DescribeTopFunctionAnalysisDataResponse>(req, "DescribeTopFunctionAnalysisData")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口用于查询七层域名业务按照指定维度的 topN 数据。
        /// 注意：
        /// 1. 本接口查询数据有 10 分钟左右延迟，建议拉取当前时间 10 分钟以前的数据。
        /// 2. 本接口默认返回防护后的流量请求数据，用户可在 `Filters.mitigatedByWebSecurity` 中自定义查询已防护缓释的数据。
        /// </summary>
        /// <param name="req"><see cref="DescribeTopL7AnalysisDataRequest"/></param>
        /// <returns><see cref="DescribeTopL7AnalysisDataResponse"/></returns>
        public Task<DescribeTopL7AnalysisDataResponse> DescribeTopL7AnalysisData(DescribeTopL7AnalysisDataRequest req)
        {
            return InternalRequestAsync<DescribeTopL7AnalysisDataResponse>(req, "DescribeTopL7AnalysisData");
        }

        /// <summary>
        /// 本接口用于查询七层域名业务按照指定维度的 topN 数据。
        /// 注意：
        /// 1. 本接口查询数据有 10 分钟左右延迟，建议拉取当前时间 10 分钟以前的数据。
        /// 2. 本接口默认返回防护后的流量请求数据，用户可在 `Filters.mitigatedByWebSecurity` 中自定义查询已防护缓释的数据。
        /// </summary>
        /// <param name="req"><see cref="DescribeTopL7AnalysisDataRequest"/></param>
        /// <returns><see cref="DescribeTopL7AnalysisDataResponse"/></returns>
        public DescribeTopL7AnalysisDataResponse DescribeTopL7AnalysisDataSync(DescribeTopL7AnalysisDataRequest req)
        {
            return InternalRequestAsync<DescribeTopL7AnalysisDataResponse>(req, "DescribeTopL7AnalysisData")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口用于查询七层缓存分析 topN 数据。此接口待废弃，请使用 <a href="https://cloud.tencent.com/document/product/1552/80646"> DescribeTopL7AnalysisData</a> 接口。
        /// </summary>
        /// <param name="req"><see cref="DescribeTopL7CacheDataRequest"/></param>
        /// <returns><see cref="DescribeTopL7CacheDataResponse"/></returns>
        public Task<DescribeTopL7CacheDataResponse> DescribeTopL7CacheData(DescribeTopL7CacheDataRequest req)
        {
            return InternalRequestAsync<DescribeTopL7CacheDataResponse>(req, "DescribeTopL7CacheData");
        }

        /// <summary>
        /// 本接口用于查询七层缓存分析 topN 数据。此接口待废弃，请使用 <a href="https://cloud.tencent.com/document/product/1552/80646"> DescribeTopL7AnalysisData</a> 接口。
        /// </summary>
        /// <param name="req"><see cref="DescribeTopL7CacheDataRequest"/></param>
        /// <returns><see cref="DescribeTopL7CacheDataResponse"/></returns>
        public DescribeTopL7CacheDataResponse DescribeTopL7CacheDataSync(DescribeTopL7CacheDataRequest req)
        {
            return InternalRequestAsync<DescribeTopL7CacheDataResponse>(req, "DescribeTopL7CacheData")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询安全策略配置模板详情
        /// </summary>
        /// <param name="req"><see cref="DescribeWebSecurityTemplateRequest"/></param>
        /// <returns><see cref="DescribeWebSecurityTemplateResponse"/></returns>
        public Task<DescribeWebSecurityTemplateResponse> DescribeWebSecurityTemplate(DescribeWebSecurityTemplateRequest req)
        {
            return InternalRequestAsync<DescribeWebSecurityTemplateResponse>(req, "DescribeWebSecurityTemplate");
        }

        /// <summary>
        /// 查询安全策略配置模板详情
        /// </summary>
        /// <param name="req"><see cref="DescribeWebSecurityTemplateRequest"/></param>
        /// <returns><see cref="DescribeWebSecurityTemplateResponse"/></returns>
        public DescribeWebSecurityTemplateResponse DescribeWebSecurityTemplateSync(DescribeWebSecurityTemplateRequest req)
        {
            return InternalRequestAsync<DescribeWebSecurityTemplateResponse>(req, "DescribeWebSecurityTemplate")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询安全策略配置模板列表
        /// </summary>
        /// <param name="req"><see cref="DescribeWebSecurityTemplatesRequest"/></param>
        /// <returns><see cref="DescribeWebSecurityTemplatesResponse"/></returns>
        public Task<DescribeWebSecurityTemplatesResponse> DescribeWebSecurityTemplates(DescribeWebSecurityTemplatesRequest req)
        {
            return InternalRequestAsync<DescribeWebSecurityTemplatesResponse>(req, "DescribeWebSecurityTemplates");
        }

        /// <summary>
        /// 查询安全策略配置模板列表
        /// </summary>
        /// <param name="req"><see cref="DescribeWebSecurityTemplatesRequest"/></param>
        /// <returns><see cref="DescribeWebSecurityTemplatesResponse"/></returns>
        public DescribeWebSecurityTemplatesResponse DescribeWebSecurityTemplatesSync(DescribeWebSecurityTemplatesRequest req)
        {
            return InternalRequestAsync<DescribeWebSecurityTemplatesResponse>(req, "DescribeWebSecurityTemplates")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 查询站点配置项导入结果接口，本接口用于站点配置导入接口（ImportZoneConfig）的结果查询。
        /// </summary>
        /// <param name="req"><see cref="DescribeZoneConfigImportResultRequest"/></param>
        /// <returns><see cref="DescribeZoneConfigImportResultResponse"/></returns>
        public Task<DescribeZoneConfigImportResultResponse> DescribeZoneConfigImportResult(DescribeZoneConfigImportResultRequest req)
        {
            return InternalRequestAsync<DescribeZoneConfigImportResultResponse>(req, "DescribeZoneConfigImportResult");
        }

        /// <summary>
        /// 查询站点配置项导入结果接口，本接口用于站点配置导入接口（ImportZoneConfig）的结果查询。
        /// </summary>
        /// <param name="req"><see cref="DescribeZoneConfigImportResultRequest"/></param>
        /// <returns><see cref="DescribeZoneConfigImportResultResponse"/></returns>
        public DescribeZoneConfigImportResultResponse DescribeZoneConfigImportResultSync(DescribeZoneConfigImportResultRequest req)
        {
            return InternalRequestAsync<DescribeZoneConfigImportResultResponse>(req, "DescribeZoneConfigImportResult")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口用于查询站点级自定义变量配置，包括变量定义和变量运算。未配置时，变量定义和变量运算均返回空列表。
        /// 
        /// 如需查询规则级自定义变量，请调用 DescribeL7AccRules 接口。
        /// </summary>
        /// <param name="req"><see cref="DescribeZoneCustomVariablesRequest"/></param>
        /// <returns><see cref="DescribeZoneCustomVariablesResponse"/></returns>
        public Task<DescribeZoneCustomVariablesResponse> DescribeZoneCustomVariables(DescribeZoneCustomVariablesRequest req)
        {
            return InternalRequestAsync<DescribeZoneCustomVariablesResponse>(req, "DescribeZoneCustomVariables");
        }

        /// <summary>
        /// 本接口用于查询站点级自定义变量配置，包括变量定义和变量运算。未配置时，变量定义和变量运算均返回空列表。
        /// 
        /// 如需查询规则级自定义变量，请调用 DescribeL7AccRules 接口。
        /// </summary>
        /// <param name="req"><see cref="DescribeZoneCustomVariablesRequest"/></param>
        /// <returns><see cref="DescribeZoneCustomVariablesResponse"/></returns>
        public DescribeZoneCustomVariablesResponse DescribeZoneCustomVariablesSync(DescribeZoneCustomVariablesRequest req)
        {
            return InternalRequestAsync<DescribeZoneCustomVariablesResponse>(req, "DescribeZoneCustomVariables")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口为旧版，EdgeOne 已对规则引擎相关接口全面升级，详情请参考 [DescribeL7AccSetting](https://cloud.tencent.com/document/product/1552/115819)。
        /// </summary>
        /// <param name="req"><see cref="DescribeZoneSettingRequest"/></param>
        /// <returns><see cref="DescribeZoneSettingResponse"/></returns>
        public Task<DescribeZoneSettingResponse> DescribeZoneSetting(DescribeZoneSettingRequest req)
        {
            return InternalRequestAsync<DescribeZoneSettingResponse>(req, "DescribeZoneSetting");
        }

        /// <summary>
        /// 本接口为旧版，EdgeOne 已对规则引擎相关接口全面升级，详情请参考 [DescribeL7AccSetting](https://cloud.tencent.com/document/product/1552/115819)。
        /// </summary>
        /// <param name="req"><see cref="DescribeZoneSettingRequest"/></param>
        /// <returns><see cref="DescribeZoneSettingResponse"/></returns>
        public DescribeZoneSettingResponse DescribeZoneSettingSync(DescribeZoneSettingRequest req)
        {
            return InternalRequestAsync<DescribeZoneSettingResponse>(req, "DescribeZoneSetting")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 该接口用于查询您有权限的站点信息。可根据不同查询条件筛选站点。
        /// </summary>
        /// <param name="req"><see cref="DescribeZonesRequest"/></param>
        /// <returns><see cref="DescribeZonesResponse"/></returns>
        public Task<DescribeZonesResponse> DescribeZones(DescribeZonesRequest req)
        {
            return InternalRequestAsync<DescribeZonesResponse>(req, "DescribeZones");
        }

        /// <summary>
        /// 该接口用于查询您有权限的站点信息。可根据不同查询条件筛选站点。
        /// </summary>
        /// <param name="req"><see cref="DescribeZonesRequest"/></param>
        /// <returns><see cref="DescribeZonesResponse"/></returns>
        public DescribeZonesResponse DescribeZonesSync(DescribeZonesRequest req)
        {
            return InternalRequestAsync<DescribeZonesResponse>(req, "DescribeZones")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 当您需要停止 Edgeone 套餐的计费，可以通过该接口销毁计费套餐。
        /// > 销毁计费套餐需要满足以下条件：
        ///     1.套餐已过期（企业版套餐除外）；
        ///     2.套餐下所有站点均已关闭或删除。
        /// 
        /// > 站点状态可以通过 [查询站点列表](https://cloud.tencent.com/document/product/1552/80713) 接口进行查询
        /// 停用站点可以通过 [切换站点状态](https://cloud.tencent.com/document/product/1552/80707) 接口将站点切换至关闭状态
        /// 删除站点可以通过 [删除站点](https://cloud.tencent.com/document/product/1552/80717) 接口将站点删除
        /// </summary>
        /// <param name="req"><see cref="DestroyPlanRequest"/></param>
        /// <returns><see cref="DestroyPlanResponse"/></returns>
        public Task<DestroyPlanResponse> DestroyPlan(DestroyPlanRequest req)
        {
            return InternalRequestAsync<DestroyPlanResponse>(req, "DestroyPlan");
        }

        /// <summary>
        /// 当您需要停止 Edgeone 套餐的计费，可以通过该接口销毁计费套餐。
        /// > 销毁计费套餐需要满足以下条件：
        ///     1.套餐已过期（企业版套餐除外）；
        ///     2.套餐下所有站点均已关闭或删除。
        /// 
        /// > 站点状态可以通过 [查询站点列表](https://cloud.tencent.com/document/product/1552/80713) 接口进行查询
        /// 停用站点可以通过 [切换站点状态](https://cloud.tencent.com/document/product/1552/80707) 接口将站点切换至关闭状态
        /// 删除站点可以通过 [删除站点](https://cloud.tencent.com/document/product/1552/80717) 接口将站点删除
        /// </summary>
        /// <param name="req"><see cref="DestroyPlanRequest"/></param>
        /// <returns><see cref="DestroyPlanResponse"/></returns>
        public DestroyPlanResponse DestroyPlanSync(DestroyPlanRequest req)
        {
            return InternalRequestAsync<DestroyPlanResponse>(req, "DestroyPlan")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口用于关闭站点的源站防护功能。停用后，相关资源不再仅使用「源站防护」提供的回源 IP 网段请求您的源站，同时停止发送回源 IP 网段更新通知。
        /// </summary>
        /// <param name="req"><see cref="DisableOriginACLRequest"/></param>
        /// <returns><see cref="DisableOriginACLResponse"/></returns>
        public Task<DisableOriginACLResponse> DisableOriginACL(DisableOriginACLRequest req)
        {
            return InternalRequestAsync<DisableOriginACLResponse>(req, "DisableOriginACL");
        }

        /// <summary>
        /// 本接口用于关闭站点的源站防护功能。停用后，相关资源不再仅使用「源站防护」提供的回源 IP 网段请求您的源站，同时停止发送回源 IP 网段更新通知。
        /// </summary>
        /// <param name="req"><see cref="DisableOriginACLRequest"/></param>
        /// <returns><see cref="DisableOriginACLResponse"/></returns>
        public DisableOriginACLResponse DisableOriginACLSync(DisableOriginACLRequest req)
        {
            return InternalRequestAsync<DisableOriginACLResponse>(req, "DisableOriginACL")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（DownloadL4Logs）用于获取四层代理业务的离线日志下载链接。
        /// **注意：**仅当离线日志功能开启期间，EO 才会存储相关离线日志并提供下载服务。具体功能介绍请见[文档](https://cloud.tencent.com/document/product/1552/73660)。
        /// </summary>
        /// <param name="req"><see cref="DownloadL4LogsRequest"/></param>
        /// <returns><see cref="DownloadL4LogsResponse"/></returns>
        public Task<DownloadL4LogsResponse> DownloadL4Logs(DownloadL4LogsRequest req)
        {
            return InternalRequestAsync<DownloadL4LogsResponse>(req, "DownloadL4Logs");
        }

        /// <summary>
        /// 本接口（DownloadL4Logs）用于获取四层代理业务的离线日志下载链接。
        /// **注意：**仅当离线日志功能开启期间，EO 才会存储相关离线日志并提供下载服务。具体功能介绍请见[文档](https://cloud.tencent.com/document/product/1552/73660)。
        /// </summary>
        /// <param name="req"><see cref="DownloadL4LogsRequest"/></param>
        /// <returns><see cref="DownloadL4LogsResponse"/></returns>
        public DownloadL4LogsResponse DownloadL4LogsSync(DownloadL4LogsRequest req)
        {
            return InternalRequestAsync<DownloadL4LogsResponse>(req, "DownloadL4Logs")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口（DownloadL7Logs）用于获取七层域名业务的离线日志下载链接。
        /// **注意：**仅当离线日志功能开启期间，EO 才会存储相关离线日志并提供下载服务。具体功能介绍请见[文档](https://cloud.tencent.com/document/product/1552/73660)。
        /// </summary>
        /// <param name="req"><see cref="DownloadL7LogsRequest"/></param>
        /// <returns><see cref="DownloadL7LogsResponse"/></returns>
        public Task<DownloadL7LogsResponse> DownloadL7Logs(DownloadL7LogsRequest req)
        {
            return InternalRequestAsync<DownloadL7LogsResponse>(req, "DownloadL7Logs");
        }

        /// <summary>
        /// 本接口（DownloadL7Logs）用于获取七层域名业务的离线日志下载链接。
        /// **注意：**仅当离线日志功能开启期间，EO 才会存储相关离线日志并提供下载服务。具体功能介绍请见[文档](https://cloud.tencent.com/document/product/1552/73660)。
        /// </summary>
        /// <param name="req"><see cref="DownloadL7LogsRequest"/></param>
        /// <returns><see cref="DownloadL7LogsResponse"/></returns>
        public DownloadL7LogsResponse DownloadL7LogsSync(DownloadL7LogsRequest req)
        {
            return InternalRequestAsync<DownloadL7LogsResponse>(req, "DownloadL7Logs")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口用于定义站点完整配置的结构，仅供查阅。注意：调用本接口不返回实际数据。
        /// </summary>
        /// <param name="req"><see cref="DummyParseZoneFullConfigRequest"/></param>
        /// <returns><see cref="DummyParseZoneFullConfigResponse"/></returns>
        public Task<DummyParseZoneFullConfigResponse> DummyParseZoneFullConfig(DummyParseZoneFullConfigRequest req)
        {
            return InternalRequestAsync<DummyParseZoneFullConfigResponse>(req, "DummyParseZoneFullConfig");
        }

        /// <summary>
        /// 本接口用于定义站点完整配置的结构，仅供查阅。注意：调用本接口不返回实际数据。
        /// </summary>
        /// <param name="req"><see cref="DummyParseZoneFullConfigRequest"/></param>
        /// <returns><see cref="DummyParseZoneFullConfigResponse"/></returns>
        public DummyParseZoneFullConfigResponse DummyParseZoneFullConfigSync(DummyParseZoneFullConfigRequest req)
        {
            return InternalRequestAsync<DummyParseZoneFullConfigResponse>(req, "DummyParseZoneFullConfig")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口用于删除指定命名空间中的一个或多个键值对数据，支持批量删除。删除后数据不可恢复。
        /// </summary>
        /// <param name="req"><see cref="EdgeKVDeleteRequest"/></param>
        /// <returns><see cref="EdgeKVDeleteResponse"/></returns>
        public Task<EdgeKVDeleteResponse> EdgeKVDelete(EdgeKVDeleteRequest req)
        {
            return InternalRequestAsync<EdgeKVDeleteResponse>(req, "EdgeKVDelete");
        }

        /// <summary>
        /// 本接口用于删除指定命名空间中的一个或多个键值对数据，支持批量删除。删除后数据不可恢复。
        /// </summary>
        /// <param name="req"><see cref="EdgeKVDeleteRequest"/></param>
        /// <returns><see cref="EdgeKVDeleteResponse"/></returns>
        public EdgeKVDeleteResponse EdgeKVDeleteSync(EdgeKVDeleteRequest req)
        {
            return InternalRequestAsync<EdgeKVDeleteResponse>(req, "EdgeKVDelete")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口用于从指定命名空间中批量读取键的值，支持一次查询最多 20 个键。
        /// </summary>
        /// <param name="req"><see cref="EdgeKVGetRequest"/></param>
        /// <returns><see cref="EdgeKVGetResponse"/></returns>
        public Task<EdgeKVGetResponse> EdgeKVGet(EdgeKVGetRequest req)
        {
            return InternalRequestAsync<EdgeKVGetResponse>(req, "EdgeKVGet");
        }

        /// <summary>
        /// 本接口用于从指定命名空间中批量读取键的值，支持一次查询最多 20 个键。
        /// </summary>
        /// <param name="req"><see cref="EdgeKVGetRequest"/></param>
        /// <returns><see cref="EdgeKVGetResponse"/></returns>
        public EdgeKVGetResponse EdgeKVGetSync(EdgeKVGetRequest req)
        {
            return InternalRequestAsync<EdgeKVGetResponse>(req, "EdgeKVGet")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口用于列出指定命名空间下的所有键名，支持前缀过滤。通过 Cursor 实现游标遍历，返回下一个游标用于继续查询。适用于遍历命名空间中的所有键。
        /// </summary>
        /// <param name="req"><see cref="EdgeKVListRequest"/></param>
        /// <returns><see cref="EdgeKVListResponse"/></returns>
        public Task<EdgeKVListResponse> EdgeKVList(EdgeKVListRequest req)
        {
            return InternalRequestAsync<EdgeKVListResponse>(req, "EdgeKVList");
        }

        /// <summary>
        /// 本接口用于列出指定命名空间下的所有键名，支持前缀过滤。通过 Cursor 实现游标遍历，返回下一个游标用于继续查询。适用于遍历命名空间中的所有键。
        /// </summary>
        /// <param name="req"><see cref="EdgeKVListRequest"/></param>
        /// <returns><see cref="EdgeKVListResponse"/></returns>
        public EdgeKVListResponse EdgeKVListSync(EdgeKVListRequest req)
        {
            return InternalRequestAsync<EdgeKVListResponse>(req, "EdgeKVList")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口用于向指定命名空间写入键值对数据，支持设置过期时间。若键已存在则覆盖原有值，若不存在则创建新键值对。
        /// </summary>
        /// <param name="req"><see cref="EdgeKVPutRequest"/></param>
        /// <returns><see cref="EdgeKVPutResponse"/></returns>
        public Task<EdgeKVPutResponse> EdgeKVPut(EdgeKVPutRequest req)
        {
            return InternalRequestAsync<EdgeKVPutResponse>(req, "EdgeKVPut");
        }

        /// <summary>
        /// 本接口用于向指定命名空间写入键值对数据，支持设置过期时间。若键已存在则覆盖原有值，若不存在则创建新键值对。
        /// </summary>
        /// <param name="req"><see cref="EdgeKVPutRequest"/></param>
        /// <returns><see cref="EdgeKVPutResponse"/></returns>
        public EdgeKVPutResponse EdgeKVPutSync(EdgeKVPutRequest req)
        {
            return InternalRequestAsync<EdgeKVPutResponse>(req, "EdgeKVPut")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口用于站点首次开启源站防护，启用后 EdgeOne 将会使用特定的回源 IP 网段为七层加速域名/四层代理实例回源。
        /// 本接口支持两种模式：**自动纳入防护模式** 和 **指定加入防护模式** 。<li>当使用 **自动纳入防护模式** 时（L7EnableMode/L4EnableMode 取值为 all），会实时的将站点下的加速域名列表和四层代理实例自动加入到源站防护列表中，无需人工干预；</li><li>当使用 **指定加入防护模式** 时（L7EnableMode/L4EnableMode 取值为 specific），需要人工指定期望加入到源站防护的资源，未指定的资源不会加入到源站防护列表中。如果有资源调整的需求，需要通过主动调用 ModifyOriginACL 接口来进行调整。</li>
        /// 
        /// 指定加入防护模式使用说明：
        /// <li>单次支持提交的七层加速域名的数量最大为 200，四层代理实例的数量最大为 100，支持七层加速域名/四层代理实例混合提交，总实例个数最大为 200;</li>
        /// <li>当需要启用超过 200 个资源时，需要先通过本接口配置第一个分片的资源，再通过 ModifyOriginACL 接口进行分片配置。例如：需要加入 500 个七层加速域名，先使用本接口设置 200 个域名，再通过 ModifyOriginACL 接口分两次配置剩余的 300 个域名，每次上限不超过 200 个。</li>
        /// 
        /// 注意：
        /// - 开启的时候对开白的账户支持选择其他回源 IP 网段版本，例如精简版，来达到使用更少的 IP 网段回源效果。
        /// - 调用本接口视为同意 [源站防护启用特别约定](https://cloud.tencent.com/document/product/1552/120141)；
        /// - 回源 IP 网段会不定期变更，EdgeOne 将在回源 IP 网段变更前 14 天、前 7 天、前 3 天和前 1 天分别通过站内信、短信、邮件等一种或多种方式发起通知，为了能正常收到回源 IP 网段的变更通知，请务必确保您在 [腾讯云消息中心控制台](https://console.cloud.tencent.com/message)内，已勾选边缘安全加速平台 EO 的产品服务相关消息通知，并配置正确的消息接收人。配置方式请参考 [消息订阅管理](https://cloud.tencent.com/document/product/567/43476)。
        /// </summary>
        /// <param name="req"><see cref="EnableOriginACLRequest"/></param>
        /// <returns><see cref="EnableOriginACLResponse"/></returns>
        public Task<EnableOriginACLResponse> EnableOriginACL(EnableOriginACLRequest req)
        {
            return InternalRequestAsync<EnableOriginACLResponse>(req, "EnableOriginACL");
        }

        /// <summary>
        /// 本接口用于站点首次开启源站防护，启用后 EdgeOne 将会使用特定的回源 IP 网段为七层加速域名/四层代理实例回源。
        /// 本接口支持两种模式：**自动纳入防护模式** 和 **指定加入防护模式** 。<li>当使用 **自动纳入防护模式** 时（L7EnableMode/L4EnableMode 取值为 all），会实时的将站点下的加速域名列表和四层代理实例自动加入到源站防护列表中，无需人工干预；</li><li>当使用 **指定加入防护模式** 时（L7EnableMode/L4EnableMode 取值为 specific），需要人工指定期望加入到源站防护的资源，未指定的资源不会加入到源站防护列表中。如果有资源调整的需求，需要通过主动调用 ModifyOriginACL 接口来进行调整。</li>
        /// 
        /// 指定加入防护模式使用说明：
        /// <li>单次支持提交的七层加速域名的数量最大为 200，四层代理实例的数量最大为 100，支持七层加速域名/四层代理实例混合提交，总实例个数最大为 200;</li>
        /// <li>当需要启用超过 200 个资源时，需要先通过本接口配置第一个分片的资源，再通过 ModifyOriginACL 接口进行分片配置。例如：需要加入 500 个七层加速域名，先使用本接口设置 200 个域名，再通过 ModifyOriginACL 接口分两次配置剩余的 300 个域名，每次上限不超过 200 个。</li>
        /// 
        /// 注意：
        /// - 开启的时候对开白的账户支持选择其他回源 IP 网段版本，例如精简版，来达到使用更少的 IP 网段回源效果。
        /// - 调用本接口视为同意 [源站防护启用特别约定](https://cloud.tencent.com/document/product/1552/120141)；
        /// - 回源 IP 网段会不定期变更，EdgeOne 将在回源 IP 网段变更前 14 天、前 7 天、前 3 天和前 1 天分别通过站内信、短信、邮件等一种或多种方式发起通知，为了能正常收到回源 IP 网段的变更通知，请务必确保您在 [腾讯云消息中心控制台](https://console.cloud.tencent.com/message)内，已勾选边缘安全加速平台 EO 的产品服务相关消息通知，并配置正确的消息接收人。配置方式请参考 [消息订阅管理](https://cloud.tencent.com/document/product/567/43476)。
        /// </summary>
        /// <param name="req"><see cref="EnableOriginACLRequest"/></param>
        /// <returns><see cref="EnableOriginACLResponse"/></returns>
        public EnableOriginACLResponse EnableOriginACLSync(EnableOriginACLRequest req)
        {
            return InternalRequestAsync<EnableOriginACLResponse>(req, "EnableOriginACL")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 导出站点配置接口，本接口支持用户根据需要的配置项进行配置导出，导出的配置用于导入站点配置接口（[ImportZoneConfig](https://cloud.tencent.com/document/product/1552/113229)）进行配置导入。
        /// 
        /// 导出的配置内容根据配置文件大小采用以下两种返回方式：
        /// - 不超过 10 MB：同时返回 Content（导出的配置内容）和 ContentDownloadUrl（配置文件下载链接）参数，您可以通过任一参数获取导出的配置内容。
        /// - 超过 10 MB：仅返回 ContentDownloadUrl 参数，Content 为空。您可以通过 ContentDownloadUrl 返回的下载链接获取配置文件，具体下载方式请参考出参 ContentDownloadUrl 的参数描述。
        /// </summary>
        /// <param name="req"><see cref="ExportZoneConfigRequest"/></param>
        /// <returns><see cref="ExportZoneConfigResponse"/></returns>
        public Task<ExportZoneConfigResponse> ExportZoneConfig(ExportZoneConfigRequest req)
        {
            return InternalRequestAsync<ExportZoneConfigResponse>(req, "ExportZoneConfig");
        }

        /// <summary>
        /// 导出站点配置接口，本接口支持用户根据需要的配置项进行配置导出，导出的配置用于导入站点配置接口（[ImportZoneConfig](https://cloud.tencent.com/document/product/1552/113229)）进行配置导入。
        /// 
        /// 导出的配置内容根据配置文件大小采用以下两种返回方式：
        /// - 不超过 10 MB：同时返回 Content（导出的配置内容）和 ContentDownloadUrl（配置文件下载链接）参数，您可以通过任一参数获取导出的配置内容。
        /// - 超过 10 MB：仅返回 ContentDownloadUrl 参数，Content 为空。您可以通过 ContentDownloadUrl 返回的下载链接获取配置文件，具体下载方式请参考出参 ContentDownloadUrl 的参数描述。
        /// </summary>
        /// <param name="req"><see cref="ExportZoneConfigRequest"/></param>
        /// <returns><see cref="ExportZoneConfigResponse"/></returns>
        public ExportZoneConfigResponse ExportZoneConfigSync(ExportZoneConfigRequest req)
        {
            return InternalRequestAsync<ExportZoneConfigResponse>(req, "ExportZoneConfig")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 操作边缘函数运行环境，支持环境变量的相关设置。
        /// 设置环境变量后，可在函数代码和函数副本代码中使用，具体参考 [边缘函数引入环境变量](https://cloud.tencent.com/document/product/1552/109151#0151fd9a-8b0e-407b-ae37-54553a60ded6)。
        /// </summary>
        /// <param name="req"><see cref="HandleFunctionRuntimeEnvironmentRequest"/></param>
        /// <returns><see cref="HandleFunctionRuntimeEnvironmentResponse"/></returns>
        public Task<HandleFunctionRuntimeEnvironmentResponse> HandleFunctionRuntimeEnvironment(HandleFunctionRuntimeEnvironmentRequest req)
        {
            return InternalRequestAsync<HandleFunctionRuntimeEnvironmentResponse>(req, "HandleFunctionRuntimeEnvironment");
        }

        /// <summary>
        /// 操作边缘函数运行环境，支持环境变量的相关设置。
        /// 设置环境变量后，可在函数代码和函数副本代码中使用，具体参考 [边缘函数引入环境变量](https://cloud.tencent.com/document/product/1552/109151#0151fd9a-8b0e-407b-ae37-54553a60ded6)。
        /// </summary>
        /// <param name="req"><see cref="HandleFunctionRuntimeEnvironmentRequest"/></param>
        /// <returns><see cref="HandleFunctionRuntimeEnvironmentResponse"/></returns>
        public HandleFunctionRuntimeEnvironmentResponse HandleFunctionRuntimeEnvironmentSync(HandleFunctionRuntimeEnvironmentRequest req)
        {
            return InternalRequestAsync<HandleFunctionRuntimeEnvironmentResponse>(req, "HandleFunctionRuntimeEnvironment")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 用于验证站点所有权。
        /// </summary>
        /// <param name="req"><see cref="IdentifyZoneRequest"/></param>
        /// <returns><see cref="IdentifyZoneResponse"/></returns>
        public Task<IdentifyZoneResponse> IdentifyZone(IdentifyZoneRequest req)
        {
            return InternalRequestAsync<IdentifyZoneResponse>(req, "IdentifyZone");
        }

        /// <summary>
        /// 用于验证站点所有权。
        /// </summary>
        /// <param name="req"><see cref="IdentifyZoneRequest"/></param>
        /// <returns><see cref="IdentifyZoneResponse"/></returns>
        public IdentifyZoneResponse IdentifyZoneSync(IdentifyZoneRequest req)
        {
            return InternalRequestAsync<IdentifyZoneResponse>(req, "IdentifyZone")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 导入站点配置接口，本接口支持站点配置文件的快速导入，发起导入后接口会返回对应的任务 ID（TaskId），用户需通过查询站点配置导入结果接口（[DescribeZoneConfigImportResult](https://cloud.tencent.com/document/product/1552/113231)）获取本次导入任务执行的结果。
        /// 
        /// 配置内容支持以下两种提交方式，请根据待导入配置内容的大小通过 InputType 参数指定：
        /// 
        /// - InputType 为 Content（或不传）：仅适用于不超过 10 MB 的配置，通过本接口的 Content 参数直接提交待导入的配置内容。
        /// - InputType 为 UploadId：适用于不超过 20 MB 的配置，一般在配置文件大小超过 10 MB 时使用。需先调用创建站点大配置文件上传链接接口（CreateLargeContentUpload）获取临时上传链接（UploadUrl）和上传编号（UploadId），并参考该接口出参 UploadUrl 的上传指引完成配置文件上传；上传完成后，将该接口返回的 UploadId 传入本接口的 UploadId 参数以完成配置的导入。
        /// </summary>
        /// <param name="req"><see cref="ImportZoneConfigRequest"/></param>
        /// <returns><see cref="ImportZoneConfigResponse"/></returns>
        public Task<ImportZoneConfigResponse> ImportZoneConfig(ImportZoneConfigRequest req)
        {
            return InternalRequestAsync<ImportZoneConfigResponse>(req, "ImportZoneConfig");
        }

        /// <summary>
        /// 导入站点配置接口，本接口支持站点配置文件的快速导入，发起导入后接口会返回对应的任务 ID（TaskId），用户需通过查询站点配置导入结果接口（[DescribeZoneConfigImportResult](https://cloud.tencent.com/document/product/1552/113231)）获取本次导入任务执行的结果。
        /// 
        /// 配置内容支持以下两种提交方式，请根据待导入配置内容的大小通过 InputType 参数指定：
        /// 
        /// - InputType 为 Content（或不传）：仅适用于不超过 10 MB 的配置，通过本接口的 Content 参数直接提交待导入的配置内容。
        /// - InputType 为 UploadId：适用于不超过 20 MB 的配置，一般在配置文件大小超过 10 MB 时使用。需先调用创建站点大配置文件上传链接接口（CreateLargeContentUpload）获取临时上传链接（UploadUrl）和上传编号（UploadId），并参考该接口出参 UploadUrl 的上传指引完成配置文件上传；上传完成后，将该接口返回的 UploadId 传入本接口的 UploadId 参数以完成配置的导入。
        /// </summary>
        /// <param name="req"><see cref="ImportZoneConfigRequest"/></param>
        /// <returns><see cref="ImportZoneConfigResponse"/></returns>
        public ImportZoneConfigResponse ImportZoneConfigSync(ImportZoneConfigRequest req)
        {
            return InternalRequestAsync<ImportZoneConfigResponse>(req, "ImportZoneConfig")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 当您的套餐绑定的站点数，或配置的 Web 防护 - 自定义规则 - 精准匹配策略的规则数，或 Web 防护 - 速率限制 - 精准速率限制模块的规则数达到套餐允许的配额上限，可以通过该接口增购对应配额。
        /// > 该接口该仅支持企业版套餐。
        /// </summary>
        /// <param name="req"><see cref="IncreasePlanQuotaRequest"/></param>
        /// <returns><see cref="IncreasePlanQuotaResponse"/></returns>
        public Task<IncreasePlanQuotaResponse> IncreasePlanQuota(IncreasePlanQuotaRequest req)
        {
            return InternalRequestAsync<IncreasePlanQuotaResponse>(req, "IncreasePlanQuota");
        }

        /// <summary>
        /// 当您的套餐绑定的站点数，或配置的 Web 防护 - 自定义规则 - 精准匹配策略的规则数，或 Web 防护 - 速率限制 - 精准速率限制模块的规则数达到套餐允许的配额上限，可以通过该接口增购对应配额。
        /// > 该接口该仅支持企业版套餐。
        /// </summary>
        /// <param name="req"><see cref="IncreasePlanQuotaRequest"/></param>
        /// <returns><see cref="IncreasePlanQuotaResponse"/></returns>
        public IncreasePlanQuotaResponse IncreasePlanQuotaSync(IncreasePlanQuotaRequest req)
        {
            return InternalRequestAsync<IncreasePlanQuotaResponse>(req, "IncreasePlanQuota")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改加速域名信息
        /// </summary>
        /// <param name="req"><see cref="ModifyAccelerationDomainRequest"/></param>
        /// <returns><see cref="ModifyAccelerationDomainResponse"/></returns>
        public Task<ModifyAccelerationDomainResponse> ModifyAccelerationDomain(ModifyAccelerationDomainRequest req)
        {
            return InternalRequestAsync<ModifyAccelerationDomainResponse>(req, "ModifyAccelerationDomain");
        }

        /// <summary>
        /// 修改加速域名信息
        /// </summary>
        /// <param name="req"><see cref="ModifyAccelerationDomainRequest"/></param>
        /// <returns><see cref="ModifyAccelerationDomainResponse"/></returns>
        public ModifyAccelerationDomainResponse ModifyAccelerationDomainSync(ModifyAccelerationDomainRequest req)
        {
            return InternalRequestAsync<ModifyAccelerationDomainResponse>(req, "ModifyAccelerationDomain")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 批量修改加速域名状态
        /// </summary>
        /// <param name="req"><see cref="ModifyAccelerationDomainStatusesRequest"/></param>
        /// <returns><see cref="ModifyAccelerationDomainStatusesResponse"/></returns>
        public Task<ModifyAccelerationDomainStatusesResponse> ModifyAccelerationDomainStatuses(ModifyAccelerationDomainStatusesRequest req)
        {
            return InternalRequestAsync<ModifyAccelerationDomainStatusesResponse>(req, "ModifyAccelerationDomainStatuses");
        }

        /// <summary>
        /// 批量修改加速域名状态
        /// </summary>
        /// <param name="req"><see cref="ModifyAccelerationDomainStatusesRequest"/></param>
        /// <returns><see cref="ModifyAccelerationDomainStatusesResponse"/></returns>
        public ModifyAccelerationDomainStatusesResponse ModifyAccelerationDomainStatusesSync(ModifyAccelerationDomainStatusesRequest req)
        {
            return InternalRequestAsync<ModifyAccelerationDomainStatusesResponse>(req, "ModifyAccelerationDomainStatuses")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改别称域名。
        /// 该功能仅企业版套餐支持，并且该功能当前仍在内测中，如需使用，请[联系我们](https://cloud.tencent.com/online-service?from=connect-us)。
        /// </summary>
        /// <param name="req"><see cref="ModifyAliasDomainRequest"/></param>
        /// <returns><see cref="ModifyAliasDomainResponse"/></returns>
        public Task<ModifyAliasDomainResponse> ModifyAliasDomain(ModifyAliasDomainRequest req)
        {
            return InternalRequestAsync<ModifyAliasDomainResponse>(req, "ModifyAliasDomain");
        }

        /// <summary>
        /// 修改别称域名。
        /// 该功能仅企业版套餐支持，并且该功能当前仍在内测中，如需使用，请[联系我们](https://cloud.tencent.com/online-service?from=connect-us)。
        /// </summary>
        /// <param name="req"><see cref="ModifyAliasDomainRequest"/></param>
        /// <returns><see cref="ModifyAliasDomainResponse"/></returns>
        public ModifyAliasDomainResponse ModifyAliasDomainSync(ModifyAliasDomainRequest req)
        {
            return InternalRequestAsync<ModifyAliasDomainResponse>(req, "ModifyAliasDomain")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改别称域名状态。
        /// 该功能仅企业版套餐支持，并且该功能当前仍在内测中，如需使用，请[联系我们](https://cloud.tencent.com/online-service?from=connect-us)。
        /// </summary>
        /// <param name="req"><see cref="ModifyAliasDomainStatusRequest"/></param>
        /// <returns><see cref="ModifyAliasDomainStatusResponse"/></returns>
        public Task<ModifyAliasDomainStatusResponse> ModifyAliasDomainStatus(ModifyAliasDomainStatusRequest req)
        {
            return InternalRequestAsync<ModifyAliasDomainStatusResponse>(req, "ModifyAliasDomainStatus");
        }

        /// <summary>
        /// 修改别称域名状态。
        /// 该功能仅企业版套餐支持，并且该功能当前仍在内测中，如需使用，请[联系我们](https://cloud.tencent.com/online-service?from=connect-us)。
        /// </summary>
        /// <param name="req"><see cref="ModifyAliasDomainStatusRequest"/></param>
        /// <returns><see cref="ModifyAliasDomainStatusResponse"/></returns>
        public ModifyAliasDomainStatusResponse ModifyAliasDomainStatusSync(ModifyAliasDomainStatusRequest req)
        {
            return InternalRequestAsync<ModifyAliasDomainStatusResponse>(req, "ModifyAliasDomainStatus")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口为旧版，如需调用请尽快迁移至新版，详情请参考 [修改四层代理实例
        /// ](https://cloud.tencent.com/document/product/1552/103411) 。
        /// </summary>
        /// <param name="req"><see cref="ModifyApplicationProxyRequest"/></param>
        /// <returns><see cref="ModifyApplicationProxyResponse"/></returns>
        public Task<ModifyApplicationProxyResponse> ModifyApplicationProxy(ModifyApplicationProxyRequest req)
        {
            return InternalRequestAsync<ModifyApplicationProxyResponse>(req, "ModifyApplicationProxy");
        }

        /// <summary>
        /// 本接口为旧版，如需调用请尽快迁移至新版，详情请参考 [修改四层代理实例
        /// ](https://cloud.tencent.com/document/product/1552/103411) 。
        /// </summary>
        /// <param name="req"><see cref="ModifyApplicationProxyRequest"/></param>
        /// <returns><see cref="ModifyApplicationProxyResponse"/></returns>
        public ModifyApplicationProxyResponse ModifyApplicationProxySync(ModifyApplicationProxyRequest req)
        {
            return InternalRequestAsync<ModifyApplicationProxyResponse>(req, "ModifyApplicationProxy")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口为旧版，如需调用请尽快迁移至新版，详情请参考 [修改四层代理转发规则
        /// ](https://cloud.tencent.com/document/product/1552/103410) 。
        /// </summary>
        /// <param name="req"><see cref="ModifyApplicationProxyRuleRequest"/></param>
        /// <returns><see cref="ModifyApplicationProxyRuleResponse"/></returns>
        public Task<ModifyApplicationProxyRuleResponse> ModifyApplicationProxyRule(ModifyApplicationProxyRuleRequest req)
        {
            return InternalRequestAsync<ModifyApplicationProxyRuleResponse>(req, "ModifyApplicationProxyRule");
        }

        /// <summary>
        /// 本接口为旧版，如需调用请尽快迁移至新版，详情请参考 [修改四层代理转发规则
        /// ](https://cloud.tencent.com/document/product/1552/103410) 。
        /// </summary>
        /// <param name="req"><see cref="ModifyApplicationProxyRuleRequest"/></param>
        /// <returns><see cref="ModifyApplicationProxyRuleResponse"/></returns>
        public ModifyApplicationProxyRuleResponse ModifyApplicationProxyRuleSync(ModifyApplicationProxyRuleRequest req)
        {
            return InternalRequestAsync<ModifyApplicationProxyRuleResponse>(req, "ModifyApplicationProxyRule")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口为旧版，如需调用请尽快迁移至新版，详情请参考 [修改四层代理转发规则状态
        /// ](https://cloud.tencent.com/document/product/1552/103409) 。
        /// </summary>
        /// <param name="req"><see cref="ModifyApplicationProxyRuleStatusRequest"/></param>
        /// <returns><see cref="ModifyApplicationProxyRuleStatusResponse"/></returns>
        public Task<ModifyApplicationProxyRuleStatusResponse> ModifyApplicationProxyRuleStatus(ModifyApplicationProxyRuleStatusRequest req)
        {
            return InternalRequestAsync<ModifyApplicationProxyRuleStatusResponse>(req, "ModifyApplicationProxyRuleStatus");
        }

        /// <summary>
        /// 本接口为旧版，如需调用请尽快迁移至新版，详情请参考 [修改四层代理转发规则状态
        /// ](https://cloud.tencent.com/document/product/1552/103409) 。
        /// </summary>
        /// <param name="req"><see cref="ModifyApplicationProxyRuleStatusRequest"/></param>
        /// <returns><see cref="ModifyApplicationProxyRuleStatusResponse"/></returns>
        public ModifyApplicationProxyRuleStatusResponse ModifyApplicationProxyRuleStatusSync(ModifyApplicationProxyRuleStatusRequest req)
        {
            return InternalRequestAsync<ModifyApplicationProxyRuleStatusResponse>(req, "ModifyApplicationProxyRuleStatus")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口为旧版，如需调用请尽快迁移至新版，详情请参考 [修改四层代理实例状态](https://cloud.tencent.com/document/product/1552/103408) 。
        /// </summary>
        /// <param name="req"><see cref="ModifyApplicationProxyStatusRequest"/></param>
        /// <returns><see cref="ModifyApplicationProxyStatusResponse"/></returns>
        public Task<ModifyApplicationProxyStatusResponse> ModifyApplicationProxyStatus(ModifyApplicationProxyStatusRequest req)
        {
            return InternalRequestAsync<ModifyApplicationProxyStatusResponse>(req, "ModifyApplicationProxyStatus");
        }

        /// <summary>
        /// 本接口为旧版，如需调用请尽快迁移至新版，详情请参考 [修改四层代理实例状态](https://cloud.tencent.com/document/product/1552/103408) 。
        /// </summary>
        /// <param name="req"><see cref="ModifyApplicationProxyStatusRequest"/></param>
        /// <returns><see cref="ModifyApplicationProxyStatusResponse"/></returns>
        public ModifyApplicationProxyStatusResponse ModifyApplicationProxyStatusSync(ModifyApplicationProxyStatusRequest req)
        {
            return InternalRequestAsync<ModifyApplicationProxyStatusResponse>(req, "ModifyApplicationProxyStatus")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改内容标识符，仅支持修改描述。该功能仅白名单开放。
        /// </summary>
        /// <param name="req"><see cref="ModifyContentIdentifierRequest"/></param>
        /// <returns><see cref="ModifyContentIdentifierResponse"/></returns>
        public Task<ModifyContentIdentifierResponse> ModifyContentIdentifier(ModifyContentIdentifierRequest req)
        {
            return InternalRequestAsync<ModifyContentIdentifierResponse>(req, "ModifyContentIdentifier");
        }

        /// <summary>
        /// 修改内容标识符，仅支持修改描述。该功能仅白名单开放。
        /// </summary>
        /// <param name="req"><see cref="ModifyContentIdentifierRequest"/></param>
        /// <returns><see cref="ModifyContentIdentifierResponse"/></returns>
        public ModifyContentIdentifierResponse ModifyContentIdentifierSync(ModifyContentIdentifierRequest req)
        {
            return InternalRequestAsync<ModifyContentIdentifierResponse>(req, "ModifyContentIdentifier")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改自定义响应页面。
        /// </summary>
        /// <param name="req"><see cref="ModifyCustomErrorPageRequest"/></param>
        /// <returns><see cref="ModifyCustomErrorPageResponse"/></returns>
        public Task<ModifyCustomErrorPageResponse> ModifyCustomErrorPage(ModifyCustomErrorPageRequest req)
        {
            return InternalRequestAsync<ModifyCustomErrorPageResponse>(req, "ModifyCustomErrorPage");
        }

        /// <summary>
        /// 修改自定义响应页面。
        /// </summary>
        /// <param name="req"><see cref="ModifyCustomErrorPageRequest"/></param>
        /// <returns><see cref="ModifyCustomErrorPageResponse"/></returns>
        public ModifyCustomErrorPageResponse ModifyCustomErrorPageSync(ModifyCustomErrorPageRequest req)
        {
            return InternalRequestAsync<ModifyCustomErrorPageResponse>(req, "ModifyCustomErrorPage")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改自定义组内容。GroupType 创建后不可修改，修改组内条目时，可通过 GroupItemOperation 指定替换、追加或移除操作。
        /// </summary>
        /// <param name="req"><see cref="ModifyCustomGroupRequest"/></param>
        /// <returns><see cref="ModifyCustomGroupResponse"/></returns>
        public Task<ModifyCustomGroupResponse> ModifyCustomGroup(ModifyCustomGroupRequest req)
        {
            return InternalRequestAsync<ModifyCustomGroupResponse>(req, "ModifyCustomGroup");
        }

        /// <summary>
        /// 修改自定义组内容。GroupType 创建后不可修改，修改组内条目时，可通过 GroupItemOperation 指定替换、追加或移除操作。
        /// </summary>
        /// <param name="req"><see cref="ModifyCustomGroupRequest"/></param>
        /// <returns><see cref="ModifyCustomGroupResponse"/></returns>
        public ModifyCustomGroupResponse ModifyCustomGroupSync(ModifyCustomGroupRequest req)
        {
            return InternalRequestAsync<ModifyCustomGroupResponse>(req, "ModifyCustomGroup")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改站点的独立 DDoS 防护。
        /// </summary>
        /// <param name="req"><see cref="ModifyDDoSProtectionRequest"/></param>
        /// <returns><see cref="ModifyDDoSProtectionResponse"/></returns>
        public Task<ModifyDDoSProtectionResponse> ModifyDDoSProtection(ModifyDDoSProtectionRequest req)
        {
            return InternalRequestAsync<ModifyDDoSProtectionResponse>(req, "ModifyDDoSProtection");
        }

        /// <summary>
        /// 修改站点的独立 DDoS 防护。
        /// </summary>
        /// <param name="req"><see cref="ModifyDDoSProtectionRequest"/></param>
        /// <returns><see cref="ModifyDDoSProtectionResponse"/></returns>
        public ModifyDDoSProtectionResponse ModifyDDoSProtectionSync(ModifyDDoSProtectionRequest req)
        {
            return InternalRequestAsync<ModifyDDoSProtectionResponse>(req, "ModifyDDoSProtection")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 您可以通过本接口批量修改 DNS 记录。
        /// </summary>
        /// <param name="req"><see cref="ModifyDnsRecordsRequest"/></param>
        /// <returns><see cref="ModifyDnsRecordsResponse"/></returns>
        public Task<ModifyDnsRecordsResponse> ModifyDnsRecords(ModifyDnsRecordsRequest req)
        {
            return InternalRequestAsync<ModifyDnsRecordsResponse>(req, "ModifyDnsRecords");
        }

        /// <summary>
        /// 您可以通过本接口批量修改 DNS 记录。
        /// </summary>
        /// <param name="req"><see cref="ModifyDnsRecordsRequest"/></param>
        /// <returns><see cref="ModifyDnsRecordsResponse"/></returns>
        public ModifyDnsRecordsResponse ModifyDnsRecordsSync(ModifyDnsRecordsRequest req)
        {
            return InternalRequestAsync<ModifyDnsRecordsResponse>(req, "ModifyDnsRecords")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 您可以通过本接口批量修改 DNS 记录的状态，批量对记录进行开启和停用。
        /// </summary>
        /// <param name="req"><see cref="ModifyDnsRecordsStatusRequest"/></param>
        /// <returns><see cref="ModifyDnsRecordsStatusResponse"/></returns>
        public Task<ModifyDnsRecordsStatusResponse> ModifyDnsRecordsStatus(ModifyDnsRecordsStatusRequest req)
        {
            return InternalRequestAsync<ModifyDnsRecordsStatusResponse>(req, "ModifyDnsRecordsStatus");
        }

        /// <summary>
        /// 您可以通过本接口批量修改 DNS 记录的状态，批量对记录进行开启和停用。
        /// </summary>
        /// <param name="req"><see cref="ModifyDnsRecordsStatusRequest"/></param>
        /// <returns><see cref="ModifyDnsRecordsStatusResponse"/></returns>
        public ModifyDnsRecordsStatusResponse ModifyDnsRecordsStatusSync(ModifyDnsRecordsStatusRequest req)
        {
            return InternalRequestAsync<ModifyDnsRecordsStatusResponse>(req, "ModifyDnsRecordsStatus")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口用于修改指定 KV 命名空间的属性信息，当前支持修改命名空间描述。
        /// </summary>
        /// <param name="req"><see cref="ModifyEdgeKVNamespaceRequest"/></param>
        /// <returns><see cref="ModifyEdgeKVNamespaceResponse"/></returns>
        public Task<ModifyEdgeKVNamespaceResponse> ModifyEdgeKVNamespace(ModifyEdgeKVNamespaceRequest req)
        {
            return InternalRequestAsync<ModifyEdgeKVNamespaceResponse>(req, "ModifyEdgeKVNamespace");
        }

        /// <summary>
        /// 本接口用于修改指定 KV 命名空间的属性信息，当前支持修改命名空间描述。
        /// </summary>
        /// <param name="req"><see cref="ModifyEdgeKVNamespaceRequest"/></param>
        /// <returns><see cref="ModifyEdgeKVNamespaceResponse"/></returns>
        public ModifyEdgeKVNamespaceResponse ModifyEdgeKVNamespaceSync(ModifyEdgeKVNamespaceRequest req)
        {
            return InternalRequestAsync<ModifyEdgeKVNamespaceResponse>(req, "ModifyEdgeKVNamespace")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改边缘函数，支持修改函数的内容及描述信息，修改且重新部署后，函数立刻生效。
        /// </summary>
        /// <param name="req"><see cref="ModifyFunctionRequest"/></param>
        /// <returns><see cref="ModifyFunctionResponse"/></returns>
        public Task<ModifyFunctionResponse> ModifyFunction(ModifyFunctionRequest req)
        {
            return InternalRequestAsync<ModifyFunctionResponse>(req, "ModifyFunction");
        }

        /// <summary>
        /// 修改边缘函数，支持修改函数的内容及描述信息，修改且重新部署后，函数立刻生效。
        /// </summary>
        /// <param name="req"><see cref="ModifyFunctionRequest"/></param>
        /// <returns><see cref="ModifyFunctionResponse"/></returns>
        public ModifyFunctionResponse ModifyFunctionSync(ModifyFunctionRequest req)
        {
            return InternalRequestAsync<ModifyFunctionResponse>(req, "ModifyFunction")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改边缘函数与组件的绑定关系，支持绑定（bind）、覆盖绑定（bind-override）、解绑（unbind）和重置绑定（rebind）四种操作模式。通过指定操作类型和组件列表，可实现对函数组件绑定关系的管理。
        /// </summary>
        /// <param name="req"><see cref="ModifyFunctionComponentBindingsRequest"/></param>
        /// <returns><see cref="ModifyFunctionComponentBindingsResponse"/></returns>
        public Task<ModifyFunctionComponentBindingsResponse> ModifyFunctionComponentBindings(ModifyFunctionComponentBindingsRequest req)
        {
            return InternalRequestAsync<ModifyFunctionComponentBindingsResponse>(req, "ModifyFunctionComponentBindings");
        }

        /// <summary>
        /// 修改边缘函数与组件的绑定关系，支持绑定（bind）、覆盖绑定（bind-override）、解绑（unbind）和重置绑定（rebind）四种操作模式。通过指定操作类型和组件列表，可实现对函数组件绑定关系的管理。
        /// </summary>
        /// <param name="req"><see cref="ModifyFunctionComponentBindingsRequest"/></param>
        /// <returns><see cref="ModifyFunctionComponentBindingsResponse"/></returns>
        public ModifyFunctionComponentBindingsResponse ModifyFunctionComponentBindingsSync(ModifyFunctionComponentBindingsRequest req)
        {
            return InternalRequestAsync<ModifyFunctionComponentBindingsResponse>(req, "ModifyFunctionComponentBindings")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口用于修改指定边缘函数副本的内容和描述。
        /// </summary>
        /// <param name="req"><see cref="ModifyFunctionReplicaRequest"/></param>
        /// <returns><see cref="ModifyFunctionReplicaResponse"/></returns>
        public Task<ModifyFunctionReplicaResponse> ModifyFunctionReplica(ModifyFunctionReplicaRequest req)
        {
            return InternalRequestAsync<ModifyFunctionReplicaResponse>(req, "ModifyFunctionReplica");
        }

        /// <summary>
        /// 本接口用于修改指定边缘函数副本的内容和描述。
        /// </summary>
        /// <param name="req"><see cref="ModifyFunctionReplicaRequest"/></param>
        /// <returns><see cref="ModifyFunctionReplicaResponse"/></returns>
        public ModifyFunctionReplicaResponse ModifyFunctionReplicaSync(ModifyFunctionReplicaRequest req)
        {
            return InternalRequestAsync<ModifyFunctionReplicaResponse>(req, "ModifyFunctionReplica")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改边缘函数触发规则，支持修改规则条件、执行函数以及描述信息。您可以先通过 DescribeFunctionRules 接口来获取需要修改的规则的 RuleId，然后传入修改后的规则内容，原规则内容会被覆盖式更新。
        /// </summary>
        /// <param name="req"><see cref="ModifyFunctionRuleRequest"/></param>
        /// <returns><see cref="ModifyFunctionRuleResponse"/></returns>
        public Task<ModifyFunctionRuleResponse> ModifyFunctionRule(ModifyFunctionRuleRequest req)
        {
            return InternalRequestAsync<ModifyFunctionRuleResponse>(req, "ModifyFunctionRule");
        }

        /// <summary>
        /// 修改边缘函数触发规则，支持修改规则条件、执行函数以及描述信息。您可以先通过 DescribeFunctionRules 接口来获取需要修改的规则的 RuleId，然后传入修改后的规则内容，原规则内容会被覆盖式更新。
        /// </summary>
        /// <param name="req"><see cref="ModifyFunctionRuleRequest"/></param>
        /// <returns><see cref="ModifyFunctionRuleResponse"/></returns>
        public ModifyFunctionRuleResponse ModifyFunctionRuleSync(ModifyFunctionRuleRequest req)
        {
            return InternalRequestAsync<ModifyFunctionRuleResponse>(req, "ModifyFunctionRule")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改边缘函数触发规则的优先级。
        /// </summary>
        /// <param name="req"><see cref="ModifyFunctionRulePriorityRequest"/></param>
        /// <returns><see cref="ModifyFunctionRulePriorityResponse"/></returns>
        public Task<ModifyFunctionRulePriorityResponse> ModifyFunctionRulePriority(ModifyFunctionRulePriorityRequest req)
        {
            return InternalRequestAsync<ModifyFunctionRulePriorityResponse>(req, "ModifyFunctionRulePriority");
        }

        /// <summary>
        /// 修改边缘函数触发规则的优先级。
        /// </summary>
        /// <param name="req"><see cref="ModifyFunctionRulePriorityRequest"/></param>
        /// <returns><see cref="ModifyFunctionRulePriorityResponse"/></returns>
        public ModifyFunctionRulePriorityResponse ModifyFunctionRulePrioritySync(ModifyFunctionRulePriorityRequest req)
        {
            return InternalRequestAsync<ModifyFunctionRulePriorityResponse>(req, "ModifyFunctionRulePriority")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 完成域名创建之后，您可以为域名配置自有证书，也可以使用 EdgeOne 为您提供的 [免费证书](https://cloud.tencent.com/document/product/1552/90437)。
        /// 如果您需要配置自有证书，请先将证书上传至 [SSL证书控制台](https://console.cloud.tencent.com/certoverview)，然后在本接口中传入对应的证书 ID。详情参考 [部署自有证书至 EdgeOne 域名
        /// ](https://cloud.tencent.com/document/product/1552/88874)。
        /// </summary>
        /// <param name="req"><see cref="ModifyHostsCertificateRequest"/></param>
        /// <returns><see cref="ModifyHostsCertificateResponse"/></returns>
        public Task<ModifyHostsCertificateResponse> ModifyHostsCertificate(ModifyHostsCertificateRequest req)
        {
            return InternalRequestAsync<ModifyHostsCertificateResponse>(req, "ModifyHostsCertificate");
        }

        /// <summary>
        /// 完成域名创建之后，您可以为域名配置自有证书，也可以使用 EdgeOne 为您提供的 [免费证书](https://cloud.tencent.com/document/product/1552/90437)。
        /// 如果您需要配置自有证书，请先将证书上传至 [SSL证书控制台](https://console.cloud.tencent.com/certoverview)，然后在本接口中传入对应的证书 ID。详情参考 [部署自有证书至 EdgeOne 域名
        /// ](https://cloud.tencent.com/document/product/1552/88874)。
        /// </summary>
        /// <param name="req"><see cref="ModifyHostsCertificateRequest"/></param>
        /// <returns><see cref="ModifyHostsCertificateResponse"/></returns>
        public ModifyHostsCertificateResponse ModifyHostsCertificateSync(ModifyHostsCertificateRequest req)
        {
            return InternalRequestAsync<ModifyHostsCertificateResponse>(req, "ModifyHostsCertificate")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改推理服务，支持更新监听端口、请求路径、容器镜像、资源配置和描述信息，仅传入的参数会被修改，未传入的参数保持不变。
        /// </summary>
        /// <param name="req"><see cref="ModifyInferenceServiceRequest"/></param>
        /// <returns><see cref="ModifyInferenceServiceResponse"/></returns>
        public Task<ModifyInferenceServiceResponse> ModifyInferenceService(ModifyInferenceServiceRequest req)
        {
            return InternalRequestAsync<ModifyInferenceServiceResponse>(req, "ModifyInferenceService");
        }

        /// <summary>
        /// 修改推理服务，支持更新监听端口、请求路径、容器镜像、资源配置和描述信息，仅传入的参数会被修改，未传入的参数保持不变。
        /// </summary>
        /// <param name="req"><see cref="ModifyInferenceServiceRequest"/></param>
        /// <returns><see cref="ModifyInferenceServiceResponse"/></returns>
        public ModifyInferenceServiceResponse ModifyInferenceServiceSync(ModifyInferenceServiceRequest req)
        {
            return InternalRequestAsync<ModifyInferenceServiceResponse>(req, "ModifyInferenceService")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 用于修改四层代理实例的配置。
        /// </summary>
        /// <param name="req"><see cref="ModifyL4ProxyRequest"/></param>
        /// <returns><see cref="ModifyL4ProxyResponse"/></returns>
        public Task<ModifyL4ProxyResponse> ModifyL4Proxy(ModifyL4ProxyRequest req)
        {
            return InternalRequestAsync<ModifyL4ProxyResponse>(req, "ModifyL4Proxy");
        }

        /// <summary>
        /// 用于修改四层代理实例的配置。
        /// </summary>
        /// <param name="req"><see cref="ModifyL4ProxyRequest"/></param>
        /// <returns><see cref="ModifyL4ProxyResponse"/></returns>
        public ModifyL4ProxyResponse ModifyL4ProxySync(ModifyL4ProxyRequest req)
        {
            return InternalRequestAsync<ModifyL4ProxyResponse>(req, "ModifyL4Proxy")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 用于修改四层代理转发规则，支持单条或者批量修改。
        /// </summary>
        /// <param name="req"><see cref="ModifyL4ProxyRulesRequest"/></param>
        /// <returns><see cref="ModifyL4ProxyRulesResponse"/></returns>
        public Task<ModifyL4ProxyRulesResponse> ModifyL4ProxyRules(ModifyL4ProxyRulesRequest req)
        {
            return InternalRequestAsync<ModifyL4ProxyRulesResponse>(req, "ModifyL4ProxyRules");
        }

        /// <summary>
        /// 用于修改四层代理转发规则，支持单条或者批量修改。
        /// </summary>
        /// <param name="req"><see cref="ModifyL4ProxyRulesRequest"/></param>
        /// <returns><see cref="ModifyL4ProxyRulesResponse"/></returns>
        public ModifyL4ProxyRulesResponse ModifyL4ProxyRulesSync(ModifyL4ProxyRulesRequest req)
        {
            return InternalRequestAsync<ModifyL4ProxyRulesResponse>(req, "ModifyL4ProxyRules")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 用于启用/停用四层代理转发规则状态，支持单条或者批量操作。
        /// </summary>
        /// <param name="req"><see cref="ModifyL4ProxyRulesStatusRequest"/></param>
        /// <returns><see cref="ModifyL4ProxyRulesStatusResponse"/></returns>
        public Task<ModifyL4ProxyRulesStatusResponse> ModifyL4ProxyRulesStatus(ModifyL4ProxyRulesStatusRequest req)
        {
            return InternalRequestAsync<ModifyL4ProxyRulesStatusResponse>(req, "ModifyL4ProxyRulesStatus");
        }

        /// <summary>
        /// 用于启用/停用四层代理转发规则状态，支持单条或者批量操作。
        /// </summary>
        /// <param name="req"><see cref="ModifyL4ProxyRulesStatusRequest"/></param>
        /// <returns><see cref="ModifyL4ProxyRulesStatusResponse"/></returns>
        public ModifyL4ProxyRulesStatusResponse ModifyL4ProxyRulesStatusSync(ModifyL4ProxyRulesStatusRequest req)
        {
            return InternalRequestAsync<ModifyL4ProxyRulesStatusResponse>(req, "ModifyL4ProxyRulesStatus")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 用于启用/停用四层代理实例。
        /// </summary>
        /// <param name="req"><see cref="ModifyL4ProxyStatusRequest"/></param>
        /// <returns><see cref="ModifyL4ProxyStatusResponse"/></returns>
        public Task<ModifyL4ProxyStatusResponse> ModifyL4ProxyStatus(ModifyL4ProxyStatusRequest req)
        {
            return InternalRequestAsync<ModifyL4ProxyStatusResponse>(req, "ModifyL4ProxyStatus");
        }

        /// <summary>
        /// 用于启用/停用四层代理实例。
        /// </summary>
        /// <param name="req"><see cref="ModifyL4ProxyStatusRequest"/></param>
        /// <returns><see cref="ModifyL4ProxyStatusResponse"/></returns>
        public ModifyL4ProxyStatusResponse ModifyL4ProxyStatusSync(ModifyL4ProxyStatusRequest req)
        {
            return InternalRequestAsync<ModifyL4ProxyStatusResponse>(req, "ModifyL4ProxyStatus")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口用于修改[规则引擎](https://cloud.tencent.com/document/product/1552/70901)中的规则，单次仅支持修改单条规则。
        /// </summary>
        /// <param name="req"><see cref="ModifyL7AccRuleRequest"/></param>
        /// <returns><see cref="ModifyL7AccRuleResponse"/></returns>
        public Task<ModifyL7AccRuleResponse> ModifyL7AccRule(ModifyL7AccRuleRequest req)
        {
            return InternalRequestAsync<ModifyL7AccRuleResponse>(req, "ModifyL7AccRule");
        }

        /// <summary>
        /// 本接口用于修改[规则引擎](https://cloud.tencent.com/document/product/1552/70901)中的规则，单次仅支持修改单条规则。
        /// </summary>
        /// <param name="req"><see cref="ModifyL7AccRuleRequest"/></param>
        /// <returns><see cref="ModifyL7AccRuleResponse"/></returns>
        public ModifyL7AccRuleResponse ModifyL7AccRuleSync(ModifyL7AccRuleRequest req)
        {
            return InternalRequestAsync<ModifyL7AccRuleResponse>(req, "ModifyL7AccRule")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口用于修改[规则引擎](https://cloud.tencent.com/document/product/1552/70901)中规则列表的优先级，本接口需要传入站点 ID 下完整的规则 ID 列表，规则 ID 列表可以通过[查询七层加速规则](https://cloud.tencent.com/document/product/1552/115820)接口获取，最终优先级顺序将调整成规则 ID 列表的顺序，从前往后执行。
        /// </summary>
        /// <param name="req"><see cref="ModifyL7AccRulePriorityRequest"/></param>
        /// <returns><see cref="ModifyL7AccRulePriorityResponse"/></returns>
        public Task<ModifyL7AccRulePriorityResponse> ModifyL7AccRulePriority(ModifyL7AccRulePriorityRequest req)
        {
            return InternalRequestAsync<ModifyL7AccRulePriorityResponse>(req, "ModifyL7AccRulePriority");
        }

        /// <summary>
        /// 本接口用于修改[规则引擎](https://cloud.tencent.com/document/product/1552/70901)中规则列表的优先级，本接口需要传入站点 ID 下完整的规则 ID 列表，规则 ID 列表可以通过[查询七层加速规则](https://cloud.tencent.com/document/product/1552/115820)接口获取，最终优先级顺序将调整成规则 ID 列表的顺序，从前往后执行。
        /// </summary>
        /// <param name="req"><see cref="ModifyL7AccRulePriorityRequest"/></param>
        /// <returns><see cref="ModifyL7AccRulePriorityResponse"/></returns>
        public ModifyL7AccRulePriorityResponse ModifyL7AccRulePrioritySync(ModifyL7AccRulePriorityRequest req)
        {
            return InternalRequestAsync<ModifyL7AccRulePriorityResponse>(req, "ModifyL7AccRulePriority")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口用于修改[站点加速](https://cloud.tencent.com/document/product/1552/96193)全局配置。
        /// </summary>
        /// <param name="req"><see cref="ModifyL7AccSettingRequest"/></param>
        /// <returns><see cref="ModifyL7AccSettingResponse"/></returns>
        public Task<ModifyL7AccSettingResponse> ModifyL7AccSetting(ModifyL7AccSettingRequest req)
        {
            return InternalRequestAsync<ModifyL7AccSettingResponse>(req, "ModifyL7AccSetting");
        }

        /// <summary>
        /// 本接口用于修改[站点加速](https://cloud.tencent.com/document/product/1552/96193)全局配置。
        /// </summary>
        /// <param name="req"><see cref="ModifyL7AccSettingRequest"/></param>
        /// <returns><see cref="ModifyL7AccSettingResponse"/></returns>
        public ModifyL7AccSettingResponse ModifyL7AccSettingSync(ModifyL7AccSettingRequest req)
        {
            return InternalRequestAsync<ModifyL7AccSettingResponse>(req, "ModifyL7AccSetting")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改负载均衡实例配置。负载均衡功能内测中，如您需要使用请 [联系我们](https://cloud.tencent.com/online-service)。
        /// </summary>
        /// <param name="req"><see cref="ModifyLoadBalancerRequest"/></param>
        /// <returns><see cref="ModifyLoadBalancerResponse"/></returns>
        public Task<ModifyLoadBalancerResponse> ModifyLoadBalancer(ModifyLoadBalancerRequest req)
        {
            return InternalRequestAsync<ModifyLoadBalancerResponse>(req, "ModifyLoadBalancer");
        }

        /// <summary>
        /// 修改负载均衡实例配置。负载均衡功能内测中，如您需要使用请 [联系我们](https://cloud.tencent.com/online-service)。
        /// </summary>
        /// <param name="req"><see cref="ModifyLoadBalancerRequest"/></param>
        /// <returns><see cref="ModifyLoadBalancerResponse"/></returns>
        public ModifyLoadBalancerResponse ModifyLoadBalancerSync(ModifyLoadBalancerRequest req)
        {
            return InternalRequestAsync<ModifyLoadBalancerResponse>(req, "ModifyLoadBalancer")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 通过本接口修改日志库。
        /// 根据站点ID （ZoneId）和日志库 ID（LogStoreId）可指定修改对应日志库的配置，待修改的日志库 ID 可通过 `DescribeLogStores` 接口进行查询。
        /// 当前可支持修改日志库内日志留存时长（RetentionDays）。
        /// </summary>
        /// <param name="req"><see cref="ModifyLogStoreRequest"/></param>
        /// <returns><see cref="ModifyLogStoreResponse"/></returns>
        public Task<ModifyLogStoreResponse> ModifyLogStore(ModifyLogStoreRequest req)
        {
            return InternalRequestAsync<ModifyLogStoreResponse>(req, "ModifyLogStore");
        }

        /// <summary>
        /// 通过本接口修改日志库。
        /// 根据站点ID （ZoneId）和日志库 ID（LogStoreId）可指定修改对应日志库的配置，待修改的日志库 ID 可通过 `DescribeLogStores` 接口进行查询。
        /// 当前可支持修改日志库内日志留存时长（RetentionDays）。
        /// </summary>
        /// <param name="req"><see cref="ModifyLogStoreRequest"/></param>
        /// <returns><see cref="ModifyLogStoreResponse"/></returns>
        public ModifyLogStoreResponse ModifyLogStoreSync(ModifyLogStoreRequest req)
        {
            return InternalRequestAsync<ModifyLogStoreResponse>(req, "ModifyLogStore")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 通过本接口修改多通道安全加速网关信息，如名称、网关 ID、IP、端口等。
        /// </summary>
        /// <param name="req"><see cref="ModifyMultiPathGatewayRequest"/></param>
        /// <returns><see cref="ModifyMultiPathGatewayResponse"/></returns>
        public Task<ModifyMultiPathGatewayResponse> ModifyMultiPathGateway(ModifyMultiPathGatewayRequest req)
        {
            return InternalRequestAsync<ModifyMultiPathGatewayResponse>(req, "ModifyMultiPathGateway");
        }

        /// <summary>
        /// 通过本接口修改多通道安全加速网关信息，如名称、网关 ID、IP、端口等。
        /// </summary>
        /// <param name="req"><see cref="ModifyMultiPathGatewayRequest"/></param>
        /// <returns><see cref="ModifyMultiPathGatewayResponse"/></returns>
        public ModifyMultiPathGatewayResponse ModifyMultiPathGatewaySync(ModifyMultiPathGatewayRequest req)
        {
            return InternalRequestAsync<ModifyMultiPathGatewayResponse>(req, "ModifyMultiPathGateway")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 通过本接口修改接入多通道安全加速网关的线路，包括 EdgeOne 四层代理线路、自定义线路。
        /// </summary>
        /// <param name="req"><see cref="ModifyMultiPathGatewayLineRequest"/></param>
        /// <returns><see cref="ModifyMultiPathGatewayLineResponse"/></returns>
        public Task<ModifyMultiPathGatewayLineResponse> ModifyMultiPathGatewayLine(ModifyMultiPathGatewayLineRequest req)
        {
            return InternalRequestAsync<ModifyMultiPathGatewayLineResponse>(req, "ModifyMultiPathGatewayLine");
        }

        /// <summary>
        /// 通过本接口修改接入多通道安全加速网关的线路，包括 EdgeOne 四层代理线路、自定义线路。
        /// </summary>
        /// <param name="req"><see cref="ModifyMultiPathGatewayLineRequest"/></param>
        /// <returns><see cref="ModifyMultiPathGatewayLineResponse"/></returns>
        public ModifyMultiPathGatewayLineResponse ModifyMultiPathGatewayLineSync(ModifyMultiPathGatewayLineRequest req)
        {
            return InternalRequestAsync<ModifyMultiPathGatewayLineResponse>(req, "ModifyMultiPathGatewayLine")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 通过本接口修改接入多通道安全加速网关的密钥，客户基于接入密钥签名接入多通道安全加速网关，修改后原密钥失效。
        /// </summary>
        /// <param name="req"><see cref="ModifyMultiPathGatewaySecretKeyRequest"/></param>
        /// <returns><see cref="ModifyMultiPathGatewaySecretKeyResponse"/></returns>
        public Task<ModifyMultiPathGatewaySecretKeyResponse> ModifyMultiPathGatewaySecretKey(ModifyMultiPathGatewaySecretKeyRequest req)
        {
            return InternalRequestAsync<ModifyMultiPathGatewaySecretKeyResponse>(req, "ModifyMultiPathGatewaySecretKey");
        }

        /// <summary>
        /// 通过本接口修改接入多通道安全加速网关的密钥，客户基于接入密钥签名接入多通道安全加速网关，修改后原密钥失效。
        /// </summary>
        /// <param name="req"><see cref="ModifyMultiPathGatewaySecretKeyRequest"/></param>
        /// <returns><see cref="ModifyMultiPathGatewaySecretKeyResponse"/></returns>
        public ModifyMultiPathGatewaySecretKeyResponse ModifyMultiPathGatewaySecretKeySync(ModifyMultiPathGatewaySecretKeyRequest req)
        {
            return InternalRequestAsync<ModifyMultiPathGatewaySecretKeyResponse>(req, "ModifyMultiPathGatewaySecretKey")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 更新多通道安全网关状态。
        /// </summary>
        /// <param name="req"><see cref="ModifyMultiPathGatewayStatusRequest"/></param>
        /// <returns><see cref="ModifyMultiPathGatewayStatusResponse"/></returns>
        public Task<ModifyMultiPathGatewayStatusResponse> ModifyMultiPathGatewayStatus(ModifyMultiPathGatewayStatusRequest req)
        {
            return InternalRequestAsync<ModifyMultiPathGatewayStatusResponse>(req, "ModifyMultiPathGatewayStatus");
        }

        /// <summary>
        /// 更新多通道安全网关状态。
        /// </summary>
        /// <param name="req"><see cref="ModifyMultiPathGatewayStatusRequest"/></param>
        /// <returns><see cref="ModifyMultiPathGatewayStatusResponse"/></returns>
        public ModifyMultiPathGatewayStatusResponse ModifyMultiPathGatewayStatusSync(ModifyMultiPathGatewayStatusRequest req)
        {
            return InternalRequestAsync<ModifyMultiPathGatewayStatusResponse>(req, "ModifyMultiPathGatewayStatus")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口用于修改站点的源站防护配置，支持以下操作：<li>**资源增删**：对七层加速域名/四层代理实例启用/关闭特定回源 IP 网段回源，适用于 **指定加入防护模式** 下的资源调整，未指定的资源不会发生变化；</li><li>**模式切换**：调整七层加速域名/四层代理实例的源站防护模式。切换为 all 后，会实时的将站点下的加速域名列表或四层代理实例自动加入到源站防护列表中，且后续的资源发生变化时也会自动进行调整，无需人工干预；切换为 specific 后，仅变更模式，已纳入防护的资源保持不变；</li><li>**网段版本切换**：对于开白的客户，支持切换到其他可用的源站防护 IP 网段版本，例如精简版，可以减少回源 IP 网段。</li>
        /// 
        /// 指定加入防护模式使用说明：
        /// <li>单次支持提交的七层加速域名的数量最大为 200，四层代理实例的数量最大为 100，支持七层加速域名/四层代理实例混合提交，总实例个数最大为 200;</li>
        /// <li>当需要变更超过 200 个资源时，请通过本接口分批提交。例如：需要加入 500 个七层加速域名，先通过本接口提交 200 个域名，再分两次提交剩余的 300 个域名，每次不超过 200 个。</li>
        /// </summary>
        /// <param name="req"><see cref="ModifyOriginACLRequest"/></param>
        /// <returns><see cref="ModifyOriginACLResponse"/></returns>
        public Task<ModifyOriginACLResponse> ModifyOriginACL(ModifyOriginACLRequest req)
        {
            return InternalRequestAsync<ModifyOriginACLResponse>(req, "ModifyOriginACL");
        }

        /// <summary>
        /// 本接口用于修改站点的源站防护配置，支持以下操作：<li>**资源增删**：对七层加速域名/四层代理实例启用/关闭特定回源 IP 网段回源，适用于 **指定加入防护模式** 下的资源调整，未指定的资源不会发生变化；</li><li>**模式切换**：调整七层加速域名/四层代理实例的源站防护模式。切换为 all 后，会实时的将站点下的加速域名列表或四层代理实例自动加入到源站防护列表中，且后续的资源发生变化时也会自动进行调整，无需人工干预；切换为 specific 后，仅变更模式，已纳入防护的资源保持不变；</li><li>**网段版本切换**：对于开白的客户，支持切换到其他可用的源站防护 IP 网段版本，例如精简版，可以减少回源 IP 网段。</li>
        /// 
        /// 指定加入防护模式使用说明：
        /// <li>单次支持提交的七层加速域名的数量最大为 200，四层代理实例的数量最大为 100，支持七层加速域名/四层代理实例混合提交，总实例个数最大为 200;</li>
        /// <li>当需要变更超过 200 个资源时，请通过本接口分批提交。例如：需要加入 500 个七层加速域名，先通过本接口提交 200 个域名，再分两次提交剩余的 300 个域名，每次不超过 200 个。</li>
        /// </summary>
        /// <param name="req"><see cref="ModifyOriginACLRequest"/></param>
        /// <returns><see cref="ModifyOriginACLResponse"/></returns>
        public ModifyOriginACLResponse ModifyOriginACLSync(ModifyOriginACLRequest req)
        {
            return InternalRequestAsync<ModifyOriginACLResponse>(req, "ModifyOriginACL")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改源站组配置，新提交的源站记录将会覆盖原有源站组中的源站记录。
        /// </summary>
        /// <param name="req"><see cref="ModifyOriginGroupRequest"/></param>
        /// <returns><see cref="ModifyOriginGroupResponse"/></returns>
        public Task<ModifyOriginGroupResponse> ModifyOriginGroup(ModifyOriginGroupRequest req)
        {
            return InternalRequestAsync<ModifyOriginGroupResponse>(req, "ModifyOriginGroup");
        }

        /// <summary>
        /// 修改源站组配置，新提交的源站记录将会覆盖原有源站组中的源站记录。
        /// </summary>
        /// <param name="req"><see cref="ModifyOriginGroupRequest"/></param>
        /// <returns><see cref="ModifyOriginGroupResponse"/></returns>
        public ModifyOriginGroupResponse ModifyOriginGroupSync(ModifyOriginGroupRequest req)
        {
            return InternalRequestAsync<ModifyOriginGroupResponse>(req, "ModifyOriginGroup")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改套餐配置。目前仅支持修改预付费套餐的自动续费开关。
        /// </summary>
        /// <param name="req"><see cref="ModifyPlanRequest"/></param>
        /// <returns><see cref="ModifyPlanResponse"/></returns>
        public Task<ModifyPlanResponse> ModifyPlan(ModifyPlanRequest req)
        {
            return InternalRequestAsync<ModifyPlanResponse>(req, "ModifyPlan");
        }

        /// <summary>
        /// 修改套餐配置。目前仅支持修改预付费套餐的自动续费开关。
        /// </summary>
        /// <param name="req"><see cref="ModifyPlanRequest"/></param>
        /// <returns><see cref="ModifyPlanResponse"/></returns>
        public ModifyPlanResponse ModifyPlanSync(ModifyPlanRequest req)
        {
            return InternalRequestAsync<ModifyPlanResponse>(req, "ModifyPlan")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口用于配置回源限速限制，该功能白名单内测中。
        /// 可通过此接口创建、修改与删除预热回源限速限制，每个账号最多支持 100 条限制。
        /// </summary>
        /// <param name="req"><see cref="ModifyPrefetchOriginLimitRequest"/></param>
        /// <returns><see cref="ModifyPrefetchOriginLimitResponse"/></returns>
        public Task<ModifyPrefetchOriginLimitResponse> ModifyPrefetchOriginLimit(ModifyPrefetchOriginLimitRequest req)
        {
            return InternalRequestAsync<ModifyPrefetchOriginLimitResponse>(req, "ModifyPrefetchOriginLimit");
        }

        /// <summary>
        /// 本接口用于配置回源限速限制，该功能白名单内测中。
        /// 可通过此接口创建、修改与删除预热回源限速限制，每个账号最多支持 100 条限制。
        /// </summary>
        /// <param name="req"><see cref="ModifyPrefetchOriginLimitRequest"/></param>
        /// <returns><see cref="ModifyPrefetchOriginLimitResponse"/></returns>
        public ModifyPrefetchOriginLimitResponse ModifyPrefetchOriginLimitSync(ModifyPrefetchOriginLimitRequest req)
        {
            return InternalRequestAsync<ModifyPrefetchOriginLimitResponse>(req, "ModifyPrefetchOriginLimit")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 通过本接口修改实时日志投递任务配置。本接口有如下限制：<li>不支持修改实时日志投递任务目的地类型（TaskType）；</li><li>不支持修改数据投递类型（LogType）</li><li>不支持修改数据投递区域（Area）</li><li>当原实时日志投递任务的目的地为腾讯云 CLS 时，不支持修改目的地详细配置，如日志集、日志主题。</li>
        /// </summary>
        /// <param name="req"><see cref="ModifyRealtimeLogDeliveryTaskRequest"/></param>
        /// <returns><see cref="ModifyRealtimeLogDeliveryTaskResponse"/></returns>
        public Task<ModifyRealtimeLogDeliveryTaskResponse> ModifyRealtimeLogDeliveryTask(ModifyRealtimeLogDeliveryTaskRequest req)
        {
            return InternalRequestAsync<ModifyRealtimeLogDeliveryTaskResponse>(req, "ModifyRealtimeLogDeliveryTask");
        }

        /// <summary>
        /// 通过本接口修改实时日志投递任务配置。本接口有如下限制：<li>不支持修改实时日志投递任务目的地类型（TaskType）；</li><li>不支持修改数据投递类型（LogType）</li><li>不支持修改数据投递区域（Area）</li><li>当原实时日志投递任务的目的地为腾讯云 CLS 时，不支持修改目的地详细配置，如日志集、日志主题。</li>
        /// </summary>
        /// <param name="req"><see cref="ModifyRealtimeLogDeliveryTaskRequest"/></param>
        /// <returns><see cref="ModifyRealtimeLogDeliveryTaskResponse"/></returns>
        public ModifyRealtimeLogDeliveryTaskResponse ModifyRealtimeLogDeliveryTaskSync(ModifyRealtimeLogDeliveryTaskRequest req)
        {
            return InternalRequestAsync<ModifyRealtimeLogDeliveryTaskResponse>(req, "ModifyRealtimeLogDeliveryTask")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口为旧版本修改规则引擎接口，EdgeOne 于 2025 年 1 月 21 日已对规则引擎相关接口全面升级，新版本修改七层加速规则接口详情请参考 [ModifyL7AccRule](https://cloud.tencent.com/document/product/1552/115818)。
        /// <p style="color: red;">注意：自 2025 年 1 月 21 日起，旧版接口停止更新迭代，后续新增功能将仅在新版接口中提供，旧版接口支持的原有能力将不受影响。为避免在使用旧版接口时出现数据字段冲突，建议您尽早迁移到新版规则引擎接口。</p>
        /// </summary>
        /// <param name="req"><see cref="ModifyRuleRequest"/></param>
        /// <returns><see cref="ModifyRuleResponse"/></returns>
        public Task<ModifyRuleResponse> ModifyRule(ModifyRuleRequest req)
        {
            return InternalRequestAsync<ModifyRuleResponse>(req, "ModifyRule");
        }

        /// <summary>
        /// 本接口为旧版本修改规则引擎接口，EdgeOne 于 2025 年 1 月 21 日已对规则引擎相关接口全面升级，新版本修改七层加速规则接口详情请参考 [ModifyL7AccRule](https://cloud.tencent.com/document/product/1552/115818)。
        /// <p style="color: red;">注意：自 2025 年 1 月 21 日起，旧版接口停止更新迭代，后续新增功能将仅在新版接口中提供，旧版接口支持的原有能力将不受影响。为避免在使用旧版接口时出现数据字段冲突，建议您尽早迁移到新版规则引擎接口。</p>
        /// </summary>
        /// <param name="req"><see cref="ModifyRuleRequest"/></param>
        /// <returns><see cref="ModifyRuleResponse"/></returns>
        public ModifyRuleResponse ModifyRuleSync(ModifyRuleRequest req)
        {
            return InternalRequestAsync<ModifyRuleResponse>(req, "ModifyRule")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 该接口用于修改 API 资源。
        /// </summary>
        /// <param name="req"><see cref="ModifySecurityAPIResourceRequest"/></param>
        /// <returns><see cref="ModifySecurityAPIResourceResponse"/></returns>
        public Task<ModifySecurityAPIResourceResponse> ModifySecurityAPIResource(ModifySecurityAPIResourceRequest req)
        {
            return InternalRequestAsync<ModifySecurityAPIResourceResponse>(req, "ModifySecurityAPIResource");
        }

        /// <summary>
        /// 该接口用于修改 API 资源。
        /// </summary>
        /// <param name="req"><see cref="ModifySecurityAPIResourceRequest"/></param>
        /// <returns><see cref="ModifySecurityAPIResourceResponse"/></returns>
        public ModifySecurityAPIResourceResponse ModifySecurityAPIResourceSync(ModifySecurityAPIResourceRequest req)
        {
            return InternalRequestAsync<ModifySecurityAPIResourceResponse>(req, "ModifySecurityAPIResource")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 该接口用于修改 API 服务。
        /// </summary>
        /// <param name="req"><see cref="ModifySecurityAPIServiceRequest"/></param>
        /// <returns><see cref="ModifySecurityAPIServiceResponse"/></returns>
        public Task<ModifySecurityAPIServiceResponse> ModifySecurityAPIService(ModifySecurityAPIServiceRequest req)
        {
            return InternalRequestAsync<ModifySecurityAPIServiceResponse>(req, "ModifySecurityAPIService");
        }

        /// <summary>
        /// 该接口用于修改 API 服务。
        /// </summary>
        /// <param name="req"><see cref="ModifySecurityAPIServiceRequest"/></param>
        /// <returns><see cref="ModifySecurityAPIServiceResponse"/></returns>
        public ModifySecurityAPIServiceResponse ModifySecurityAPIServiceSync(ModifySecurityAPIServiceRequest req)
        {
            return InternalRequestAsync<ModifySecurityAPIServiceResponse>(req, "ModifySecurityAPIService")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改客户端认证选项。
        /// </summary>
        /// <param name="req"><see cref="ModifySecurityClientAttesterRequest"/></param>
        /// <returns><see cref="ModifySecurityClientAttesterResponse"/></returns>
        public Task<ModifySecurityClientAttesterResponse> ModifySecurityClientAttester(ModifySecurityClientAttesterRequest req)
        {
            return InternalRequestAsync<ModifySecurityClientAttesterResponse>(req, "ModifySecurityClientAttester");
        }

        /// <summary>
        /// 修改客户端认证选项。
        /// </summary>
        /// <param name="req"><see cref="ModifySecurityClientAttesterRequest"/></param>
        /// <returns><see cref="ModifySecurityClientAttesterResponse"/></returns>
        public ModifySecurityClientAttesterResponse ModifySecurityClientAttesterSync(ModifySecurityClientAttesterRequest req)
        {
            return InternalRequestAsync<ModifySecurityClientAttesterResponse>(req, "ModifySecurityClientAttester")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改安全 IP 组。
        /// </summary>
        /// <param name="req"><see cref="ModifySecurityIPGroupRequest"/></param>
        /// <returns><see cref="ModifySecurityIPGroupResponse"/></returns>
        public Task<ModifySecurityIPGroupResponse> ModifySecurityIPGroup(ModifySecurityIPGroupRequest req)
        {
            return InternalRequestAsync<ModifySecurityIPGroupResponse>(req, "ModifySecurityIPGroup");
        }

        /// <summary>
        /// 修改安全 IP 组。
        /// </summary>
        /// <param name="req"><see cref="ModifySecurityIPGroupRequest"/></param>
        /// <returns><see cref="ModifySecurityIPGroupResponse"/></returns>
        public ModifySecurityIPGroupResponse ModifySecurityIPGroupSync(ModifySecurityIPGroupRequest req)
        {
            return InternalRequestAsync<ModifySecurityIPGroupResponse>(req, "ModifySecurityIPGroup")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改 JavaScript 注入规则。
        /// </summary>
        /// <param name="req"><see cref="ModifySecurityJSInjectionRuleRequest"/></param>
        /// <returns><see cref="ModifySecurityJSInjectionRuleResponse"/></returns>
        public Task<ModifySecurityJSInjectionRuleResponse> ModifySecurityJSInjectionRule(ModifySecurityJSInjectionRuleRequest req)
        {
            return InternalRequestAsync<ModifySecurityJSInjectionRuleResponse>(req, "ModifySecurityJSInjectionRule");
        }

        /// <summary>
        /// 修改 JavaScript 注入规则。
        /// </summary>
        /// <param name="req"><see cref="ModifySecurityJSInjectionRuleRequest"/></param>
        /// <returns><see cref="ModifySecurityJSInjectionRuleResponse"/></returns>
        public ModifySecurityJSInjectionRuleResponse ModifySecurityJSInjectionRuleSync(ModifySecurityJSInjectionRuleRequest req)
        {
            return InternalRequestAsync<ModifySecurityJSInjectionRuleResponse>(req, "ModifySecurityJSInjectionRule")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改Web&Bot安全配置。
        /// </summary>
        /// <param name="req"><see cref="ModifySecurityPolicyRequest"/></param>
        /// <returns><see cref="ModifySecurityPolicyResponse"/></returns>
        public Task<ModifySecurityPolicyResponse> ModifySecurityPolicy(ModifySecurityPolicyRequest req)
        {
            return InternalRequestAsync<ModifySecurityPolicyResponse>(req, "ModifySecurityPolicy");
        }

        /// <summary>
        /// 修改Web&Bot安全配置。
        /// </summary>
        /// <param name="req"><see cref="ModifySecurityPolicyRequest"/></param>
        /// <returns><see cref="ModifySecurityPolicyResponse"/></returns>
        public ModifySecurityPolicyResponse ModifySecurityPolicySync(ModifySecurityPolicyRequest req)
        {
            return InternalRequestAsync<ModifySecurityPolicyResponse>(req, "ModifySecurityPolicy")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 用于修改共享 CNAME。当前仅支持修改共享 CNAME 的描述和设置 IP SSL类型的共享CNAME关联IP SSL 域名，共享 CNAME 本身创建后不支持修改。该功能白名单内测中。
        /// </summary>
        /// <param name="req"><see cref="ModifySharedCNAMERequest"/></param>
        /// <returns><see cref="ModifySharedCNAMEResponse"/></returns>
        public Task<ModifySharedCNAMEResponse> ModifySharedCNAME(ModifySharedCNAMERequest req)
        {
            return InternalRequestAsync<ModifySharedCNAMEResponse>(req, "ModifySharedCNAME");
        }

        /// <summary>
        /// 用于修改共享 CNAME。当前仅支持修改共享 CNAME 的描述和设置 IP SSL类型的共享CNAME关联IP SSL 域名，共享 CNAME 本身创建后不支持修改。该功能白名单内测中。
        /// </summary>
        /// <param name="req"><see cref="ModifySharedCNAMERequest"/></param>
        /// <returns><see cref="ModifySharedCNAMEResponse"/></returns>
        public ModifySharedCNAMEResponse ModifySharedCNAMESync(ModifySharedCNAMERequest req)
        {
            return InternalRequestAsync<ModifySharedCNAMEResponse>(req, "ModifySharedCNAME")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改安全策略配置模板
        /// </summary>
        /// <param name="req"><see cref="ModifyWebSecurityTemplateRequest"/></param>
        /// <returns><see cref="ModifyWebSecurityTemplateResponse"/></returns>
        public Task<ModifyWebSecurityTemplateResponse> ModifyWebSecurityTemplate(ModifyWebSecurityTemplateRequest req)
        {
            return InternalRequestAsync<ModifyWebSecurityTemplateResponse>(req, "ModifyWebSecurityTemplate");
        }

        /// <summary>
        /// 修改安全策略配置模板
        /// </summary>
        /// <param name="req"><see cref="ModifyWebSecurityTemplateRequest"/></param>
        /// <returns><see cref="ModifyWebSecurityTemplateResponse"/></returns>
        public ModifyWebSecurityTemplateResponse ModifyWebSecurityTemplateSync(ModifyWebSecurityTemplateRequest req)
        {
            return InternalRequestAsync<ModifyWebSecurityTemplateResponse>(req, "ModifyWebSecurityTemplate")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 修改站点信息。
        /// </summary>
        /// <param name="req"><see cref="ModifyZoneRequest"/></param>
        /// <returns><see cref="ModifyZoneResponse"/></returns>
        public Task<ModifyZoneResponse> ModifyZone(ModifyZoneRequest req)
        {
            return InternalRequestAsync<ModifyZoneResponse>(req, "ModifyZone");
        }

        /// <summary>
        /// 修改站点信息。
        /// </summary>
        /// <param name="req"><see cref="ModifyZoneRequest"/></param>
        /// <returns><see cref="ModifyZoneResponse"/></returns>
        public ModifyZoneResponse ModifyZoneSync(ModifyZoneRequest req)
        {
            return InternalRequestAsync<ModifyZoneResponse>(req, "ModifyZone")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口用于管理站点级自定义变量，支持创建、修改和删除变量定义及变量运算。提交的列表将覆盖对应的现有配置；如需清空配置，请传入空列表。未传入的配置项保持不变。变量定义和变量运算的默认值均为空。
        /// 
        /// 规则级自定义变量相关操作，请调用 CreateL7AccRules 或 ModifyL7AccRule 接口。
        /// </summary>
        /// <param name="req"><see cref="ModifyZoneCustomVariablesRequest"/></param>
        /// <returns><see cref="ModifyZoneCustomVariablesResponse"/></returns>
        public Task<ModifyZoneCustomVariablesResponse> ModifyZoneCustomVariables(ModifyZoneCustomVariablesRequest req)
        {
            return InternalRequestAsync<ModifyZoneCustomVariablesResponse>(req, "ModifyZoneCustomVariables");
        }

        /// <summary>
        /// 本接口用于管理站点级自定义变量，支持创建、修改和删除变量定义及变量运算。提交的列表将覆盖对应的现有配置；如需清空配置，请传入空列表。未传入的配置项保持不变。变量定义和变量运算的默认值均为空。
        /// 
        /// 规则级自定义变量相关操作，请调用 CreateL7AccRules 或 ModifyL7AccRule 接口。
        /// </summary>
        /// <param name="req"><see cref="ModifyZoneCustomVariablesRequest"/></param>
        /// <returns><see cref="ModifyZoneCustomVariablesResponse"/></returns>
        public ModifyZoneCustomVariablesResponse ModifyZoneCustomVariablesSync(ModifyZoneCustomVariablesRequest req)
        {
            return InternalRequestAsync<ModifyZoneCustomVariablesResponse>(req, "ModifyZoneCustomVariables")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口为旧版，EdgeOne 已对规则引擎相关接口全面升级，详情请参考 [ModifyL7AccSetting](https://cloud.tencent.com/document/product/1552/115817)。
        /// </summary>
        /// <param name="req"><see cref="ModifyZoneSettingRequest"/></param>
        /// <returns><see cref="ModifyZoneSettingResponse"/></returns>
        public Task<ModifyZoneSettingResponse> ModifyZoneSetting(ModifyZoneSettingRequest req)
        {
            return InternalRequestAsync<ModifyZoneSettingResponse>(req, "ModifyZoneSetting");
        }

        /// <summary>
        /// 本接口为旧版，EdgeOne 已对规则引擎相关接口全面升级，详情请参考 [ModifyL7AccSetting](https://cloud.tencent.com/document/product/1552/115817)。
        /// </summary>
        /// <param name="req"><see cref="ModifyZoneSettingRequest"/></param>
        /// <returns><see cref="ModifyZoneSettingResponse"/></returns>
        public ModifyZoneSettingResponse ModifyZoneSettingSync(ModifyZoneSettingRequest req)
        {
            return InternalRequestAsync<ModifyZoneSettingResponse>(req, "ModifyZoneSetting")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 用于开启，关闭站点。
        /// </summary>
        /// <param name="req"><see cref="ModifyZoneStatusRequest"/></param>
        /// <returns><see cref="ModifyZoneStatusResponse"/></returns>
        public Task<ModifyZoneStatusResponse> ModifyZoneStatus(ModifyZoneStatusRequest req)
        {
            return InternalRequestAsync<ModifyZoneStatusResponse>(req, "ModifyZoneStatus");
        }

        /// <summary>
        /// 用于开启，关闭站点。
        /// </summary>
        /// <param name="req"><see cref="ModifyZoneStatusRequest"/></param>
        /// <returns><see cref="ModifyZoneStatusResponse"/></returns>
        public ModifyZoneStatusResponse ModifyZoneStatusSync(ModifyZoneStatusRequest req)
        {
            return InternalRequestAsync<ModifyZoneStatusResponse>(req, "ModifyZoneStatus")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 本接口用于修改站点下各配置模块的工作模式。站点各配置模块可按照配置组维度开启「版本管理模式」或「即时生效模式」，详情请参考 [版本管理](https://cloud.tencent.com/document/product/1552/113690)。
        /// </summary>
        /// <param name="req"><see cref="ModifyZoneWorkModeRequest"/></param>
        /// <returns><see cref="ModifyZoneWorkModeResponse"/></returns>
        public Task<ModifyZoneWorkModeResponse> ModifyZoneWorkMode(ModifyZoneWorkModeRequest req)
        {
            return InternalRequestAsync<ModifyZoneWorkModeResponse>(req, "ModifyZoneWorkMode");
        }

        /// <summary>
        /// 本接口用于修改站点下各配置模块的工作模式。站点各配置模块可按照配置组维度开启「版本管理模式」或「即时生效模式」，详情请参考 [版本管理](https://cloud.tencent.com/document/product/1552/113690)。
        /// </summary>
        /// <param name="req"><see cref="ModifyZoneWorkModeRequest"/></param>
        /// <returns><see cref="ModifyZoneWorkModeResponse"/></returns>
        public ModifyZoneWorkModeResponse ModifyZoneWorkModeSync(ModifyZoneWorkModeRequest req)
        {
            return InternalRequestAsync<ModifyZoneWorkModeResponse>(req, "ModifyZoneWorkMode")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 操作推理服务域名，支持停止、启用和删除推理服务域名，删除后的资源不可恢复。
        /// </summary>
        /// <param name="req"><see cref="OperateInferenceDomainRequest"/></param>
        /// <returns><see cref="OperateInferenceDomainResponse"/></returns>
        public Task<OperateInferenceDomainResponse> OperateInferenceDomain(OperateInferenceDomainRequest req)
        {
            return InternalRequestAsync<OperateInferenceDomainResponse>(req, "OperateInferenceDomain");
        }

        /// <summary>
        /// 操作推理服务域名，支持停止、启用和删除推理服务域名，删除后的资源不可恢复。
        /// </summary>
        /// <param name="req"><see cref="OperateInferenceDomainRequest"/></param>
        /// <returns><see cref="OperateInferenceDomainResponse"/></returns>
        public OperateInferenceDomainResponse OperateInferenceDomainSync(OperateInferenceDomainRequest req)
        {
            return InternalRequestAsync<OperateInferenceDomainResponse>(req, "OperateInferenceDomain")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 操作推理服务，支持停止、启动和删除推理服务，删除后资源不可恢复。
        /// </summary>
        /// <param name="req"><see cref="OperateInferenceServiceRequest"/></param>
        /// <returns><see cref="OperateInferenceServiceResponse"/></returns>
        public Task<OperateInferenceServiceResponse> OperateInferenceService(OperateInferenceServiceRequest req)
        {
            return InternalRequestAsync<OperateInferenceServiceResponse>(req, "OperateInferenceService");
        }

        /// <summary>
        /// 操作推理服务，支持停止、启动和删除推理服务，删除后资源不可恢复。
        /// </summary>
        /// <param name="req"><see cref="OperateInferenceServiceRequest"/></param>
        /// <returns><see cref="OperateInferenceServiceResponse"/></returns>
        public OperateInferenceServiceResponse OperateInferenceServiceSync(OperateInferenceServiceRequest req)
        {
            return InternalRequestAsync<OperateInferenceServiceResponse>(req, "OperateInferenceService")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 通过本接口刷新多通道安全加速网关的密钥。客户基于接入密钥签名接入多通道安全加速网关。每个站点下只有一个密钥，可用于接入该站点下的所有网关，刷新密钥后，原始密钥会失效。
        /// </summary>
        /// <param name="req"><see cref="RefreshMultiPathGatewaySecretKeyRequest"/></param>
        /// <returns><see cref="RefreshMultiPathGatewaySecretKeyResponse"/></returns>
        public Task<RefreshMultiPathGatewaySecretKeyResponse> RefreshMultiPathGatewaySecretKey(RefreshMultiPathGatewaySecretKeyRequest req)
        {
            return InternalRequestAsync<RefreshMultiPathGatewaySecretKeyResponse>(req, "RefreshMultiPathGatewaySecretKey");
        }

        /// <summary>
        /// 通过本接口刷新多通道安全加速网关的密钥。客户基于接入密钥签名接入多通道安全加速网关。每个站点下只有一个密钥，可用于接入该站点下的所有网关，刷新密钥后，原始密钥会失效。
        /// </summary>
        /// <param name="req"><see cref="RefreshMultiPathGatewaySecretKeyRequest"/></param>
        /// <returns><see cref="RefreshMultiPathGatewaySecretKeyResponse"/></returns>
        public RefreshMultiPathGatewaySecretKeyResponse RefreshMultiPathGatewaySecretKeySync(RefreshMultiPathGatewaySecretKeyRequest req)
        {
            return InternalRequestAsync<RefreshMultiPathGatewaySecretKeyResponse>(req, "RefreshMultiPathGatewaySecretKey")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 当您的套餐需要延长有效期，可以通过该接口进行续费。套餐续费仅支持个人版，基础版，标准版套餐。
        /// > 费用详情可参考 [套餐费用](https://cloud.tencent.com/document/product/1552/94158)
        /// </summary>
        /// <param name="req"><see cref="RenewPlanRequest"/></param>
        /// <returns><see cref="RenewPlanResponse"/></returns>
        public Task<RenewPlanResponse> RenewPlan(RenewPlanRequest req)
        {
            return InternalRequestAsync<RenewPlanResponse>(req, "RenewPlan");
        }

        /// <summary>
        /// 当您的套餐需要延长有效期，可以通过该接口进行续费。套餐续费仅支持个人版，基础版，标准版套餐。
        /// > 费用详情可参考 [套餐费用](https://cloud.tencent.com/document/product/1552/94158)
        /// </summary>
        /// <param name="req"><see cref="RenewPlanRequest"/></param>
        /// <returns><see cref="RenewPlanResponse"/></returns>
        public RenewPlanResponse RenewPlanSync(RenewPlanRequest req)
        {
            return InternalRequestAsync<RenewPlanResponse>(req, "RenewPlan")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 当您需要使用高等级套餐才拥有的功能，可以通过本接口升级套餐，仅支持个人版，基础版套餐进行升级。
        /// > 不同类型 Edgeone 计费套餐区别参考 [Edgeone计费套餐选型对比](https://cloud.tencent.com/document/product/1552/94165)
        /// 计费套餐升级规则以及资费详情参考 [Edgeone计费套餐升配说明](https://cloud.tencent.com/document/product/1552/95291)
        /// 如果需要将套餐升级至企业版，请 [联系我们](https://cloud.tencent.com/online-service)
        /// </summary>
        /// <param name="req"><see cref="UpgradePlanRequest"/></param>
        /// <returns><see cref="UpgradePlanResponse"/></returns>
        public Task<UpgradePlanResponse> UpgradePlan(UpgradePlanRequest req)
        {
            return InternalRequestAsync<UpgradePlanResponse>(req, "UpgradePlan");
        }

        /// <summary>
        /// 当您需要使用高等级套餐才拥有的功能，可以通过本接口升级套餐，仅支持个人版，基础版套餐进行升级。
        /// > 不同类型 Edgeone 计费套餐区别参考 [Edgeone计费套餐选型对比](https://cloud.tencent.com/document/product/1552/94165)
        /// 计费套餐升级规则以及资费详情参考 [Edgeone计费套餐升配说明](https://cloud.tencent.com/document/product/1552/95291)
        /// 如果需要将套餐升级至企业版，请 [联系我们](https://cloud.tencent.com/online-service)
        /// </summary>
        /// <param name="req"><see cref="UpgradePlanRequest"/></param>
        /// <returns><see cref="UpgradePlanResponse"/></returns>
        public UpgradePlanResponse UpgradePlanSync(UpgradePlanRequest req)
        {
            return InternalRequestAsync<UpgradePlanResponse>(req, "UpgradePlan")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 在 CNAME 接入模式下，您需要对站点或者域名的归属权进行验证，可以通过本接口触发验证。若站点通过归属权验证后，后续添加域名无需再验证。详情参考 [站点/域名归属权验证](https://cloud.tencent.com/document/product/1552/70789)。
        /// 
        /// 在 NS 接入模式下，您也可以通过本接口来查询 NS 服务器是否切换成功，详情参考 [修改 DNS 服务器](https://cloud.tencent.com/document/product/1552/90452)。
        /// </summary>
        /// <param name="req"><see cref="VerifyOwnershipRequest"/></param>
        /// <returns><see cref="VerifyOwnershipResponse"/></returns>
        public Task<VerifyOwnershipResponse> VerifyOwnership(VerifyOwnershipRequest req)
        {
            return InternalRequestAsync<VerifyOwnershipResponse>(req, "VerifyOwnership");
        }

        /// <summary>
        /// 在 CNAME 接入模式下，您需要对站点或者域名的归属权进行验证，可以通过本接口触发验证。若站点通过归属权验证后，后续添加域名无需再验证。详情参考 [站点/域名归属权验证](https://cloud.tencent.com/document/product/1552/70789)。
        /// 
        /// 在 NS 接入模式下，您也可以通过本接口来查询 NS 服务器是否切换成功，详情参考 [修改 DNS 服务器](https://cloud.tencent.com/document/product/1552/90452)。
        /// </summary>
        /// <param name="req"><see cref="VerifyOwnershipRequest"/></param>
        /// <returns><see cref="VerifyOwnershipResponse"/></returns>
        public VerifyOwnershipResponse VerifyOwnershipSync(VerifyOwnershipRequest req)
        {
            return InternalRequestAsync<VerifyOwnershipResponse>(req, "VerifyOwnership")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

    }
}
