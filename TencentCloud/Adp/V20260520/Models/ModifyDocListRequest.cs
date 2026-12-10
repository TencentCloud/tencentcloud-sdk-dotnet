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

namespace TencentCloud.Adp.V20260520.Models
{
    using System.Collections.Generic;

    public class ModifyDocListRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>待修改的文档 ID 列表（数量：1~20）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DocIdList")]
        public string[] DocIdList{ get; set; }

        /// <summary>
        /// <p>所属知识库 ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KbId")]
        public string KbId{ get; set; }

        /// <summary>
        /// <p>归属分类 ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CategoryId")]
        public string CategoryId{ get; set; }

        /// <summary>
        /// <p>生效作用域<table><tbody><tr><td>枚举项</td><td>枚举值</td><td>描述</td></tr><tr><td>KNOWLEDGE_EFFECTIVE_DOMAIN_UNKNOWN</td><td>0</td><td></td></tr><tr><td>KNOWLEDGE_EFFECTIVE_DOMAIN_NONE</td><td>1</td><td>停用</td></tr><tr><td>KNOWLEDGE_EFFECTIVE_DOMAIN_DEV</td><td>2</td><td>仅开发域</td></tr><tr><td>KNOWLEDGE_EFFECTIVE_DOMAIN_RELEASE</td><td>3</td><td>仅发布域</td></tr><tr><td>KNOWLEDGE_EFFECTIVE_DOMAIN_ALL</td><td>4</td><td>全域</td></tr></tbody></table></p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EffectiveDomain")]
        public long? EffectiveDomain{ get; set; }

        /// <summary>
        /// <p>过期策略（有效时间与超过有效时间后的行为）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExpirationPolicy")]
        public ExpirationPolicy ExpirationPolicy{ get; set; }

        /// <summary>
        /// <p>外部链接</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExternalLink")]
        public DocExternalLink ExternalLink{ get; set; }

        /// <summary>
        /// <p>标签列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LabelRefList")]
        public LabelRefIdentityList LabelRefList{ get; set; }

        /// <summary>
        /// <p>开关配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Switch")]
        public DocSwitch Switch{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArraySimple(map, prefix + "DocIdList.", this.DocIdList);
            this.SetParamSimple(map, prefix + "KbId", this.KbId);
            this.SetParamSimple(map, prefix + "CategoryId", this.CategoryId);
            this.SetParamSimple(map, prefix + "EffectiveDomain", this.EffectiveDomain);
            this.SetParamObj(map, prefix + "ExpirationPolicy.", this.ExpirationPolicy);
            this.SetParamObj(map, prefix + "ExternalLink.", this.ExternalLink);
            this.SetParamObj(map, prefix + "LabelRefList.", this.LabelRefList);
            this.SetParamObj(map, prefix + "Switch.", this.Switch);
        }
    }
}

