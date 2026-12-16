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

namespace TencentCloud.Tcb.V20180608.Models
{
    using System.Collections.Generic;

    public class PGConfig : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>规格</p><ul><li>pg.it.micro1：0.5核 1 GiB，磁盘 20～16000 GB </li><li>pg.it.small2：1 核 2 GiB，磁盘 20～32000 GB </li><li>pg.it.medium4：2 核 4 GiB，磁盘 20～32000 GB </li><li>pg.it.medium6：2 核 6 GiB，磁盘 20～32000 GB </li><li>pg.it.large8：4 核 8 GiB，磁盘 20～32000 GB </li><li>pg.it.2xlarge16：8 核 16 GiB，磁盘 20～32000 GB </li><li>pg.it.4xlarge32：16 核 32 GiB，磁盘 20～32000 GB </li><li>pg.it.8xlarge64：32 核 64 GiB，磁盘 20～32000 GB</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PGSpec")]
        public string PGSpec{ get; set; }

        /// <summary>
        /// <p>磁盘大小；取值必须大于或等于20且为10的倍数。</p><p>单位：GB</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PGStorage")]
        public long? PGStorage{ get; set; }

        /// <summary>
        /// <p>实例类型（微型/标准）</p><ul><li>SHARED：微型</li><li>DEDICATED：标准</li><li>仅满足要求的套餐支持标准pg；仅有标准pg支持指定pg参数（如规格、磁盘）</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TenantType")]
        public string TenantType{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "PGSpec", this.PGSpec);
            this.SetParamSimple(map, prefix + "PGStorage", this.PGStorage);
            this.SetParamSimple(map, prefix + "TenantType", this.TenantType);
        }
    }
}

