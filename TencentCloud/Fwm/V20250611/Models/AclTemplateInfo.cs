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

namespace TencentCloud.Fwm.V20250611.Models
{
    using System.Collections.Generic;

    public class AclTemplateInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>模板Id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TemplateId")]
        public string TemplateId{ get; set; }

        /// <summary>
        /// <p>模板类型</p><p>枚举值：</p><ul><li>1： IP模板</li><li>5： 域名模板</li><li>6： 端口模板</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TemplateType")]
        public long? TemplateType{ get; set; }

        /// <summary>
        /// <p>可使用范围: 1-边界防火墙, 2-企业安全组</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Scope")]
        public long? Scope{ get; set; }

        /// <summary>
        /// <p>模板名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TemplateName")]
        public string TemplateName{ get; set; }

        /// <summary>
        /// <p>模板内容</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TemplateContent")]
        public string TemplateContent{ get; set; }

        /// <summary>
        /// <p>模板副本列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Replicas")]
        public AclTemplateReplica[] Replicas{ get; set; }

        /// <summary>
        /// <p>协议类型(端口模板专用): TCP/UDP/ANY</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProtocolType")]
        public string ProtocolType{ get; set; }

        /// <summary>
        /// <p>IP版本(IP模板专用): 0-IPv4, 1-IPv6</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IpVersion")]
        public long? IpVersion{ get; set; }

        /// <summary>
        /// <p>模板描述</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TemplateDesc")]
        public string TemplateDesc{ get; set; }

        /// <summary>
        /// <p>模板条目数量</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ItemCount")]
        public long? ItemCount{ get; set; }

        /// <summary>
        /// <p>关联规则</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RelatedRules")]
        public AclRuleRef[] RelatedRules{ get; set; }

        /// <summary>
        /// <p>关联规则组</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RelatedRuleGroups")]
        public AclRuleGroupRef[] RelatedRuleGroups{ get; set; }

        /// <summary>
        /// <p>创建时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// <p>更新时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdateTime")]
        public string UpdateTime{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "TemplateId", this.TemplateId);
            this.SetParamSimple(map, prefix + "TemplateType", this.TemplateType);
            this.SetParamSimple(map, prefix + "Scope", this.Scope);
            this.SetParamSimple(map, prefix + "TemplateName", this.TemplateName);
            this.SetParamSimple(map, prefix + "TemplateContent", this.TemplateContent);
            this.SetParamArrayObj(map, prefix + "Replicas.", this.Replicas);
            this.SetParamSimple(map, prefix + "ProtocolType", this.ProtocolType);
            this.SetParamSimple(map, prefix + "IpVersion", this.IpVersion);
            this.SetParamSimple(map, prefix + "TemplateDesc", this.TemplateDesc);
            this.SetParamSimple(map, prefix + "ItemCount", this.ItemCount);
            this.SetParamArrayObj(map, prefix + "RelatedRules.", this.RelatedRules);
            this.SetParamArrayObj(map, prefix + "RelatedRuleGroups.", this.RelatedRuleGroups);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "UpdateTime", this.UpdateTime);
        }
    }
}

