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

namespace TencentCloud.Ccc.V20200210.Models
{
    using System.Collections.Generic;

    public class DescribeAutoCalloutTaskResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 任务名
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// 任务描述
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// 任务起始时间戳
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NotBefore")]
        public long? NotBefore{ get; set; }

        /// <summary>
        /// 任务结束时间戳
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NotAfter")]
        public long? NotAfter{ get; set; }

        /// <summary>
        /// 主叫列表
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Callers")]
        public string[] Callers{ get; set; }

        /// <summary>
        /// 被叫信息列表
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Callees")]
        public AutoCalloutTaskCalleeInfo[] Callees{ get; set; }

        /// <summary>
        /// 任务使用的IvrId
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IvrId")]
        public ulong? IvrId{ get; set; }

        /// <summary>
        /// 任务状态 0初始 1运行中 2已完成 3结束中 4已终止 5已暂停
        /// </summary>
        [Newtonsoft.Json.JsonProperty("State")]
        public ulong? State{ get; set; }

        /// <summary>
        /// 最大振铃时长，达到时长阈值自动挂断。 仅自携号码支持当前参数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxRingTimeoutSecond")]
        public long? MaxRingTimeoutSecond{ get; set; }

        /// <summary>
        /// 唯一请求 ID，由服务端生成，每次请求都会返回（若请求因其他原因未能抵达服务端，则该次请求不会获得 RequestId）。定位问题时需要提供该次请求的 RequestId。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequestId")]
        public string RequestId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamSimple(map, prefix + "NotBefore", this.NotBefore);
            this.SetParamSimple(map, prefix + "NotAfter", this.NotAfter);
            this.SetParamArraySimple(map, prefix + "Callers.", this.Callers);
            this.SetParamArrayObj(map, prefix + "Callees.", this.Callees);
            this.SetParamSimple(map, prefix + "IvrId", this.IvrId);
            this.SetParamSimple(map, prefix + "State", this.State);
            this.SetParamSimple(map, prefix + "MaxRingTimeoutSecond", this.MaxRingTimeoutSecond);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

