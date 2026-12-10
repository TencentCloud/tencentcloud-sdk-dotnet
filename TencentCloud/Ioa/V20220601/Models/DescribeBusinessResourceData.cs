/*
 * Copyright (c) 2018-2025 Tencent. All Rights Reserved.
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

namespace TencentCloud.Ioa.V20220601.Models
{
    using System.Collections.Generic;

    public class DescribeBusinessResourceData : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>业务资源id(只支持32位)</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServiceId")]
        public long? ServiceId{ get; set; }

        /// <summary>
        /// <p>业务资源名称</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServiceName")]
        public string ServiceName{ get; set; }

        /// <summary>
        /// <p>资源类型:ip,domain,ip_section，对应ip，域名，ip段</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServiceType")]
        public string ServiceType{ get; set; }

        /// <summary>
        /// <p>业务资源地址</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServiceAddress")]
        public string ServiceAddress{ get; set; }

        /// <summary>
        /// <p>业务资源端口 all,1-65535</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServicePort")]
        public string ServicePort{ get; set; }

        /// <summary>
        /// <p>业务资源创建时间</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// <p>业务资源最后修改时间</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdateTime")]
        public string UpdateTime{ get; set; }

        /// <summary>
        /// <p>说明字段</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Remark")]
        public string Remark{ get; set; }

        /// <summary>
        /// <p>资源模块ID(只支持32位)</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AreaId")]
        public long? AreaId{ get; set; }

        /// <summary>
        /// <p>零信任网关id(只支持32位)</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SmartGateIds")]
        public long?[] SmartGateIds{ get; set; }

        /// <summary>
        /// <p>业务资源协议类型,3：所有,2：UDP，1：TCP(只支持32位)</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Protocol")]
        public long? Protocol{ get; set; }

        /// <summary>
        /// <p>业务资源等级(只支持32位)</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Levels")]
        public long? Levels{ get; set; }

        /// <summary>
        /// <p>零信任网关名称</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SmartGateNames")]
        public string SmartGateNames{ get; set; }

        /// <summary>
        /// <p>网关连通性(只支持32位)</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DirectConn")]
        public long? DirectConn{ get; set; }

        /// <summary>
        /// <p>网关连通性状态(只支持32位)</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DetectState")]
        public long? DetectState{ get; set; }

        /// <summary>
        /// <p>网关连通性信息</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DetectInfo")]
        public string DetectInfo{ get; set; }

        /// <summary>
        /// <p>网关连通性创建时间</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DetectTime")]
        public string DetectTime{ get; set; }

        /// <summary>
        /// <p>绑定的连接器组Id</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConnectorGroupId")]
        public string ConnectorGroupId{ get; set; }

        /// <summary>
        /// <p>绑定的连接器组的名称</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConnectorGroupName")]
        public string ConnectorGroupName{ get; set; }

        /// <summary>
        /// <p>资源连通性可达最后的检测时间</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReachableTime")]
        public string ReachableTime{ get; set; }

        /// <summary>
        /// <p>资源连通性可达状态,0：未检测，1：未连通，2：已连通</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReachableState")]
        public long? ReachableState{ get; set; }

        /// <summary>
        /// <p>访问类型:0-NGN 1-web(只支持32位)</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AccessType")]
        public long? AccessType{ get; set; }

        /// <summary>
        /// <p>web资源-后端协议</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BackendScheme")]
        public string BackendScheme{ get; set; }

        /// <summary>
        /// <p>web资源-后端路径</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BackendPath")]
        public string BackendPath{ get; set; }

        /// <summary>
        /// <p>web资源-前端协议</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FrontScheme")]
        public string FrontScheme{ get; set; }

        /// <summary>
        /// <p>web资源-前端host</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FrontHost")]
        public string FrontHost{ get; set; }

        /// <summary>
        /// <p>web资源-前端host(只支持32位)</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FrontPort")]
        public long? FrontPort{ get; set; }

        /// <summary>
        /// <p>web资源-前端路径 默认&quot;/&quot;</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FrontPath")]
        public string FrontPath{ get; set; }

        /// <summary>
        /// <p>web资源-是否禁用外网访问：0-可通过外网访问 1-不能通过外网访问(只支持32位)</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DisableFront")]
        public long? DisableFront{ get; set; }

        /// <summary>
        /// <p>web资源-租户自定义域名</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CustomDomain")]
        public string CustomDomain{ get; set; }

        /// <summary>
        /// <p>web资源-自定义host</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CustomHost")]
        public string CustomHost{ get; set; }

        /// <summary>
        /// <p>web资源-Cname状态(只支持32位)</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CnameStatus")]
        public long? CnameStatus{ get; set; }

        /// <summary>
        /// <p>web资源-关联证书ID(只支持32位)</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CertificateId")]
        public long? CertificateId{ get; set; }

        /// <summary>
        /// <p>web资源类型：0-应用 1-API(只支持32位)</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WebGwResourceType")]
        public long? WebGwResourceType{ get; set; }

        /// <summary>
        /// <p>web资源-如果选择API类型资源，则需要配置密钥(只支持32位)</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("APISecretId")]
        public long? APISecretId{ get; set; }

        /// <summary>
        /// <p>所属资源组名称</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AreaName")]
        public string AreaName{ get; set; }

        /// <summary>
        /// <p>web资源-前端协议是HTTPS类型，需要配置证书</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SSLCertId")]
        public string SSLCertId{ get; set; }

        /// <summary>
        /// <p>web资源-是否启用依赖地址：0-不启用 1-启用(只支持32位)</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnableDependentAddr")]
        public long? EnableDependentAddr{ get; set; }

        /// <summary>
        /// <p>web资源-依赖地址的后端服务器地址</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DependentAddr")]
        public string DependentAddr{ get; set; }

        /// <summary>
        /// <p>web免鉴权：1-鉴权 2-免鉴权</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WebGwNoAuth")]
        public long? WebGwNoAuth{ get; set; }

        /// <summary>
        /// <p>通道类型</p><p>枚举值：</p><ul><li>vpc： vpc类型</li><li>native： 专线类型</li></ul><p>默认值：native</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConnectorGroupType")]
        public string ConnectorGroupType{ get; set; }

        /// <summary>
        /// <p>域名后缀</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DomainSuffix")]
        public string DomainSuffix{ get; set; }

        /// <summary>
        /// <p>连通性检查开关，0-关闭 1-开启，默认1(只支持32位)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConnectivityCheckSwitch")]
        public long? ConnectivityCheckSwitch{ get; set; }

        /// <summary>
        /// <p>连通性检查测试间隔数值，最小为1，默认1(只支持32位)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConnectivityCheckInterval")]
        public long? ConnectivityCheckInterval{ get; set; }

        /// <summary>
        /// <p>连通性检查测试间隔单位 minutes/hours/days，默认hours</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConnectivityCheckIntervalUnit")]
        public string ConnectivityCheckIntervalUnit{ get; set; }

        /// <summary>
        /// <p>URL审计开关：0-关闭 1-开启，默认0</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("URLAuditState")]
        public long? URLAuditState{ get; set; }

        /// <summary>
        /// <p>URL审计证书ID列表，多个用分号分隔</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("URLAuditId")]
        public string URLAuditId{ get; set; }

        /// <summary>
        /// <p>URL审计路径，多个用分号分隔</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("URLPath")]
        public string URLPath{ get; set; }

        /// <summary>
        /// <p>检测方式：0-未检测 1-主动 2-流量</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReachableType")]
        public long? ReachableType{ get; set; }

        /// <summary>
        /// <p>API密钥名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("APISecretName")]
        public string APISecretName{ get; set; }

        /// <summary>
        /// <p>API密钥Key</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("APISecretKey")]
        public string APISecretKey{ get; set; }

        /// <summary>
        /// <p>是否为敏感资源：0-否 1-是</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnableSensitiveRes")]
        public long? EnableSensitiveRes{ get; set; }

        /// <summary>
        /// <p>用户接入IP限制开关：0-不启用 1-启用</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnableIPPolicy")]
        public long? EnableIPPolicy{ get; set; }

        /// <summary>
        /// <p>IP分组属性：0-白名单 1-黑名单</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IPPolicyAttr")]
        public long? IPPolicyAttr{ get; set; }

        /// <summary>
        /// <p>IP分组ID列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IPPolicyIds")]
        public long?[] IPPolicyIds{ get; set; }

        /// <summary>
        /// <p>IP分组名称（分号分隔）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IPPolicyNames")]
        public string IPPolicyNames{ get; set; }

        /// <summary>
        /// <p>访问浏览器规则开关：0-不启用 1-启用</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnableUserAgent")]
        public long? EnableUserAgent{ get; set; }

        /// <summary>
        /// <p>浏览器规则属性：0-白名单 1-黑名单</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserAgentAttr")]
        public long? UserAgentAttr{ get; set; }

        /// <summary>
        /// <p>浏览器规则ID列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserAgentIds")]
        public string[] UserAgentIds{ get; set; }

        /// <summary>
        /// <p>浏览器规则名称（分号分隔）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserAgentNames")]
        public string UserAgentNames{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ServiceId", this.ServiceId);
            this.SetParamSimple(map, prefix + "ServiceName", this.ServiceName);
            this.SetParamSimple(map, prefix + "ServiceType", this.ServiceType);
            this.SetParamSimple(map, prefix + "ServiceAddress", this.ServiceAddress);
            this.SetParamSimple(map, prefix + "ServicePort", this.ServicePort);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "UpdateTime", this.UpdateTime);
            this.SetParamSimple(map, prefix + "Remark", this.Remark);
            this.SetParamSimple(map, prefix + "AreaId", this.AreaId);
            this.SetParamArraySimple(map, prefix + "SmartGateIds.", this.SmartGateIds);
            this.SetParamSimple(map, prefix + "Protocol", this.Protocol);
            this.SetParamSimple(map, prefix + "Levels", this.Levels);
            this.SetParamSimple(map, prefix + "SmartGateNames", this.SmartGateNames);
            this.SetParamSimple(map, prefix + "DirectConn", this.DirectConn);
            this.SetParamSimple(map, prefix + "DetectState", this.DetectState);
            this.SetParamSimple(map, prefix + "DetectInfo", this.DetectInfo);
            this.SetParamSimple(map, prefix + "DetectTime", this.DetectTime);
            this.SetParamSimple(map, prefix + "ConnectorGroupId", this.ConnectorGroupId);
            this.SetParamSimple(map, prefix + "ConnectorGroupName", this.ConnectorGroupName);
            this.SetParamSimple(map, prefix + "ReachableTime", this.ReachableTime);
            this.SetParamSimple(map, prefix + "ReachableState", this.ReachableState);
            this.SetParamSimple(map, prefix + "AccessType", this.AccessType);
            this.SetParamSimple(map, prefix + "BackendScheme", this.BackendScheme);
            this.SetParamSimple(map, prefix + "BackendPath", this.BackendPath);
            this.SetParamSimple(map, prefix + "FrontScheme", this.FrontScheme);
            this.SetParamSimple(map, prefix + "FrontHost", this.FrontHost);
            this.SetParamSimple(map, prefix + "FrontPort", this.FrontPort);
            this.SetParamSimple(map, prefix + "FrontPath", this.FrontPath);
            this.SetParamSimple(map, prefix + "DisableFront", this.DisableFront);
            this.SetParamSimple(map, prefix + "CustomDomain", this.CustomDomain);
            this.SetParamSimple(map, prefix + "CustomHost", this.CustomHost);
            this.SetParamSimple(map, prefix + "CnameStatus", this.CnameStatus);
            this.SetParamSimple(map, prefix + "CertificateId", this.CertificateId);
            this.SetParamSimple(map, prefix + "WebGwResourceType", this.WebGwResourceType);
            this.SetParamSimple(map, prefix + "APISecretId", this.APISecretId);
            this.SetParamSimple(map, prefix + "AreaName", this.AreaName);
            this.SetParamSimple(map, prefix + "SSLCertId", this.SSLCertId);
            this.SetParamSimple(map, prefix + "EnableDependentAddr", this.EnableDependentAddr);
            this.SetParamSimple(map, prefix + "DependentAddr", this.DependentAddr);
            this.SetParamSimple(map, prefix + "WebGwNoAuth", this.WebGwNoAuth);
            this.SetParamSimple(map, prefix + "ConnectorGroupType", this.ConnectorGroupType);
            this.SetParamSimple(map, prefix + "DomainSuffix", this.DomainSuffix);
            this.SetParamSimple(map, prefix + "ConnectivityCheckSwitch", this.ConnectivityCheckSwitch);
            this.SetParamSimple(map, prefix + "ConnectivityCheckInterval", this.ConnectivityCheckInterval);
            this.SetParamSimple(map, prefix + "ConnectivityCheckIntervalUnit", this.ConnectivityCheckIntervalUnit);
            this.SetParamSimple(map, prefix + "URLAuditState", this.URLAuditState);
            this.SetParamSimple(map, prefix + "URLAuditId", this.URLAuditId);
            this.SetParamSimple(map, prefix + "URLPath", this.URLPath);
            this.SetParamSimple(map, prefix + "ReachableType", this.ReachableType);
            this.SetParamSimple(map, prefix + "APISecretName", this.APISecretName);
            this.SetParamSimple(map, prefix + "APISecretKey", this.APISecretKey);
            this.SetParamSimple(map, prefix + "EnableSensitiveRes", this.EnableSensitiveRes);
            this.SetParamSimple(map, prefix + "EnableIPPolicy", this.EnableIPPolicy);
            this.SetParamSimple(map, prefix + "IPPolicyAttr", this.IPPolicyAttr);
            this.SetParamArraySimple(map, prefix + "IPPolicyIds.", this.IPPolicyIds);
            this.SetParamSimple(map, prefix + "IPPolicyNames", this.IPPolicyNames);
            this.SetParamSimple(map, prefix + "EnableUserAgent", this.EnableUserAgent);
            this.SetParamSimple(map, prefix + "UserAgentAttr", this.UserAgentAttr);
            this.SetParamArraySimple(map, prefix + "UserAgentIds.", this.UserAgentIds);
            this.SetParamSimple(map, prefix + "UserAgentNames", this.UserAgentNames);
        }
    }
}

