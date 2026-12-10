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

namespace TencentCloud.Cfw.V20190904.Models
{
    using System.Collections.Generic;

    public class ModifyEdgeIpSwitchRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>0 关闭开关<br>1 打开开关<br>2 不操作开关，此次切换模式</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Enable")]
        public long? Enable{ get; set; }

        /// <summary>
        /// <p>操作开关详情</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EdgeIpSwitchLst")]
        public EdgeIpSwitch[] EdgeIpSwitchLst{ get; set; }

        /// <summary>
        /// <p>0 不自动选择子网<br>1 自动选择子网创建私有连接</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AutoChooseSubnet")]
        public long? AutoChooseSubnet{ get; set; }

        /// <summary>
        /// <p>0 切换为旁路<br>1 切换为串行<br>2 不切换模式，此次操作开关</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SwitchMode")]
        public long? SwitchMode{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Enable", this.Enable);
            this.SetParamArrayObj(map, prefix + "EdgeIpSwitchLst.", this.EdgeIpSwitchLst);
            this.SetParamSimple(map, prefix + "AutoChooseSubnet", this.AutoChooseSubnet);
            this.SetParamSimple(map, prefix + "SwitchMode", this.SwitchMode);
        }
    }
}

