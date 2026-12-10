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

namespace TencentCloud.Tcss.V20201101.Models
{
    using System.Collections.Generic;

    public class DescribeAccessControlDetailResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 事件基本信息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EventBaseInfo")]
        public RunTimeEventBaseInfo EventBaseInfo{ get; set; }

        /// <summary>
        /// 进程信息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProcessInfo")]
        public ProcessDetailInfo ProcessInfo{ get; set; }

        /// <summary>
        /// 被篡改信息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TamperedFileInfo")]
        public FileAttributeInfo TamperedFileInfo{ get; set; }

        /// <summary>
        /// 事件描述
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EventDetail")]
        public AccessControlEventDescription EventDetail{ get; set; }

        /// <summary>
        /// 父进程信息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ParentProcessInfo")]
        public ProcessBaseInfo ParentProcessInfo{ get; set; }

        /// <summary>
        /// 祖先进程信息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AncestorProcessInfo")]
        public ProcessBaseInfo AncestorProcessInfo{ get; set; }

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
            this.SetParamObj(map, prefix + "EventBaseInfo.", this.EventBaseInfo);
            this.SetParamObj(map, prefix + "ProcessInfo.", this.ProcessInfo);
            this.SetParamObj(map, prefix + "TamperedFileInfo.", this.TamperedFileInfo);
            this.SetParamObj(map, prefix + "EventDetail.", this.EventDetail);
            this.SetParamObj(map, prefix + "ParentProcessInfo.", this.ParentProcessInfo);
            this.SetParamObj(map, prefix + "AncestorProcessInfo.", this.AncestorProcessInfo);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

