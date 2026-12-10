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

namespace TencentCloud.Weilingwith.V20230427.Models
{
    using System.Collections.Generic;

    public class AlarmStatusData : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 告警状态ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StatusID")]
        public string StatusID{ get; set; }

        /// <summary>
        /// 告警状态名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StatusName")]
        public string StatusName{ get; set; }

        /// <summary>
        /// 告警状态类型
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StatusType")]
        public string StatusType{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "StatusID", this.StatusID);
            this.SetParamSimple(map, prefix + "StatusName", this.StatusName);
            this.SetParamSimple(map, prefix + "StatusType", this.StatusType);
        }
    }
}

