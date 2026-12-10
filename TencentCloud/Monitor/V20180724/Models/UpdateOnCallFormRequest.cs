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

namespace TencentCloud.Monitor.V20180724.Models
{
    using System.Collections.Generic;

    public class UpdateOnCallFormRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>固定值，为&quot;monitor&quot;</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Module")]
        public string Module{ get; set; }

        /// <summary>
        /// <p>值班表id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OnCallFormID")]
        public string OnCallFormID{ get; set; }

        /// <summary>
        /// <p>值班表名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OnCallFormName")]
        public string OnCallFormName{ get; set; }

        /// <summary>
        /// <p>值班人员id组</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StaffInfos")]
        public StaffInfo[] StaffInfos{ get; set; }

        /// <summary>
        /// <p>轮转类型</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RotationType")]
        public string RotationType{ get; set; }

        /// <summary>
        /// <p>换班时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ShiftTime")]
        public string ShiftTime{ get; set; }

        /// <summary>
        /// <p>有效期开始时间，单位s</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EffectiveStartTime")]
        public long? EffectiveStartTime{ get; set; }

        /// <summary>
        /// <p>有效期结束时间，单位s</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EffectiveEndTime")]
        public long? EffectiveEndTime{ get; set; }

        /// <summary>
        /// <p>时区(-12 - 12)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TimeZone")]
        public float? TimeZone{ get; set; }

        /// <summary>
        /// <p>值班表描述</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OnCallFormDesc")]
        public string OnCallFormDesc{ get; set; }

        /// <summary>
        /// <p>轮班信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CoverStaffInfos")]
        public CoverStaffInfo[] CoverStaffInfos{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Module", this.Module);
            this.SetParamSimple(map, prefix + "OnCallFormID", this.OnCallFormID);
            this.SetParamSimple(map, prefix + "OnCallFormName", this.OnCallFormName);
            this.SetParamArrayObj(map, prefix + "StaffInfos.", this.StaffInfos);
            this.SetParamSimple(map, prefix + "RotationType", this.RotationType);
            this.SetParamSimple(map, prefix + "ShiftTime", this.ShiftTime);
            this.SetParamSimple(map, prefix + "EffectiveStartTime", this.EffectiveStartTime);
            this.SetParamSimple(map, prefix + "EffectiveEndTime", this.EffectiveEndTime);
            this.SetParamSimple(map, prefix + "TimeZone", this.TimeZone);
            this.SetParamSimple(map, prefix + "OnCallFormDesc", this.OnCallFormDesc);
            this.SetParamArrayObj(map, prefix + "CoverStaffInfos.", this.CoverStaffInfos);
        }
    }
}

