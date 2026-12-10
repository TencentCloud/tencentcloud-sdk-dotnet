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

namespace TencentCloud.Wedata.V20210820.Models
{
    using System.Collections.Generic;

    public class DeleteIntegrationTaskResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 任务删除成功与否标识
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Data")]
        public bool? Data{ get; set; }

        /// <summary>
        /// 任务删除成功与否标识
        /// 0表示删除成功
        /// 1 表示失败，失败原因见 DeleteErrInfo
        /// 100 表示running or suspend task can't be deleted失败，失败原因也会写到DeleteErrInfo里面
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeleteFlag")]
        public long? DeleteFlag{ get; set; }

        /// <summary>
        /// 删除失败原因
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeleteErrInfo")]
        public string DeleteErrInfo{ get; set; }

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
            this.SetParamSimple(map, prefix + "Data", this.Data);
            this.SetParamSimple(map, prefix + "DeleteFlag", this.DeleteFlag);
            this.SetParamSimple(map, prefix + "DeleteErrInfo", this.DeleteErrInfo);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

