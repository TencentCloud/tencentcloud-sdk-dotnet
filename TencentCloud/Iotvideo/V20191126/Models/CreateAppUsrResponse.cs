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

    public class CreateAppUsrResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 厂商云标识用户的唯一ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CunionId")]
        public string CunionId{ get; set; }

        /// <summary>
        /// 客户的终端用户在IoT Video上的唯一标识ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AccessId")]
        public string AccessId{ get; set; }

        /// <summary>
        /// 用户是否为新创建
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NewRegist")]
        public bool? NewRegist{ get; set; }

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
            this.SetParamSimple(map, prefix + "CunionId", this.CunionId);
            this.SetParamSimple(map, prefix + "AccessId", this.AccessId);
            this.SetParamSimple(map, prefix + "NewRegist", this.NewRegist);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

