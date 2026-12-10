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

namespace TencentCloud.Aca.V20210323.Models
{
    using System.Collections.Generic;

    public class DoctorInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 医生ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DoctorId")]
        public string DoctorId{ get; set; }

        /// <summary>
        /// 医生姓名
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DoctorName")]
        public string DoctorName{ get; set; }

        /// <summary>
        /// 医生电话
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DoctorPhone")]
        public string DoctorPhone{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "DoctorId", this.DoctorId);
            this.SetParamSimple(map, prefix + "DoctorName", this.DoctorName);
            this.SetParamSimple(map, prefix + "DoctorPhone", this.DoctorPhone);
        }
    }
}

