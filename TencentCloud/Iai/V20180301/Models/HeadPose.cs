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

namespace TencentCloud.Iai.V20180301.Models
{
    using System.Collections.Generic;

    public class HeadPose : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 上下偏移。
        /// - 取值范围：[-30,30]。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Pitch")]
        public long? Pitch{ get; set; }

        /// <summary>
        /// 左右偏移。
        /// - 取值范围：[-30,30]。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Yaw")]
        public long? Yaw{ get; set; }

        /// <summary>
        /// 平面旋转。
        /// - 取值范围：[-180,180]。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Roll")]
        public long? Roll{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Pitch", this.Pitch);
            this.SetParamSimple(map, prefix + "Yaw", this.Yaw);
            this.SetParamSimple(map, prefix + "Roll", this.Roll);
        }
    }
}

