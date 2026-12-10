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

namespace TencentCloud.Tokenhub.V20260322.Models
{
    using System.Collections.Generic;

    public class UsageSeries : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>[tokens / apikey_usage 族]总 token 数用量时间周期内的 JSON 字符串形式，如 <code>&quot;[12,null,15]&quot;</code>。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TotalToken")]
        public string TotalToken{ get; set; }

        /// <summary>
        /// <p>[tokens / apikey_usage 族]输入 token 数用量时间周期内的 JSON 字符串形式，如 <code>&quot;[7,null,9]&quot;</code>。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InputTotalToken")]
        public string InputTotalToken{ get; set; }

        /// <summary>
        /// <p>[tokens / apikey_usage 族]输出 token 数用量时间周期内的 JSON 字符串形式，如 <code>&quot;[5,null,6]&quot;</code>。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OutputTotalToken")]
        public string OutputTotalToken{ get; set; }

        /// <summary>
        /// <p>[tokens / apikey_usage 族]读缓存 token 数用量时间周期内的 JSON 字符串形式，如<code>&quot;[5,null,6]&quot;</code>。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CacheTotalToken")]
        public string CacheTotalToken{ get; set; }

        /// <summary>
        /// <p>[search 族] 搜索请求数用量时间周期内的 JSON 字符串形式，如<code>&quot;[5,null,6]&quot;</code>。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SearchRequestCount")]
        public string SearchRequestCount{ get; set; }

        /// <summary>
        /// <p>[search 族] 搜索引擎调用次数用量时间周期内的 JSON 字符串形式，如<code>&quot;[5,null,6]&quot;</code>。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SearchCount")]
        public string SearchCount{ get; set; }

        /// <summary>
        /// <p>[apikey_usage 族] 请求次数在时间周期内的 JSON 字符串形式，如 <code>&quot;[12,null,15]&quot;</code>。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequestCount")]
        public string RequestCount{ get; set; }

        /// <summary>
        /// <p>[apikey_usage 族] 请求失败次数在时间周期内的 JSON 字符串形式，如 &quot;[12,null,15]&quot;。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequestFailCount")]
        public string RequestFailCount{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "TotalToken", this.TotalToken);
            this.SetParamSimple(map, prefix + "InputTotalToken", this.InputTotalToken);
            this.SetParamSimple(map, prefix + "OutputTotalToken", this.OutputTotalToken);
            this.SetParamSimple(map, prefix + "CacheTotalToken", this.CacheTotalToken);
            this.SetParamSimple(map, prefix + "SearchRequestCount", this.SearchRequestCount);
            this.SetParamSimple(map, prefix + "SearchCount", this.SearchCount);
            this.SetParamSimple(map, prefix + "RequestCount", this.RequestCount);
            this.SetParamSimple(map, prefix + "RequestFailCount", this.RequestFailCount);
        }
    }
}

