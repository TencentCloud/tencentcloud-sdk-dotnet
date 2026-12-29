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

namespace TencentCloud.Fwm.V20250611.Models
{
    using System.Collections.Generic;

    public class DescribeSecurityGroupRulesResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 规则列表
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Rules")]
        public SecGroupRuleResp[] Rules{ get; set; }

        /// <summary>
        /// 总数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TotalCount")]
        public long? TotalCount{ get; set; }

        /// <summary>
        /// 不过滤的规则总数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AllTotalCount")]
        public long? AllTotalCount{ get; set; }

        /// <summary>
        /// 已占用优先级位图，Base64 编码。解码后第 N 位（bit 0 起）为 1 表示优先级 N+1 已被占用：第 1 字节的 bit0 对应优先级 1，bit7 对应优先级 8，第 2 字节的 bit0 对应优先级 9，依此类推。长度 = ceil(最大优先级 / 8) 字节，超出位图长度的优先级视为空闲；空串表示该作用域下没有规则。该字段供前端在用户输入优先级时即时提示冲突。系统自动分配模式下同样返回，前端可忽略。作用域：互联网边界/NAT 边界按「规则组+方向」，VPC 边界/企业安全组按「规则组」。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OccupiedBitmap")]
        public string OccupiedBitmap{ get; set; }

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
            this.SetParamArrayObj(map, prefix + "Rules.", this.Rules);
            this.SetParamSimple(map, prefix + "TotalCount", this.TotalCount);
            this.SetParamSimple(map, prefix + "AllTotalCount", this.AllTotalCount);
            this.SetParamSimple(map, prefix + "OccupiedBitmap", this.OccupiedBitmap);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

