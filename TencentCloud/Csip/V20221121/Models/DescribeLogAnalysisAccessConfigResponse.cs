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

    public class DescribeLogAnalysisAccessConfigResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>LogAccessList 的日志格式版本。多成员时取第一个成员</p>枚举值：1：老版2：新版
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ActiveVersion")]
        public long? ActiveVersion{ get; set; }

        /// <summary>
        /// <p>存储页、投递页使用的当前可配置产品，结构同 LogAccessList。按成员合并：先取 LogAccessList，再补上 V1LogAccessList 里尚未出现的产品（V2 上即主机、容器等）。同一产品以 LogAccessList 整条为准，不并入老版历史分组。V1 账号与 LogAccessList 相同</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConfigLogAccessList")]
        public LogAccessSourceEntry[] ConfigLogAccessList{ get; set; }

        /// <summary>
        /// 唯一请求 ID，由服务端生成，每次请求都会返回（若请求因其他原因未能抵达服务端，则该次请求不会获得 RequestId）。定位问题时需要提供该次请求的 RequestId。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequestId")]
        public string RequestId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ActiveVersion", this.ActiveVersion);
            this.SetParamArrayObj(map, prefix + "ConfigLogAccessList.", this.ConfigLogAccessList);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

