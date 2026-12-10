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

    public class UnHandleEvent : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 伪攻击链类型
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EventTableListStruct")]
        public UnHandleEventDetail[] EventTableListStruct{ get; set; }

        /// <summary>
        /// 1 是  0否
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BaseLineUser")]
        public ulong? BaseLineUser{ get; set; }

        /// <summary>
        /// 1 打开 0 关闭
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BaseLineInSwitch")]
        public ulong? BaseLineInSwitch{ get; set; }

        /// <summary>
        /// 1 打开 0 关闭
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BaseLineOutSwitch")]
        public ulong? BaseLineOutSwitch{ get; set; }

        /// <summary>
        /// vpc间防火墙实例数量
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VpcFwCount")]
        public ulong? VpcFwCount{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArrayObj(map, prefix + "EventTableListStruct.", this.EventTableListStruct);
            this.SetParamSimple(map, prefix + "BaseLineUser", this.BaseLineUser);
            this.SetParamSimple(map, prefix + "BaseLineInSwitch", this.BaseLineInSwitch);
            this.SetParamSimple(map, prefix + "BaseLineOutSwitch", this.BaseLineOutSwitch);
            this.SetParamSimple(map, prefix + "VpcFwCount", this.VpcFwCount);
        }
    }
}

