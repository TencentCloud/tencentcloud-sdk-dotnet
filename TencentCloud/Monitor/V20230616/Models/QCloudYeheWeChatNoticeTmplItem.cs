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

namespace TencentCloud.Monitor.V20230616.Models
{
    using System.Collections.Generic;

    public class QCloudYeheWeChatNoticeTmplItem : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 告警内容模板
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AlarmContentTmpl")]
        public string AlarmContentTmpl{ get; set; }

        /// <summary>
        /// 告警对象模板
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AlarmObjectTmpl")]
        public string AlarmObjectTmpl{ get; set; }

        /// <summary>
        /// 告警地域模板
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AlarmRegionTmpl")]
        public string AlarmRegionTmpl{ get; set; }

        /// <summary>
        /// 告警时间模板
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AlarmTimeTmpl")]
        public string AlarmTimeTmpl{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "AlarmContentTmpl", this.AlarmContentTmpl);
            this.SetParamSimple(map, prefix + "AlarmObjectTmpl", this.AlarmObjectTmpl);
            this.SetParamSimple(map, prefix + "AlarmRegionTmpl", this.AlarmRegionTmpl);
            this.SetParamSimple(map, prefix + "AlarmTimeTmpl", this.AlarmTimeTmpl);
        }
    }
}

