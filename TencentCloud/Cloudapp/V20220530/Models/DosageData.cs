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

    public class DosageData : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>用量唯一ID，用来标识唯一一条用量</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DosageId")]
        public string DosageId{ get; set; }

        /// <summary>
        /// <p>用量值（长整型数值）。需要小数数值时，可按用量单位缩放(小时-&gt;秒)，或者按10^8放大。dosage&gt;=0</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Dosage")]
        public ulong? Dosage{ get; set; }

        /// <summary>
        /// <p>开始时间，格式固定为：yyyy-MM-dd HH:mm:ss。以北京时间为时区。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StartTime")]
        public string StartTime{ get; set; }

        /// <summary>
        /// <p>结束时间，格式固定为：yyyy-MM-dd HH:mm:ss。以北京时间为时区。</p><p>如果是时长类型用量，Dosage取值需和 EndTime、StartTime的间隔时间保持一致，即满足 Dosage = EndTime - StartTime。EndTime不能低于计量的时间窗口</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndTime")]
        public string EndTime{ get; set; }

        /// <summary>
        /// <p>推量数据属性</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Attributes")]
        public DosageAttribute[] Attributes{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "DosageId", this.DosageId);
            this.SetParamSimple(map, prefix + "Dosage", this.Dosage);
            this.SetParamSimple(map, prefix + "StartTime", this.StartTime);
            this.SetParamSimple(map, prefix + "EndTime", this.EndTime);
            this.SetParamArrayObj(map, prefix + "Attributes.", this.Attributes);
        }
    }
}

