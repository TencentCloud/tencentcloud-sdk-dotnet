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

namespace TencentCloud.Csip.V20221121.Models
{
    using System.Collections.Generic;

    public class ModifyDspmIdentifyRuleRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>数据项id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Id")]
        public ulong? Id{ get; set; }

        /// <summary>
        /// <p>数据项名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// <p>集团账号的成员id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MemberId")]
        public string[] MemberId{ get; set; }

        /// <summary>
        /// <p>数据项描述</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// <p>数据项启用状态</p><p>枚举值：</p><ul><li>0： 未启用</li><li>1： 启用</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public ulong? Status{ get; set; }

        /// <summary>
        /// <p>结构化规则</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StructuredRule")]
        public string StructuredRule{ get; set; }

        /// <summary>
        /// <p>非结构化规则</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UnStructuredRule")]
        public string UnStructuredRule{ get; set; }

        /// <summary>
        /// <p>操作来源：空/dspm=数据库风险监测入口，cos=对象存储风险监测入口</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OperationSource")]
        public string OperationSource{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Id", this.Id);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamArraySimple(map, prefix + "MemberId.", this.MemberId);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "StructuredRule", this.StructuredRule);
            this.SetParamSimple(map, prefix + "UnStructuredRule", this.UnStructuredRule);
            this.SetParamSimple(map, prefix + "OperationSource", this.OperationSource);
        }
    }
}

