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

namespace TencentCloud.Iotvideoindustry.V20201201.Models
{
    using System.Collections.Generic;

    public class TimeTemplateSpec : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 一周中的周几
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DayofWeek")]
        public long? DayofWeek{ get; set; }

        /// <summary>
        /// 时间片段的开始时分。格式【HH:MM】
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BeginTime")]
        public string BeginTime{ get; set; }

        /// <summary>
        /// 时间片段的结束时分。格式【HH:MM】
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndTime")]
        public string EndTime{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "DayofWeek", this.DayofWeek);
            this.SetParamSimple(map, prefix + "BeginTime", this.BeginTime);
            this.SetParamSimple(map, prefix + "EndTime", this.EndTime);
        }
    }
}

