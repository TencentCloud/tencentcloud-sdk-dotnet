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

    public class CoverStaffInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 轮班人员id组
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CoverStaffIDs")]
        public string[] CoverStaffIDs{ get; set; }

        /// <summary>
        /// 轮班开始时间
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CoverStartTime")]
        public long? CoverStartTime{ get; set; }

        /// <summary>
        /// 轮班结束时间
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CoverEndTime")]
        public long? CoverEndTime{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArraySimple(map, prefix + "CoverStaffIDs.", this.CoverStaffIDs);
            this.SetParamSimple(map, prefix + "CoverStartTime", this.CoverStartTime);
            this.SetParamSimple(map, prefix + "CoverEndTime", this.CoverEndTime);
        }
    }
}

