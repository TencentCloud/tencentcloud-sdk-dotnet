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

    public class DescribeAgentRunModePolicyRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>集团账号的成员id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MemberId")]
        public string[] MemberId{ get; set; }

        /// <summary>
        /// <p>安全优先偏移量，默认 0</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AdvanceOffset")]
        public long? AdvanceOffset{ get; set; }

        /// <summary>
        /// <p>安全优先分页大小，默认 20，最大 100</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AdvanceLimit")]
        public long? AdvanceLimit{ get; set; }

        /// <summary>
        /// <p>按安全优先机器的实例 ID、实例名、内网 IP 或公网 IP 模糊搜索</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AdvanceKeyword")]
        public string AdvanceKeyword{ get; set; }

        /// <summary>
        /// <p>自定义偏移量，默认 0</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CustomOffset")]
        public long? CustomOffset{ get; set; }

        /// <summary>
        /// <p>自定义分页大小，默认 20，最大 100</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CustomLimit")]
        public long? CustomLimit{ get; set; }

        /// <summary>
        /// <p>按自定义机器的实例 ID、实例名、内网 IP 或公网 IP 模糊搜索</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CustomKeyword")]
        public string CustomKeyword{ get; set; }

        /// <summary>
        /// <p>业务优先偏移量，默认 0</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BasicOffset")]
        public long? BasicOffset{ get; set; }

        /// <summary>
        /// <p>业务优先页大小，默认 20，最大 100</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BasicLimit")]
        public long? BasicLimit{ get; set; }

        /// <summary>
        /// <p>过滤条件数组（多个 Filter 间是 AND 关系；同 Filter 多 Values 是 OR 关系）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BasicFilters")]
        public Filters[] BasicFilters{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArraySimple(map, prefix + "MemberId.", this.MemberId);
            this.SetParamSimple(map, prefix + "AdvanceOffset", this.AdvanceOffset);
            this.SetParamSimple(map, prefix + "AdvanceLimit", this.AdvanceLimit);
            this.SetParamSimple(map, prefix + "AdvanceKeyword", this.AdvanceKeyword);
            this.SetParamSimple(map, prefix + "CustomOffset", this.CustomOffset);
            this.SetParamSimple(map, prefix + "CustomLimit", this.CustomLimit);
            this.SetParamSimple(map, prefix + "CustomKeyword", this.CustomKeyword);
            this.SetParamSimple(map, prefix + "BasicOffset", this.BasicOffset);
            this.SetParamSimple(map, prefix + "BasicLimit", this.BasicLimit);
            this.SetParamArrayObj(map, prefix + "BasicFilters.", this.BasicFilters);
        }
    }
}

