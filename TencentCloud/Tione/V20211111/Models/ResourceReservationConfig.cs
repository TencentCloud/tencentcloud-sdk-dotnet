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

namespace TencentCloud.Tione.V20211111.Models
{
    using System.Collections.Generic;

    public class ResourceReservationConfig : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>是否开启重启保留资源</p><p>默认值：false</p><p>开启后，任务自动重启时会为新任务保留原任务占用的节点资源，保留时长由 ReserveDurationInHours 指定；新任务开始调度后自动释放。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Enable")]
        public bool? Enable{ get; set; }

        /// <summary>
        /// <p>重启保留资源的保留时长</p><p>取值范围：[1, 9999]</p><p>单位：小时</p><p>仅在 Enable 为 true 时生效；Enable 为 true 时该值必须大于 0。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReserveDurationInHours")]
        public ulong? ReserveDurationInHours{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Enable", this.Enable);
            this.SetParamSimple(map, prefix + "ReserveDurationInHours", this.ReserveDurationInHours);
        }
    }
}

