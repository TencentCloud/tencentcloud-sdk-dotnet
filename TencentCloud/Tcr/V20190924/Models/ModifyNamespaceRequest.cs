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

namespace TencentCloud.Tcr.V20190924.Models
{
    using System.Collections.Generic;

    public class ModifyNamespaceRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>实例Id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RegistryId")]
        public string RegistryId{ get; set; }

        /// <summary>
        /// <p>命名空间名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NamespaceName")]
        public string NamespaceName{ get; set; }

        /// <summary>
        /// <p>访问级别，True为公开，False为私有</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsPublic")]
        public bool? IsPublic{ get; set; }

        /// <summary>
        /// <p>扫描级别，True为自动，False为手动</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsAutoScan")]
        public bool? IsAutoScan{ get; set; }

        /// <summary>
        /// <p>阻断开关，True为开放，False为关闭</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsPreventVUL")]
        public bool? IsPreventVUL{ get; set; }

        /// <summary>
        /// <p>阻断漏洞等级，目前仅支持 low、medium、high</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Severity")]
        public string Severity{ get; set; }

        /// <summary>
        /// <p>漏洞白名单列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CVEWhitelistItems")]
        public CVEWhitelistItem[] CVEWhitelistItems{ get; set; }

        /// <summary>
        /// <p>tag列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TagSpecification")]
        public TagSpecification TagSpecification{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "RegistryId", this.RegistryId);
            this.SetParamSimple(map, prefix + "NamespaceName", this.NamespaceName);
            this.SetParamSimple(map, prefix + "IsPublic", this.IsPublic);
            this.SetParamSimple(map, prefix + "IsAutoScan", this.IsAutoScan);
            this.SetParamSimple(map, prefix + "IsPreventVUL", this.IsPreventVUL);
            this.SetParamSimple(map, prefix + "Severity", this.Severity);
            this.SetParamArrayObj(map, prefix + "CVEWhitelistItems.", this.CVEWhitelistItems);
            this.SetParamObj(map, prefix + "TagSpecification.", this.TagSpecification);
        }
    }
}

