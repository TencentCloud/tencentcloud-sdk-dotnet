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

namespace TencentCloud.Ags.V20250920.Models
{
    using System.Collections.Generic;

    public class ResizeResources : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>沙箱实例主容器的 CPU 规格。可按核或毫核指定，例如 2 和 2000m 均表示 2 核。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CPU")]
        public string CPU{ get; set; }

        /// <summary>
        /// <p>沙箱实例主容器的内存规格。使用 Gi 或 Mi 指定，例如 4Gi 和 4096Mi 均表示 4 GiB。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Memory")]
        public string Memory{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "CPU", this.CPU);
            this.SetParamSimple(map, prefix + "Memory", this.Memory);
        }
    }
}

