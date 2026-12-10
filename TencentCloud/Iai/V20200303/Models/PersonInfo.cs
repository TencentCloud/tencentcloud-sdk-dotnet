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

    public class PersonInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 人员名称。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PersonName")]
        public string PersonName{ get; set; }

        /// <summary>
        /// 人员Id。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PersonId")]
        public string PersonId{ get; set; }

        /// <summary>
        /// 人员性别。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Gender")]
        public long? Gender{ get; set; }

        /// <summary>
        /// 人员描述字段内容。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PersonExDescriptions")]
        public string[] PersonExDescriptions{ get; set; }

        /// <summary>
        /// 包含的人脸照片列表。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FaceIds")]
        public string[] FaceIds{ get; set; }

        /// <summary>
        /// 人员的创建时间和日期 CreationTimestamp。
        /// - CreationTimestamp 的值是自 Unix 纪元时间到Person创建时间的毫秒数。 
        /// - Unix 纪元时间是 1970 年 1 月 1 日星期四，协调世界时 (UTC) 00:00:00。
        /// - 有关更多信息，请参阅 Unix 时间。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreationTimestamp")]
        public ulong? CreationTimestamp{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "PersonName", this.PersonName);
            this.SetParamSimple(map, prefix + "PersonId", this.PersonId);
            this.SetParamSimple(map, prefix + "Gender", this.Gender);
            this.SetParamArraySimple(map, prefix + "PersonExDescriptions.", this.PersonExDescriptions);
            this.SetParamArraySimple(map, prefix + "FaceIds.", this.FaceIds);
            this.SetParamSimple(map, prefix + "CreationTimestamp", this.CreationTimestamp);
        }
    }
}

