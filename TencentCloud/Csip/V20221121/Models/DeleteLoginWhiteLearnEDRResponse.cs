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

    public class DeleteLoginWhiteLearnEDRResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>删除的主机记录行数（一个规则组可能含多行，与自定义白名单接口按规则条数统计的口径不同）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeletedCount")]
        public long? DeletedCount{ get; set; }

        /// <summary>
        /// <p>删除失败的账号 AppId 列表；仅当全部失败时才返回错误</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FailedAppIds")]
        public ulong?[] FailedAppIds{ get; set; }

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
            this.SetParamSimple(map, prefix + "DeletedCount", this.DeletedCount);
            this.SetParamArraySimple(map, prefix + "FailedAppIds.", this.FailedAppIds);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

