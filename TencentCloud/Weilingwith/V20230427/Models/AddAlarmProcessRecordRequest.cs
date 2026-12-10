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

namespace TencentCloud.Weilingwith.V20230427.Models
{
    using System.Collections.Generic;

    public class AddAlarmProcessRecordRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 处理记录项
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RecordSet")]
        public ProcessRecordInfo[] RecordSet{ get; set; }

        /// <summary>
        /// 工作空间id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WorkspaceId")]
        public long? WorkspaceId{ get; set; }

        /// <summary>
        /// 应用token
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApplicationToken")]
        public string ApplicationToken{ get; set; }

        /// <summary>
        /// 非孪生平台外部应用appid
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApplicationId")]
        public long? ApplicationId{ get; set; }

        /// <summary>
        /// 此字段填写的是非孪生中台的用户id（多个用逗号分隔），如果是非孪生中台用户必填该字段
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExtendOne")]
        public string ExtendOne{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArrayObj(map, prefix + "RecordSet.", this.RecordSet);
            this.SetParamSimple(map, prefix + "WorkspaceId", this.WorkspaceId);
            this.SetParamSimple(map, prefix + "ApplicationToken", this.ApplicationToken);
            this.SetParamSimple(map, prefix + "ApplicationId", this.ApplicationId);
            this.SetParamSimple(map, prefix + "ExtendOne", this.ExtendOne);
        }
    }
}

