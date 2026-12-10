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

namespace TencentCloud.Iai.V20200303.Models
{
    using System.Collections.Generic;

    public class GetPersonBaseInfoResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 人员名称。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PersonName")]
        public string PersonName{ get; set; }

        /// <summary>
        /// 人员性别。
        /// - 取值范围：0代表未填写，1代表男性，2代表女性。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Gender")]
        public long? Gender{ get; set; }

        /// <summary>
        /// 包含的人脸 ID 列表。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FaceIds")]
        public string[] FaceIds{ get; set; }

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
            this.SetParamSimple(map, prefix + "PersonName", this.PersonName);
            this.SetParamSimple(map, prefix + "Gender", this.Gender);
            this.SetParamArraySimple(map, prefix + "FaceIds.", this.FaceIds);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

