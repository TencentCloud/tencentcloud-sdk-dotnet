/*
 * Copyright (c) 2018 Tencent. All Rights Reserved.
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

namespace TencentCloud.Ecc.V20181213
{

   using System.Threading.Tasks;
   using TencentCloud.Ecc.V20181213.Models;

   public class EccClient : TencentCloud.Common.AbstractClient{

       private const string endpoint = "ecc.tencentcloudapi.com";
       private const string version = "2018-12-13";
       private const string sdkVersion = "SDK_NET_3.0.1551";

        /// <summary>
        /// Client constructor.
        /// </summary>
        /// <param name="credential">Credentials.</param>
        /// <param name="region">Region name, such as "ap-guangzhou".</param>
        public EccClient(TencentCloud.Common.Credential credential, string region)
            : this(credential, region, new TencentCloud.Common.Profile.ClientProfile { Language = TencentCloud.Common.Profile.Language.ZH_CN })
        {

        }

        /// <summary>
        /// Client Constructor.
        /// </summary>
        /// <param name="credential">Credentials.</param>
        /// <param name="region">Region name, such as "ap-guangzhou".</param>
        /// <param name="profile">Client profiles.</param>
        public EccClient(TencentCloud.Common.Credential credential, string region, TencentCloud.Common.Profile.ClientProfile profile)
            : base(endpoint, version, credential, region, profile)
        {
            SdkVersion = sdkVersion;
        }

        /// <summary>
        /// 产品规划
        /// 
        /// https://ecc.tencentcloudapi.com/?Action=CorrectMultiImage
        /// 多图像识别批改接口
        /// </summary>
        /// <param name="req"><see cref="CorrectMultiImageRequest"/></param>
        /// <returns><see cref="CorrectMultiImageResponse"/></returns>
        public Task<CorrectMultiImageResponse> CorrectMultiImage(CorrectMultiImageRequest req)
        {
            return InternalRequestAsync<CorrectMultiImageResponse>(req, "CorrectMultiImage");
        }

        /// <summary>
        /// 产品规划
        /// 
        /// https://ecc.tencentcloudapi.com/?Action=CorrectMultiImage
        /// 多图像识别批改接口
        /// </summary>
        /// <param name="req"><see cref="CorrectMultiImageRequest"/></param>
        /// <returns><see cref="CorrectMultiImageResponse"/></returns>
        public CorrectMultiImageResponse CorrectMultiImageSync(CorrectMultiImageRequest req)
        {
            return InternalRequestAsync<CorrectMultiImageResponse>(req, "CorrectMultiImage")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 产品规划
        /// 
        /// 异步任务结果查询接口
        /// </summary>
        /// <param name="req"><see cref="DescribeTaskRequest"/></param>
        /// <returns><see cref="DescribeTaskResponse"/></returns>
        public Task<DescribeTaskResponse> DescribeTask(DescribeTaskRequest req)
        {
            return InternalRequestAsync<DescribeTaskResponse>(req, "DescribeTask");
        }

        /// <summary>
        /// 产品规划
        /// 
        /// 异步任务结果查询接口
        /// </summary>
        /// <param name="req"><see cref="DescribeTaskRequest"/></param>
        /// <returns><see cref="DescribeTaskResponse"/></returns>
        public DescribeTaskResponse DescribeTaskSync(DescribeTaskRequest req)
        {
            return InternalRequestAsync<DescribeTaskResponse>(req, "DescribeTask")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 产品规划
        /// 
        /// 纯文本英语作文批改
        /// </summary>
        /// <param name="req"><see cref="ECCRequest"/></param>
        /// <returns><see cref="ECCResponse"/></returns>
        public Task<ECCResponse> ECC(ECCRequest req)
        {
            return InternalRequestAsync<ECCResponse>(req, "ECC");
        }

        /// <summary>
        /// 产品规划
        /// 
        /// 纯文本英语作文批改
        /// </summary>
        /// <param name="req"><see cref="ECCRequest"/></param>
        /// <returns><see cref="ECCResponse"/></returns>
        public ECCResponse ECCSync(ECCRequest req)
        {
            return InternalRequestAsync<ECCResponse>(req, "ECC")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// 产品规划
        /// 
        /// https://ecc.tencentcloudapi.com/?Action=EHOCR
        /// 图像识别批改接口
        /// </summary>
        /// <param name="req"><see cref="EHOCRRequest"/></param>
        /// <returns><see cref="EHOCRResponse"/></returns>
        public Task<EHOCRResponse> EHOCR(EHOCRRequest req)
        {
            return InternalRequestAsync<EHOCRResponse>(req, "EHOCR");
        }

        /// <summary>
        /// 产品规划
        /// 
        /// https://ecc.tencentcloudapi.com/?Action=EHOCR
        /// 图像识别批改接口
        /// </summary>
        /// <param name="req"><see cref="EHOCRRequest"/></param>
        /// <returns><see cref="EHOCRResponse"/></returns>
        public EHOCRResponse EHOCRSync(EHOCRRequest req)
        {
            return InternalRequestAsync<EHOCRResponse>(req, "EHOCR")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

    }
}
