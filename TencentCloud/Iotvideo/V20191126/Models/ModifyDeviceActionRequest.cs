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

namespace TencentCloud.Iotvideo.V20191126.Models
{
    using System.Collections.Generic;

    public class ModifyDeviceActionRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 设备TID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tid")]
        public string Tid{ get; set; }

        /// <summary>
        /// 如果设备处于休眠状态，是否唤醒设备
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Wakeup")]
        public bool? Wakeup{ get; set; }

        /// <summary>
        /// 物模型的分支路径
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Branch")]
        public string Branch{ get; set; }

        /// <summary>
        /// 写入的物模型数据，如果是json需要转义成字符串
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Value")]
        public string Value{ get; set; }

        /// <summary>
        /// Value字段的类型是否为数值（float、int）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsNum")]
        public bool? IsNum{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Tid", this.Tid);
            this.SetParamSimple(map, prefix + "Wakeup", this.Wakeup);
            this.SetParamSimple(map, prefix + "Branch", this.Branch);
            this.SetParamSimple(map, prefix + "Value", this.Value);
            this.SetParamSimple(map, prefix + "IsNum", this.IsNum);
        }
    }
}

