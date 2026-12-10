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

namespace TencentCloud.Tcbr.V20220217.Models
{
    using System.Collections.Generic;

    public class VersionFlowInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 版本名
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VersionName")]
        public string VersionName{ get; set; }

        /// <summary>
        /// 是否默认版本
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsDefaultPriority")]
        public bool? IsDefaultPriority{ get; set; }

        /// <summary>
        /// 流量比例
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FlowRatio")]
        public long? FlowRatio{ get; set; }

        /// <summary>
        /// 测试KV值
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UrlParam")]
        public ObjectKV UrlParam{ get; set; }

        /// <summary>
        /// 权重
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Priority")]
        public long? Priority{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "VersionName", this.VersionName);
            this.SetParamSimple(map, prefix + "IsDefaultPriority", this.IsDefaultPriority);
            this.SetParamSimple(map, prefix + "FlowRatio", this.FlowRatio);
            this.SetParamObj(map, prefix + "UrlParam.", this.UrlParam);
            this.SetParamSimple(map, prefix + "Priority", this.Priority);
        }
    }
}

