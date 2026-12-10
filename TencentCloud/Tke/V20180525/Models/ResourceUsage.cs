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

namespace TencentCloud.Tke.V20180525.Models
{
    using System.Collections.Generic;

    public class ResourceUsage : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 资源类型，参考k8s 官方资源
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// 资源使用量，单位：个数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Usage")]
        public ulong? Usage{ get; set; }

        /// <summary>
        /// 资源使用详情
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Details")]
        public ResourceUsageDetail[] Details{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "Usage", this.Usage);
            this.SetParamArrayObj(map, prefix + "Details.", this.Details);
        }
    }
}

