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

    public class ModifyAgentSecurityConfigRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>集团账号的成员id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MemberId")]
        public string[] MemberId{ get; set; }

        /// <summary>
        /// <p>增强日志模式：0 关闭，1 开启；省略不修改</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnhanceLogMode")]
        public ulong? EnhanceLogMode{ get; set; }

        /// <summary>
        /// <p>自适应威胁检测：0 关闭，1 开启；省略不修改</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MalwarePocMode")]
        public ulong? MalwarePocMode{ get; set; }

        /// <summary>
        /// <p>日志采集类型：tcp_src_port、tcp_ingress、http_egress、http_ingress、app_access。省略不修改；全不选传 [&quot;none&quot;] 或显式空数组；none 不能混传。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogCollectSettings")]
        public string[] LogCollectSettings{ get; set; }

        /// <summary>
        /// <p>资产选择方式：all、tag 或 direct；省略不修改范围，更新范围时必传</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AssetSelectionType")]
        public string AssetSelectionType{ get; set; }

        /// <summary>
        /// <p>tag 模式选中的标签 ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TagIds")]
        public string[] TagIds{ get; set; }

        /// <summary>
        /// <p>direct 模式直选的主机实例 ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceIDs")]
        public string[] InstanceIDs{ get; set; }

        /// <summary>
        /// <p>all 模式排除的主机实例 ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExcludeInstanceIDs")]
        public string[] ExcludeInstanceIDs{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArraySimple(map, prefix + "MemberId.", this.MemberId);
            this.SetParamSimple(map, prefix + "EnhanceLogMode", this.EnhanceLogMode);
            this.SetParamSimple(map, prefix + "MalwarePocMode", this.MalwarePocMode);
            this.SetParamArraySimple(map, prefix + "LogCollectSettings.", this.LogCollectSettings);
            this.SetParamSimple(map, prefix + "AssetSelectionType", this.AssetSelectionType);
            this.SetParamArraySimple(map, prefix + "TagIds.", this.TagIds);
            this.SetParamArraySimple(map, prefix + "InstanceIDs.", this.InstanceIDs);
            this.SetParamArraySimple(map, prefix + "ExcludeInstanceIDs.", this.ExcludeInstanceIDs);
        }
    }
}

