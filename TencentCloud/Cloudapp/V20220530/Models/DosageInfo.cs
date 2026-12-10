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

namespace TencentCloud.Cloudapp.V20220530.Models
{
    using System.Collections.Generic;

    public class DosageInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>推量参数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DosageType")]
        public string DosageType{ get; set; }

        /// <summary>
        /// <p>按量计费项状态</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// <p>按量计费项激活时间</p><p>参数格式：2025-11-28T18:10:00+08:00</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ActivationDate")]
        public string ActivationDate{ get; set; }

        /// <summary>
        /// <p>按量计费项失活时间</p><p>参数格式：2025-11-28T18:10:00+08:00</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeactivationDate")]
        public string DeactivationDate{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "DosageType", this.DosageType);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "ActivationDate", this.ActivationDate);
            this.SetParamSimple(map, prefix + "DeactivationDate", this.DeactivationDate);
        }
    }
}

