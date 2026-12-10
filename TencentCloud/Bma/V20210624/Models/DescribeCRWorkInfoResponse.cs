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

namespace TencentCloud.Bma.V20210624.Models
{
    using System.Collections.Generic;

    public class DescribeCRWorkInfoResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 作品名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WorkName")]
        public string WorkName{ get; set; }

        /// <summary>
        /// 监测状态
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MonitorStatus")]
        public long? MonitorStatus{ get; set; }

        /// <summary>
        /// 授权文件状态
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AuthStatus")]
        public long? AuthStatus{ get; set; }

        /// <summary>
        /// 委托书状态
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CommStatus")]
        public long? CommStatus{ get; set; }

        /// <summary>
        /// 是否著作权人
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsProducer")]
        public long? IsProducer{ get; set; }

        /// <summary>
        /// 存证证书状态
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EvidenceStatus")]
        public long? EvidenceStatus{ get; set; }

        /// <summary>
        /// 作品类型
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WorkCategory")]
        public string WorkCategory{ get; set; }

        /// <summary>
        /// 是否原创
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsOriginal")]
        public string IsOriginal{ get; set; }

        /// <summary>
        /// 是否已发表
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsRelease")]
        public string IsRelease{ get; set; }

        /// <summary>
        /// 著作权人姓名
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProducerName")]
        public string ProducerName{ get; set; }

        /// <summary>
        /// 发表时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProduceTime")]
        public string ProduceTime{ get; set; }

        /// <summary>
        /// 白名单
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WhiteLists")]
        public string[] WhiteLists{ get; set; }

        /// <summary>
        /// 作品描述
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WorkDesc")]
        public string WorkDesc{ get; set; }

        /// <summary>
        /// 授权书
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Authorization")]
        public string Authorization{ get; set; }

        /// <summary>
        /// 授权书生效日期
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AuthorizationStartTime")]
        public string AuthorizationStartTime{ get; set; }

        /// <summary>
        /// 授权书截止日期
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AuthorizationEndTime")]
        public string AuthorizationEndTime{ get; set; }

        /// <summary>
        /// 委托书
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Commission")]
        public string Commission{ get; set; }

        /// <summary>
        /// 委托书生效日期
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CommissionStartTime")]
        public string CommissionStartTime{ get; set; }

        /// <summary>
        /// 委托书截止日期
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CommissionEndTime")]
        public string CommissionEndTime{ get; set; }

        /// <summary>
        /// 存证证书
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EvidenceUrl")]
        public string EvidenceUrl{ get; set; }

        /// <summary>
        /// 存证证书生效日期
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EvidenceStartTime")]
        public string EvidenceStartTime{ get; set; }

        /// <summary>
        /// 存证证书截止日期
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EvidenceEndTime")]
        public string EvidenceEndTime{ get; set; }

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
            this.SetParamSimple(map, prefix + "WorkName", this.WorkName);
            this.SetParamSimple(map, prefix + "MonitorStatus", this.MonitorStatus);
            this.SetParamSimple(map, prefix + "AuthStatus", this.AuthStatus);
            this.SetParamSimple(map, prefix + "CommStatus", this.CommStatus);
            this.SetParamSimple(map, prefix + "IsProducer", this.IsProducer);
            this.SetParamSimple(map, prefix + "EvidenceStatus", this.EvidenceStatus);
            this.SetParamSimple(map, prefix + "WorkCategory", this.WorkCategory);
            this.SetParamSimple(map, prefix + "IsOriginal", this.IsOriginal);
            this.SetParamSimple(map, prefix + "IsRelease", this.IsRelease);
            this.SetParamSimple(map, prefix + "ProducerName", this.ProducerName);
            this.SetParamSimple(map, prefix + "ProduceTime", this.ProduceTime);
            this.SetParamArraySimple(map, prefix + "WhiteLists.", this.WhiteLists);
            this.SetParamSimple(map, prefix + "WorkDesc", this.WorkDesc);
            this.SetParamSimple(map, prefix + "Authorization", this.Authorization);
            this.SetParamSimple(map, prefix + "AuthorizationStartTime", this.AuthorizationStartTime);
            this.SetParamSimple(map, prefix + "AuthorizationEndTime", this.AuthorizationEndTime);
            this.SetParamSimple(map, prefix + "Commission", this.Commission);
            this.SetParamSimple(map, prefix + "CommissionStartTime", this.CommissionStartTime);
            this.SetParamSimple(map, prefix + "CommissionEndTime", this.CommissionEndTime);
            this.SetParamSimple(map, prefix + "EvidenceUrl", this.EvidenceUrl);
            this.SetParamSimple(map, prefix + "EvidenceStartTime", this.EvidenceStartTime);
            this.SetParamSimple(map, prefix + "EvidenceEndTime", this.EvidenceEndTime);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

