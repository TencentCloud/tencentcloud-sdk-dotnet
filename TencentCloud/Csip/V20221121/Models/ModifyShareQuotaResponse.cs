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

namespace TencentCloud.Csip.V20221121.Models
{
    using System.Collections.Generic;

    public class ModifyShareQuotaResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 请求处理结果。取值：0（请求已被正常处理，含部分账号被剔除或部分模块写入失败），明细见 ModuleResults。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Result")]
        public long? Result{ get; set; }

        /// <summary>
        /// 请求级结果说明。全部模块写入成功时为 success；任一模块失败时为 partial failure: <模块名列表>，模块级明细见 ModuleResults。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Msg")]
        public string Msg{ get; set; }

        /// <summary>
        /// 各模块处理结果列表，顺序与请求 ModuleList 一致，最多 8 个。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModuleResults")]
        public ModifyShareQuotaModuleResult[] ModuleResults{ get; set; }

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
            this.SetParamSimple(map, prefix + "Result", this.Result);
            this.SetParamSimple(map, prefix + "Msg", this.Msg);
            this.SetParamArrayObj(map, prefix + "ModuleResults.", this.ModuleResults);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

